using Bunit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using Vipi.Application.Abstractions;
using Vipi.Application.Auth;
using Vipi.Application.Stats;
using Vipi.Ui;
using Vipi.Ui.Pages;
using Xunit;
using Vipi.Domain;

namespace Vipi.Ui.Tests;

/// <summary>
/// Chi può aprire le statistiche personali di un <b>altro</b> controllore, e cosa resta scritto quando lo fa.
///
/// <para>La pagina è una sola per due indirizzi: <c>/services/stats</c> (le proprie) e
/// <c>/services/stats/user/{vid}</c> (quelle di un altro, solo staff). È la scelta che tiene i due casi
/// allineati, ed è anche quella che rende necessaria questa rete: la guardia non è più «una pagina in una
/// cartella admin», è un <c>if</c> dentro un metodo, e un <c>if</c> si sposta per sbaglio.</para>
/// </summary>
public class StatsProfileAccessTests : TestContext
{
    private sealed class KeyLocalizer : IStringLocalizer<SharedResource>
    {
        public LocalizedString this[string name] => new(name, name, resourceNotFound: false);
        public LocalizedString this[string name, params object[] arguments] =>
            new(name, name + ":" + string.Join(",", arguments), false);
        public IEnumerable<LocalizedString> GetAllStrings(bool includeParentCultures) =>
            Enumerable.Empty<LocalizedString>();
    }

    private sealed class FakeUser : ICurrentUserProvider
    {
        public CurrentUser? User { get; set; }
        public CurrentUser? Get() => User;
    }

    /// <summary>Autorizzazione ridotta all'osso: alla pagina interessa <c>IsAdmin</c> e nient'altro.</summary>
    private sealed class FakeAuthz : IEditAuthorizationService
    {
        public bool IsAdmin { get; set; }
        public VipiRole Role => IsAdmin ? VipiRole.Admin : VipiRole.User;
        public int? CurrentUserId => null;
        public string? CurrentName => null;
        public void EnsureAdmin() { }
    }

    private sealed class FakeSettings : IStatsSettingsStore
    {
        public Task<StatsSettings> GetAsync(CancellationToken ct = default) =>
            Task.FromResult(StatsSettings.Default);
        public Task SaveAsync(bool p, int u, CancellationToken ct = default) => Task.CompletedTask;
    }

    /// <summary>
    /// ⚠️ Ogni lettura è un'eccezione, di proposito. Il test sul divieto non deve solo verificare che la
    /// pagina scriva «non ti è permesso»: deve verificare che <b>nessuna query sia partita</b>. Una guardia
    /// messa dopo le letture nasconderebbe i numeri a schermo e li avrebbe comunque tirati fuori dal DB.
    /// </summary>
    private sealed class NessunaLettura : IAtcStatsQueries
    {
        private static T Boom<T>() => throw new InvalidOperationException("query eseguita: la guardia è arrivata tardi");

