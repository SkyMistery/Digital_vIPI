# Pacchetto 1.79.0 — solo i file cambiati

> **Timbro:** `1.79.0 · c3853f9` (22 dicembre 2026), nel **piè di pagina** (staff), nella riga `Versione` della
> **Diagnostica** e in `diagnostica/avvio-diagnostica.txt`.

> **Parte da 1.78.0** (`59e7243`, online dal 22 dicembre). È una **MINOR senza migrazioni**, e si consegna da sola via
> FTP. Nessun segreto nuovo, nessuna configurazione da toccare, nessuna domanda da fare al database.
> **11 file**: 1 in **`en/`**, 3 in **`wwwroot/_content/Vipi.Ui/`** e 7 in **radice**.

> ⚠️ **Il caricamento si fa come sempre**: nome finto, poi rinomina — procedura in
> [`LEGGIMI-AGGIORNARE-VIA-FTP.md`](LEGGIMI-AGGIORNARE-VIA-FTP.md). Meglio non usare l'editor mentre si carica, ed
> **evitare hh:55–57**.

---

## Che cos'è

- **S139 — le SID della vista rapida si filtrano e si ordinano**, come nel documento: nella vista live (torre e area) e
  nel pannello aperto dalla ricerca. Una tendina per FIX, Transition, Type, Cat. e WTC, accanto alla ricerca e alle piste
  che c'erano già; l'ordine si sceglie dalle intestazioni. Filtri e ordine restano quando arrivano dati nuovi. Dal
  telefono le tendine stanno dietro il tasto «Filtri», e «Transition» è abbreviata in «Tran.».
- **S140 — via due avvisi falsi in Diagnostica.** «Trasferimento senza ripiego» non scatta più quando a coprire il punto
  è un settore di un altro ACC: chiuso Brindisi il traffico va su UNICOM, non a Roma. Dentro lo stesso ACC l'avviso resta.

## Gli 11 file, e l'ordine

Le impronte `sha256` stanno in `IMPRONTE.txt`, dentro la cartella del pacchetto.

1. **`en/` (1)** — per primo: `en/Vipi.Ui.resources.dll`
2. **`wwwroot/_content/Vipi.Ui/` (3)**:

```
vipi-theme.css   vipi-theme.css.br   vipi-theme.css.gz
```

3. **in radice (7)**, in quest'ordine, ogni `.pdb` col suo `.dll`:

```
Vipi.Host.staticwebassets.endpoints.json                       ← insieme ai file di wwwroot
Vipi.Application.pdb       Vipi.Application.dll
Vipi.Ui.pdb                Vipi.Ui.dll
Vipi.Host.pdb              Vipi.Host.dll          ← per ultimo (timbro)
```

Poi `tmp/restart.txt` **e si apre il sito una volta**. ⚠️ **Non aprire il sito fra le rinomine e il `restart.txt`**: il
processo vecchio, ancora acceso, può caricare un file nuovo e dare una pagina d'errore per qualche secondo (è successo
con 1.54.2).

⚠️ **Restano fuori** `Vipi.Domain`, `Vipi.Infrastructure`, `Vipi.Infrastructure.MySqlMigrations`, `Vipi.Hosting`,
`Vipi.AuroraBridge.Contracts`, `Vipi.AuroraProfiles` (sorgente invariato: cambia solo l'impronta di compilazione),
`deps.json`, `runtimeconfig.json`, `appsettings.json` e il resto di `wwwroot`: controllato per impronta, confrontando con
la 1.78.0 che gira, e col `git diff`.

**Per tornare indietro** alla 1.78.0 bastano le rinomine: nessuna migrazione.

## Il controllo dopo il riavvio

⚠️ **Da anonimo la Ricerca è chiusa** (login obbligatorio da 1.54.0): il controllo della Ricerca si fa **col login**.
`https://atc.it.ivao.aero/services/vsop/search`, scrivete **`LIRF`**: devono comparire **dei documenti** (vIPI Roma,
LIRF…), non solo la riga «N risultati». «0 risultati per LIRF» è un **guasto**, anche se la riga è cambiata.

- il timbro **`1.79.0 · c3853f9`** nel piè di pagina (staff);
- in Diagnostica **`Schema` = `0`** (nessuna migrazione: deve restare zero);
- in Diagnostica nessuna riga «Trasferimento senza ripiego», e `https://atc.it.ivao.aero/vsop/health` torna **Healthy**
  (con la 1.78.0 è `Degraded` per le due righe di LIBB e LIRR). Se resta `Degraded`, guardate le righe «grave»;
- nella vista live, sopra le SID di uno scalo, ci sono le tendine;
- se la pagina appare senza stile, è il CSS vecchio in cache o non caricato con l'indice: da fuori l'indirizzo
  dev'essere `vipi-theme.css?v=51dd16ae`.

## Dopo il carico

- Una pubblicazione di prima del 21 ottobre con le note (1.78): non è ancora stata guardata.
- Restano dalle versioni di prima: la scheda dell'API con una chiave vera (1.74), scrivere il testo comune delle torri
  radar e rileggerne la traduzione (1.72–1.73); le due frasi di Milano dei trasferimenti da riscrivere (1.71); la
  sezione «Radar di torre» nasce nascosta: si mostra scalo per scalo (1.68); gli elenchi di Torino–Genova ({WN0} e
  {WS0}), Padova e Bologna, ripubblicare le vIPI ACC. LIRE/LIBG aspettano il SOD.
