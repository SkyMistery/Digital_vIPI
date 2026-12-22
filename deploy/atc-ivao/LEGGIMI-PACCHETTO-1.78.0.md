# Pacchetto 1.78.0 — solo i file cambiati

> **Timbro:** `1.78.0 · 59e7243` (22 dicembre 2026), nel **piè di pagina** (staff), nella riga `Versione` della
> **Diagnostica** e in `diagnostica/avvio-diagnostica.txt`.

> **Parte da 1.77.0** (`5135ae6`, online dal 4 novembre). È una **MINOR con una migrazione DISTRUTTIVA**
> (`TogliNoteDelloScalo`: toglie `AirportLvpMinima.Note` e `AirportRunwayRules.Note`). La applica il sito da solo al
> primo avvio. Nessun segreto nuovo, nessuna configurazione da toccare.
> **22 file**: 1 in **`en/`**, 6 in **`wwwroot/_content/Vipi.Ui/`** e 15 in **radice**.

> 🔴 **Questo è il secondo giro della 1.78.0** (dentro anche S137 e S138). Il primo, timbro `192fd83` e cartella
> `solo-19-file-1.78.0`, **non si carica**.

> 🔴 **NON SI TORNA INDIETRO con le rinomine.** Dopo il primo avvio le due colonne non ci sono più, e la 1.77.0 le
> cerca. Per tornare indietro serve la copia del database fatta prima.

> ⚠️ **Il caricamento si fa come sempre**: nome finto, poi rinomina — procedura in
> [`LEGGIMI-AGGIORNARE-VIA-FTP.md`](LEGGIMI-AGGIORNARE-VIA-FTP.md). Meglio non usare l'editor mentre si carica, ed
> **evitare hh:55–57**.

---

## Prima di caricare

1. **Le due domande al database di produzione.** Non devono dare **nessuna riga**:

```sql
SELECT a.Icao, m.Note FROM AirportLvpMinima m JOIN Airports a ON a.Id = m.AirportId
WHERE m.Note IS NOT NULL;

SELECT a.Icao, r.`Order` + 1 AS Regola, r.Name, r.Note FROM AirportRunwayRules r JOIN Airports a ON a.Id = r.AirportId
WHERE r.Note IS NOT NULL;
```

   🔴 Se esce una riga, **non caricate**: quel testo non è mai passato nei paragrafi del documento, e questa versione non
   ha più il codice che lo sposta. Si copia a mano nella sezione LVP o regole piste dello scalo, poi si carica.

2. **Una copia fresca del database** (Diagnostica → copia del database). È l'unica strada per tornare indietro.

## Che cos'è

- **S135 — via le colonne delle vecchie note.** Dalla 1.71.0 le note delle LVP e delle regole piste sono paragrafi dei
  documenti; le due colonne vuote e il codice rimasto se ne vanno. A schermo non cambia niente. Le pubblicazioni di
  prima del 21 ottobre mostrano ancora le loro note.
- **S136 — le statistiche ATC della divisione si filtrano** (`/services/stats/division`): per tipo di postazione, per
  postazione (`LIRF_TWR`), aeroporto (`LIRF`) o ACC coi suoi scali (`LIRR`). La classifica va per ore, turni o
  movimenti; ogni postazione dice chi è in testa; c'è la classifica del mese, coi posti guadagnati o persi.
- **S136 — «Le tue posizioni»** nella pagina personale (`/services/stats`): il proprio posto per tipo e per postazione.
  Si vede anche a classifica spenta, perché non dice niente degli altri.

- **S137 — la tabella SID/STAR si filtra**, nei documenti d'aeroporto e nei vSOP militari: ricerca per punto o nome e
  una tendina per FIX, Transition, Type, Cat. e WTC. Fra le piste c'è anche «Tutte». I comandi non si stampano.
- **S138 — la tabella SID/STAR si ordina** dalle intestazioni: un clic crescente, due decrescente, tre torna l'ordine
  del documento. Corretta una sezione STAR che si apriva vuota se la pista in uso non aveva procedure sue.

## I 22 file, e l'ordine

Le impronte `sha256` stanno in `IMPRONTE.txt`, dentro la cartella del pacchetto.