        public Task<StatsTotals> TotalsAsync(int? u, DateTimeOffset f, DateTimeOffset t, StatsFilter? fi = null, CancellationToken ct = default) => Boom<Task<StatsTotals>>();
        public Task<IReadOnlyList<StatsByKey>> ByPositionAsync(int? u, DateTimeOffset f, DateTimeOffset t, int l = 20, StatsFilter? fi = null, CancellationToken ct = default) => Boom<Task<IReadOnlyList<StatsByKey>>>();
        public Task<IReadOnlyList<StatsByKey>> ByMonthAsync(int? u, DateTimeOffset f, DateTimeOffset t, StatsFilter? fi = null, CancellationToken ct = default) => Boom<Task<IReadOnlyList<StatsByKey>>>();
        public Task<IReadOnlyList<StatsSessionRow>> SessionsAsync(int? u, DateTimeOffset f, DateTimeOffset t, int l = 50, CancellationToken ct = default) => Boom<Task<IReadOnlyList<StatsSessionRow>>>();
        public Task<StatsSessionDetail?> SessionAsync(long id, CancellationToken ct = default) => Boom<Task<StatsSessionDetail?>>();
        public Task<IReadOnlyList<ControllerRanking>> TopControllersAsync(DateTimeOffset f, DateTimeOffset t, int l = 20, StatsFilter? fi = null, StatsSort so = StatsSort.Hours, CancellationToken ct = default) => Boom<Task<IReadOnlyList<ControllerRanking>>>();
        public Task<IReadOnlyList<CoverageCell>> CoverageAsync(int? u, DateTimeOffset f, DateTimeOffset t, StatsFilter? fi = null, CancellationToken ct = default) => Boom<Task<IReadOnlyList<CoverageCell>>>();
        public Task<IReadOnlyList<StatsByKey>> TopAirportsAsync(int? u, DateTimeOffset f, DateTimeOffset t, int l = 15, CancellationToken ct = default) => Boom<Task<IReadOnlyList<StatsByKey>>>();
        public Task<IReadOnlyList<StatsByKey>> ManagedAirportsAsync(int? u, DateTimeOffset f, DateTimeOffset t, int l = 15, CancellationToken ct = default) => Boom<Task<IReadOnlyList<StatsByKey>>>();
        public Task<IReadOnlyList<StatsByKey>> TopAircraftAsync(int? u, DateTimeOffset f, DateTimeOffset t, int l = 15, CancellationToken ct = default) => Boom<Task<IReadOnlyList<StatsByKey>>>();
        public Task<StatsStreak> StreakAsync(int u, DateTimeOffset f, DateTimeOffset t, CancellationToken ct = default) => Boom<Task<StatsStreak>>();
        public Task<StatsRank> RankAsync(int u, DateTimeOffset f, DateTimeOffset t, StatsFilter? fi = null, StatsSort so = StatsSort.Hours, CancellationToken ct = default) => Boom<Task<StatsRank>>();
        public Task<StatsPlacements> PlacementsAsync(int u, DateTimeOffset f, DateTimeOffset t, CancellationToken ct = default) => Boom<Task<StatsPlacements>>();
        public Task<IReadOnlyList<StatsLeader>> LeadersAsync(DateTimeOffset f, DateTimeOffset t, CancellationToken ct = default) => Boom<Task<IReadOnlyList<StatsLeader>>>();
        public Task<DateTimeOffset?> ArchiveStartAsync(int? u, CancellationToken ct = default) => Boom<Task<DateTimeOffset?>>();
    }

    /// <summary>Archivio vuoto, ma che ANNOTA di chi gli sono stati chiesti i numeri.</summary>
    private sealed class ArchivioVuoto : IAtcStatsQueries
    {
        public List<int?> VidChiesti { get; } = new();

        public Task<StatsTotals> TotalsAsync(int? u, DateTimeOffset f, DateTimeOffset t, StatsFilter? fi = null, CancellationToken ct = default)
        {
            VidChiesti.Add(u);
            return Task.FromResult(new StatsTotals(Sessioni, Sessioni, Sessioni * 3600L, 0, 0));
        }
        public Task<IReadOnlyList<StatsByKey>> ByPositionAsync(int? u, DateTimeOffset f, DateTimeOffset t, int l = 20, StatsFilter? fi = null, CancellationToken ct = default) => Vuoto<StatsByKey>();
        public Task<IReadOnlyList<StatsByKey>> ByMonthAsync(int? u, DateTimeOffset f, DateTimeOffset t, StatsFilter? fi = null, CancellationToken ct = default) => Vuoto<StatsByKey>();
        public Task<IReadOnlyList<StatsSessionRow>> SessionsAsync(int? u, DateTimeOffset f, DateTimeOffset t, int l = 50, CancellationToken ct = default) => Vuoto<StatsSessionRow>();
        public Task<StatsSessionDetail?> SessionAsync(long id, CancellationToken ct = default) => Task.FromResult<StatsSessionDetail?>(null);
        public Task<IReadOnlyList<ControllerRanking>> TopControllersAsync(DateTimeOffset f, DateTimeOffset t, int l = 20, StatsFilter? fi = null, StatsSort so = StatsSort.Hours, CancellationToken ct = default) => Vuoto<ControllerRanking>();
        public Task<IReadOnlyList<CoverageCell>> CoverageAsync(int? u, DateTimeOffset f, DateTimeOffset t, StatsFilter? fi = null, CancellationToken ct = default) => Vuoto<CoverageCell>();
        public Task<IReadOnlyList<StatsByKey>> TopAirportsAsync(int? u, DateTimeOffset f, DateTimeOffset t, int l = 15, CancellationToken ct = default) => Vuoto<StatsByKey>();
        public Task<IReadOnlyList<StatsByKey>> ManagedAirportsAsync(int? u, DateTimeOffset f, DateTimeOffset t, int l = 15, CancellationToken ct = default) => Vuoto<StatsByKey>();
        public Task<IReadOnlyList<StatsByKey>> TopAircraftAsync(int? u, DateTimeOffset f, DateTimeOffset t, int l = 15, CancellationToken ct = default) => Vuoto<StatsByKey>();
        public Task<StatsStreak> StreakAsync(int u, DateTimeOffset f, DateTimeOffset t, CancellationToken ct = default) => Task.FromResult(new StatsStreak(0, 0, null));
        public Task<StatsRank> RankAsync(int u, DateTimeOffset f, DateTimeOffset t, StatsFilter? fi = null, StatsSort so = StatsSort.Hours, CancellationToken ct = default) => Task.FromResult(new StatsRank(0, 0));
        public Task<StatsPlacements> PlacementsAsync(int u, DateTimeOffset f, DateTimeOffset t, CancellationToken ct = default) => Task.FromResult(Posti);
        public StatsPlacements Posti { get; set; } = new(Array.Empty<StatsPlacement>(), Array.Empty<StatsPlacement>());
        public int Sessioni { get; set; }
        public Task<IReadOnlyList<StatsLeader>> LeadersAsync(DateTimeOffset f, DateTimeOffset t, CancellationToken ct = default) => Vuoto<StatsLeader>();
        public Task<DateTimeOffset?> ArchiveStartAsync(int? u, CancellationToken ct = default) => Task.FromResult<DateTimeOffset?>(null);

