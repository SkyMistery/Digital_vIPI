using System;
using System.Collections.Generic;
using System.Linq;

namespace Vipi.Application.Stats;

/// <summary>Per che cosa si ordina la classifica di divisione.</summary>
public enum StatsSort { Hours, Shifts, Movements }

/// <summary>
/// Quali postazioni entrano nei numeri della divisione: per <b>tipo</b> (TWR, APP…) e per <b>dove</b>.
///
/// <para>«Dove» è un campo solo, e quel che vi è scritto dice da sé che cos'è: con un trattino basso è un nominativo
/// intero (<c>LIRF_TWR</c>), senza è un luogo — un aeroporto (<c>LIRF</c>) o un ACC (<c>LIRR</c>, che vale i suoi
/// settori e le postazioni dei suoi scali).</para>
///
/// <para>⚠️ Il tipo si ricava dal <b>nominativo</b> e non da <c>AtcSession.Position</c>, che può essere vuota: è la
/// stessa regola dei colori (<c>StatsView.PosClass</c>), AFIS con TWR e DEP con APP.</para>
/// </summary>
/// <param name="Type">Uno di <see cref="Types"/>; <c>null</c> = tutti.</param>
/// <param name="Where">Nominativo o luogo, in maiuscolo; <c>null</c> = ovunque.</param>
public sealed record StatsFilter(string? Type, string? Where)
{
    /// <summary>I tipi fra cui si sceglie, dal suolo in su.</summary>
    public static readonly IReadOnlyList<string> Types = new[] { "DEL", "GND", "TWR", "APP", "CTR", "FSS" };

    public bool IsEmpty => Type is null && Where is null;

    /// <summary>Vero se <see cref="Where"/> è un nominativo intero e non un luogo.</summary>
    public bool IsCallsign => Where is not null && Where.Contains('_');

    /// <summary>
    /// Il filtro da due testi liberi (vengono dall'indirizzo, che chiunque può scrivere): quel che non si riconosce
    /// si ignora, invece di far cadere la pagina o di mostrarla vuota.
    /// </summary>
    public static StatsFilter Parse(string? type, string? where)
    {
        var t = type?.Trim().ToUpperInvariant();
        var w = where?.Trim().ToUpperInvariant();
        return new StatsFilter(
            t is not null && Types.Contains(t) ? t : null,
            w is { Length: >= 2 and <= 24 } && w.All(c => c is (>= 'A' and <= 'Z') or (>= '0' and <= '9') or '_') ? w : null);
    }

    /// <summary>Il tipo di un nominativo, coi sinonimi raccolti; <c>null</c> se non è uno di <see cref="Types"/>.</summary>
    public static string? TypeOf(string callsign)
    {
        var coda = callsign.Trim().Split('_')[^1].ToUpperInvariant();
        return coda switch
        {
            "AFIS" => "TWR",
            "DEP" => "APP",
            _ => Types.Contains(coda) ? coda : null,
        };
    }

    /// <summary>La testa di un nominativo: lo scalo, o l'ACC di un settore d'area (<c>LIRR_NE_CTR</c> → <c>LIRR</c>).</summary>
    public static string PlaceOf(string callsign) => callsign.Trim().Split('_')[0].ToUpperInvariant();

    /// <param name="callsign">Il nominativo di <b>oggi</b> (rinomine già tradotte).</param>
    /// <param name="accAirports">Gli scali dell'ACC <see cref="Where"/>; vuoto se non è un ACC.</param>
    public bool Matches(string callsign, IReadOnlySet<string> accAirports)
    {
        if (Type is not null && TypeOf(callsign) != Type) return false;
        if (Where is null) return true;
        if (IsCallsign) return string.Equals(callsign.Trim(), Where, StringComparison.OrdinalIgnoreCase);

        var luogo = PlaceOf(callsign);
        return luogo == Where || accAirports.Contains(luogo);
    }
}
