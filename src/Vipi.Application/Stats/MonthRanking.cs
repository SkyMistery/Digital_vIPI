using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Vipi.Application.Abstractions;

namespace Vipi.Application.Stats;

/// <summary>Una riga della classifica del mese.</summary>
/// <param name="Position">Il posto in questo mese, da 1.</param>
/// <param name="Previous">Il posto nel mese prima; <c>null</c> = non c'era.</param>
public sealed record MonthRankingRow(int Position, int? Previous, ControllerRanking Ranking)
{
    /// <summary>Posti guadagnati (positivo) o persi; <c>null</c> se il mese prima non c'era.</summary>
    public int? Gained => Previous - Position;
}

/// <summary>
/// La classifica di un mese di calendario (UTC), col posto di ognuno nel mese prima.
///
/// <para>⚠️ Il confronto è fra <b>posti</b>, non fra ore: a metà mese le ore sarebbero sempre «in calo» contro un mese
/// intero, mentre il posto si confronta anche a mese aperto.</para>
/// </summary>
public static class MonthRanking
{
    /// <summary>
    /// Il mese chiesto dall'indirizzo (<c>2026-11</c>). Illeggibile, futuro o troppo vecchio per essere vero vale il
    /// mese corrente: l'indirizzo lo scrive chiunque.
    /// </summary>
    public static DateTimeOffset Parse(string? month, DateTimeOffset now)
    {
        var corrente = FirstDay(now);
        return DateTimeOffset.TryParseExact(month, "yyyy-MM", CultureInfo.InvariantCulture,
                   DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out var m)
               && m <= corrente && m.Year >= 2000
            ? m
            : corrente;
    }

    public static DateTimeOffset FirstDay(DateTimeOffset t) => new(t.UtcDateTime.Year, t.UtcDateTime.Month, 1, 0, 0, 0, TimeSpan.Zero);

    /// <summary>L'ultimo istante del mese: le letture comprendono tutti e due gli estremi.</summary>
    public static DateTimeOffset LastInstant(DateTimeOffset firstDay) => firstDay.AddMonths(1).AddTicks(-1);

    /// <param name="month">La classifica del mese, già in ordine e intera.</param>
    /// <param name="previous">Quella del mese prima, con lo stesso filtro e lo stesso ordine.</param>
    public static IReadOnlyList<MonthRankingRow> Build(
        IReadOnlyList<ControllerRanking> month, IReadOnlyList<ControllerRanking> previous)
    {
        var prima = previous.Select((r, i) => (r.UserId, Posto: i + 1)).ToDictionary(x => x.UserId, x => x.Posto);
        return month
            .Select((r, i) => new MonthRankingRow(i + 1, prima.TryGetValue(r.UserId, out var p) ? p : null, r))
            .ToList();
    }
}