        private static Task<IReadOnlyList<T>> Vuoto<T>() => Task.FromResult<IReadOnlyList<T>>(Array.Empty<T>());
    }

    private sealed class RegistroFinto : IStatsAccessLog
    {
        public List<(int Attore, int Soggetto)> Accessi { get; } = new();
        public Task RecordProfileViewAsync(int attore, int soggetto, CancellationToken ct = default)
        {
            if (attore != soggetto) Accessi.Add((attore, soggetto));
            return Task.CompletedTask;
        }
    }

    private sealed class RosterFinto : IStaffRosterRepository
    {
        public Task<StaffRosterEntry?> FindAsync(int userId, CancellationToken ct = default) =>
            Task.FromResult<StaffRosterEntry?>(null);

        public Dictionary<int, string> Nomi { get; } = new();
        public Task<IReadOnlyDictionary<int, string>> GetDisplayNamesAsync(IReadOnlyCollection<int> ids, CancellationToken ct = default) =>
            Task.FromResult<IReadOnlyDictionary<int, string>>(
                Nomi.Where(k => ids.Contains(k.Key)).ToDictionary(k => k.Key, k => k.Value));

        public Task UpsertLoginAsync(int u, string? n, IReadOnlyList<string> p, CancellationToken ct = default) => Task.CompletedTask;
        public Task<IReadOnlyList<StaffRosterEntry>> ListActiveAsync(CancellationToken ct = default) =>
            Task.FromResult<IReadOnlyList<StaffRosterEntry>>(Array.Empty<StaffRosterEntry>());
        public Task<IReadOnlyList<int>> ListAllUserIdsAsync(CancellationToken ct = default) =>
            Task.FromResult<IReadOnlyList<int>>(Array.Empty<int>());
        public Task UpdateVerifiedAsync(int u, string? n, string? r, IReadOnlyList<string> p, CancellationToken ct = default) => Task.CompletedTask;
        public Task DeactivateAsync(int u, CancellationToken ct = default) => Task.CompletedTask;
    }

    private readonly RegistroFinto _registro = new();
    private readonly RosterFinto _roster = new();

