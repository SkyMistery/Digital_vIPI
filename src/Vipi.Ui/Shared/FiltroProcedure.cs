using System;
using System.Collections.Generic;
using System.Linq;
using Vipi.Application.Content;

namespace Vipi.Ui.Shared;

/// <summary>
/// Quel che il lettore ha scelto sopra la tabella delle SID (o delle STAR). <c>null</c> = quella colonna non filtra.
///
/// <para>⚠️ Una riga senza pista, senza categoria o senza WTC («—») <b>vale per tutte</b>: resta anche quando si filtra
/// su quella colonna. Toglierla direbbe che la procedura non c'è per quell'aeroplano, ed è il contrario. FIX,
/// transition e type invece dicono che cosa la procedura <b>è</b>: lì «—» è un valore come gli altri.</para>
/// </summary>
public sealed record FiltroProcedure(
    string? Pista = null, string Testo = "", string? Fix = null, string? Transition = null,
    string? Type = null, string? Cat = null, string? Wtc = null)
{
    private const string Vuoto = "—";

    /// <summary>C'è qualcosa oltre alla pista? È quel che il tasto «togli i filtri» toglie: la pista ha le sue chip.</summary>
    public bool Attivo => Testo.Trim().Length > 0 || Fix is not null || Transition is not null || Type is not null
                          || Cat is not null || Wtc is not null;

    public bool Combacia(AirportSidRowView r) =>
        SullaPista(r)
        && (Fix is null || Uguale(r.Fix, Fix))
        && (Transition is null || Uguale(r.Transition, Transition))
        && (Type is null || Uguale(r.Type, Type))
        && ValePer(r.Cat, Cat)
        && ValePer(r.Wtc, Wtc)
        && AirportViewFormat.SidMatches(r, Testo);

    public bool SullaPista(AirportSidRowView r) =>
        Pista is null || string.IsNullOrWhiteSpace(r.Runway) || r.Runway == Vuoto || Uguale(r.Runway, Pista);

    /// <summary>I valori distinti di una colonna, in ordine; «—» in fondo.</summary>
    public static IReadOnlyList<string> Valori(IEnumerable<AirportSidRowView> righe, Func<AirportSidRowView, string> colonna) =>
        righe.Select(colonna).Where(v => !string.IsNullOrWhiteSpace(v))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(v => v == Vuoto).ThenBy(v => v, StringComparer.OrdinalIgnoreCase).ToList();

    /// <summary>I singoli valori di una colonna a elenco («A, B, C»), nell'ordine dato; quelli fuori ordine in fondo.</summary>
    public static IReadOnlyList<string> Voci(IEnumerable<AirportSidRowView> righe, Func<AirportSidRowView, string> colonna, string ordine) =>
        righe.SelectMany(r => Voci(colonna(r)))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(v => ordine.IndexOf(v, StringComparison.OrdinalIgnoreCase) is >= 0 and var i ? i : int.MaxValue)
            .ThenBy(v => v, StringComparer.OrdinalIgnoreCase).ToList();

    private static IEnumerable<string> Voci(string? cella) =>
        (cella ?? "").Split(new[] { ',', '/' }, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Where(v => v != Vuoto);

    private static bool ValePer(string cella, string? scelto) =>
        scelto is null || !Voci(cella).Any() || Voci(cella).Any(v => Uguale(v, scelto));

    private static bool Uguale(string a, string b) => string.Equals(a, b, StringComparison.OrdinalIgnoreCase);
}
