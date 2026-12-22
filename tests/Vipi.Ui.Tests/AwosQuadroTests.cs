namespace Vipi.Ui.Tests;

/// <summary>
/// Il quadro vAWOS (committente, 30 settembre 2026): niente TEST METAR, e l'altezza è quella VISIBILE.
/// ⚠️ Presidi sul sorgente: la pagina è SSR statica con dieci servizi dietro, e l'altezza è una regola del foglio
/// che nessun test di componente misura.
/// </summary>
public class AwosQuadroTests
{
    [Fact]
    public void Il_quadro_non_ha_piu_il_METAR_di_prova()
    {
        var pagina = Leggi("Pages/AwosPage.razor");
        Assert.DoesNotContain(">TEST METAR<", pagina);
        Assert.DoesNotContain("data-awos-mask=\"prova\"", pagina);
        Assert.DoesNotContain("Name = \"test\"", pagina);

        // Il modulo non deve più inoltrare all'API un `?test=` preso dall'indirizzo della pagina.
        Assert.DoesNotContain("get('test')", Leggi("wwwroot/vipi-awos.js"));
    }

    /// <summary>
    /// 🔴 Nell'Edge del committente, a 1920×917 visibili, il quadro misurava ~1003px con una pista come con due, e
    /// `100dvh` non è bastato (30 settembre 2026, seconda volta). Il quadro È la finestra (fisso, `inset: 0`), e
    /// nessuna altezza la decide più il calcolo intrinseco del motore: niente `vh`, niente `max-content`, niente
    /// righe `min-content` fuori dal telefono.
    /// </summary>
    [Fact]
    public void Il_quadro_e_ancorato_alla_finestra()
    {
        var foglio = Leggi("wwwroot/vipi-awos.css");
        var inizio = foglio.IndexOf(".awos {", StringComparison.Ordinal);
        var regola = foglio[inizio..foglio.IndexOf('}', inizio)];

        Assert.Contains("position: fixed;", regola);
        Assert.Contains("inset: 0;", regola);
        Assert.Contains("overflow-y: auto;", regola);
        Assert.DoesNotContain("height: 100vh", regola);
        Assert.DoesNotContain("height: 100dvh", regola);

        var righe = foglio.Split('\n').Where(r => !r.TrimStart().StartsWith("/*") && !r.TrimStart().StartsWith("*")
                                                  && !r.StartsWith("   ")).ToList();
        Assert.DoesNotContain(righe, r => r.Contains("max-content"));
        Assert.DoesNotContain(righe, r => r.Contains("minmax(min-content"));
    }

    /// <summary>
    /// S141 (committente, 22 dicembre 2026): ogni clic ruota la freccia, verde se è la direzione della pista in
    /// uso e gialla se è l'altra. Prima il giro era a tre stati e un clic cambiava solo il colore.
    /// </summary>
    [Fact]
    public void Ogni_clic_ruota_la_freccia_e_la_scelta_uguale_alla_pista_in_uso_si_dimentica()
    {
        var modulo = Leggi("wwwroot/vipi-awos.js");

        Assert.Contains("manuale[i] = manuale[i] ? undefined : derivata(vista.piste[i]).testata === 'L' ? 'R' : 'L';", modulo);
        Assert.Contains("if (manuale[i] === derivata(striscia).testata) manuale[i] = undefined;", modulo);
        Assert.Contains("scelta ? '#a08000' : d.inUso ? '#2a8a3a' : '#8a8a8a'", modulo);
    }

    private static string Leggi(string relativo) =>
        File.ReadAllText(Path.Combine(Radice(), relativo.Replace('/', Path.DirectorySeparatorChar)));

    private static string Radice()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            var c = Path.Combine(dir.FullName, "src", "Vipi.Ui");
            if (Directory.Exists(Path.Combine(c, "Pages"))) return c;
            dir = dir.Parent;
        }
        throw new DirectoryNotFoundException($"src/Vipi.Ui non trovata risalendo da {AppContext.BaseDirectory}");
    }
}