    private IRenderedComponent<StatsHome> Render(bool staff, int? vidGuardato, IAtcStatsQueries archivio,
                                                 int io = 704798)
    {
        JSInterop.SetupVoid("vipiWireCollapse").SetVoidResult();   // lo chiede ogni sezione (StatsSezione)
        Services.AddSingleton<IStringLocalizer<SharedResource>>(new KeyLocalizer());
        Services.AddSingleton<Vipi.Ui.StringheDelSito>();
        Services.AddSingleton<IAtcStatsQueries>(archivio);
        Services.AddSingleton<IStatsSettingsStore>(new FakeSettings());
        Services.AddSingleton<ICurrentUserProvider>(new FakeUser
        {
            User = new CurrentUser(io, "Chi Guarda", "LIRR", staff ? new[] { "IT-AOC" } : Array.Empty<string>()),
        });
        Services.AddSingleton<IEditAuthorizationService>(new FakeAuthz { IsAdmin = staff });
        Services.AddSingleton<IStatsAccessLog>(_registro);
        Services.AddSingleton<IStaffRosterRepository>(_roster);
        Services.AddSingleton<IRegistroAccessi>(_accessi);

        return RenderComponent<StatsHome>(p =>
        {
            if (vidGuardato is { } v) p.Add(c => c.Vid, v);
        });
    }

    /// <summary>
    /// ⚠️ Il caso che conta: un socio qualunque scrive l'indirizzo a mano. Non deve vedere niente — e
    /// nemmeno il database deve essere interrogato.
    /// </summary>
    [Fact]
    public void Un_non_staff_non_apre_le_statistiche_di_un_altro()
    {
        var cut = Render(staff: false, vidGuardato: 555003, new NessunaLettura());

        Assert.Contains("Stats_ProfileForbidden", cut.Markup);
        Assert.DoesNotContain("Stats_StaffViewingTitle", cut.Markup);   // niente fascia: non sta guardando niente
        Assert.Empty(_registro.Accessi);                                // e non si registra un accesso mai avvenuto
    }

    /// <summary>Lo staff entra, e la pagina dice a chiare lettere di chi sono i numeri.</summary>
    [Fact]
    public void Lo_staff_apre_le_statistiche_di_un_altro_e_la_pagina_lo_dichiara()
    {
        _roster.Nomi[555003] = "Mario Rossi";
        var archivio = new ArchivioVuoto();

        var cut = Render(staff: true, vidGuardato: 555003, archivio);

        Assert.Contains("Stats_StaffViewingTitle", cut.Markup);
        Assert.Contains("Mario Rossi", cut.Markup);
        Assert.Contains("555003", cut.Markup);
        Assert.DoesNotContain("Stats_ProfileForbidden", cut.Markup);
        Assert.Contains(555003, archivio.VidChiesti);       // i numeri sono i SUOI, non i miei
    }

    /// <summary>
    /// In testata il nome di chi è guardato: il nome breve del registro degli accessi (chi è entrato nel sito), non
    /// il solo VID — 30 settembre 2026, nuova veste delle statistiche.
    /// </summary>
    [Fact]
    public void In_testata_c_e_il_nome_breve_di_chi_e_guardato()
    {
        _accessi.Nomi[555003] = "Mario R.";
        var cut = Render(staff: true, vidGuardato: 555003, new ArchivioVuoto(), io: 704798);

        Assert.Equal("Mario R.", cut.Find(".sx-name").TextContent.Trim());
    }

    /// <summary>La riga di audit si scrive: è ciò che la fascia promette a chi viene guardato.</summary>
    [Fact]
    public void Aprire_le_statistiche_di_un_altro_lascia_traccia()
    {
        Render(staff: true, vidGuardato: 555003, new ArchivioVuoto(), io: 704798);

        Assert.Equal((704798, 555003), Assert.Single(_registro.Accessi));
    }

    /// <summary>
    /// Le proprie restano le proprie: nessuna fascia, nessuna riga di audit — nemmeno per uno staffista, e
    /// nemmeno arrivandoci per l'indirizzo lungo col proprio VID.
    /// </summary>
    [Theory]
    [InlineData(null)]
    [InlineData(704798)]
    public void Le_proprie_statistiche_non_sono_un_accesso_ai_dati_di_un_altro(int? vid)
    {
        var cut = Render(staff: true, vidGuardato: vid, new ArchivioVuoto(), io: 704798);

        Assert.DoesNotContain("Stats_StaffViewingTitle", cut.Markup);
        Assert.Contains("Stats_Title", cut.Markup);
        Assert.Empty(_registro.Accessi);
    }

