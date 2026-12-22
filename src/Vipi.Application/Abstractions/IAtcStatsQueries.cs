using Vipi.Application.Stats;
using Vipi.Domain;
using Vipi.Domain.Entities;

namespace Vipi.Application.Abstractions;

/// <summary>I numeri in cima a una pagina di statistiche.</summary>
/// <param name="Shifts">Turni, non connessioni: gli spezzoni di una caduta di linea contano per uno.</param>
/// <param name="Movements">Tratte che si sono <b>mosse</b>: è il numero da mettere in evidenza.</param>
/// <param name="Presences">Tutte le tratte viste, parcheggiati compresi.</param>
public sealed record StatsTotals(int Sessions, int Shifts, long Seconds, int Movements, int Presences);

/// <summary>Una riga di raggruppamento: per postazione, per mese, per aeroporto.</summary>
public sealed record StatsByKey(string Key, int Sessions, long Seconds, int Movements);

/// <summary>Una sessione nell'elenco.</summary>
public sealed record StatsSessionRow(
    long SessionId, int UserId, string Callsign, string? Position, string? Frequency,
    DateTimeOffset StartUtc, DateTimeOffset? EndUtc, int DurationSeconds,
    int TrafficCount, int MovementCount, int TrafficMinutes, long ShiftKey);

/// <summary>Un aeroplano gestito, come si legge nel dettaglio di una sessione.</summary>
/// <param name="HandoffTo">Callsign di chi l'ha preso dopo di noi; <c>null</c> = nessuno, o sessione potata.</param>
/// <param name="HandoffFrom">Callsign di chi ce l'ha passato.</param>
public sealed record StatsTrafficRow(
    string PilotCallsign, int LegOrdinal, string? DepIcao, string? ArrIcao, string? AircraftIcao,
    DateTimeOffset FirstSeenUtc, DateTimeOffset LastSeenUtc, int SeenMinutes,
    bool SawMovement, bool HasObservationGap, TrafficOrigin Origin,
    FlightPhase? FirstPhase = null, FlightPhase? LastPhase = null, bool SawAirborne = false,
    int? EntryAltitudeFt = null, int? ExitAltitudeFt = null, int? MaxAltitudeFt = null,
    string? HandoffTo = null, string? HandoffFrom = null);

/// <summary>
/// Dove sta una persona nella classifica di divisione, senza mostrarle la classifica.
/// </summary>
/// <param name="Position">1 = prima. Zero se in questo periodo non ha turni.</param>
/// <param name="Total">Quanti controllori hanno almeno un turno nel periodo.</param>
public sealed record StatsRank(int Position, int Total)
{
    /// <summary>Percentuale di controllori che stanno sotto o insieme a te; 0 se non sei in classifica.</summary>
    public int TopPercent => Position <= 0 || Total <= 0 ? 0 : (int)Math.Ceiling(Position * 100.0 / Total);
}

/// <summary>Il posto di una persona in una classifica ristretta, e le ore che ce lo portano.</summary>
/// <param name="Key">La postazione (<c>LIRF_TWR</c>) o il tipo (<c>TWR</c>).</param>
public sealed record StatsPlacement(string Key, StatsRank Rank, long Seconds);

/// <summary>I posti di una persona, per ogni tipo e per ogni postazione su cui ha controllato.</summary>
public sealed record StatsPlacements(IReadOnlyList<StatsPlacement> ByType, IReadOnlyList<StatsPlacement> ByPosition);

/// <summary>Chi ha più ore su una postazione.</summary>
/// <param name="Position">Il nominativo di oggi.</param>
/// <param name="Controllers">Quante persone ci hanno controllato nel periodo.</param>
public sealed record StatsLeader(string Position, int UserId, long Seconds, int Controllers);

/// <summary>Una configurazione di pista, con l'istante da cui vale.</summary>
public sealed record StatsRunwayRow(DateTimeOffset FromUtc, string Arrival, string Departure);

/// <summary>Il dettaglio di una sessione: la riga, i suoi aeroplani e le piste che si sono succedute.</summary>
public sealed record StatsSessionDetail(
    StatsSessionRow Session,
    IReadOnlyList<StatsTrafficRow> Traffic,
    IReadOnlyList<StatsRunwayRow> Runways);

