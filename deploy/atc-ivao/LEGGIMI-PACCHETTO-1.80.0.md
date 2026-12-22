# Pacchetto 1.80.0 — solo i file cambiati

> **Timbro:** `1.80.0 · 5925321` (22 dicembre 2026), nel **piè di pagina** (staff), nella riga `Versione` della
> **Diagnostica** e in `diagnostica/avvio-diagnostica.txt`.

> **Parte da 1.79.0** (`c3853f9`, online dal 22 dicembre). È una **MINOR senza migrazioni**, e si consegna da sola via
> FTP. Nessun segreto nuovo, nessuna configurazione da toccare, nessuna domanda da fare al database.
> **14 file**: 9 in **`wwwroot/_content/Vipi.Ui/`** e 5 in **radice**. Stavolta niente in `en/`.

> ⚠️ **Il caricamento si fa come sempre**: nome finto, poi rinomina — procedura in
> [`LEGGIMI-AGGIORNARE-VIA-FTP.md`](LEGGIMI-AGGIORNARE-VIA-FTP.md). Meglio non usare l'editor mentre si carica, ed
> **evitare hh:55–57**.

---

## Che cos'è

- **S141 — la freccia del vAWOS.** Ogni clic la ruota: verde se è la direzione della pista in uso, gialla se è l'altra,
  grigia se su quella striscia non c'è una pista in uso. Prima servivano tre clic per fare il giro.
- **S142 — le sezioni delle statistiche ATC si chiudono** e si riaprono dal titolo, nella pagina personale, in quella
  della divisione e nel dettaglio del turno. Nascono aperte e il browser ricorda la scelta. Nella pagina della divisione
  la ricerca per VID e i tasti del mese stanno ora sotto il titolo, dentro la sezione.
- **S142 — i riquadri che ricordano se sono aperti o chiusi**, in tutto il sito, non perdono più la scelta cambiando
  pagina (script comune `vipi-ui.js`).
- **S143** — da telefono le etichette accanto ai titoli delle statistiche vanno a capo.

## I 14 file, e l'ordine

Le impronte `sha256` stanno in `IMPRONTE.txt`, dentro la cartella del pacchetto.

1. **`wwwroot/_content/Vipi.Ui/` (9)**:

```
vipi-awos.js     vipi-awos.js.br     vipi-awos.js.gz
vipi-theme.css   vipi-theme.css.br   vipi-theme.css.gz
vipi-ui.js       vipi-ui.js.br       vipi-ui.js.gz
```

2. **in radice (5)**, in quest'ordine, ogni `.pdb` col suo `.dll`:

```
Vipi.Host.staticwebassets.endpoints.json                       ← insieme ai file di wwwroot
Vipi.Ui.pdb                Vipi.Ui.dll
Vipi.Host.pdb              Vipi.Host.dll          ← per ultimo (timbro)
```

Poi `tmp/restart.txt` **e si apre il sito una volta**. ⚠️ **Non aprire il sito fra le rinomine e il `restart.txt`**: il
processo vecchio, ancora acceso, può caricare un file nuovo e dare una pagina d'errore per qualche secondo (è successo
con 1.54.2). ⚠️ I file di `wwwroot` vanno **con** l'indice `Vipi.Host.staticwebassets.endpoints.json`, o il sito chiede
nomi che non esistono.

⚠️ **Restano fuori** `en/Vipi.Ui.resources.dll` (nessuna frase cambiata), `Vipi.Domain`, `Vipi.Application`,
`Vipi.Infrastructure`, `Vipi.Infrastructure.MySqlMigrations`, `Vipi.Hosting`, `Vipi.AuroraBridge.Contracts`,
`Vipi.AuroraProfiles` (sorgente invariato: cambia solo l'impronta di compilazione), `deps.json`, `runtimeconfig.json`,
`appsettings.json` e il resto di `wwwroot`: controllato per impronta, confrontando con la 1.79.0 che gira, e col
`git diff`.

**Per tornare indietro** alla 1.79.0 bastano le rinomine: nessuna migrazione.

## Il controllo dopo il riavvio

⚠️ **Da anonimo la Ricerca è chiusa** (login obbligatorio da 1.54.0): il controllo della Ricerca si fa **col login**.
`https://atc.it.ivao.aero/services/vsop/search`, scrivete **`LIRF`**: devono comparire **dei documenti** (vIPI Roma,
LIRF…), non solo la riga «N risultati». «0 risultati per LIRF» è un **guasto**, anche se la riga è cambiata.

- il timbro **`1.80.0 · 5925321`** nel piè di pagina (staff);
- in Diagnostica **`Schema` = `0`** (nessuna migrazione: deve restare zero), e
  `https://atc.it.ivao.aero/vsop/health` ancora **Healthy**;
- in `/services/stats/division` un clic su un titolo chiude la sezione, e cambiando periodo resta chiusa;
- nel vAWOS di uno scalo un clic sulla freccia la gira e la fa gialla, un altro la riporta verde;
- se la pagina appare senza stile, è il CSS vecchio in cache o non caricato con l'indice: da fuori gli indirizzi devono
  essere `vipi-theme.css?v=fa5f77cc` e `vipi-ui.js?v=2102aeb6`.

## Dopo il carico

- Una pubblicazione di prima del 21 ottobre con le note (1.78): non è ancora stata guardata.
- Restano dalle versioni di prima: la scheda dell'API con una chiave vera (1.74), scrivere il testo comune delle torri
  radar e rileggerne la traduzione (1.72–1.73); le due frasi di Milano dei trasferimenti da riscrivere (1.71); la
  sezione «Radar di torre» nasce nascosta: si mostra scalo per scalo (1.68); gli elenchi di Torino–Genova ({WN0} e
  {WS0}) e Bologna, ripubblicare le vIPI ACC. LIRE/LIBG aspettano il SOD.