    /// <summary>
    /// ⚠️ I chip del periodo devono restare sulla persona guardata: con l'indirizzo fisso «/services/stats»
    /// il primo chip premuto riportava lo staffista sulle PROPRIE statistiche, in silenzio.
    /// </summary>
    [Fact]
    public void I_chip_del_periodo_restano_sulla_persona_guardata()
    {
        var cut = Render(staff: true, vidGuardato: 555003, new ArchivioVuoto());

        var indirizzi = cut.FindAll("nav.chipbar a.chip-link").Select(a => a.GetAttribute("href")!).ToList();
        Assert.NotEmpty(indirizzi);
        Assert.All(indirizzi, h => Assert.StartsWith("/services/stats/user/555003?p=", h));
    }

    /// <summary>
    /// ⚠️ Il tasto sta sulla riga del titolo e non in fondo alla pagina, ed è il difetto che il committente
    /// ha segnalato il 25 agosto 2026: chi poteva entrare non sapeva di poterlo. Se torna in coda al
    /// disclaimer, questo test non se ne accorge — ma se sparisce del tutto, sì.
    /// </summary>
    [Fact]
    public void Lo_staff_trova_il_tasto_della_divisione_sulla_riga_del_titolo()
    {
        var cut = Render(staff: true, vidGuardato: null, new ArchivioVuoto());

        var tasto = cut.Find(".sh-title a.sh-go");
        Assert.Equal("/services/stats/division", tasto.GetAttribute("href"));
    }

    /// <summary>
    /// A classifica spenta un socio qualunque non ha niente da aprire: il tasto non c'è. Offrirlo e poi
    /// negare la pagina è la promessa che il §6 vieta.
    /// </summary>
    [Fact]
    public void Senza_permesso_e_a_classifica_spenta_il_tasto_non_c_e()
    {
        var cut = Render(staff: false, vidGuardato: null, new ArchivioVuoto());
        Assert.Empty(cut.FindAll(".sh-title a.sh-go"));
    }

    /// <summary>
    /// L'esportazione CSV è stata tolta il 25 agosto 2026 su richiesta del committente: tasto <b>e</b>
    /// meccanismo. Il test resta e cambia mestiere — prima sorvegliava che non si offrisse l'esportazione
    /// <i>altrui</i>, ora che non se ne offra <b>nessuna</b>, da nessuna delle due pagine.
    /// </summary>
    [Theory]
    [InlineData(null)]
    [InlineData(555003)]
    public void L_esportazione_csv_non_si_offre_piu(int? vidGuardato)
    {
        var cut = Render(staff: true, vidGuardato: vidGuardato, new ArchivioVuoto());
        Assert.DoesNotContain("export.csv", cut.Markup);
    }

    /// <summary>
    /// «Le tue posizioni» (22 dicembre 2026): i posti si leggono anche a classifica spenta, ma il collegamento alla
    /// classifica solo se chi guarda la può aprire. E «1° su 1» non è una medaglia.
    /// </summary>
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Le_posizioni_si_vedono_sempre_e_portano_alla_classifica_solo_chi_puo(bool staff)
    {
        var cut = Render(staff, vidGuardato: null, new ArchivioVuoto
        {
            Sessioni = 1,
            Posti = new StatsPlacements(
                new[] { new StatsPlacement("TWR", new StatsRank(12, 90), 7200) },
                new[] { new StatsPlacement("LIRF_TWR", new StatsRank(3, 28), 3600), new StatsPlacement("LIRN_GND", new StatsRank(1, 1), 3600) }),
        });

        Assert.Equal(new[] { "Stats_PlacementOf:12,90", "Stats_PlacementOf:3,28", "Stats_PlacementOf:1,1" },
            cut.FindAll(".sx-posti .sx-tag").Select(x => x.TextContent));
        Assert.Equal("Stats_PlacementOf:3,28", Assert.Single(cut.FindAll(".sx-posti .sx-tag.gold")).TextContent);
        Assert.Equal(staff
                ? new[] { "/services/stats/division?p=365&t=TWR", "/services/stats/division?p=365&c=LIRF_TWR", "/services/stats/division?p=365&c=LIRN_GND" }
                : Array.Empty<string>(),
            cut.FindAll(".sx-posti a.k").Select(x => x.GetAttribute("href")!).ToArray());
    }

