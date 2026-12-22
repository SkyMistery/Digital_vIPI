using Microsoft.EntityFrameworkCore;
using Vipi.Application.Abstractions;
using Vipi.Application.Aor;
using Vipi.Application.Content;
using Vipi.Application.Stats;
using Vipi.Domain.Entities;

namespace Vipi.Infrastructure.Persistence;

/// <summary>
/// Le letture delle pagine statistiche.
///
/// <para>⚠️ Il filtro delle connessioni-lampo (&lt; 60 s) è <b>uno solo</b>, in <see cref="Contate"/>, e ogni
/// lettura ci passa: una soglia ripetuta in sei query è una soglia che un giorno sarà diversa in una di esse.</para>
/// </summary>
public sealed class EfAtcStatsQueries : IAtcStatsQueries
{
    private readonly VipiDbContext _db;

    public EfAtcStatsQueries(VipiDbContext db) => _db = db;

    private IQueryable<AtcSession> Contate(int? userId, DateTimeOffset from, DateTimeOffset to)
    {
        var da = from.UtcDateTime;
        var a = to.UtcDateTime;
        var soglia = (int)StatsCounting.MinCountedSession.TotalSeconds;

        // ⚠️ DiDivisione() sta qui, nell'imbuto di ogni lettura: dal 28 agosto 2026 la tabella contiene
        // anche le postazioni del resto del mondo, che sono la maggioranza delle righe. Senza questo filtro
        // le ore, la classifica e i movimenti della divisione diventerebbero quelli del pianeta.
        var q = _db.AtcSessions.AsNoTracking().DiDivisione()
            .Where(s => s.StartUtc >= da && s.StartUtc <= a && s.DurationSeconds >= soglia);

        return userId is { } vid ? q.Where(s => s.UserId == vid) : q;
    }

    /// <summary>
    /// Le sessioni contate, ristrette al filtro delle postazioni.
    ///
    /// <para>Il filtro si risolve prima in un elenco di nominativi <b>com'erano scritti</b> — sul database vero le
    /// postazioni distinte sono circa duecento — e la query prende quelli: così la regola (tipo, luogo, rinomine) sta
    /// in <see cref="StatsFilter.Matches"/> e non in una traduzione SQL per ogni provider.</para>
    /// </summary>
    private async Task<IQueryable<AtcSession>> ContateAsync(
        int? userId, DateTimeOffset from, DateTimeOffset to, StatsFilter? filter, CancellationToken ct)
    {
        var q = Contate(userId, from, to);
        if (filter is null || filter.IsEmpty) return q;

        var tutti = await Contate(null, from, to).Select(s => s.Callsign).Distinct().ToListAsync(ct);
        var ammesso = await AmmessoAsync(filter, from, to, ct);
        var nominativi = tutti.Where(ammesso).ToList();
        return q.Where(s => nominativi.Contains(s.Callsign));
    }

    /// <summary>L'ultimo filtro risolto. La pagina fa sei letture con lo stesso filtro e lo stesso istante: rinomine e
    /// scali dell'ACC si leggono una volta. ⚠️ La chiave porta la finestra, quindi il caricamento dopo li rilegge.</summary>
    private (StatsFilter Filtro, DateTimeOffset Da, DateTimeOffset A, Func<string, bool> Ammesso)? _risolto;

    private async Task<Func<string, bool>> AmmessoAsync(
        StatsFilter filter, DateTimeOffset from, DateTimeOffset to, CancellationToken ct)
    {
        if (_risolto is { } r && r.Filtro == filter && r.Da == from && r.A == to) return r.Ammesso;

        var storia = await StoriaDeiNominativiAsync(ct);
        var scali = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        if (filter.Where is { } dove && !filter.IsCallsign)
            scali.UnionWith(await _db.Airports.AsNoTracking()
                .Where(a => a.Acc!.Code == dove).Select(a => a.Icao).ToListAsync(ct));

        // Anche il nominativo cercato può essere quello vecchio: un indirizzo salvato prima della rinomina.
        var attuale = filter.IsCallsign ? filter with { Where = storia.Canonical(filter.Where!).ToUpperInvariant() } : filter;
        Func<string, bool> ammesso = c => attuale.Matches(storia.Canonical(c.Trim()), scali);
        _risolto = (filter, from, to, ammesso);
        return ammesso;
    }

