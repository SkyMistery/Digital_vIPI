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
/// La pagina della divisione: chi vede che cosa.
///
/// <para>⚠️ Il caso che conta è il socio con la <b>classifica accesa</b>. Non è un anonimo respinto sulla
/// porta: è dentro la pagina, e da lì in giù ci sono due cose che non sono sue — la ricerca per VID (porta
/// alle statistiche personali di chiunque) e il traffico coperto/scoperto di ogni scalo (strumento di
/// pianificazione dello staff). Se un giorno una delle due guardie scivola, è questo test a dirlo.</para>
/// </summary>
public class StatsDivisionPageTests : TestContext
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
        public bool Pubblica { get; set; }
        public Task<StatsSettings> GetAsync(CancellationToken ct = default) =>
            Task.FromResult(StatsSettings.Default with { PublicLeaderboard = Pubblica });
        public Task SaveAsync(bool p, int u, CancellationToken ct = default) { Pubblica = p; return Task.CompletedTask; }
    }

    private sealed class ArchivioVuoto : IAtcStatsQueries
    {
        /// <summary>Quante volte sono stati chiesti i totali: dice se la pagina è tornata a leggere.</summary>
        public int Letture { get; private set; }

        public Task<StatsTotals> TotalsAsync(int? u, DateTimeOffset f, DateTimeOffset t, StatsFilter? fi = null, CancellationToken ct = default)
        {
            Letture++;
            return Task.FromResult(new StatsTotals(0, 0, 0, 0, 0));
        }
        public Task<IReadOnlyList<StatsByKey>> ByPositionAsync(int? u, DateTimeOffset f, DateTimeOffset t, int l = 20, StatsFilter? fi = null, CancellationToken ct = default) => Task.FromResult(Postazioni);
        public Task<IReadOnlyList<StatsByKey>> ByMonthAsync(int? u, DateTimeOffset f, DateTimeOffset t, StatsFilter? fi = null, CancellationToken ct = default) => Vuoto<StatsByKey>();
        public Task<IReadOnlyList<StatsSessionRow>> SessionsAsync(int? u, DateTimeOffset f, DateTimeOffset t, int l = 50, CancellationToken ct = default) => Vuoto<StatsSessionRow>();
        public Task<StatsSessionDetail?> SessionAsync(long id, CancellationToken ct = default) => Task.FromResult<StatsSessionDetail?>(null);
        public IReadOnlyList<ControllerRanking> Classifica { get; set; } = Array.Empty<ControllerRanking>();
        public Task<IReadOnlyList<ControllerRanking>> TopControllersAsync(DateTimeOffset f, DateTimeOffset t, int l = 20, StatsFilter? fi = null, StatsSort so = StatsSort.Hours, CancellationToken ct = default) 
        {
            // Un mese di calendario è la classifica del mese, il resto è il periodo della pagina.
            if (f.Day == 1 && f.TimeOfDay == TimeSpan.Zero)
            {
                MesiChiesti.Add((f, t, fi, so));
                return Task.FromResult(Mesi.TryGetValue(f.ToString("yyyy-MM"), out var m) ? m : Array.Empty<ControllerRanking>());
            }
            ClassificaChiesta = (fi, so);
            return Task.FromResult(Classifica);
        }
        public Dictionary<string, IReadOnlyList<ControllerRanking>> Mesi { get; } = new();
        public List<(DateTimeOffset Da, DateTimeOffset A, StatsFilter? Filtro, StatsSort Ordine)> MesiChiesti { get; } = new();
        public (StatsFilter? Filtro, StatsSort Ordine) ClassificaChiesta { get; private set; }
        public (StatsFilter? Filtro, StatsSort Ordine) PosizioneChiesta { get; private set; }
        public Task<IReadOnlyList<CoverageCell>> CoverageAsync(int? u, DateTimeOffset f, DateTimeOffset t, StatsFilter? fi = null, CancellationToken ct = default) => Vuoto<CoverageCell>();
        public Task<IReadOnlyList<StatsByKey>> TopAirportsAsync(int? u, DateTimeOffset f, DateTimeOffset t, int l = 15, CancellationToken ct = default) => Vuoto<StatsByKey>();
        public Task<IReadOnlyList<StatsByKey>> ManagedAirportsAsync(int? u, DateTimeOffset f, DateTimeOffset t, int l = 15, CancellationToken ct = default) => Vuoto<StatsByKey>();
        public Task<IReadOnlyList<StatsByKey>> TopAircraftAsync(int? u, DateTimeOffset f, DateTimeOffset t, int l = 15, CancellationToken ct = default) => Vuoto<StatsByKey>();
        public Task<StatsStreak> StreakAsync(int u, DateTimeOffset f, DateTimeOffset t, CancellationToken ct = default) => Task.FromResult(new StatsStreak(0, 0, null));
        public Task<StatsRank> RankAsync(int u, DateTimeOffset f, DateTimeOffset t, StatsFilter? fi = null, StatsSort so = StatsSort.Hours, CancellationToken ct = default) 
        {
            PosizioneChiesta = (fi, so);
            return Task.FromResult(new StatsRank(0, 3));
        }
        public Task<StatsPlacements> PlacementsAsync(int u, DateTimeOffset f, DateTimeOffset t, CancellationToken ct = default) => Task.FromResult(new StatsPlacements(Array.Empty<StatsPlacement>(), Array.Empty<StatsPlacement>()));
        public Task<IReadOnlyList<StatsLeader>> LeadersAsync(DateTimeOffset f, DateTimeOffset t, CancellationToken ct = default) => Task.FromResult(Primi);
        public IReadOnlyList<StatsLeader> Primi { get; set; } = Array.Empty<StatsLeader>();
        public IReadOnlyList<StatsByKey> Postazioni { get; set; } = Array.Empty<StatsByKey>();
        public Task<DateTimeOffset?> ArchiveStartAsync(int? u, CancellationToken ct = default) => Task.FromResult<DateTimeOffset?>(new DateTimeOffset(2026, 10, 5, 0, 0, 0, TimeSpan.Zero));

        private static Task<IReadOnlyList<T>> Vuoto<T>() => Task.FromResult<IReadOnlyList<T>>(Array.Empty<T>());
    }

    private sealed class RosterFinto : IStaffRosterRepository
    {
        public Task<StaffRosterEntry?> FindAsync(int userId, CancellationToken ct = default) =>
            Task.FromResult<StaffRosterEntry?>(null);

        public Task<IReadOnlyDictionary<int, string>> GetDisplayNamesAsync(IReadOnlyCollection<int> ids, CancellationToken ct = default) =>
            Task.FromResult<IReadOnlyDictionary<int, string>>(new Dictionary<int, string>());
        public Task UpsertLoginAsync(int u, string? n, IReadOnlyList<string> p, CancellationToken ct = default) => Task.CompletedTask;
        public Task<IReadOnlyList<StaffRosterEntry>> ListActiveAsync(CancellationToken ct = default) =>
            Task.FromResult<IReadOnlyList<StaffRosterEntry>>(Array.Empty<StaffRosterEntry>());
        public Task<IReadOnlyList<int>> ListAllUserIdsAsync(CancellationToken ct = default) =>
            Task.FromResult<IReadOnlyList<int>>(Array.Empty<int>());
        public Task UpdateVerifiedAsync(int u, string? n, string? r, IReadOnlyList<string> p, CancellationToken ct = default) => Task.CompletedTask;
        public Task DeactivateAsync(int u, CancellationToken ct = default) => Task.CompletedTask;
    }

    /// <summary>
    /// ⚠️ Esplode a ogni metodo, di proposito: la guardia del traffico d'aeroporto deve stare <b>prima</b>
    /// della query. Nasconderlo nel markup lo avrebbe comunque già tirato fuori dal database.
    /// </summary>
    private sealed class NessunaLetturaAeroporti : IAirportCoverageQueries
    {
        public Task<AirportCoverageSummary> ByAirportAsync(DateTimeOffset f, DateTimeOffset t, string? acc = null, CancellationToken ct = default) =>
            throw new InvalidOperationException("query eseguita: la guardia è arrivata tardi");
        public Task<IReadOnlyList<(string Code, string Name, int Airports)>> GroupsAsync(CancellationToken ct = default) =>
            throw new InvalidOperationException("query eseguita: la guardia è arrivata tardi");
    }

    private sealed class AeroportiFinti : IAirportCoverageQueries
    {
        public List<string?> GruppiChiesti { get; } = new();

        public Task<AirportCoverageSummary> ByAirportAsync(DateTimeOffset f, DateTimeOffset t, string? acc = null, CancellationToken ct = default)
        {
            GruppiChiesti.Add(acc);
            return Task.FromResult(new AirportCoverageSummary(
                new[]
                {
                    new AirportCoverageRow("LIRF", "Fiumicino", "LIRR", 400, 100, 600, 1440),
                    new AirportCoverageRow("LIRA", "Ciampino", "LIRR", 50, 0, 0, 1440),
                },
                450, 100, 600, f, 1, 1));
        }

        public Task<IReadOnlyList<(string Code, string Name, int Airports)>> GroupsAsync(CancellationToken ct = default) =>
            Task.FromResult<IReadOnlyList<(string, string, int)>>(new[] { ("LIRR", "Roma", 42), ("LIMM", "Milano", 25) });
    }

    /// <summary>Il registro degli accessi: dà il nome breve solo a chi è entrato nel sito.</summary>
    private sealed class AccessiFinti : IRegistroAccessi
    {
        public Dictionary<int, string> Nomi { get; } = new();
        public Task RegistraAsync(CurrentUser utente, CancellationToken ct = default) => Task.CompletedTask;
        public Task<ElencoAccessi> ElencoAsync(string? cerca, CancellationToken ct = default) => throw new InvalidOperationException("non qui");
        public Task<AccessoAlSitoRiga?> MieiAsync(CancellationToken ct = default) => Task.FromResult<AccessoAlSitoRiga?>(null);
        public Task<IReadOnlyDictionary<int, string>> NomiBreviAsync(IReadOnlyCollection<int> userIds, CancellationToken ct = default) =>
            Task.FromResult<IReadOnlyDictionary<int, string>>(Nomi.Where(n => userIds.Contains(n.Key)).ToDictionary(n => n.Key, n => n.Value));
    }

    private readonly ArchivioVuoto _archivio = new();
    private readonly AccessiFinti _accessi = new();

    private IRenderedComponent<StatsDivisionPage> Render(
        bool staff, bool classificaPubblica, IAirportCoverageQueries aeroporti, string? gruppo = null)
    {
        JSInterop.SetupVoid("vipiWireCollapse").SetVoidResult();   // lo chiede ogni sezione (StatsSezione)
        Services.AddSingleton<IStringLocalizer<SharedResource>>(new KeyLocalizer());
        Services.AddSingleton<Vipi.Ui.StringheDelSito>();
        Services.AddSingleton<IAtcStatsQueries>(_archivio);
        Services.AddSingleton<IStatsSettingsStore>(new FakeSettings { Pubblica = classificaPubblica });
        Services.AddSingleton<ICurrentUserProvider>(new FakeUser
        {
            User = new CurrentUser(704798, "Chi Guarda", "LIRR", staff ? new[] { "IT-AOC" } : Array.Empty<string>()),
        });
        Services.AddSingleton<IEditAuthorizationService>(new FakeAuthz { IsAdmin = staff });
        Services.AddSingleton<IStaffRosterRepository>(new RosterFinto());
        Services.AddSingleton(aeroporti);
        Services.AddSingleton<IRegistroAccessi>(_accessi);

        // ⚠️ Un parametro `[SupplyParameterFromQuery]` non si passa a mano: bUnit lo rifiuta e chiede di
        // navigare, che è anche il modo in cui la pagina lo riceve davvero.
        if (gruppo is not null)
            Services.GetRequiredService<Microsoft.AspNetCore.Components.NavigationManager>()
                .NavigateTo($"http://localhost/services/stats/division?g={gruppo}");

        return RenderComponent<StatsDivisionPage>();
    }

    [Fact]
    public void Lo_staff_vede_il_traffico_degli_aeroporti_e_il_totale()
    {
        var cut = Render(staff: true, classificaPubblica: false, new AeroportiFinti());

        Assert.Contains("Stats_Airports", cut.Markup);
        Assert.Contains("LIRF", cut.Markup);
        Assert.Contains("Fiumicino", cut.Markup);
        // 100 su 400 = 25%, e il totale 100 su 450 = 22%.
        Assert.Contains("100 · 25%", cut.Markup);
        Assert.Contains("100 · 22%", cut.Markup);
    }

    /// <summary>
    /// S142 (committente, 22 dicembre 2026): ogni sezione si chiude dal titolo. Nascono aperte, ognuna si ricorda con
    /// un nome suo, e nella testata non ci sono comandi: dentro un summary un clic chiuderebbe la sezione.
    /// </summary>
    [Fact]
    public void Le_sezioni_si_chiudono_dal_titolo_e_la_testata_non_ha_comandi()
    {
        var cut = Render(staff: true, classificaPubblica: false, new AeroportiFinti());

        var sezioni = cut.FindAll("details.sx-fold");
        Assert.Equal(
            new[] { "aeroporti", "mesi", "tipi", "copertura", "classifica", "mese", "postazioni", "strumenti" },
            sezioni.Select(s => s.GetAttribute("data-persist")!["stats-div-".Length..]));
        Assert.All(sezioni, s => Assert.True(s.HasAttribute("open")));
        Assert.Empty(cut.FindAll("details.sx-fold > summary :is(a, button, input, label)"));
        Assert.Single(cut.FindAll("details#mese"));
    }

    /// <summary>
    /// S143 (regressione della S142, trovata dal Master sul pacchetto): un'etichetta lunga nel titolo allargava la pagina
    /// da telefono. Presidio sul foglio: la larghezza a schermo qui non la misura nessuno.
    /// </summary>
    [Fact]
    public void L_etichetta_accanto_al_titolo_va_a_capo()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !Directory.Exists(Path.Combine(dir.FullName, "src", "Vipi.Ui"))) dir = dir.Parent;
        var foglio = File.ReadAllLines(Path.Combine(dir!.FullName, "src", "Vipi.Ui", "wwwroot", "vipi-theme.css"));

        var regola = Assert.Single(foglio, r => r.StartsWith(":where(.vipi-root) .sx-fold>.sx-fold-h .sx-tag{", StringComparison.Ordinal));
        Assert.Contains("white-space:normal", regola);
        Assert.Contains("max-width:100%", regola);
    }

    /// <summary>
    /// ⚠️ Un socio con la classifica accesa è DENTRO la pagina: la sezione aeroporti non deve solo essere
    /// nascosta, la sua query non deve nemmeno partire.
    /// </summary>
    [Fact]
    public void Un_socio_non_vede_il_traffico_degli_aeroporti_e_la_query_non_parte()
    {
        var cut = Render(staff: false, classificaPubblica: true, new NessunaLetturaAeroporti());

        Assert.Contains("Stats_TopControllers", cut.Markup);      // la classifica sì, è pubblica
        Assert.DoesNotContain("Stats_Airports", cut.Markup);      // gli aeroporti no
    }

    // ⚠️ Due test e non uno con due `Render`: bUnit congela il contenitore dei servizi al primo uso, e un
    // secondo `Render` nello stesso caso esplode con «services cannot be registered after…».
    [Fact]
    public void Un_socio_non_puo_cercare_le_statistiche_di_un_altro()
    {
        var cut = Render(staff: false, classificaPubblica: true, new NessunaLetturaAeroporti());
        Assert.Empty(cut.FindAll(".vid-find"));
    }

    [Fact]
    public void Lo_staff_puo_cercare_per_vid()
    {
        var cut = Render(staff: true, classificaPubblica: false, new AeroportiFinti());
        Assert.Single(cut.FindAll(".vid-find"));
    }

    /// <summary>
    /// ⚠️ Le due file di chip non si cancellano a vicenda: cambiare il periodo deve conservare il gruppo,
    /// o chi guarda Milano torna su tutta l'Italia senza capire perché.
    /// </summary>
    [Fact]
    public void Le_chip_del_periodo_conservano_il_gruppo_scelto()
    {
        var cut = Render(staff: true, classificaPubblica: false, new AeroportiFinti(), gruppo: "LIMM");

        var indirizzi = cut.FindAll("nav.chipbar a.chip-link").Select(a => a.GetAttribute("href")!).ToList();
        var periodi = indirizzi.Where(h => h.Contains("p=")).ToList();

        Assert.NotEmpty(periodi);
        Assert.All(periodi.Take(StatsView.Periods.Count), h => Assert.Contains("g=LIMM", h));
    }

    /// <summary>
    /// ⚠️ Il difetto segnalato dal committente il 25 agosto 2026, e la ragione per cui questa pagina carica
    /// in <c>OnParametersSetAsync</c>: è l'unica delle tre <b>interattiva</b>, e su un componente
    /// interattivo l'inizializzazione gira <b>una volta sola</b>. Le chip sono link che cambiano la sola
    /// stringa di query — l'indirizzo cambiava, la chip si accendeva, e i numeri restavano quelli di prima.
    /// </summary>
    [Fact]
    public void Premere_una_chip_fa_rileggere_i_numeri()
    {
        var aeroporti = new AeroportiFinti();
        Render(staff: true, classificaPubblica: false, aeroporti);

        var primeLetture = _archivio.Letture;
        Assert.True(primeLetture > 0);

        var nav = Services.GetRequiredService<Microsoft.AspNetCore.Components.NavigationManager>();
        nav.NavigateTo("http://localhost/services/stats/division?p=30&g=LIMM");

        Assert.True(_archivio.Letture > primeLetture, "cambiando la stringa di query i numeri non sono stati riletti");
        Assert.Contains("LIMM", aeroporti.GruppiChiesti);
    }

    /// <summary>
    /// ...ma non a ogni render: la chiave dell'ultimo caricamento evita di rifare tutte le query quando i
    /// parametri non sono cambiati (l'interruttore della classifica ne provoca parecchi).
    /// </summary>
    [Fact]
    public void Un_render_senza_parametri_nuovi_non_rifa_le_query()
    {
        var cut = Render(staff: true, classificaPubblica: false, new AeroportiFinti());

        var primeLetture = _archivio.Letture;
        cut.Render();

        Assert.Equal(primeLetture, _archivio.Letture);
    }

    [Fact]
    public void Il_gruppo_dell_indirizzo_arriva_alla_query()
    {
        var aeroporti = new AeroportiFinti();
        Render(staff: true, classificaPubblica: false, aeroporti, gruppo: "lirr");

        Assert.Equal(new string?[] { "LIRR" }, aeroporti.GruppiChiesti.ToArray());
    }

    /// <summary>
    /// Decisione del committente del 30 settembre 2026: in classifica «Mario R.» e il VID per chi è entrato nel
    /// sito, il solo VID per gli altri — a chiunque veda la classifica, non solo allo staff.
    /// </summary>
    [Fact]
    public void In_classifica_il_nome_breve_di_chi_e_entrato_e_il_solo_vid_degli_altri()
    {
        _archivio.Classifica = new[]
        {
            new ControllerRanking(111111, 10, 36000, 5),
            new ControllerRanking(222222, 8, 18000, 3),
        };
        _accessi.Nomi[111111] = "Mario R.";
        var cut = Render(staff: false, classificaPubblica: true, new NessunaLetturaAeroporti());

        var righe = cut.FindAll("table.res-table tbody tr").Select(r => r.TextContent).ToList();
        Assert.Contains(righe, r => r.Contains("Mario R.") && r.Contains("111111"));
        Assert.Contains(righe, r => r.Contains("222222") && !r.Contains("Mario"));
    }

    /// <summary>I primi dieci, più la propria riga in coda quando si è più in basso.</summary>
    [Fact]
    public void La_classifica_mostra_i_primi_dieci_e_la_propria_riga()
    {
        _archivio.Classifica = Enumerable.Range(1, 30)
            .Select(i => new ControllerRanking(i == 26 ? 704798 : 100000 + i, 1, 3600L * (40 - i), 0))
            .ToList();
        var cut = Render(staff: false, classificaPubblica: true, new NessunaLetturaAeroporti());

        var righe = cut.FindAll("table.res-table tbody tr").ToList();
        Assert.Equal(11, righe.Count);
        Assert.Contains("rank-me", righe.Last().ClassName);
        Assert.Contains("…26", righe.Last().TextContent);
    }

    // ---- I filtri delle postazioni (22 dicembre 2026) -----------------------------------------------------

    private IRenderedComponent<StatsDivisionPage> RenderSu(string query)
    {
        var cut = Render(staff: false, classificaPubblica: true, new NessunaLetturaAeroporti());
        Services.GetRequiredService<Microsoft.AspNetCore.Components.NavigationManager>()
            .NavigateTo("http://localhost/services/stats/division?" + query);
        return cut;
    }

    [Fact]
    public void Il_filtro_e_l_ordine_dell_indirizzo_arrivano_alla_classifica_e_alla_posizione()
    {
        RenderSu("t=twr&c=lirf_twr&o=movements");

        Assert.Equal((new StatsFilter("TWR", "LIRF_TWR"), StatsSort.Movements), _archivio.ClassificaChiesta);
        Assert.Equal(_archivio.ClassificaChiesta, _archivio.PosizioneChiesta);
    }

    [Fact]
    public void Un_filtro_senza_senso_si_ignora()
    {
        RenderSu("t=PIPPO&c=%3Cb%3E&o=99");
        Assert.Equal((new StatsFilter(null, null), StatsSort.Hours), _archivio.ClassificaChiesta);
    }

    [Fact]
    public void Le_chip_si_conservano_a_vicenda_e_un_altro_tipo_fa_cadere_la_postazione()
    {
        var cut = RenderSu("p=30&c=LIRF_TWR&o=shifts");
        var chip = cut.FindAll("nav.chipbar a.chip-link").ToDictionary(a => a.TextContent.Trim(), a => a.GetAttribute("href")!);

        Assert.Equal("/services/stats/division?p=90&c=LIRF_TWR&o=shifts", chip["Stats_P90"]);
        Assert.Equal("/services/stats/division?p=30&t=TWR&c=LIRF_TWR&o=shifts", chip["TWR"]);
        Assert.Equal("/services/stats/division?p=30&t=APP&o=shifts", chip["APP"]);
        Assert.Equal("/services/stats/division?p=30&c=LIRF_TWR", chip["Stats_Hours"]);
    }

    [Fact]
    public void Scrivere_una_postazione_porta_alla_sua_classifica()
    {
        var cut = RenderSu("p=30&t=APP");
        cut.Find(".pos-find input").Input(" lirf_twr ");
        cut.Find(".pos-find button").Click();

        // Il tipo acceso era un altro: vince la postazione scritta.
        Assert.EndsWith("?p=30&c=LIRF_TWR",
            Services.GetRequiredService<Microsoft.AspNetCore.Components.NavigationManager>().Uri);
        Assert.Equal(new StatsFilter(null, "LIRF_TWR"), _archivio.ClassificaChiesta.Filtro);
    }

    /// <summary>Accanto a ogni postazione chi ci ha più ore: col nome breve anche se non è fra i primi in classifica.</summary>
    [Fact]
    public void Ogni_postazione_dice_chi_e_in_testa()
    {
        _archivio.Postazioni = new[] { new StatsByKey("LIRF_TWR", 9, 36000, 5), new StatsByKey("LIRN_GND", 2, 3600, 1) };
        _archivio.Primi = new[]
        {
            new StatsLeader("LIRF_TWR", 111111, 18000, 7), new StatsLeader("LIRN_GND", 222222, 3600, 1),
            new StatsLeader("LIML_TWR", 333333, 60, 1),     // non è in elenco: non si mostra
        };
        _accessi.Nomi[111111] = "Mario R.";
        var cut = Render(staff: false, classificaPubblica: true, new NessunaLetturaAeroporti());

        var primi = cut.FindAll(".sx-primo").Select(x => x.TextContent).ToList();
        Assert.Equal(2, primi.Count);
        Assert.Contains("Mario R.", primi[0]);
        Assert.Contains("111111", primi[0]);
        Assert.Contains("222222", primi[1]);
    }

    // ---- La classifica del mese (22 dicembre 2026) --------------------------------------------------------

    private static ControllerRanking Riga(int vid, int ore) => new(vid, 1, ore * 3600L, 0);

    [Fact]
    public void La_classifica_del_mese_dice_i_posti_guadagnati_persi_e_chi_e_nuovo()
    {
        _archivio.Mesi["2026-10"] = new[] { Riga(111111, 9), Riga(222222, 8), Riga(333333, 7), Riga(555555, 6) };
        _archivio.Mesi["2026-11"] = new[] { Riga(333333, 9), Riga(222222, 8), Riga(444444, 5), Riga(111111, 1) };
        var cut = RenderSu("p=30&c=LIRF_TWR&o=shifts&m=2026-11");

        var righe = cut.FindAll("#mese tbody tr").Select(r => r.QuerySelectorAll("td")[1].TextContent.Trim()).ToList();
        Assert.Equal(new[] { "▲ 2", "=", "Stats_MonthNew", "▼ 3" }, righe);

        // Mese intero, estremi compresi, con filtro e ordine della pagina.
        var (da, a, filtro, ordine) = _archivio.MesiChiesti.Last();
        Assert.Equal(new DateTimeOffset(2026, 11, 1, 0, 0, 0, TimeSpan.Zero), da);
        Assert.Equal(new DateTimeOffset(2026, 12, 1, 0, 0, 0, TimeSpan.Zero).AddTicks(-1), a);
        Assert.Equal((new StatsFilter(null, "LIRF_TWR"), StatsSort.Shifts), (filtro, ordine));

        // Il mese resta scelto cambiando il resto, e il resto resta scelto cambiando mese.
        Assert.Contains(cut.FindAll("nav.chipbar a"), x => x.GetAttribute("href") == "/services/stats/division?p=90&c=LIRF_TWR&o=shifts&m=2026-11");
        Assert.Equal("/services/stats/division?p=30&c=LIRF_TWR&o=shifts&m=2026-10#mese", cut.Find(".sx-mesi a").GetAttribute("href"));
    }

    [Fact]
    public void Col_mese_prima_vuoto_nessuno_e_nuovo_e_prima_dell_archivio_non_si_va()
    {
        _archivio.Mesi["2026-10"] = new[] { Riga(111111, 9) };
        var cut = RenderSu("m=2026-10");

        Assert.Equal("—", cut.Find("#mese tbody tr td:nth-child(2)").TextContent.Trim());
        Assert.Contains("›", Assert.Single(cut.FindAll(".sx-mesi a")).TextContent);     // solo avanti
    }

    [Theory]
    [InlineData("2026-11", "2026-11")]
    [InlineData("2027-01", "2026-12")]      // futuro
    [InlineData("0001-01", "2026-12")]      // il mese prima non esiste
    [InlineData("pippo", "2026-12")]
    [InlineData(null, "2026-12")]
    public void Il_mese_dell_indirizzo_illeggibile_vale_quello_in_corso(string? chiesto, string atteso) =>
        Assert.Equal(atteso, MonthRanking.Parse(chiesto, new DateTimeOffset(2026, 12, 31, 23, 59, 0, TimeSpan.Zero)).ToString("yyyy-MM"));
}
