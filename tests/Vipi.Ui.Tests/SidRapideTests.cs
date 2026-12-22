using Bunit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Localization;
using Vipi.Application.Content;
using Vipi.Ui.Components.App;
using Xunit;

namespace Vipi.Ui.Tests;

/// <summary>
/// La tabella SID della vista rapida (vista live): filtri per colonna e ordine dalle intestazioni come nel documento
/// (committente, 22 dicembre 2026). Le regole sono provate in <see cref="SezioniAeroportoTests"/>; qui si prova che la
/// tabella le usa, e le cose che sono solo sue: la pista che arriva da fuori e le colonne che non devono ballare.
/// </summary>
public class SidRapideTests : TestContext
{
    private sealed class ChiaveComeValore : IStringLocalizer<SharedResource>
    {
        public LocalizedString this[string name] => new(name, name, resourceNotFound: false);
        public LocalizedString this[string name, params object[] arguments] =>
            new(name, name + ":" + string.Join(",", arguments), resourceNotFound: false);
        public IEnumerable<LocalizedString> GetAllStrings(bool includeParentCultures) => Enumerable.Empty<LocalizedString>();
    }

    public SidRapideTests()
    {
        Services.AddSingleton<IStringLocalizer<SharedResource>>(new ChiaveComeValore());
        Services.AddSingleton<Vipi.Ui.StringheDelSito>();
    }

    private static readonly AirportSidRowView[] Righe =
    {
        new("16L", "ALAXI", "ALAX7G", "—", "10000", "RNAV", "A, B, C", "—", "—"),
        new("34R", "ALAXI", "ALAX3B", "BOL", "5000", "CONV", "D, E", "—", "—"),
        new("34R", "ELKAP", "ELKA1X", "—", "—", "RNAV", "—", "—", "—"),
    };

    private IRenderedComponent<SidRapide> Rendi(string? pista = null) => RenderComponent<SidRapide>(p => p
        .Add(x => x.Righe, Righe).Add(x => x.Pista, pista).Add(x => x.HaPiste, true).Add(x => x.TransitionAltitudeFt, 6000));

    private static string[] Codici(IRenderedComponent<SidRapide> cut) =>
        cut.FindAll("tbody td.col-sid").Select(x => x.TextContent.Trim()).ToArray();

    private static AngleSharp.Dom.IElement Tendina(IRenderedComponent<SidRapide> cut, string nome) =>
        cut.FindAll(".sid-tend").Single(x => x.QuerySelector("span")!.TextContent == nome).QuerySelector("select")!;

    [Fact]
    public void Si_filtra_e_si_ordina_come_nel_documento()
    {
        var cut = Rendi();

        cut.Find("th.col-climb button").Click();
        Assert.Equal(new[] { "ALAX3B", "ALAX7G", "ELKA1X" }, Codici(cut));     // 5000, 10000, nessuna quota
        Tendina(cut, "Cat.").Change("C");
        Assert.Equal(new[] { "ALAX7G", "ELKA1X" }, Codici(cut));                // «—» vale per tutte
        Assert.Contains("Airport_ProcCount:2,3", cut.Markup);
        cut.Find(".sid-find-x").Click();
        Assert.Equal(3, Codici(cut).Length);
    }

    /// <summary>La pista la sceglie il pannello: cambiandola i filtri già messi restano.</summary>
    [Fact]
    public void La_pista_di_fuori_si_somma_ai_filtri()
    {
        var cut = Rendi("34R");
        Tendina(cut, "FIX").Change("ALAXI");
        Assert.Equal(new[] { "ALAX3B" }, Codici(cut));

        cut.SetParametersAndRender(p => p.Add(x => x.Pista, "16L"));
        Assert.Equal(new[] { "ALAX7G" }, Codici(cut));
        cut.SetParametersAndRender(p => p.Add(x => x.Pista, null));
        Assert.Equal(new[] { "ALAX7G", "ALAX3B" }, Codici(cut));
    }

    /// <summary>🔴 Le colonne si decidono su tutte le righe: filtrando, Cat. non deve sparire (5 settembre 2026).</summary>
    [Fact]
    public void Filtrando_le_colonne_non_ballano()
    {
        var cut = Rendi();
        Tendina(cut, "FIX").Change("ELKAP");

        Assert.Equal(new[] { "ELKA1X" }, Codici(cut));
        Assert.Single(cut.FindAll("th.col-cat"));
        Assert.Empty(cut.FindAll("th.col-wtc"));       // vuota su tutto lo scalo: non c'è mai stata
    }

    /// <summary>Da telefono «Transition» copriva la colonna accanto: c'è la forma corta, col nome intero nel titolo. Quale si
    /// vede lo decide il foglio di stile, che la larghezza la sa.</summary>
    [Fact]
    public void Transition_ha_la_forma_corta_per_il_telefono()
    {
        var th = Rendi().Find("th.col-trans");

        Assert.Equal("Aqp_ColTransition", th.QuerySelector(".th-lungo")!.TextContent);
        Assert.Equal("Tran.", th.QuerySelector("abbr.th-corto")!.TextContent);
        Assert.Equal("Aqp_ColTransition", th.QuerySelector("abbr.th-corto")!.GetAttribute("title"));
    }

    [Fact]
    public void Senza_risultati_dice_se_e_la_ricerca_o_un_filtro()
    {
        var cut = Rendi();
        cut.Find(".sid-find input").Input("zzz");
        Assert.Contains("Aqp_NoSidMatch:zzz", cut.Markup);
        Tendina(cut, "Type").Change("CONV");
        Assert.Contains("Airport_ProcNone:SID", cut.Markup);
    }
}