    /// <summary>S142 (committente, 22 dicembre 2026): ogni sezione si chiude dal titolo e nasce aperta.</summary>
    [Fact]
    public void Le_sezioni_si_chiudono_dal_titolo()
    {
        var cut = Render(staff: false, vidGuardato: null, new ArchivioVuoto { Sessioni = 1 });

        var sezioni = cut.FindAll("details.sx-fold");
        Assert.Equal(new[] { "mesi", "dove", "griglia", "aeroporti", "aerei", "turni" },
            sezioni.Select(s => s.GetAttribute("data-persist")!["stats-io-".Length..]));
        Assert.All(sezioni, s => Assert.True(s.HasAttribute("open")));
        Assert.Empty(cut.FindAll("details.sx-fold > summary :is(a, button, input, label)"));
    }

    // ------------------------------------------------------------------ il dettaglio di un turno (U-116)

    /// <summary>Un solo turno, del controllore 555003: basta alla pagina di dettaglio.</summary>
    private sealed class UnTurno : IAtcStatsQueries
    {
        private readonly ArchivioVuoto _vuoto = new();
        public Task<StatsSessionDetail?> SessionAsync(long id, CancellationToken ct = default) =>
            Task.FromResult<StatsSessionDetail?>(new StatsSessionDetail(
                new StatsSessionRow(id, 555003, "LIRF_TWR", null, "118.700",
                    new DateTimeOffset(2026, 9, 20, 18, 0, 0, TimeSpan.Zero), new DateTimeOffset(2026, 9, 20, 20, 0, 0, TimeSpan.Zero),
                    7200, 0, 0, 0, 1),
                Array.Empty<StatsTrafficRow>(), Array.Empty<StatsRunwayRow>()));

        public Task<StatsTotals> TotalsAsync(int? u, DateTimeOffset f, DateTimeOffset t, StatsFilter? fi = null, CancellationToken ct = default) => _vuoto.TotalsAsync(u, f, t, fi, ct);
        public Task<IReadOnlyList<StatsByKey>> ByPositionAsync(int? u, DateTimeOffset f, DateTimeOffset t, int l = 20, StatsFilter? fi = null, CancellationToken ct = default) => _vuoto.ByPositionAsync(u, f, t, l, fi, ct);
        public Task<IReadOnlyList<StatsByKey>> ByMonthAsync(int? u, DateTimeOffset f, DateTimeOffset t, StatsFilter? fi = null, CancellationToken ct = default) => _vuoto.ByMonthAsync(u, f, t, fi, ct);
        public Task<IReadOnlyList<StatsSessionRow>> SessionsAsync(int? u, DateTimeOffset f, DateTimeOffset t, int l = 50, CancellationToken ct = default) => _vuoto.SessionsAsync(u, f, t, l, ct);
        public Task<IReadOnlyList<ControllerRanking>> TopControllersAsync(DateTimeOffset f, DateTimeOffset t, int l = 20, StatsFilter? fi = null, StatsSort so = StatsSort.Hours, CancellationToken ct = default) => _vuoto.TopControllersAsync(f, t, l, fi, so, ct);
        public Task<IReadOnlyList<CoverageCell>> CoverageAsync(int? u, DateTimeOffset f, DateTimeOffset t, StatsFilter? fi = null, CancellationToken ct = default) => _vuoto.CoverageAsync(u, f, t, fi, ct);
        public Task<IReadOnlyList<StatsByKey>> TopAirportsAsync(int? u, DateTimeOffset f, DateTimeOffset t, int l = 15, CancellationToken ct = default) => _vuoto.TopAirportsAsync(u, f, t, l, ct);
        public Task<IReadOnlyList<StatsByKey>> ManagedAirportsAsync(int? u, DateTimeOffset f, DateTimeOffset t, int l = 15, CancellationToken ct = default) => _vuoto.ManagedAirportsAsync(u, f, t, l, ct);
        public Task<IReadOnlyList<StatsByKey>> TopAircraftAsync(int? u, DateTimeOffset f, DateTimeOffset t, int l = 15, CancellationToken ct = default) => _vuoto.TopAircraftAsync(u, f, t, l, ct);
        public Task<StatsStreak> StreakAsync(int u, DateTimeOffset f, DateTimeOffset t, CancellationToken ct = default) => _vuoto.StreakAsync(u, f, t, ct);
        public Task<StatsRank> RankAsync(int u, DateTimeOffset f, DateTimeOffset t, StatsFilter? fi = null, StatsSort so = StatsSort.Hours, CancellationToken ct = default) => _vuoto.RankAsync(u, f, t, fi, so, ct);
        public Task<StatsPlacements> PlacementsAsync(int u, DateTimeOffset f, DateTimeOffset t, CancellationToken ct = default) => _vuoto.PlacementsAsync(u, f, t, ct);
        public Task<IReadOnlyList<StatsLeader>> LeadersAsync(DateTimeOffset f, DateTimeOffset t, CancellationToken ct = default) => _vuoto.LeadersAsync(f, t, ct);
        public Task<DateTimeOffset?> ArchiveStartAsync(int? u, CancellationToken ct = default) => _vuoto.ArchiveStartAsync(u, ct);
    }

