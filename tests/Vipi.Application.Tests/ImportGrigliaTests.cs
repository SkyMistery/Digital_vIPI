using System.Runtime.InteropServices;
using System.Linq;
using Vipi.Application.Import;
using Xunit;

namespace Vipi.Application.Tests;

/// <summary>
/// Il primo stadio dell'import: da un testo o da un file a una <b>griglia di celle</b>, e nient'altro.
///
/// <para>E' una funzione pura perche' e' un <b>giudizio</b> — «questa e' una tabella separata da punto e
/// virgola», «questa riga di trattini e' impaginazione» — e un giudizio va potuto provare e smentire senza un
/// database e senza un browser.</para>
/// </summary>
public class ImportGrigliaTests
{
    // ---- riconoscimento della forma -------------------------------------------------------------------

    [Fact]
    public void Le_tabulazioni_vincono_su_tutto()
    {
        var g = Griglia.Leggi("A\tB\tC\n1\t2\t3");

        Assert.Equal(FormaGriglia.Tabulazioni, g.Forma);
        Assert.Equal(new[] { "A", "B", "C" }, g.Riga(0));
        Assert.Equal(3, g.Colonne);
    }

    [Fact]
    public void Il_punto_e_virgola_fa_un_csv()
    {
        var g = Griglia.Leggi("Nome;Numeri;Usato da\nAlfa;1-4;Squadrone 1");

        Assert.Equal(FormaGriglia.Csv, g.Forma);
        Assert.Equal(new[] { "Alfa", "1-4", "Squadrone 1" }, g.Riga(1));
    }

    [Fact]
    public void Le_virgolette_tengono_dentro_separatore_e_a_capo()
    {
        var g = Griglia.LeggiCsvEsplicito("a;\"uno; due\";c\nd;\"riga\nspezzata\";f", ';');

        Assert.Equal(new[] { "a", "uno; due", "c" }, g.Riga(0));
        Assert.Equal(new[] { "d", "riga\nspezzata", "f" }, g.Riga(1));
    }

    [Fact]
    public void Il_doppio_apice_dentro_le_virgolette_e_un_apice()
    {
        var g = Griglia.LeggiCsvEsplicito("\"detto \"\"cosi\"\"\";b", ';');

        Assert.Equal("detto \"cosi\"", g.Riga(0)[0]);
    }

    /// <summary>
    /// ⚠️ La virgola e' l'ultimo separatore che si prova: una riga sola con due virgole non fa un CSV, o
    /// «MNL TAC, 99Y, 115.25» diventerebbe tre colonne dentro una cella sola.
    /// </summary>
    [Fact]
    public void Una_virgola_sparsa_non_fa_un_csv()
    {
        var g = Griglia.Leggi("LIBA Amendola MNL TAC - 99Y, 115.25\nLIBR Brindisi BRD TAC - 79X 113.20");

        Assert.Equal(FormaGriglia.RigaIntera, g.Forma);
        Assert.Single(g.Riga(0));
    }

    [Fact]
    public void La_virgola_regolare_invece_fa_un_csv()
    {
        var g = Griglia.Leggi("a,b,c\nd,e,f\ng,h,i");

        Assert.Equal(FormaGriglia.Csv, g.Forma);
        Assert.Equal(3, g.Righe.Count);
        Assert.Equal(new[] { "d", "e", "f" }, g.Riga(1));
    }

    // ---- markdown --------------------------------------------------------------------------------------

    [Fact]
    public void La_riga_dei_trattini_e_impaginazione_non_dato()
    {
        var g = Griglia.Leggi("| Nome | Numeri |\n|------|:------:|\n| Alfa | 1-4 |");

        Assert.Equal(FormaGriglia.Markdown, g.Forma);
        Assert.Equal(2, g.Righe.Count);
        Assert.Equal(new[] { "Nome", "Numeri" }, g.Riga(0));
        Assert.Equal(new[] { "Alfa", "1-4" }, g.Riga(1));
    }

    // ---- html ------------------------------------------------------------------------------------------

    [Fact]
    public void Dalla_clipboard_di_excel_le_celle_sono_celle()
    {
        var g = Griglia.Leggi(
            "<html><body><table><tr><th>AIRPORT</th><th>NAVAIDS</th></tr>" +
            "<tr><td>LIBA Amendola</td><td>MNL TAC &ndash; 99Y</td></tr></table></body></html>");

        Assert.Equal(FormaGriglia.Html, g.Forma);
        Assert.Equal(new[] { "AIRPORT", "NAVAIDS" }, g.Riga(0));
        Assert.Equal(new[] { "LIBA Amendola", "MNL TAC - 99Y" }, g.Riga(1));
    }