    /// <summary>
    /// 🔴 T-030 (revisione del 13 settembre 2026): il <b>riassunto mensile</b> delle sessioni già potate, per i mesi
    /// che cadono <b>interi</b> nella finestra. Si scriveva e non si leggeva mai: dopo la potatura il periodo
    /// lungo, la classifica e le posizioni perdevano i mesi vecchi, un po' di più ogni notte.
    ///
    /// <para>⚠️ Riassunto e sessioni sono DISGIUNTI — la potatura riassume e cancella nella stessa transazione —
    /// quindi si sommano senza contare due volte. Un mese a cavallo dell'inizio resta fuori: non si sa quanto
    /// ne stia dentro. Quel che il riassunto non sa dire, dichiarato: i turni (non ha la chiave) e la soglia
    /// delle connessioni-lampo (ci sono confluite tutte).</para>
    /// </summary>
    private async Task<List<AtcMonthRollup>> RiassuntiAsync(
        int? userId, DateTimeOffset from, DateTimeOffset to, StatsFilter? filter, CancellationToken ct)
    {
        var da = from.UtcDateTime;
        var a = to.UtcDateTime;
        var q = _db.AtcMonthRollups.AsNoTracking().Where(r => r.Month >= da && r.Month <= a);
        if (userId is { } vid) q = q.Where(r => r.UserId == vid);
        var righe = await q.ToListAsync(ct);
        if (filter is null || filter.IsEmpty || righe.Count == 0) return righe;
        var ammesso = await AmmessoAsync(filter, from, to, ct);
        return righe.Where(r => ammesso(r.Callsign)).ToList();
    }

    public async Task<StatsTotals> TotalsAsync(
        int? userId, DateTimeOffset from, DateTimeOffset to,
        StatsFilter? filter = null, CancellationToken ct = default)
    {
        var q = await ContateAsync(userId, from, to, filter, ct);

        // Un solo giro sul database: i turni sono il conteggio dei distinti, non una seconda query.
        var righe = await q
            .Select(s => new { s.ShiftKey, s.DurationSeconds, s.MovementCount, s.TrafficCount })
            .ToListAsync(ct);
        var riassunti = await RiassuntiAsync(userId, from, to, filter, ct);

        return new StatsTotals(
            Sessions: righe.Count + riassunti.Sum(r => r.Sessions),
            Shifts: righe.Select(r => r.ShiftKey).Distinct().Count(),
            Seconds: righe.Sum(r => (long)r.DurationSeconds) + riassunti.Sum(r => r.Seconds),
            Movements: righe.Sum(r => r.MovementCount) + riassunti.Sum(r => r.TrafficMoved),
            Presences: righe.Sum(r => r.TrafficCount) + riassunti.Sum(r => r.TrafficSeen));
    }

    public async Task<IReadOnlyList<StatsByKey>> ByPositionAsync(
        int? userId, DateTimeOffset from, DateTimeOffset to, int limit = 20,
        StatsFilter? filter = null, CancellationToken ct = default)
    {
        limit = Math.Max(1, limit);

        // ⚠️ La proiezione del raggruppamento va in un tipo ANONIMO, non nel record: EF non sa tradurre un
        // `GroupBy` che costruisce un record, e lancia a runtime — cioè con la pagina già aperta, non in
        // compilazione. Trovato aprendo la pagina davvero, ed è il motivo per cui questa classe ora ha i test.
        var gruppi = (await ContateAsync(userId, from, to, filter, ct))
            .GroupBy(s => s.Callsign)
            .Select(g => new
            {
                Key = g.Key,
                Sessions = g.Count(),
                Seconds = g.Sum(s => s.DurationSeconds),
                Movements = g.Sum(s => s.MovementCount),
            })
            .OrderByDescending(r => r.Seconds);

        // Le sessioni portano il nominativo di ALLORA, e giustamente: dicono un fatto. Ma una postazione
        // rinominata a giugno non deve comparire come due righe che si dividono le ore. Si traduce in lettura.
        var storia = await StoriaDeiNominativiAsync(ct);
        var riassunti = await RiassuntiAsync(userId, from, to, filter, ct);
        if (storia.IsEmpty && riassunti.Count == 0)
            return (await gruppi.Take(limit).ToListAsync(ct))
                .Select(r => new StatsByKey(r.Key, r.Sessions, r.Seconds, r.Movements)).ToList();

        // ⚠️ Con le rinomine o i mesi riassunti in mezzo il `Take` NON può restare nel database: due righe che si
        // fondono possono entrare fra le prime dopo essere state sommate, e tagliare prima le escluderebbe. Si
        // tronca dopo, e le righe da fondere sono poche — sul database vero le postazioni distinte sono ~200.
        return (await gruppi.ToListAsync(ct))
            .Select(r => new StatsByKey(r.Key, r.Sessions, r.Seconds, r.Movements))
            .Concat(riassunti.Select(r => new StatsByKey(r.Callsign, r.Sessions, r.Seconds, r.TrafficMoved)))
            .GroupBy(r => storia.Canonical(r.Key), StringComparer.OrdinalIgnoreCase)
            .Select(g => new StatsByKey(g.Key, g.Sum(r => r.Sessions), g.Sum(r => r.Seconds),
                g.Sum(r => r.Movements)))
            .OrderByDescending(r => r.Seconds)
            .Take(limit)
            .ToList();
    }