    private IRenderedComponent<StatsSessionPage> RenderTurno(bool staff, int io)
    {
        JSInterop.SetupVoid("vipiWireCollapse").SetVoidResult();   // lo chiede ogni sezione (StatsSezione)
        Services.AddSingleton<IStringLocalizer<SharedResource>>(new KeyLocalizer());
        Services.AddSingleton<Vipi.Ui.StringheDelSito>();
        Services.AddSingleton<IAtcStatsQueries>(new UnTurno());
        Services.AddSingleton<ICurrentUserProvider>(new FakeUser
        {
            User = new CurrentUser(io, "Chi Guarda", "LIRR", staff ? new[] { "IT-AOC" } : Array.Empty<string>()),
        });
        Services.AddSingleton<IEditAuthorizationService>(new FakeAuthz { IsAdmin = staff });
        Services.AddSingleton<IStatsAccessLog>(_registro);
        Services.AddSingleton(Microsoft.Extensions.Options.Options.Create(new Vipi.Application.DivisionOptions()));

        return RenderComponent<StatsSessionPage>(p => p.Add(c => c.SessionId, 42L));
    }

    /// <summary>
    /// U-116: il turno di un altro porta gli stessi orari della pagina profilo, e la carta §14.2 vuole la
    /// riga di audit anche qui. Prima lo staff lo apriva per id senza lasciare traccia.
    /// </summary>
    [Fact]
    public void Aprire_il_turno_di_un_altro_lascia_traccia_e_la_pagina_lo_dichiara()
    {
        var cut = RenderTurno(staff: true, io: 704798);

        Assert.Equal((704798, 555003), Assert.Single(_registro.Accessi));
        Assert.Contains("Stats_StaffViewingSessionTitle", cut.Markup);
        Assert.Equal("/services/stats/user/555003", cut.Find(".callout.info a").GetAttribute("href"));
    }

    /// <summary>Il proprio turno non è un accesso ai dati di un altro; e chi non è staff non lo apre.</summary>
    [Theory]
    [InlineData(true, 555003)]
    [InlineData(false, 704798)]
    public void Il_proprio_turno_e_il_divieto_non_scrivono_niente(bool staff, int io)
    {
        var cut = RenderTurno(staff, io);

        Assert.Empty(_registro.Accessi);
        Assert.DoesNotContain("Stats_StaffViewingSessionTitle", cut.Markup);
    }

    private readonly AccessiFinti _accessi = new();

    private sealed class AccessiFinti : IRegistroAccessi
    {
        public Dictionary<int, string> Nomi { get; } = new();
        public Task RegistraAsync(CurrentUser utente, CancellationToken ct = default) => Task.CompletedTask;
        public Task<ElencoAccessi> ElencoAsync(string? cerca, CancellationToken ct = default) => throw new NotSupportedException();
        public Task<AccessoAlSitoRiga?> MieiAsync(CancellationToken ct = default) => Task.FromResult<AccessoAlSitoRiga?>(null);
        public Task<IReadOnlyDictionary<int, string>> NomiBreviAsync(IReadOnlyCollection<int> userIds, CancellationToken ct = default) =>
            Task.FromResult<IReadOnlyDictionary<int, string>>(userIds.Where(Nomi.ContainsKey).ToDictionary(v => v, v => Nomi[v]));
    }
}