1. **`en/` (1)** — per primo: `en/Vipi.Ui.resources.dll`
2. **`wwwroot/_content/Vipi.Ui/` (6)**:

```
vipi-print.css   vipi-print.css.br   vipi-print.css.gz
vipi-theme.css   vipi-theme.css.br   vipi-theme.css.gz
```

3. **in radice (15)**, in quest'ordine, ogni `.pdb` col suo `.dll`:

```
Vipi.Host.staticwebassets.endpoints.json                       ← insieme ai file di wwwroot
Vipi.Domain.pdb                         Vipi.Domain.dll
Vipi.Application.pdb                    Vipi.Application.dll
Vipi.Infrastructure.MySqlMigrations.pdb Vipi.Infrastructure.MySqlMigrations.dll   ← la migrazione: NON dimenticarlo
Vipi.Infrastructure.pdb                 Vipi.Infrastructure.dll
Vipi.Hosting.pdb                        Vipi.Hosting.dll
Vipi.Ui.pdb                             Vipi.Ui.dll
Vipi.Host.pdb                           Vipi.Host.dll          ← per ultimo (timbro)
```

Poi `tmp/restart.txt` **e si apre il sito una volta**. ⚠️ **Non aprire il sito fra le rinomine e il `restart.txt`**: il
processo vecchio, ancora acceso, può caricare un file nuovo e dare una pagina d'errore per qualche secondo (è successo
con 1.54.2). ⚠️ I sette assiemi vanno **insieme**, e i file di `wwwroot` vanno **con** l'indice
`Vipi.Host.staticwebassets.endpoints.json`, o il sito chiede nomi che non esistono.

🔴 **Senza `Vipi.Infrastructure.MySqlMigrations.dll`** le colonne restano nel database e il modello non le conosce: la
Diagnostica dice `Schema` diverso da 0.

⚠️ **Restano fuori** `Vipi.AuroraBridge.Contracts`, `Vipi.AuroraProfiles` (sorgente invariato: cambia solo l'impronta
di compilazione), `deps.json`, `runtimeconfig.json`, `appsettings.json` e il resto di `wwwroot`: controllato per
impronta, confrontando con la 1.77.0 che gira, e col `git diff`.

## Il controllo dopo il riavvio

⚠️ **Da anonimo la Ricerca è chiusa** (login obbligatorio da 1.54.0): il controllo della Ricerca si fa **col login**.
`https://atc.it.ivao.aero/services/vsop/search`, scrivete **`LIRF`**: devono comparire **dei documenti** (vIPI Roma,
LIRF…), non solo la riga «N risultati». «0 risultati per LIRF» è un **guasto**, anche se la riga è cambiata.

- il timbro **`1.78.0 · 59e7243`** nel piè di pagina (staff);
- 🔴 in Diagnostica **`Schema` = `0`**: dice che la migrazione è passata;
- da fuori l'indirizzo del foglio di stile dev'essere `vipi-theme.css?v=b99017c4` (se la pagina appare senza stile, è
  il CSS vecchio in cache o non caricato con l'indice);
- in uno scalo con le LVP scritte, il testo della nota è ancora nella sezione LVP;
- `/services/stats/division`: scrivete `LIRF` nel campo e premete «Filtra», la classifica cambia;
- in una vIPI d'aeroporto con le SID (LIRF): «Tutte», poi un clic su «FIX» nell'intestazione, la tabella si riordina.

## Dopo il carico

- Guardare quanto ci mette ad aprirsi `/services/stats/division` sui dati veri: ora fa più letture di prima.
- Aprire una pubblicazione di prima del 21 ottobre che abbia le note: non è stata provata.
- Restano dalle versioni di prima: la scheda dell'API con una chiave vera (1.74), scrivere il testo comune delle torri
  radar e rileggerne la traduzione (1.72–1.73); le due frasi di Milano dei trasferimenti da riscrivere (1.71); la
  sezione «Radar di torre» nasce nascosta: si mostra scalo per scalo (1.68); gli elenchi di Torino–Genova ({WN0} e
  {WS0}), Padova e Bologna, ripubblicare le vIPI ACC. LIRE/LIBG aspettano il SOD.