    /// <summary>
    /// Le rinomine in archivio, per tradurre i nominativi storici. Normalmente la tabella è vuota e il
    /// chiamante non fa niente di diverso.
    /// </summary>
    private async Task<CallsignHistory> StoriaDeiNominativiAsync(CancellationToken ct)
    {
        var coppie = await _db.CallsignAliases.AsNoTracking()
            .Select(a => new { a.OldCallsign, a.NewCallsign })
            .ToListAsync(ct);
        return new CallsignHistory(coppie.Select(a => (a.OldCallsign, a.NewCallsign)));
    }

    public async Task<IReadOnlyList<StatsByKey>> ByMonthAsync(
        int? userId, DateTimeOffset from, DateTimeOffset to,
        StatsFilter? filter = null, CancellationToken ct = default)
    {
        // Il raggruppamento per mese si fa in memoria: le funzioni di data cambiano da un provider all'altro
        // (SQLite, Postgres, MariaDB) e qui le righe sono quelle di un anno di una persona, non un archivio.
        var righe = await (await ContateAsync(userId, from, to, filter, ct))
            .Select(s => new { s.StartUtc, s.DurationSeconds, s.MovementCount })
            .ToListAsync(ct);

        var riassunti = await RiassuntiAsync(userId, from, to, filter, ct);

        return righe
            .Select(r => new StatsByKey(r.StartUtc.ToString("yyyy-MM"), 1, r.DurationSeconds, r.MovementCount))
            .Concat(riassunti.Select(r => new StatsByKey(r.Month.ToString("yyyy-MM"), r.Sessions, r.Seconds, r.TrafficMoved)))
            .GroupBy(r => r.Key)
            .Select(g => new StatsByKey(g.Key, g.Sum(r => r.Sessions), g.Sum(r => r.Seconds), g.Sum(r => r.Movements)))
            .OrderBy(r => r.Key, StringComparer.Ordinal)
            .ToList();
    }

    public async Task<IReadOnlyList<StatsSessionRow>> SessionsAsync(
        int? userId, DateTimeOffset from, DateTimeOffset to, int limit = 50, CancellationToken ct = default)
    {
        var righe = await Contate(userId, from, to)
            .OrderByDescending(s => s.StartUtc)
            .Take(Math.Max(1, limit))
            .ToListAsync(ct);

        return righe.Select(Riga).ToList();
    }

    public async Task<StatsSessionDetail?> SessionAsync(long sessionId, CancellationToken ct = default)
    {
        var sessione = await _db.AtcSessions.AsNoTracking()
            .FirstOrDefaultAsync(s => s.SessionId == sessionId, ct);
        if (sessione is null) return null;

        var traffico = await _db.AtcSessionTraffic.AsNoTracking()
            .Where(t => t.SessionId == sessionId)
            .OrderBy(t => t.FirstSeenUtc).ThenBy(t => t.PilotCallsign)
            .ToListAsync(ct);

        // I callsign delle consegne: due id sulla riga, e un giro solo per tradurli. ⚠️ Non è una join
        // sulla tratta perché la sessione dall'altra parte può non esistere più (potatura del dettaglio):
        // quel che manca resta `null`, e la targhetta lo dice senza collegamento.
        var idConsegne = traffico
            .SelectMany(t => new[] { t.HandoffToSessionId, t.HandoffFromSessionId })
            .OfType<long>().Distinct().ToList();

        var callsignConsegne = idConsegne.Count == 0
            ? new Dictionary<long, string>()
            : await _db.AtcSessions.AsNoTracking()
                .Where(x => idConsegne.Contains(x.SessionId))
                .ToDictionaryAsync(x => x.SessionId, x => x.Callsign, ct);

        var piste = await _db.AtcSessionRunways.AsNoTracking()
            .Where(r => r.SessionId == sessionId)
            .OrderBy(r => r.FromUtc)
            .Select(r => new { r.FromUtc, r.Arrival, r.Departure })
            .ToListAsync(ct);

        return new StatsSessionDetail(
            Riga(sessione),
            traffico.Select(t => new StatsTrafficRow(
                t.PilotCallsign, t.LegOrdinal, t.DepIcao, t.ArrIcao, t.AircraftIcao,
                Utc(t.FirstSeenUtc), Utc(t.LastSeenUtc), t.SeenMinutes,
                t.SawMovement, t.HasObservationGap, t.Origin,
                t.FirstPhase, t.LastPhase, t.SawAirborne,
                t.EntryAltitudeFt, t.ExitAltitudeFt, t.MaxAltitudeFt,
                Consegna(callsignConsegne, t.HandoffToSessionId),
                Consegna(callsignConsegne, t.HandoffFromSessionId))).ToList(),
            piste.Select(r => new StatsRunwayRow(Utc(r.FromUtc), r.Arrival, r.Departure)).ToList());
    }

