using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text.RegularExpressions;
using Vipi.Application.Content;

namespace Vipi.Ui.Shared;

/// <summary>Le colonne della tabella SID/STAR per cui si può ordinare. La Condition è prosa e resta fuori.</summary>
public enum ColonnaProcedura { Pista, Fix, Nome, Transition, Climb, Type, Cat, Wtc }

/// <summary>
/// L'ordine scelto da chi legge: <c>Colonna</c> nulla = quello del <b>documento</b> (punto, poi la priorità messa
/// dallo staff), che non è un ordine qualunque e a cui si deve poter tornare.
///
/// <para>⚠️ «—» sta in fondo nei due versi: è un dato che manca, non il più piccolo né il più grande. A parità si
/// conserva l'ordine del documento, anche andando al contrario.</para>
/// </summary>
public sealed record OrdineProcedure(ColonnaProcedura? Colonna = null, bool Decrescente = false)
{
    private static readonly Regex Livello = new(@"^FL\s*(\d+)", RegexOptions.Compiled | RegexOptions.IgnoreCase);
    private static readonly Regex Piedi = new(@"^([\d,]+)", RegexOptions.Compiled);

    /// <summary>Il clic su un'intestazione: crescente, poi decrescente, poi di nuovo l'ordine del documento.</summary>
    public OrdineProcedure Premi(ColonnaProcedura colonna) =>
        Colonna != colonna ? new(colonna) : Decrescente ? new() : this with { Decrescente = true };

    public IEnumerable<AirportSidRowView> Applica(IEnumerable<AirportSidRowView> righe)
    {
        if (Colonna is not { } c) return righe;
        if (c == ColonnaProcedura.Climb)
        {
            // Una quota è un numero: come testo «10000» starebbe prima di «5000».
            var conQuota = righe.Select(r => (Riga: r, Quota: Quota(r.InitialClimb))).OrderBy(x => x.Quota is null);
            return (Decrescente ? conQuota.ThenByDescending(x => x.Quota) : conQuota.ThenBy(x => x.Quota)).Select(x => x.Riga);
        }

        Func<AirportSidRowView, string> testo = c switch
        {
            ColonnaProcedura.Pista => r => r.Runway,
            ColonnaProcedura.Fix => r => r.Fix,
            ColonnaProcedura.Nome => r => r.Name,
            ColonnaProcedura.Transition => r => r.Transition,
            ColonnaProcedura.Type => r => r.Type,
            ColonnaProcedura.Cat => r => r.Cat,
            _ => r => r.Wtc,
        };
        var conDato = righe.OrderBy(r => string.IsNullOrWhiteSpace(testo(r)) || testo(r) == "—");
        return Decrescente
            ? conDato.ThenByDescending(testo, StringComparer.OrdinalIgnoreCase)
            : conDato.ThenBy(testo, StringComparer.OrdinalIgnoreCase);
    }

    /// <summary>La quota in piedi scritta nella cella («5000», «5,000 ft (to coord with APP)», «FL120»); <c>null</c> se non c'è.</summary>
    public static int? Quota(string? cella)
    {
        var s = (cella ?? "").Trim();
        if (Livello.Match(s) is { Success: true } fl)
            return int.TryParse(fl.Groups[1].Value, NumberStyles.None, CultureInfo.InvariantCulture, out var l) ? l * 100 : null;
        return Piedi.Match(s) is { Success: true } p
               && int.TryParse(p.Groups[1].Value.Replace(",", ""), NumberStyles.None, CultureInfo.InvariantCulture, out var ft)
            ? ft : null;
    }
}