    /// <summary>⚠️ Una cella su due colonne diventa la cella piu' una vuota: senza, le celle successive
    /// scalerebbero a sinistra e il dato sembrerebbe sbagliato invece che unito.</summary>
    [Fact]
    public void Il_colspan_si_espande_in_celle_vuote()
    {
        var g = Griglia.Leggi("<table><tr><td colspan=\"2\">unita</td><td>c</td></tr></table>");

        Assert.Equal(new[] { "unita", "", "c" }, g.Riga(0));
    }

    /// <summary>
    /// ⚠️ <b>E lo stesso vale in verticale.</b> Fino al 7 settembre 2026 il commento del file prometteva la
    /// cella vuota per il <c>rowspan</c> e non c'era nessun ramo che la inserisse: la riga di continuazione
    /// aveva un <c>td</c> in meno, e da lì in giù ogni colonna scalava a sinistra. Non un buco — una tabella
    /// plausibile e sbagliata, che è precisamente il difetto per cui il <c>colspan</c> si espande.
    ///
    /// <para>Le tabelle aeronautiche uniscono in verticale di continuo, e le rende così anche questo sito:
    /// bastava copiare una pagina della vIPI e reincollarla nell'import (revisione del 6 settembre, R-020).</para>
    /// </summary>
    [Fact]
    public void Il_rowspan_lascia_la_cella_vuota_nella_riga_sotto()
    {
        var g = Griglia.Leggi(
            "<table>" +
            "<tr><td rowspan=\"2\">LIRF</td><td>16R</td><td>ILS</td></tr>" +
            "<tr><td>16L</td><td>RNP</td></tr>" +
            "<tr><td>LIRA</td><td>16</td><td>VOR</td></tr>" +
            "</table>");

        Assert.Equal(new[] { "LIRF", "16R", "ILS" }, g.Riga(0));
        // La riga di mezzo ha DUE celle scritte e tre colonne: la prima è quella coperta dall'unione.
        Assert.Equal(new[] { "", "16L", "RNP" }, g.Riga(1));
        Assert.Equal(new[] { "LIRA", "16", "VOR" }, g.Riga(2));
    }

    /// <summary>Una cella unita per tre righe copre le due sotto, non solo la prima.</summary>
    [Fact]
    public void Un_rowspan_di_tre_copre_le_due_righe_sotto()
    {
        var g = Griglia.Leggi(
            "<table>" +
            "<tr><td rowspan=\"3\">LIRR</td><td>a</td></tr>" +
            "<tr><td>b</td></tr><tr><td>c</td></tr><tr><td>LIMM</td><td>d</td></tr>" +
            "</table>");

        Assert.Equal(new[] { "LIRR", "a" }, g.Riga(0));
        Assert.Equal(new[] { "", "b" }, g.Riga(1));
        Assert.Equal(new[] { "", "c" }, g.Riga(2));
        Assert.Equal(new[] { "LIMM", "d" }, g.Riga(3));
    }

    /// <summary>⚠️ L'unione sull'ULTIMA colonna: sotto non c'è nessuna cella scritta a farle da innesco, e
    /// la vuota va messa lo stesso o la riga esce più corta.</summary>
    [Fact]
    public void Un_rowspan_in_coda_riga_lascia_la_vuota_lo_stesso()
    {
        var g = Griglia.Leggi(
            "<table>" +
            "<tr><td>a</td><td rowspan=\"2\">nota</td></tr><tr><td>b</td></tr>" +
            "</table>");

        Assert.Equal(new[] { "a", "nota" }, g.Riga(0));
        Assert.Equal(new[] { "b", "" }, g.Riga(1));
    }

    /// <summary>Le due unioni insieme: due colonne e due righe dalla stessa cella.</summary>
    [Fact]
    public void Colspan_e_rowspan_insieme_coprono_il_rettangolo()
    {
        var g = Griglia.Leggi(
            "<table>" +
            "<tr><td colspan=\"2\" rowspan=\"2\">blocco</td><td>x</td></tr>" +
            "<tr><td>y</td></tr>" +
            "</table>");

        Assert.Equal(new[] { "blocco", "", "x" }, g.Riga(0));
        Assert.Equal(new[] { "", "", "y" }, g.Riga(1));
    }