    public async Task<IReadOnlyList<ControllerRanking>> TopControllersAsync(
        DateTimeOffset from, DateTimeOffset to, int limit = 20,
        StatsFilter? filter = null, StatsSort sort = StatsSort.Hours, CancellationToken ct = default) =>
        (await ClassificaAsync(from, to, filter, sort, ct)).Take(Math.Max(1, limit)).ToList();

    /// <summary>
    /// Tutta la classifica, in ordine. ⚠️ Una sola per l'elenco e per la posizione (<see cref="RankAsync"/>): con due
    /// ordinamenti la frase «sei 7° su…» e la riga evidenziata potrebbero dire due numeri diversi. A parità decidono
    /// le ore e poi il VID, perché l'ordine non cambi da un caricamento all'altro.
    /// </summary>
    private async Task<List<ControllerRanking>> ClassificaAsync(
        DateTimeOffset from, DateTimeOffset to, StatsFilter? filter, StatsSort sort, CancellationToken ct)
    {
        var righe = await (await ContateAsync(null, from, to, filter, ct))
            .Select(s => new { s.UserId, s.ShiftKey, s.DurationSeconds, s.MovementCount })
            .ToListAsync(ct);
        var riassunti = (await RiassuntiAsync(null, from, to, filter, ct)).ToLookup(r => r.UserId);

        // T-030: i mesi riassunti sommano ore e movimenti; i turni no — il riassunto non ha la chiave del turno.
        var perVid = righe.ToLookup(r => r.UserId);
        return perVid.Select(g => g.Key).Concat(riassunti.Select(g => g.Key)).Distinct()
            .Select(vid =>
            {
                var mie = perVid[vid];
                var vecchie = riassunti[vid];
                return new ControllerRanking(
                    vid,
                    mie.Select(r => r.ShiftKey).Distinct().Count(),
                    mie.Sum(r => (long)r.DurationSeconds) + vecchie.Sum(r => r.Seconds),
                    mie.Sum(r => r.MovementCount) + vecchie.Sum(r => r.TrafficMoved));
            })
            .OrderByDescending(r => sort switch
            {
                StatsSort.Shifts => r.Shifts,
                StatsSort.Movements => r.Movements,
                _ => r.Seconds,
            })
            .ThenByDescending(r => r.Seconds)
            .ThenBy(r => r.UserId)
            .ToList();
    }

    public async Task<IReadOnlyList<CoverageCell>> CoverageAsync(
        int? userId, DateTimeOffset from, DateTimeOffset to,
        StatsFilter? filter = null, CancellationToken ct = default)
    {
        var righe = await (await ContateAsync(userId, from, to, filter, ct))
            .Select(s => new { s.StartUtc, s.EndUtc, s.DurationSeconds })
            .ToListAsync(ct);

        if (righe.Count == 0) return CoverageGrid.Build(Array.Empty<OnlineSpan>(), from, to);

        // ⚠️ La fine si prende da EndUtc quando c'è; per una sessione ancora aperta si usa la DURATA
        // dichiarata dalla sorgente — che è il dato autorevole — invece di tirarla fino ad adesso.
        var spans = righe
            .Select(r => new OnlineSpan(
                Utc(r.StartUtc),
                r.EndUtc is { } fine ? Utc(fine) : Utc(r.StartUtc).AddSeconds(r.DurationSeconds)))
            .ToList();

        // ⚠️ La finestra si stringe al periodo di cui abbiamo DAVVERO dati, e non è un dettaglio: chiedere
        // dodici mesi a un archivio che ne contiene una settimana dà una griglia di «2%» in ogni casella —
        // vera, inutile e scoraggiante. Con l'inizio vero, il lunedì sera si vede che è coperto.
        var primo = spans.Min(s => s.StartUtc);
        var inizio = primo > from ? primo : from;

        return CoverageGrid.Build(spans, inizio, to);
    }

    public Task<IReadOnlyList<StatsByKey>> TopAirportsAsync(
        int? userId, DateTimeOffset from, DateTimeOffset to, int limit = 15, CancellationToken ct = default) =>
        PerChiave(userId, from, to, limit, aeroporti: true, ct);