/// <summary>Una riga di classifica.</summary>
public sealed record ControllerRanking(int UserId, int Shifts, long Seconds, int Movements);

/// <summary>
/// Le letture delle pagine statistiche. Porta di sola lettura: nessun metodo scrive.
///
/// <para>⚠️ Tutte le letture <b>escludono le connessioni sotto il minuto</b>
/// (<see cref="Vipi.Application.Stats.StatsCounting"/>): sono il 32% delle sessioni italiane vere, entrate e
/// uscite, e contarle gonfierebbe ogni numero di un terzo. Restano in archivio — servono a ricostruire i
/// turni — ma non fanno numero, e il filtro sta qui una volta per tutte invece che in ogni pagina.</para>
///
/// <para>Dove c'è un <see cref="StatsFilter"/>, i numeri sono quelli delle sole postazioni che ci entrano, col
/// nominativo di oggi: una postazione rinominata conta anche per le ore fatte col nome vecchio.</para>
/// </summary>
public interface IAtcStatsQueries
{
    /// <param name="userId">VID di cui si vogliono i numeri; <c>null</c> = tutta la divisione.</param>
    Task<StatsTotals> TotalsAsync(int? userId, DateTimeOffset from, DateTimeOffset to,
        StatsFilter? filter = null, CancellationToken ct = default);

    /// <summary>Ore e movimenti per postazione, dalla più frequentata.</summary>
    Task<IReadOnlyList<StatsByKey>> ByPositionAsync(int? userId, DateTimeOffset from, DateTimeOffset to,
        int limit = 20, StatsFilter? filter = null, CancellationToken ct = default);

    /// <summary>Ore e movimenti per mese (<c>yyyy-MM</c>), dal più vecchio.</summary>
    Task<IReadOnlyList<StatsByKey>> ByMonthAsync(int? userId, DateTimeOffset from, DateTimeOffset to,
        StatsFilter? filter = null, CancellationToken ct = default);

    /// <summary>Le sessioni, dalla più recente.</summary>
    Task<IReadOnlyList<StatsSessionRow>> SessionsAsync(int? userId, DateTimeOffset from, DateTimeOffset to,
        int limit = 50, CancellationToken ct = default);

    /// <summary>Una sessione col suo traffico; <c>null</c> se non esiste.</summary>
    Task<StatsSessionDetail?> SessionAsync(long sessionId, CancellationToken ct = default);

    /// <summary>Classifica, dal più alto: per ore, o per quel che dice <paramref name="sort"/>.</summary>
    Task<IReadOnlyList<ControllerRanking>> TopControllersAsync(DateTimeOffset from, DateTimeOffset to,
        int limit = 20, StatsFilter? filter = null, StatsSort sort = StatsSort.Hours,
        CancellationToken ct = default);

    /// <summary>
    /// La griglia ora × giorno. <paramref name="userId"/> null = copertura della <b>divisione</b> (quando
    /// c'era qualcuno), valorizzato = quando controlla quella persona.
    ///
    /// <para>⚠️ Gli intervalli si <b>uniscono</b> prima di contare (<see cref="Vipi.Application.Stats.CoverageGrid"/>):
    /// tre controllori insieme fanno un'ora coperta, non tre.</para>
    /// </summary>
    Task<IReadOnlyList<CoverageCell>> CoverageAsync(int? userId, DateTimeOffset from, DateTimeOffset to,
        StatsFilter? filter = null, CancellationToken ct = default);

    /// <summary>
    /// Gli aeroporti <b>visti</b>: i due capi del piano di volo di ogni traffico gestito, dal più frequente.
    /// Un LIRF→EGLL conta per tutti e due, e EGLL ci finisce anche se non lo si coprirà mai — la domanda è
    /// «quali aeroporti ti passano davanti».
    /// </summary>
    Task<IReadOnlyList<StatsByKey>> TopAirportsAsync(int? userId, DateTimeOffset from, DateTimeOffset to,
        int limit = 15, CancellationToken ct = default);