    [Fact]
    public void Le_entita_e_le_interruzioni_si_sciolgono()
    {
        var g = Griglia.Leggi("<table><tr><td>a&amp;b<br>c</td><td>308&#176;</td></tr></table>");

        Assert.Equal(new[] { "a&b c", "308°" }, g.Riga(0));
    }

    /// <summary>
    /// 🔴 T-023 (revisione del 13 settembre 2026): l'HTML permette di omettere <c>&lt;/tr&gt;</c> e
    /// <c>&lt;/td&gt;</c>, e la lettura con regex pigre scorreva fino in fondo al testo per ogni <c>&lt;tr</c>:
    /// costo quadratico, pochi MB bloccavano il circuito. La lettura ora è lineare, e le righe senza chiusura si
    /// leggono come le leggerebbe un browser.
    ///
    /// <para>⚠️ Si misura la CPU di QUESTO filo, non l'orologio (S144, 23 dicembre 2026). Il limite di 5 s su un
    /// <c>Task.Run</c> contava anche l'attesa: col pool dei thread pieno o la CPU contesa la suite intera lo faceva cadere
    /// con la lettura giusta (60 ms da sola). Il confronto è fra due lavori della stessa taglia, sedici tabelle corte e
    /// una lunga sedici volte tanto: lineare ≈ 1, quadratico ≈ 16.</para>
    /// </summary>
    [Fact]
    public void Righe_e_celle_senza_chiusura_si_leggono_in_tempo_lineare()
    {
        var g = TabellaHtml.Leggi(SenzaChiusure(4_000));
        Assert.Equal(4_000, g.Righe.Count);
        Assert.Equal(new[] { "LIRF", "16L" }, g.Riga(0));
        Assert.Equal(new[] { "LIRF", "16L" }, g.Riga(3_999));

        var costo = CostoDellaLunga(TabellaHtml.Leggi);
        Assert.True(costo < 4, $"la tabella lunga costa {costo:F1} volte le sedici corte: la lettura non è più lineare");
    }

    private static string SenzaChiusure(int righe)
    {
        var html = new System.Text.StringBuilder("<table>");
        for (var i = 0; i < righe; i++) html.Append("<tr><td>LIRF<td>16L");
        return html.Append("</table>").ToString();
    }

    /// <summary>
    /// Quante volte costa una tabella da 4 000 righe rispetto a sedici da 250. Il minimo di tre giri: una raccolta della
    /// memoria o una compilazione possono cadere dentro un giro, non abbassarne il costo.
    /// </summary>
    internal static double CostoDellaLunga(Func<string, Griglia> leggi)
    {
        string corta = SenzaChiusure(250), lunga = SenzaChiusure(4_000);
        double corte = double.MaxValue, una = double.MaxValue;
        for (var giro = 0; giro < 3; giro++)
        {
            corte = Math.Min(corte, CpuDelFilo.Di(() => { for (var k = 0; k < 16; k++) leggi(corta); }));
            una = Math.Min(una, CpuDelFilo.Di(() => leggi(lunga)));
        }
        return una / corte;
    }

    /// <summary>
    /// Il lavoro fatto dal filo corrente, in un'unità qualunque (cicli su Windows, nanosecondi altrove): serve solo per
    /// i confronti. .NET non lo offre per filo, quindi si chiede al sistema.
    /// </summary>
    private static class CpuDelFilo
    {
        public static double Di(Action lavoro)
        {
            var prima = Adesso();
            lavoro();
            return Adesso() - prima;
        }

        private static double Adesso()
        {
            if (OperatingSystem.IsWindows())
                return QueryThreadCycleTime(GetCurrentThread(), out var cicli) ? cicli : throw new InvalidOperationException("QueryThreadCycleTime");
            // CLOCK_THREAD_CPUTIME_ID: 3 su Linux, 16 su macOS.
            return clock_gettime(OperatingSystem.IsMacOS() ? 16 : 3, out var t) == 0
                ? t.Secondi * 1e9 + t.Nano : throw new InvalidOperationException("clock_gettime");
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct Tempo { public nint Secondi; public nint Nano; }

        [DllImport("kernel32")] private static extern nint GetCurrentThread();
        [DllImport("kernel32")] private static extern bool QueryThreadCycleTime(nint filo, out ulong cicli);
        [DllImport("libc")] private static extern int clock_gettime(int orologio, out Tempo t);
    }