    public Task<IReadOnlyList<StatsByKey>> TopAircraftAsync(
        int? userId, DateTimeOffset from, DateTimeOffset to, int limit = 15, CancellationToken ct = default) =>
        PerChiave(userId, from, to, limit, aeroporti: false, ct);

    /// <summary>
    /// Gli aeroporti gestiti, col traffico da e per ciascuno. Il campo lo dice il <b>callsign</b> per le
    /// postazioni d’aeroporto e la <b>geometria</b> per i settori d’area.
    ///
    /// <para>⚠️ Le due strade non sono un doppione: <c>LIRF_TWR</c> porta l’ICAO scritto nel nome, e quello
    /// è storia — non cambierà mai più. <c>LIRR_NE_CTR</c> no, e per lui l’unica risposta possibile è
    /// «quali aeroporti stanno dentro il mio poligono», che è il poligono di <b>oggi</b>: una risettorizzazione
    /// cambia i numeri dei turni passati. Scelta consapevole del committente il 25 agosto 2026, contro
    /// l’alternativa di congelare il dato al poll (§15 della carta).</para>
    ///
    /// <para>⚠️ Non si usa l’albero dei settori (<c>Airport.ParentCallsign</c>): è un campo che l’admin
    /// compila a mano, e il 25 agosto 2026 lo avevano <b>31 aeroporti su 93</b>, con <b>12 CTR su 140</b>
    /// che avessero qualcosa sotto. I poligoni invece ci sono tutti (153 su 153) e le coordinate le hanno
    /// 84 aeroporti su 93 — i 9 che mancano sono voci di FIR/TMA («Roma TMA», «Milano TMA») e sei campi
    /// minuscoli. Un elenco vuoto per metà della divisione sarebbe stato uno zero che sembra un dato.</para>
    ///
    /// <para>🔴 U-219 (revisione totale 3, scelta del committente del 28 settembre 2026): per un <c>_APP</c> (o
    /// <c>_DEP</c>) il solo ICAO del callsign non basta — <c>LIBD_CS0_APP</c> copre anche Brindisi. Gli si accreditano
    /// anche gli scali che nell'albero hanno lui come padre di copertura (<c>Airport.ParentCallsign</c>), l'albero
    /// di <b>oggi</b> come per i poligoni d'area. ⚠️ Solo i figli diretti: è il campo che la Struttura compila.
    /// Uno scalo non ancora collocato nell'albero resta fuori, e per l'APP vale il prefisso come prima.</para>
    /// </summary>
    public async Task<IReadOnlyList<StatsByKey>> ManagedAirportsAsync(
        int? userId, DateTimeOffset from, DateTimeOffset to, int limit = 15, CancellationToken ct = default)
    {
        var sessioni = await Contate(userId, from, to)
            .Select(s => new { s.SessionId, s.Callsign })
            .ToListAsync(ct);
        if (sessioni.Count == 0) return Array.Empty<StatsByKey>();

        // Due famiglie di sessioni, due modi di sapere qual è il campo. Chi non ricade in nessuna delle due
        // (un FSS senza poligono, un callsign storto) semplicemente non porta aeroporti.
        var campoPerSessione = new Dictionary<long, HashSet<string>>();
        var areaPerSessione = new Dictionary<long, string>();
        var figliPerApp = await ScaliSottoAsync(ct);
        foreach (var s in sessioni)
        {
            var callsign = s.Callsign.Trim().ToUpperInvariant();
            if (TrafficStory.StationIcao(callsign) is { } icao)
            {
                var campi = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { icao };
                if ((callsign.EndsWith("_APP", StringComparison.Ordinal) || callsign.EndsWith("_DEP", StringComparison.Ordinal))
                    && figliPerApp.TryGetValue(callsign, out var figli))
                    campi.UnionWith(figli);
                campoPerSessione[s.SessionId] = campi;
            }
            else areaPerSessione[s.SessionId] = callsign;
        }

        var dentroPerSettore = await AeroportiPerSettoreAsync(areaPerSessione.Values.ToHashSet(StringComparer.OrdinalIgnoreCase), ct);

        var ids = campoPerSessione.Keys.Concat(areaPerSessione.Keys).Distinct().ToList();
        var righe = await _db.AtcSessionTraffic.AsNoTracking()
            .Where(t => ids.Contains(t.SessionId))
            .Select(t => new { t.SessionId, t.DepIcao, t.ArrIcao, t.SawMovement })
            .ToListAsync(ct);

        var conteggi = new Dictionary<string, (int Tratte, int Movimenti)>(StringComparer.OrdinalIgnoreCase);
        var daAccreditare = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var t in righe)
        {
            // ⚠️ Un insieme, non due contatori: un LIRF→LIRF (circuito, rientro) è UNA tratta per LIRF, e
            // lo stesso vale per un settore d’area che ha tutti e due i capi in casa.
            daAccreditare.Clear();

            if (campoPerSessione.TryGetValue(t.SessionId, out var campi))
            {
                // Da O per: un sorvolo vettorato mentre si copriva LIRF non è traffico «di» LIRF.
                if (Normale(t.DepIcao) is { } dep && campi.Contains(dep)) daAccreditare.Add(dep);
                if (Normale(t.ArrIcao) is { } arr && campi.Contains(arr)) daAccreditare.Add(arr);
            }
            else if (areaPerSessione.TryGetValue(t.SessionId, out var settore)
                     && dentroPerSettore.TryGetValue(settore, out var dentro))
            {
                // Stessa regola, ma «tuo» lo decide il poligono. I capi fuori area (EGLL, EDDF) restano fuori:
                // sono traffico gestito, non traffico DI un tuo aeroporto.
                if (Normale(t.DepIcao) is { } dep && dentro.Contains(dep)) daAccreditare.Add(dep);
                if (Normale(t.ArrIcao) is { } arr && dentro.Contains(arr)) daAccreditare.Add(arr);
            }

            foreach (var k in daAccreditare)
            {
                var v = conteggi.GetValueOrDefault(k);
                conteggi[k] = (v.Tratte + 1, v.Movimenti + (t.SawMovement ? 1 : 0));
            }
        }