    /// <summary>
    /// Gli aeroporti <b>gestiti</b>: quelli del proprio callsign, col traffico da e per quel campo.
    ///
    /// <para>È la domanda opposta a <see cref="TopAirportsAsync"/> — «quanto traffico ho fatto sui campi che
    /// coprivo», non «quali campi mi sono passati davanti» — e le due risposte vanno lette insieme.</para>
    ///
    /// <para>⚠️ Solo le postazioni che <b>dichiarano un campo</b> nel callsign (TWR/GND/DEL/APP/DEP/AFIS,
    /// vedi <c>TrafficStory.StationIcao</c>): <c>LIRR_NE1_CTR</c> è una FIR, non un aeroporto. Quali campi un
    /// settore d'area stesse coprendo <b>non è registrato</b> — la copertura si calcola dall'albero dei
    /// settori online al momento del poll e nelle righe di traffico non resta — quindi chi fa solo area non
    /// ha aeroporti gestiti, e l'elenco è vuoto per un motivo, non per un buco.</para>
    ///
    /// <para>⚠️ Contano le tratte <b>da o per</b> quel campo, non tutte quelle attribuite: un sorvolo
    /// vettorato mentre si copriva LIRF non è traffico «di» LIRF. Resta però nei totali e nei movimenti —
    /// gestito lo è stato. Una tratta LIRF→LIRF (circuito, rientro) conta <b>una</b> volta.</para>
    /// </summary>
    Task<IReadOnlyList<StatsByKey>> ManagedAirportsAsync(int? userId, DateTimeOffset from, DateTimeOffset to,
        int limit = 15, CancellationToken ct = default);

    /// <summary>I tipi di aeromobile gestiti, dal più frequente.</summary>
    Task<IReadOnlyList<StatsByKey>> TopAircraftAsync(int? userId, DateTimeOffset from, DateTimeOffset to,
        int limit = 15, CancellationToken ct = default);

    /// <summary>Settimane consecutive con almeno un turno (<see cref="Vipi.Application.Stats.ControllerStreak"/>).</summary>
    Task<StatsStreak> StreakAsync(int userId, DateTimeOffset from, DateTimeOffset to,
        CancellationToken ct = default);

    /// <summary>
    /// Posizione in classifica di una persona. ⚠️ Si legge <b>anche a classifica spenta</b>: dire «sei nel
    /// primo 12%» non svela le ore di nessun altro, ed è l'unico confronto che la pagina personale può
    /// mostrare finché lo staff non ha deciso di aprire l'elenco.
    /// </summary>
    Task<StatsRank> RankAsync(int userId, DateTimeOffset from, DateTimeOffset to,
        StatsFilter? filter = null, StatsSort sort = StatsSort.Hours, CancellationToken ct = default);

    /// <summary>
    /// Il posto per ore in ogni classifica in cui la persona compare: gli stessi numeri di <see cref="RankAsync"/> col
    /// filtro di quella postazione o di quel tipo, in una lettura sola. Dal posto relativamente più alto: 3° su 28 viene
    /// prima di 1° su 1. ⚠️ Come <see cref="RankAsync"/> si legge anche a classifica spenta, e per questo non porta
    /// niente degli altri: né chi sono, né quante ore hanno.
    /// </summary>
    Task<StatsPlacements> PlacementsAsync(int userId, DateTimeOffset from, DateTimeOffset to,
        CancellationToken ct = default);

    /// <summary>
    /// Il primo di ogni postazione, per ore: lo stesso che apre <see cref="TopControllersAsync"/> filtrata su quella.
    /// ⚠️ Dice chi è e quante ore ha: è classifica, e la legge solo chi la classifica la può vedere.
    /// </summary>
    Task<IReadOnlyList<StatsLeader>> LeadersAsync(DateTimeOffset from, DateTimeOffset to, CancellationToken ct = default);

    /// <summary>
    /// La prima connessione in archivio (di tutti, o di una persona); <c>null</c> se non ce n'è nessuna.
    /// Serve a non promettere periodi che l'archivio non ha.
    /// </summary>
    Task<DateTimeOffset?> ArchiveStartAsync(int? userId, CancellationToken ct = default);
}