    [Fact]
    public void Thead_e_tbody_non_si_scambiano_per_celle_o_righe()
    {
        var g = Griglia.Leggi("<table><thead><tr><th>ICAO</th></tr></thead><tbody><tr><td>LIRF</td></tr></tbody></table>");

        Assert.Equal(new[] { "ICAO" }, g.Riga(0));
        Assert.Equal(new[] { "LIRF" }, g.Riga(1));
    }

    [Fact]
    public void Senza_tabella_l_html_non_da_niente()
    {
        Assert.False(TabellaHtml.Leggi("<p>nessuna tabella</p>").Piena);
    }

    // ---- larghezza fissa -------------------------------------------------------------------------------

    [Fact]
    public void I_tagli_suggeriti_stanno_dove_tutte_le_righe_hanno_spazio()
    {
        const string testo = "LIBA  Amendola\nLIBR  Brindisi";

        Assert.Equal(new[] { 6 }, TestoTabellare.TagliSuggeriti(testo));
    }

    [Fact]
    public void I_tagli_a_mano_producono_le_colonne()
    {
        var g = Griglia.LeggiLarghezzaFissa("LIBA  Amendola\nLIBR  Brindisi", new[] { 6 });

        Assert.Equal(FormaGriglia.LarghezzaFissa, g.Forma);
        Assert.Equal(new[] { "LIBA", "Amendola" }, g.Riga(0));
        Assert.Equal(new[] { "LIBR", "Brindisi" }, g.Riga(1));
    }

    /// <summary>Una riga piu' corta del taglio da' una cella vuota: e' quel che si vede trascinando la
    /// maniglia, non un errore da rifiutare.</summary>
    [Fact]
    public void Un_taglio_oltre_la_riga_da_una_cella_vuota()
    {
        var g = Griglia.LeggiLarghezzaFissa("ab", new[] { 10 });

        Assert.Equal(new[] { "ab", "" }, g.Riga(0));
    }

    // ---- pulizie ---------------------------------------------------------------------------------------

    /// <summary>Nelle cinque righe d'esempio degli «Aeroporti alternati» convivono il trattino lungo e
    /// quello normale, e una riga ha un doppio spazio.</summary>
    [Fact]
    public void I_trattini_lunghi_e_gli_spazi_ripetuti_si_appianano()
    {
        Assert.Equal("MNL TAC - 99Y 115.25",
            TestoTabellare.NormalizzaSegni("MNL TAC – 99Y  115.25"));
        Assert.Equal("a b", TestoTabellare.NormalizzaSegni("a\u00A0b"));
    }

    /// <summary>⚠️ Le righe restano irregolari: pareggiarle qui nasconderebbe che la lettura ha perso un
    /// pezzo. Le pareggia la specifica che sa quante colonne vuole.</summary>
    [Fact]
    public void Le_righe_restano_irregolari()
    {
        var g = Griglia.Leggi("a\tb\tc\nd\te");

        Assert.Equal(3, g.Riga(0).Count);
        Assert.Equal(2, g.Riga(1).Count);
    }

    [Fact]
    public void Un_testo_vuoto_non_e_un_errore()
    {
        Assert.False(Griglia.Leggi(null).Piena);
        Assert.False(Griglia.Leggi("   \n  ").Piena);
        Assert.Equal(FormaGriglia.Vuota, Griglia.Leggi("").Forma);
    }

    [Fact]
    public void Senza_la_prima_riga_restano_i_dati()
    {
        var g = Griglia.Leggi("H1\tH2\na\tb").SenzaPrima();

        Assert.Single(g.Righe);
        Assert.Equal(new[] { "a", "b" }, g.Riga(0));
    }

    // ---- il giro si chiude -----------------------------------------------------------------------------