        return conteggi
            .Select(kv => new StatsByKey(kv.Key, kv.Value.Tratte, 0, kv.Value.Movimenti))
            .OrderByDescending(r => r.Sessions)
            .ThenBy(r => r.Key, StringComparer.Ordinal)
            .Take(Math.Max(1, limit))
            .ToList();
    }

    /// <summary>Per ogni padre di copertura dell'albero (callsign in maiuscolo), gli ICAO degli scali che ha sotto.</summary>
    private async Task<IReadOnlyDictionary<string, HashSet<string>>> ScaliSottoAsync(CancellationToken ct)
    {
        var righe = await _db.Airports.AsNoTracking()
            .Where(a => a.ParentCallsign != null)
            .Select(a => new { a.Icao, a.ParentCallsign })
            .ToListAsync(ct);
        return righe
            .GroupBy(a => a.ParentCallsign!.Trim().ToUpperInvariant())
            .ToDictionary(g => g.Key,
                g => g.Select(a => a.Icao.Trim().ToUpperInvariant()).ToHashSet(StringComparer.OrdinalIgnoreCase),
                StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>
    /// Per ogni callsign d’area chiesto, gli ICAO degli aeroporti che cadono dentro il suo poligono.
    ///
    /// <para>Il punto-nel-poligono è lo stesso di <c>PolygonGeometry</c> che usa l’attribuzione del traffico:
    /// una seconda regola qui si scollerebbe dalla prima al primo cambiamento.</para>
    ///
    /// <para>⚠️ Si calcola una volta per <b>settore</b>, non per tratta: sono un centinaio di aeroporti per
    /// una manciata di callsign, mentre le tratte di un anno sono decine di migliaia.</para>
    /// </summary>
    private async Task<IReadOnlyDictionary<string, HashSet<string>>> AeroportiPerSettoreAsync(
        IReadOnlySet<string> callsigns, CancellationToken ct)
    {
        var vuoto = new Dictionary<string, HashSet<string>>(StringComparer.OrdinalIgnoreCase);
        if (callsigns.Count == 0) return vuoto;

        var poligoni = await _db.AccSectors.AsNoTracking()
            .Where(a => callsigns.Contains(a.ComposePosition) && a.RegionMapPolygon != null)
            .Select(a => new { a.ComposePosition, a.RegionMapPolygon })
            .ToListAsync(ct);
        if (poligoni.Count == 0) return vuoto;

        // ⚠️ Nove aeroporti su 93 non hanno coordinate, e non è un difetto da aggirare: tre sono voci di
        // FIR/TMA («Roma TMA», «Milano TMA», «Apulia») che un aeroporto non lo sono, gli altri sei sono campi
        // minuscoli. Restano fuori, e va bene così.
        var aeroporti = await _db.Airports.AsNoTracking()
            .Where(a => a.Latitude != null && a.Longitude != null)
            .Select(a => new { a.Icao, Lat = a.Latitude!.Value, Lon = a.Longitude!.Value })
            .ToListAsync(ct);

        foreach (var p in poligoni)
        {
            var anello = PolygonGeometry.ToRing(p.RegionMapPolygon);
            if (anello is null) continue;

            var dentro = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var a in aeroporti)
                if (PolygonGeometry.Contains(anello, a.Lat, a.Lon))
                    dentro.Add(a.Icao.Trim().ToUpperInvariant());

            if (dentro.Count > 0) vuoto[p.ComposePosition.Trim().ToUpperInvariant()] = dentro;
        }

        return vuoto;
    }

    private static string? Normale(string? icao) =>
        string.IsNullOrWhiteSpace(icao) ? null : icao.Trim().ToUpperInvariant();

    /// <summary>
    /// Aeroporti o tipi del traffico gestito. Un volo LIRF→LIRN conta per <b>tutti e due</b> gli scali:
    /// la domanda è «quali aeroporti ti passano davanti», non «da dove partivano».
    /// </summary>
    private async Task<IReadOnlyList<StatsByKey>> PerChiave(
        int? userId, DateTimeOffset from, DateTimeOffset to, int limit, bool aeroporti, CancellationToken ct)
    {
        var sessioni = Contate(userId, from, to).Select(s => s.SessionId);

        var righe = await _db.AtcSessionTraffic.AsNoTracking()
            .Where(t => sessioni.Contains(t.SessionId))
            .Select(t => new { t.DepIcao, t.ArrIcao, t.AircraftIcao, t.SawMovement })
            .ToListAsync(ct);

        var conteggi = new Dictionary<string, (int Tratte, int Movimenti)>(StringComparer.OrdinalIgnoreCase);
        void Conta(string? chiave, bool movimento)
        {
            if (string.IsNullOrWhiteSpace(chiave)) return;
            var k = chiave.Trim().ToUpperInvariant();
            var v = conteggi.GetValueOrDefault(k);
            conteggi[k] = (v.Tratte + 1, v.Movimenti + (movimento ? 1 : 0));
        }

        foreach (var t in righe)
        {
            if (aeroporti) { Conta(t.DepIcao, t.SawMovement); Conta(t.ArrIcao, t.SawMovement); }
            else Conta(t.AircraftIcao, t.SawMovement);
        }

        return conteggi
            .Select(kv => new StatsByKey(kv.Key, kv.Value.Tratte, 0, kv.Value.Movimenti))
            .OrderByDescending(r => r.Sessions)
            .ThenBy(r => r.Key, StringComparer.Ordinal)
            .Take(Math.Max(1, limit))
            .ToList();
    }

    public async Task<StatsStreak> StreakAsync(
        int userId, DateTimeOffset from, DateTimeOffset to, CancellationToken ct = default)
    {
        var inizi = await Contate(userId, from, to).Select(s => s.StartUtc).ToListAsync(ct);
        return ControllerStreak.Build(inizi.Select(Utc), to);
    }

    public async Task<StatsRank> RankAsync(
        int userId, DateTimeOffset from, DateTimeOffset to,
        StatsFilter? filter = null, StatsSort sort = StatsSort.Hours, CancellationToken ct = default)
    {
        // ⚠️ Tutta la classifica, non i primi venti: la posizione di chi è 47° esiste solo se si contano
        // anche gli altri 46. Sono le sessioni di un anno di una divisione — poche migliaia di righe.
        var tutti = await ClassificaAsync(from, to, filter, sort, ct);
        var posizione = tutti.FindIndex(r => r.UserId == userId) + 1;   // FindIndex dà -1 se non c'è: 0 va bene
        return new StatsRank(posizione, tutti.Count);
    }

    public async Task<StatsPlacements> PlacementsAsync(
        int userId, DateTimeOffset from, DateTimeOffset to, CancellationToken ct = default)
    {
        var tutte = await OrePerNominativoAsync(from, to, ct);
        return new StatsPlacements(
            Posti(tutte.Select(r => (r.Vid, StatsFilter.TypeOf(r.Nominativo), r.Secondi)), userId),
            Posti(tutte.Select(r => (r.Vid, (string?)r.Nominativo, r.Secondi)), userId));
    }

    public async Task<IReadOnlyList<StatsLeader>> LeadersAsync(
        DateTimeOffset from, DateTimeOffset to, CancellationToken ct = default) =>
        (await OrePerNominativoAsync(from, to, ct))
            .GroupBy(r => r.Nominativo)
            .Select(g =>
            {
                var ordine = InOrdine(g.Select(r => (r.Vid, r.Secondi)));
                return new StatsLeader(g.Key, ordine[0].Vid, ordine[0].Secondi, ordine.Count);
            })
            .ToList();

    /// <summary>Le ore di ogni persona su ogni nominativo di <b>oggi</b>, mesi riassunti compresi.</summary>
    private async Task<List<(int Vid, string Nominativo, long Secondi)>> OrePerNominativoAsync(
        DateTimeOffset from, DateTimeOffset to, CancellationToken ct)
    {
        var righe = await Contate(null, from, to)
            .GroupBy(s => new { s.UserId, s.Callsign })
            .Select(g => new { g.Key.UserId, g.Key.Callsign, Secondi = g.Sum(s => (long)s.DurationSeconds) })
            .ToListAsync(ct);
        var riassunti = await RiassuntiAsync(null, from, to, null, ct);
        var storia = await StoriaDeiNominativiAsync(ct);

        return righe.Select(r => (r.UserId, r.Callsign, r.Secondi))
            .Concat(riassunti.Select(r => (r.UserId, r.Callsign, Secondi: r.Seconds)))
            .Select(r => (r.UserId, Nominativo: storia.Canonical(r.Callsign.Trim()).ToUpperInvariant(), r.Secondi))
            .ToList();
    }

    /// <summary>⚠️ Lo stesso ordine di <see cref="ClassificaAsync"/> per ore, VID a spareggio: la pagina della divisione
    /// filtrata su quella postazione deve dare lo stesso posto.</summary>
    private static List<(int Vid, long Secondi)> InOrdine(IEnumerable<(int Vid, long Secondi)> ore) =>
        ore.GroupBy(r => r.Vid)
            .Select(v => (Vid: v.Key, Secondi: v.Sum(r => r.Secondi)))
            .OrderByDescending(v => v.Secondi).ThenBy(v => v.Vid).ToList();

    private static List<StatsPlacement> Posti(IEnumerable<(int Vid, string? Chiave, long Secondi)> righe, int userId) =>
        righe.Where(r => r.Chiave is not null)
            .GroupBy(r => r.Chiave!)
            .Select(g =>
            {
                var ordine = InOrdine(g.Select(r => (r.Vid, r.Secondi)));
                var i = ordine.FindIndex(v => v.Vid == userId);
                return i < 0 ? null : new StatsPlacement(g.Key, new StatsRank(i + 1, ordine.Count), ordine[i].Secondi);
            })
            .OfType<StatsPlacement>()
            .OrderBy(p => p.Rank.TopPercent).ThenBy(p => p.Rank.Position)
            .ThenByDescending(p => p.Seconds).ThenBy(p => p.Key, StringComparer.Ordinal)
            .ToList();

    public async Task<DateTimeOffset?> ArchiveStartAsync(int? userId, CancellationToken ct = default)
    {
        var q = _db.AtcSessions.AsNoTracking().DiDivisione();
        if (userId is { } vid) q = q.Where(s => s.UserId == vid);

        // ⚠️ Senza soglia sulla durata: qui la domanda è «da quando esiste l'archivio», e una connessione
        // lampo è comunque un giorno in cui il poller stava registrando.
        var prima = await q.OrderBy(s => s.StartUtc).Select(s => (DateTime?)s.StartUtc).FirstOrDefaultAsync(ct);

        // ⚠️ E il RIASSUNTO mensile, che è più vecchio delle sessioni per costruzione: dal 26 agosto 2026 le
        // sessioni si potano a dodici mesi, e questa risposta senza il riassunto direbbe che l'archivio
        // comincia esattamente un anno fa — cioè si accorcerebbe da sola ogni notte, mentre i numeri dei mesi
        // vecchi ci sono ancora.
        var r = _db.AtcMonthRollups.AsNoTracking();
        if (userId is { } vid2) r = r.Where(x => x.UserId == vid2);
        var primoMese = await r.OrderBy(x => x.Month).Select(x => (DateTime?)x.Month).FirstOrDefaultAsync(ct);

        var inizio = (prima, primoMese) switch
        {
            ({ } a, { } b) => a < b ? a : b,
            ({ } a, null) => a,
            (null, { } b) => b,
            _ => (DateTime?)null,
        };
        return inizio is { } t ? Utc(t) : null;
    }

    private static string? Consegna(IReadOnlyDictionary<long, string> callsign, long? sessionId) =>
        sessionId is { } id && callsign.TryGetValue(id, out var c) ? c : null;

    private static StatsSessionRow Riga(AtcSession s) => new(
        s.SessionId, s.UserId, s.Callsign, s.Position, s.Frequency,
        Utc(s.StartUtc), s.EndUtc is { } f ? Utc(f) : null,
        s.DurationSeconds, s.TrafficCount, s.MovementCount, s.TrafficMinutes, s.ShiftKey);

    private static DateTimeOffset Utc(DateTime t) => new(DateTime.SpecifyKind(t, DateTimeKind.Utc));
}