    /// <summary>
    /// ⚠️ L'esportazione e' il verso opposto dell'import, e deve chiudere il giro: quel che esce da
    /// <c>Csv.Scrivi</c> si rilegge con <c>Griglia.Leggi</c> senza che nessuno scelga niente. Il punto e
    /// virgola non e' una preferenza: e' il primo separatore che la lettura prova, ed e' quello che apre
    /// bene in un foglio di calcolo italiano.
    /// </summary>
    [Fact]
    public void Quel_che_si_esporta_si_rilegge()
    {
        var csv = Vipi.Application.Import.Csv.Scrivi(
            new[] { "Nome", "Note" },
            new[]
            {
                new[] { "Alfa", "uno; due" },
                new[] { "Beta", "con \"virgolette\"" },
                new[] { "Gamma", "riga\nspezzata" },
            });

        var g = Griglia.Leggi(csv);

        Assert.Equal(FormaGriglia.Csv, g.Forma);
        Assert.Equal(new[] { "Nome", "Note" }, g.Riga(0));
        Assert.Equal(new[] { "Alfa", "uno; due" }, g.Riga(1));
        Assert.Equal(new[] { "Beta", "con \"virgolette\"" }, g.Riga(2));
        Assert.Equal(new[] { "Gamma", "riga\nspezzata" }, g.Riga(3));
    }

    /// <summary>Il segno d'ordine dei byte in testa non deve diventare parte della prima cella: senza la
    /// pulizia, l'intestazione «Nome» si chiamerebbe «﻿Nome» e non combacerebbe con niente.</summary>
    [Fact]
    public void Il_segno_d_ordine_dei_byte_non_entra_nella_prima_cella()
    {
        var csv = Vipi.Application.Import.Csv.Scrivi(new[] { "Nome", "Note" }, new[] { new[] { "a", "b" } });

        Assert.Equal("Nome", Griglia.Leggi(csv).Riga(0)[0]);
    }

    [Fact]
    public void Il_nome_del_file_non_fa_arrabbiare_nessun_sistema()
    {
        Assert.Equal("Aeroporti-alternati-LIBA.csv",
            Vipi.Application.Import.Csv.NomeFile("Aeroporti alternati / LIBA"));
    }

    // ---- una colonna sola, piegata ---------------------------------------------------------------------

    /// <summary>
    /// ⚠️ Il caso peggiore del copia-incolla da PDF: l'estrattore non emette righe, emette UNA CELLA PER
    /// RIGA. Nel testo non c'e' piu' nessuna struttura da riconoscere: l'unica cosa che la rimette e' una
    /// persona che dice quante colonne erano.
    /// </summary>
    [Fact]
    public void Una_colonna_sola_si_piega_riga_per_riga()
    {
        var g = Griglia.Leggi("NOME\nNUMERI\nUSATO DA\nAlfa\n1-4\nSquadrone 1");

        var piegata = g.Piega(3, perColonne: false);

        Assert.Equal(new[] { "NOME", "NUMERI", "USATO DA" }, piegata.Riga(0));
        Assert.Equal(new[] { "Alfa", "1-4", "Squadrone 1" }, piegata.Riga(1));
    }

    /// <summary>Certi estrattori sputano fuori una colonna alla volta, dall'alto in basso: allora si legge
    /// nell'altro verso.</summary>
    [Fact]
    public void Una_colonna_sola_si_piega_anche_per_colonne()
    {
        var g = Griglia.Leggi("NOME\nAlfa\nNUMERI\n1-4\nUSATO DA\nSquadrone 1");

        var piegata = g.Piega(3, perColonne: true);

        Assert.Equal(new[] { "NOME", "NUMERI", "USATO DA" }, piegata.Riga(0));
        Assert.Equal(new[] { "Alfa", "1-4", "Squadrone 1" }, piegata.Riga(1));
    }

    /// <summary>⚠️ L'ultima riga corta RESTA corta: pareggiarla nasconderebbe che i conti non tornano, ed e'
    /// proprio il segno che il numero di colonne scelto e' sbagliato.</summary>
    [Fact]
    public void L_ultima_riga_corta_resta_corta()
    {
        var piegata = Griglia.Leggi("a\nb\nc\nd\ne").Piega(3, perColonne: false);

        Assert.Equal(2, piegata.Righe.Count);
        Assert.Equal(new[] { "a", "b", "c" }, piegata.Riga(0));
        Assert.Equal(new[] { "d", "e" }, piegata.Riga(1));
    }

    [Fact]
    public void Piegare_in_meno_di_due_colonne_non_fa_niente()
    {
        var g = Griglia.Leggi("a\nb\nc");

        Assert.Same(g.Righe, g.Piega(1, perColonne: false).Righe);
        Assert.Same(g.Righe, g.Piega(0, perColonne: true).Righe);
    }
}
