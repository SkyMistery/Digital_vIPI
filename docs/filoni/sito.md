# Filone sito vIPI — stato

> Scrive **solo** la chat Sito (`/sito`: cartella `vipi-sito`, ramo `sito/lavori`; fino al 25 settembre la cartella
> era `vIPI-sito`). Regole: [`come-si-lavora-in-parallelo.md`](come-si-lavora-in-parallelo.md). Numerazione del
> filone: **S1, S2…** (le voci §A in `docs/lavori-aperti.md` le scrive il Master alla consegna).

## Dove siamo — 22 dicembre 2026

> **Al 22 dicembre**: 🟢 **S135** su `sito/lavori`: via le colonne delle note di LVP e regole piste e il codice rimasto
> delle note (migrazione **distruttiva** `TogliNoteDelloScalo`). Carta `docs/feature/2026-10-21-via-le-note.md` §5.

> **Al 4 novembre**: S133 è **online in 1.76.0** dal 28 ottobre (§A170). **S134** è **online in 1.77.0** (§A171):
> nella pagina «Sezioni da scrivere», sopra le facoltative, l'elenco dei documenti con sezioni vuote
> (si apre e dice quali, il nome apre l'editor). Niente migrazione.

> **Al 28 ottobre**: 🟢 **S133** pronto da fondere su `sito/lavori` @ `527fbba9` — lo **stato dei documenti** rifatto:
> il confronto con la copia pubblicata guarda il testo, una scheda per documento (editor e pagina Documenti), la
> pagina Documenti come cruscotto (chip e quattro colonne), le sezioni facoltative decise da un admin. **Due
> migrazioni additive** (`AggiungiConfrontiDocumenti`, `AggiungiSezioniFacoltative`). Carta
> `docs/feature/2026-10-28-stato-dei-documenti.md`.

> **Al 26 ottobre**: 🟢 **S132** pronto da fondere su `sito/lavori` — la scheda dell'API aeroporti porta anche la
> **pista in uso adesso** (`runwayInUse`), con lo stesso calcolo della pagina del documento. Niente migrazione.

> **Al 25 ottobre**: tutto il lavoro del filone è **online o fuso**, fino a **S131**. **S129** (la scheda
> dell'API aeroporti porta torre radar e regole di scelta pista) è **online in 1.74.0** dal 23 ottobre (§A167); **S130**
> e **S131** (due test che cadevano nella suite intera, corretti nei soli test) sono fusi in `main` **senza
> pacchetto** (§A168). **Niente in corso.** La scheda con una chiave vera online non l'ha ancora vista nessuno: la
> prova la fa il programma che la usa. Restano al committente le cose della riga qui sotto. S96 (tabellone) resta in
> pausa su `fix/tabellone`.

> **Al 23 ottobre**: tutto il lavoro del filone è **online o fuso**, fino a **S128**. Il «Radar di torre» è
> cresciuto in giorni successivi: S115 (sezione, 1.68.0), S118–S120 (tecnica a blocchi, via la colonna del testo),
> S124 (la tecnica nasce aperta), S127 (testo comune a tutte le torri, **1.72.0**, §A165) e **S128** (il testo comune si
> rilegge e si corregge nel pannello «Traduzione», solo admin: **online in 1.73.0** dal 22 ottobre, §A166). S121–S126
> (allegati nei callout, link, via le note, conta-test, test instabile) sono online in 1.71.0 (§A164); S116–S117 fusi
> senza pacchetto (§A161). **Niente in corso.**
> **Resta al committente**: scrivere il testo comune vero (da admin) e ripubblicare gli scali che «Da fare» elenca;
> guardare col login le frasi «testo comune» nel pannello «Traduzione» (mai viste online); riscrivere le due frasi di
> Milano dei trasferimenti (S123c). S96 (tabellone) resta in pausa su `fix/tabellone`.
> Le note qui sotto sono quelle dei giorni prima.

> **Aggiornamento del 20 ottobre**: **S114** e **S115** (il «Radar di torre») sono **online in 1.68.0** (§A160; Schema 0
> confermato dal committente; la migrazione `TorreRadar` è passata; da fuori CSS e health Healthy). **S116** e **S117**
> (avvisi NuGet di E2E e pin di `lib.e_sqlite3`) sono fusi in `main` (§A161) **senza pacchetto**: il sito spedito non
> cambia. **Mai visti col login**: la sezione «Radar di torre» negli editor (nasce nascosta ovunque) e la pastiglia
> nella vista live, che compare solo dopo averla mostrata e pubblicata su uno scalo.
> Il riassunto qui sotto è quello del 18 ottobre.

> **In una riga**: tutto il lavoro del filone è **online** fino a **S113**: nella **1.62.0** (12 ottobre notte) i tre
> ritocchi ai NOTAM, S105 e S106, e il banco di prova rifatto, S107; nella **1.63.0** (16 ottobre) S108, gli altri
> centri nel banco; nella **1.65.0** (17 ottobre, §A157) **S109** (configurazioni possibili: «Tutti i settori» della
> mappa detto in Struttura e tradotto) e **S110** (il convertitore di coordinate perdeva l'arco con «centred on:» e
> contava male le righe lette); nella **1.67.0** (18 ottobre, §A159) **S111** (le sezioni da scrivere in ogni editor e
> nella pagina Versioni, carta `docs/feature/2026-10-18-sezioni-da-scrivere.md`), **S112** e **S113** (quante
> richieste dal campo sono ancora aperte, nella barra dello staff e per gli admin sulla chiave in alto). La 1.64.0 e
> la 1.66.0 non sono mai uscite: assorbite dalla versione dopo.
> **Pronto ma in attesa: S114** (18 ottobre), correzione delle sezioni da scrivere: una sezione con le sottosezioni
> scritte non è più segnata vuota. Il committente: «aspettiamo, fondiamo quando ci sarà altra roba» — esce col
> prossimo lavoro, fatto sopra lo stesso `sito/lavori`.
> **Resta da guardare online, col login**: il convertitore sul limite di Torino–Genova, la nota di S109 in
> Struttura, il numero delle richieste e le sezioni da scrivere (da fuori il Master ha visto porta, 401 e health
> Healthy). Voci S109–S114 qui sotto.
> Carte: `docs/feature/2026-10-12-notam-sui-documenti.md` (NOTAM) e `docs/feature/2026-10-04-copertura-unica.md`
> §11–§12 (banco).
>
> ✅ **Online in 1.63.0 dal 16 ottobre — S108** (§A155, 11 file, nessuna migrazione; il committente ha confermato
> Schema 0): nel **banco di prova** si aprono e si chiudono
> anche gli **enti degli altri centri** che compaiono negli accordi dell'ACC, con chi li raccoglie e le
> configurazioni del loro centro. Il committente: «nel test bench mancano i trasferimenti tra ACC» — c'erano, ma
> l'altro lato era sempre aperto. Carta §12. **Resta da guardare online, col login**: il banco su Milano con le
> clausole vere (il Master sul publish ha visto LIBB: 16 enti di altri centri, chiuso `LGGG_W_CTR` 14 clausole
> cambiano mano).
>
> ✅ **Online in 1.62.0 dal 12 ottobre notte — S105, S106 e S107** (fusi dal Master in `main` @ `9105d607`, pacchetto
> §A154, 16 file, **nessuna migrazione**; il committente al filone: «1.62 online»; da fuori `/vsop/health` risponde
> Healthy — il timbro non l'ho letto io, la voce «ONLINE» in §A la scrive il Master).
> **S105 e S106** li aveva chiesti il 12 ottobre sera, dopo la 1.61.0.
> - **S105**: nella vIPI di ACC il NOTAM di uno scalo sta **dentro il blocco dell'APP** a cui si riferisce (in testa
>   restano quelli dell'ACC); la vista live dell'APP remotizzato mostra quelli del suo blocco. Carta §7.
> - **S106**: la sezione NOTAM **si vede negli editor**, come il meteo (carta §8); nella **vista live è sempre in
>   fondo, chiusa**, e la chip la apre e ci porta la finestra (carta §6).
> - **Tre scelte del filone dette al committente e senza risposta** (se risponde sono ritocchi): (1) nella vista
>   live di un APP remotizzato conta il **blocco**, non il singolo APP — APP di scali
>   diversi nello stesso blocco condividono i NOTAM; (2) negli editor **non è una sezione del catalogo** come il
>   meteo (niente indice, non si sposta, non entra nella release); (3) nella vista live la sezione c'è **anche a
>   zero NOTAM** («Nessun NOTAM…»), la chip no.
> - **Mai visti**: lo scorrimento animato in un browser vero (misurata la sola posizione d'arrivo), la vista live
>   da telefono, l'editor della vIPI di ACC mentre si aggiunge un APP a un blocco.
>
> - **S107**: il **banco di prova** di Struttura mostra **tutte** le clausole degli accordi, una riga ciascuna con
>   l'esito, e i tasti delle configurazioni sono **divisi per gruppo** — uno scenario è una configurazione dell'area
>   più una per ente. Prima un trasferimento che funziona come è scritto non compariva. Il committente, visti numeri
>   e schermata sulla copia di produzione: «va bene così». Carta `docs/feature/2026-10-04-copertura-unica.md` §11.
> - **Resta da guardare online, col login**: il banco su **Milano** con le clausole vere (Struttura → Banco di prova
>   → LIMM: 46 clausole; sul publish il Master l'ha potuto provare solo su LIBB, in locale Milano non ne ha), e i
>   NOTAM dentro il blocco dell'APP e negli editor. Se nel banco un trasferimento «non compare», serve il nome
>   dell'accordo: è il seguito di S107.
>
> ✅ **Online in 1.61.0 dal 12 ottobre — S103 e S104** (§A153; il committente ha confermato timbro e Schema 0, cioè
> la migrazione `NotamDellaDivisione` — la tabella `Notams` — è passata sul database vero). S103: i NOTAM in testa
> ai documenti pubblici (aeroporto, vSOP, APP, vIPI di ACC); S104: nella vista live la chip rossa «! NOTAM».
> Decisioni del committente: le **vLOA restano fuori**; nella vista live **solo a documento pubblico**; da 7 giorni
> prima dell'inizio fino alla scadenza. Sul publish il Master ha visto il giro contro IVAO vero («4 creati»), il
> riquadro sulla vIPI ACC di Milano e la chip su `LIMM_WS2_CTR`. **Resta da guardare col login, online**: la riga
> «NOTAM» in Sorgenti («aggiornata», giro ogni 30 minuti), uno scalo con un NOTAM (oggi LIRQ, LIPC/LIPE/LIPK/LIPR,
> LIMG/LIMJ; vIPI ACC di LIMM, LIPP, LIRR — dove pubblicati) e la chip sulle sue postazioni. Mai vista da nessuno:
> la chip che compare da sola a un tick live. ⚠️ I «PERM» scadono il 31 dicembre / 1° gennaio se nessuno li
> rinnova su IVAO: quel giorno spariscono dai documenti.
>
> Tutto quel che è elencato qui sotto, fino a **S108**, è in `main` e **online**. Prima della 1.61.0: la **1.60.0**
> (S102, l'archivio ATC che dice dove sta la postazione), online dal 10 ottobre sera: il committente ha confermato
> timbro e Schema 0, cioè la migrazione `CentroDelleSessioniAtc` è passata sul database vero — §A152. Prima, lo
> stesso giorno, la **1.59.0** (S100 ordinamento degli accordi col verso, S101 motto nel piè di pagina; nessuna
> migrazione — §A151). Da fondere: niente. **Fuori da `main`, in pausa**: **S96** tabellone partenze/arrivi,
> sul ramo `fix/tabellone` (aspetta la chiave del booking; carta
> `docs/feature/2026-10-02-tabellone-partenze-arrivi.md` §7, che sta su quel ramo).
>
> **Resta al committente, da S102**: la **prova del validatore dei tour** sull'archivio, con la sua chiave
> (`GET /vsop/api/v1/atc/sessions`: i campi nuovi `latitude` e `longitude`). Cosa dirgli sta nella voce S102, in
> fondo, e nella carta `docs/feature/2026-08-28-archivio-atc-mondiale.md` §11: è un punto e non l'area, e manca
> sulle righe scritte prima del carico. Se segnala qualcosa è il seguito di S102.
>
> **S100 e S101 sono chiusi**: il committente li ha guardati online il 10 ottobre e ha confermato le scelte del
> filone («sì, vanno bene») — chi non ha punti o quota resta in fondo nei due versi, il verso si legge «A→Z / Z→A»
> e «1→9 / 9→1», il motto è in minuscolo. Mai toccati, se un giorno li chiede: i glifi della barra degli accordi
> (⊞ ⊟ ¶ ▤ ☰) e dei pannelli.
>
> **Gesti che restano al committente, da S99** (carta `docs/feature/2026-10-08-configurazioni-possibili.md`; voce
> S99, in fondo): in Struttura, «Configurazioni possibili», **accendere «L'elenco è completo» sui settori d'area di
> LIMM** — è quello che toglie il falso «Trasferimento senza ripiego» e riporta `/vsop/health` a Healthy: il
> travaso ha portato gli elenchi dei documenti **tutti spenti**, e finché restano spenti niente è cambiato.
> ⚠️ Al 10 ottobre sera `/vsop/health` da fuori **è tornato Healthy** (letto dal Master alle 20:37Z): se è perché
> l'elenco di LIMM è stato acceso, il committente non l'ha ancora detto — chiederlo prima di darlo per fatto. Poi: a
> Torino–Genova aggiungere {WN0} e {WS0} da soli e solo dopo accendere; Roma e Venezia lasciarle spente o
> riscriverle (sulle sessioni vere stanno all'elenco il 2% del tempo); Padova e Bologna si possono accendere. Su
> questi e sulla ripubblicazione delle vIPI ACC il committente il 10 ottobre ha detto «poi provo».
>
> Prove che restano al committente, da S97: **ripubblicare le vIPI ACC** (la tabella delle configurazioni segue il
> motore unico: sulla copia di produzione cambiava solo LIMM «Conf 2 b»); guardare i **3 avvisi «quota di un altro
> settore»** nel cruscotto ◎ dei Trasferimenti (Zagabria `LDZO_CTR`/`LDZO_S_CTR` su AIOSA, Milano `WS2`/`ES2` su
> NELAB); aprire un **documento reso con clausole condivise**, alla prima che si condivide davvero — è il solo pezzo
> di S97 mai visto a schermo. Dalle precedenti: i numeri delle aperture sulla pagina dell'ACC man mano che si
> accumulano (S93); il primo evento vero con gli account dell'evento (S95); la prima correzione vera in Spazi aerei e
> il primo KMZ dell'AIP caricato dopo (S63). In attesa di assegnazione, non preso: i 45 login falliti per nonce del
> 1-ott, recuperati dal secondo giro (§A148).

- ✅ **S1** editor APP unito, «sezioni comuni» non ricarica più la pagina: fuso e **online in 1.43.0**
  (`docs/lavori-aperti.md` §S1, §A118). Al prossimo scarico di diagnostica: che non tornino gli
  `ObjectDisposedException` di `UnionPanel` su `/services/vsop/<icao>/apps/editor`.
- ✅ **S2** dopo «Hide» (sezioni in comune) i MEMBRI si ricaricano — fuso, **online in 1.43.1**.
  - **Difetto**: `UnioneCambiata` delle tre pagine ospite (APP, aeroporto, vSOP MIL) ricaricava solo il
    proprio documento; le sezioni nascoste nei membri restavano a schermo fino al ricarico della pagina.
  - **Perché non era banale**: `UnionMembersEditor` teneva una lista in cui i membri si aggiungevano e basta —
    un membro tolto o rimontato restava dentro con lo scope chiuso, e ricaricarli tutti = `ObjectDisposedException`.
  - **Rimedio**: `RegistroMembri` (nuovo, `Components/Doc/`) tiene gli editor **per documento**: un editor nuovo
    dello stesso documento sostituisce il vecchio, `OnParametersSet` toglie chi non è più membro e riordina
    secondo l'unione (prima l'indice seguiva l'ordine di registrazione, non «Sposta»). `@key="m.DocumentId"`
    sulle sezioni dei membri. L'ospite chiama `_membri.RicaricaAsync(<id dei membri appena riletti>)`: chi è
    appena uscito non viene toccato.
  - **Test**: `RegistroMembriTests` (9: registro + guardie sul sorgente delle tre pagine e del `@key`).
    `Vipi.Ui.Tests` 1659 → **1668** su net8 e net10.
  - **Prova dal vivo** (copia del DB di sviluppo, unione vIPI LIBV + vSOP MIL LIBV, editor aeroporto): «Hide» su
    «Piste» nel solo MIL → il membro passa da 1 a 2 sezioni nascoste senza ricarico, zero errori nel log.
    **Controprova** con la riga spenta: il servizio nasconde «LVP» («one section changed») e il membro resta fermo.
- ✅ **S3** fra i punti dei trasferimenti mancavano le STAR (segnalato: «ERIKA» a LIRN non proponeva ERIKA 1A) —
  fuso, **online in 1.43.1**.
  - **Causa**: i suggerimenti vengono dal DB (tabella viva, rilette a ogni apertura del form), ma solo le righe in
    vigore OGGI. Le STAR il sito le legge dal 21 settembre (1.35.0): al primo import sono righe nuove e prendono il
    ciclo che il sectorfile dichiara — `2610.txt`, in vigore dal 1° ottobre — quindi tutte fuori nel 2609.
    Riprodotto su copia del DB con l'import acceso: 10 STAR di LIRN timbrate `2610`, le SID restano `2607`.
  - **Rimedio** (scelto dal committente fra tre): `ProcedureReferenceResolver.ElencoAsync` deriva la tabella al
    ciclo ENTRANTE (`IAiracService` facoltativo nel costruttore). Vale per i punti dei trasferimenti e per il
    selettore «Cita». ⚠️ **Codice in comune toccato**: `Vipi.Application` (solo questo file).
  - ⚠️ **Non toccato, di proposito**: fino al 1° ottobre le sezioni «STAR» dei documenti aeroporto restano vuote
    (stesso timbro 2610); si sistemano da sole col ciclo.
  - Test: `L_elenco_guarda_al_ciclo_ENTRANTE`. `Vipi.Application.Tests` 2903 → **2904**. Dal vivo: accordo
    LIBB_ES → LIRR_TS, sezione Arrivi LIRN, «ERIK» propone ERIKA 1A (24) ed ERIKA 1C (06).
- ✅ **S4** larghezza delle colonne delle tabelle editabile da chi scrive (richiesta del committente, 23-set) —
  fuso, **online in 1.44.0** (§A120), **nessuna migrazione**.
  - **Dato**: chiave nuova `widths` nel JSON della tabella generica (`{"columns":…,"widths":[25,null],"rows":…}`),
    una per colonna, percento 1–100, `null` = automatica. Si scrive solo se almeno una è fissata: le tabelle
    senza larghezze restano byte per byte quelle di prima. Letta/scritta in `TabellaGenerica.Larghezze/Scrivi`
    (⚠️ **codice in comune toccato**: `Vipi.Application`, solo questo file). La traduzione non la tocca (numeri).
  - **Editor** (tutti e due: `DocumentSectionsEditor` e `DocumentBlocksEditor`): campo «auto %» sotto il nome di
    ogni colonna. Ogni mutazione rilegge e riscrive le larghezze (senza, un clic su una cella le cancellava);
    togliere una colonna si porta via la sua. Avviso sotto la tabella quando la pagina non potrà rispettarle
    alla lettera (tutte fissate e somma ≠ 100, o somma > 100): nell'editor lo spazio avanzato lo prende la
    colonna dei tasti, e la tabella sembrerebbe giusta.
  - **Render**: `Blocks/ColonneTabella.razor` (un `<colgroup>` + classe `tab-larg`) per pagina, anteprima ed
    editor. `tab-larg` rimette `auto` alle colonne automatiche, che altrimenti prendevano il 26/38/18/18% cablato
    di `.cfg-table`. Nella tabella `unified` non si applica (la cella di gruppo è una colonna in più).
  - **Test**: `TabellaGenericaLarghezzeTests` (18) · `LarghezzeColonneTests` (9). Application 2904 → **2922**,
    Ui 1668 → **1677**, net8 e net10.
  - **Prova dal vivo** (copia del DB, editor aeroporto LIBV, «Procedure generali» + blocco Tabella): 25% sulla
    prima → 171/683 px nell'editor, 240/959 nella bozza; sopravvive al riavvio e alla modifica di una cella;
    colonna aggiunta a 30% e tolta la seconda → `[25,30]`; avviso a somma 55; svuotata → `widths:[25,null]` nel DB.
  - **Col mouse** (seconda richiesta, stesso giorno): maniglia `.col-grip` sul bordo destro di ogni intestazione
    nell'editor (`vipi-editor.js`, delegato sul documento, installato una volta). Trascinando si allarga il `<col>`
    dal vivo e il campo «%» segue; al rilascio si scrive il campo e gli si manda un `change` → si salva dalla
    STESSA strada del numero scritto a mano (nessuna chiamata .NET nuova). Doppio clic = automatica;
    `pointercancel` rimette com'era. Nell'editor il colgroup c'è sempre (`ColonneTabella Sempre`) e la tabella è
    sempre `tab-larg`: senza, le colonne automatiche prendevano il 26/38% e la colonna dei tasti 246px.
    Test: `LarghezzeColonneTests` +4 (bUnit `Sempre` + guardie sul sorgente: bUnit non esegue il JS).
    Ui 1677 → **1681**. Dal vivo: trascinamento VERO col mouse 25% → 50% (salvato nel DB), doppio clic →
    `widths` sparisce dal JSON; da automatica a 25% con anteprima dal vivo a metà gesto (35%); annullamento ok.
- ✅ **S5** avviso «procedura non trovata» nell'editor degli accordi (dalla coda `da-fare.md`; il manager diceva S4,
  ma S4 era già preso). **Carta scritta, codice ZERO**: [`2026-09-23-procedure-non-trovate-negli-accordi.md`](../feature/2026-09-23-procedure-non-trovate-negli-accordi.md).
  ✅ Decise dal committente il 23-set (carta §0): D1 ENTRANTE ma sparizione avvisata solo 3 giorni prima del cambio
  ciclo · D2 terzo tasto diagnostico sulla barra dei trasferimenti · D3 riga fissa sulle copie congelate.
  ✅ **Codice fatto**, fuso con S4 e **online in 1.44.0** (§A120).
  - `ProceduraNeiPunti.NonTrovate` (funzione pura, `GiorniDiAnticipo = 3`) + `ProceduraNonTrovata`, `NomiAlCambio`.
  - `IProcedureReferenceResolver.PerTabelleEntrantiAsync` (tabelle al ciclo entrante + data del cambio; la lettura
    resta a OGGI). `IAgreementService.ProcedureNonTrovateAsync`: i due cicli in fila, via breve senza procedure.
    ⚠️ **Codice in comune toccato**: `Vipi.Application` (questi tre file + `AgreementEditingService`).
  - `AdminTrasferimentiPage`: terzo tasto «⚠ Procedure non trovate (n)» dopo «Lacune», pannello con nome · accordo ·
    sezione · punti · stato · ↗, riga fissa sulle copie congelate; ricalcolo a ogni `LoadAsync` (cioè dopo ogni
    scrittura). Guida `#accordi` aggiornata (IT/EN).
  - Test: `ProcedureNonTrovateTests` (9) + 1 in `ProcedureReferenceResolverTests`. Application 2922 → **2932**.
  - Dal vivo (copia del DB, LIBB, clausola 4 partenze LIBD scritta «PISIP, BANAV 6W, ZOPPA 9Z»): tasto (1), solo
    ZOPPA 9Z (BANAV 6W è viva), ↗ → `accordo=1&sezione=1`; corretta la clausola DALL'EDITOR («Start editing», 💾)
    → tasto (0) spento. Log senza errori. Il ramo «sparisce col ciclo» solo nei test (in locale un ciclo entrante
    diverso non c'è).
- ✅ **S6** STAR nei trasferimenti: «autorizzato **alla STAR** X» invece di «via» (richiesta del committente, 23-set:
  la STAR la assegna l'APP; le SID restano «via», le autorizza la torre). Fuso, **online in 1.44.1** (§A121).
  - Nuovo segnaposto `{cleared}` nei quattro template «autorizzato» (IT/EN, uscente/entrante) + parole
    `ClearedVia` («via {points}») e `ClearedStar` («alla STAR {points}» / EN «via the {points} arrival», scelta del committente),
    sovrascrivibili dal file `content/coordination-sentence.json` (`CoordinationSentenceOptions`).
  - Solo negli ARRIVI (`CoordinationSentenceComposer.Cleared`): partenze, sorvoli e altri restano «via».
    Misti: «via MAREL o alla STAR TOPNO 3A»; più nomi → «via MAREL o ELB, o alla STAR PIS 1A o PIS 1B».
  - ⚠️ Un template del file SENZA `{cleared}` (la forma vecchia «via {point}») continua a dire «via» a tutto.
    Il file di produzione oggi non sovrascrive i template «autorizzato».
  - Caratterizzazione `real-coordination.approved.txt`: cambiano SOLO le 4 righe TOPNO 3A (arrivo LIBP, IT+EN).
  - Test: +4 in `ProceduraNeiPuntiTests` (2 riscritti). Application 2932 → **2936**. ⚠️ **Codice in comune**:
    `Vipi.Application` (template + composer), `Vipi.Hosting` (opzioni del file).
  - Dal vivo (copia del DB, editor trasferimenti LIBB, anteprima frase): IT «autorizzato via MAREL o alla STAR
    TOPNO 3A», partenza «autorizzato via PISIP o BANAV 6W»; EN «cleared via MAREL or via the TOPNO 3A arrival».
- ✅ **S4 bis** (online in 1.44.1, §A121; 23-set, committente: «la linea si vede solo passandoci sopra»): la maniglia `.col-grip` ha una linea
  SEMPRE visibile, 2px `--brand-ink` al 70%; piena e larga 4px sotto il mouse e mentre si trascina (solo quella
  presa, `:active`). `--brand-ink` e non `--ivao-lightblue`: sul tema scuro il blu al 60% misurava ~1,5:1 sullo
  sfondo dell'intestazione, `--brand-ink` ~3,3:1; sul chiaro è il blu IVAO scuro su bianco.
- ✅ **S7** la Ricerca «non trova niente» (dalla coda `da-fare.md`, 24-set). **La ricerca non era rotta: partiva solo
  coi tasti.** `SearchPage` aggiornava il testo a `input` (`@bind:event="oninput"`) ma cercava a `keyup` (`@onkeyup`).
  Tutto ciò che scrive senza tasti — incolla col mouse, completamento automatico, testo trascinato, e le prove via
  script col browser integrato (Edge automatico non parte) — lasciava la parola NUOVA col conteggio VECCHIO.
  - **Misurato in produzione** (da anonimo, sola lettura, 24-set): `?q=Brindisi` → 16; campo con `input`+`keyup` →
    LIRF 13, radar 19, Brindisi 16; barra in alto → PISIP 1; **solo `input`** → «0 results for Brindisi», e appena
    arriva un `keyup` → 16. In locale (copia del 15-set) idem: 4 per Brindisi. Indice, `AccCode`, testa della
    release in vigore: tutti a posto, non c'entravano.
  - ⚠️ Occhio nelle prove: in pagina ci sono **due** campi con lo stesso segnaposto, quello della barra in alto
    (`form.top-search`, GET verso `/search?q=`) e quello della pagina (`.wrap input`). Scrivere nel primo non
    tocca la pagina.
  - **Correzione**: la ricerca parte da `@bind:after` (il cambio del testo), con la stessa pausa di 200 ms e la
    stessa porta (`InFilaAsync`, un giro alla volta). Tolto `@onkeyup`.
  - **Test**: `RicercaUnaAllaVoltaTests.Il_testo_arrivato_senza_tasti_cerca_lo_stesso`, rosso sul codice di prima;
    quello delle ricerche sovrapposte ora scrive solo con `input`. Ui 1699 → **1700**.
  - **Dal vivo** (locale, dopo la correzione): solo `input` → «4 risultati per Brindisi», «5 risultati per radar».
- ✅ **S8** la verifica di consegna pretende un risultato (dalla coda `da-fare.md`, 24-set).
  - `pacchetto-verifica.js`: scrive **`LIRF`** (costante `TERMINE`, col perché; sovrascrivibile da fuori) e, dopo
    «la Ricerca risponde», un controllo nuovo **«la Ricerca trova LIRF fra i documenti pubblici»**: conta i
    `.res-row` che NON portano alla Guida (le voci della Guida escono da un catalogo in memoria e ci sarebbero anche
    a database vuoto). Zero documenti con la ricerca che ha risposto → «termine di prova da cambiare, oppure la ricerca
    non trova», non «sito rotto». Prima scriveva `LI`, che trova anche la Guida.
  - Selettori provati sulla pagina VERA di produzione (browser integrato, sola lettura): LIRF → 13 documenti, 0 Guida.
  - 🔎 **Trovato strada facendo**: la pagina riconosceva le voci della Guida dal testo «Guida ›», e in inglese la
    Guida scrive «Guide ›»: in inglese perdevano il libro e sembravano documenti. Ora `IsGuide` guarda l'indirizzo
    (`/services/vsop/guide`). Test `Una_voce_della_Guida_in_inglese_resta_una_voce_della_Guida`, rosso con la
    regola di prima. Ui 1700 → **1701**.
  - Runbook `docs/guide/preparare-un-pacchetto.md` §6, §6-bis, §7 e trappole: «la Ricerca TROVA», e la frase del
    foglio da copiare. ⚠️ **Per l'integratore** (`deploy/` è suo): `deploy/atc-ivao/LEGGIMI-AGGIORNARE-VIA-FTP.md`
    riga «scrivendo `LI` nel campo … deve cambiare» va portata alla frase nuova, e così il foglio del prossimo
    pacchetto.
  - ⚠️ `pacchetto-verifica.js` **non l'ho potuto lanciare**: Edge 153 in modalità automatica si chiude subito, con
    ogni variante (`headless` new/true/shell, profilo pulito, `pipe` → «Target closed»). Da riga di comando
    `msedge --headless=new --dump-dom` funziona, e nessun criterio di Edge vieta il controllo remoto. È l'ambiente,
    non il codice: sintassi controllata (`node --check`), selettori provati a mano.
- 🟢 **Stato 24-set: PRONTO DA FONDERE** — S7 (`Ricerca: parte dal cambio del testo`) e S8 (`Verifica di consegna`),
  CI verde su `sito/lavori` (corse 35973468894, 35974009415). Nessuna migrazione. Nel pacchetto: `Vipi.Ui.dll`
  (SearchPage). Resta all'integratore: fondere, la frase nuova in `deploy/atc-ivao/LEGGIMI-AGGIORNARE-VIA-FTP.md` e
  nel foglio del prossimo pacchetto, voce §A in `lavori-aperti.md`.
- ✅ **S9** revisione totale, terzo giro (chiesta dal committente il 26-set sera, chiusa il 27-set). Registro
  [`docs/history/audit-2026-09-26-revisione-totale-3.md`](../history/audit-2026-09-26-revisione-totale-3.md) con gli
  allegati in `docs/history/revisione-totale-3/`: **256 findings U-001…U-256, 0 S1, 18 S2**, 5 confutati.
  - Base su `e24557e` (1.46.5): build 0 avvisi, 14 874 test verdi, nessun pacchetto vulnerabile; `sql_mode` di
    produzione è strict (letto dalla Diagnostica).
  - Workflow a 17 dimensioni + verificatori; tre stop sul limite di sessione, completato a pezzi: 6 dimensioni
    senza verificatore (marcate NV, gli S2 riletti a mano).
  - Dal vivo su due copie del DB di produzione (MariaDB locale, uscite spente), produzione in sola lettura:
    riprodotti 9 S2 (backfill che ripubblica la bozza, schede che si sovrascrivono, riga incompleta, testo oltre
    32 KB perso, doppio clic che uccide Struttura e «Pubblica ora», vista rapida FL100 → «10000 ft», archivio API
    aperto). Design misurato a 375/768/1024 px.
  - ⚠️ **U-009 ha una scadenza**: il 1-ott 00:00Z la release programmata #187 di LIBV_APP (9-set) sostituisce la
    #423 in vigore. Gesto in produzione prima di quella data (lotto L0 del registro).
  - Nessun codice cambiato: le correzioni vanno per lotti (L0…L11), col via del committente.
- ✅ **S10** lotto **L1 «Pubblicazione e release»** della revisione 3 (via del committente il 27-set): U-009, U-006,
  U-017, U-013, U-014. Ogni correzione è partita da una prova rossa. **Nessuna migrazione.** ⚠️ **Codice in comune
  toccato**: `Vipi.Application` (`IReleaseService`/`ReleaseService` perdono il backfill, `IDocumentMaintenance`
  guadagna `RiallineaProfonditaAsync`).
  - **U-009** (programmata vecchia che torna al rollover): in `EfReleaseRepository.RecomputeStatuses` una
    programmata perde anche contro una release **più recente** (numero più alto) che entra in vigore non dopo di
    lei. «Una per ciclo» è il caso a data uguale. Annullare la release nuova rimette in piedi il piano. Lo stato
    Superseded non dipende dall'ora, quindi non invecchia. In produzione la #187 di LIBV_APP diventa Superseded
    al primo giro di `ReleaseSweepHostedService` (ricalcola gli stati di tutti i bersagli poco dopo l'avvio): ⚠️
    **solo se il pacchetto entra prima del 1-ott**, altrimenti resta il gesto a mano di L0. Il pannello dice
    PRIMA del gesto quali programmate saranno sostituite: `Rel_NowReplacesScheduled`, `Rel_CycleReplacesScheduled`.
  - **U-006** (backfill d'avvio che ripubblica la bozza): **tolto** del tutto. Chiamata d'avvio,
    `BackfillVipiReleases`, `BackfillMissingReleasesAsync` e il suo test. La migrazione A è finita a luglio, e
    ormai l'ingresso lo aprivano solo casi sbagliati: l'annullo dell'unica release, un documento con la sola
    programmata, uno scheletro di vLOA generato. Le manutenzioni d'avvio tornano **quattro**.
  - **U-017** (doppio clic su «Pubblica ora»): sentinella `if (_busy) return` in `Run`, `ForceShapes`, `SalvaLingua`
    e rete generale con «Errore imprevisto: …». `Releases` resta sul contesto del circuito, di proposito (la nota in
    cima al pannello: il publish si compone con `BeforePublishAsync` della pagina).
  - **U-013** («Validità e revisione» svuotata a ogni consegna): il passo 2 di `ReconcileCookedSections` salta le
    sezioni `HostAndBlocks` (`KeepsOwnBlocks`).
  - **U-014** (profondità rimasta indietro, «Crea bozza» che esplode): `CreateDraftAsync` copia seguendo l'albero e
    ricava `Depth` dal padre. Passata nuova `RiallineaProfonditaAsync`, dopo tutte quelle che spostano: sistema la
    riga 5720 di Perugia Approach e ogni spostamento futuro. Nel giro c'era anche un buco: la somma che decide il
    timbro non contava `traffico` (lo spostamento del VFR). Aggiunto.
  - **Test**: `Pubblica_ora_dopo_una_programmata_resta_in_vigore_al_rollover`,
    `Programmata_dopo_una_pubblica_ora_entra_al_suo_ciclo`, `I_blocchi_propri_di_Validita_e_revisione_restano`,
    `CreateDraft_Non_Si_Fida_Della_Colonna_Depth`, `La_passata_d_avvio_riallinea_la_profondita_all_albero`,
    `Il_doppio_clic_su_Pubblica_ora_…`, `Un_guasto_imprevisto_resta_un_messaggio_nel_pannello`, due
    sull'avviso delle sostituite. `StartupMaintenanceTests` vuole 4 passate e nessuna che pubblica. Tolto
    `Backfill_Creates_…`. Infrastructure 1622 → **1626**, Ui 1715 → **1719**, net8 e net10.
  - **Prova dal vivo** (copia del DB di sviluppo, SQLite, :5199, editor aeroporto LIBC): programmata al 2610 → il
    pannello dice che «Publish now» la sostituisce. Doppio clic (del browser e sincrono da JS) → circuito su,
    zero eccezioni, la 2610 è Superseded. ⚠️ Su SQLite i due clic escono come DUE pubblicazioni in fila, perché le
    chiamate «async» del provider non cedono il turno. La corsa vera (secondo clic con la prima pubblicazione in
    volo) la prova solo il bUnit: su MariaDB non l'ho rifatta.
  - Resta, non toccato: `DocumentBirth.Semina` e `AggiungiPlaceholderSeServe` seminano un blocco tabella vuoto
    anche nelle sezioni `HostAndBlocks` (la nota in fondo a U-013). Da guardare con L11.
  - ⚠️ `tools/conta-test.sh` non si può lanciare da una chat: il cancello globale ne legge il contenuto e lo
    rifiuta («Comando annidato troppe volte»). I due file di `tests/conteggi/` sono scritti a mano dal log della
    corsa intera. Il confronto lo rifà la CI.
- ✅ **S11** lotto **L2 «Scritture che si perdono o si sovrascrivono»** della revisione 3 (via del committente il
  27-set): U-016, U-051, U-109, U-010, U-011. Ogni correzione è partita da una prova rossa. **Nessuna migrazione.**
  ⚠️ **Codice in comune toccato**: `Vipi.Application` (`VloaDerivationService` prende `IDocumentLockGuard`).
  - **U-016** (tetto SignalR a 32 KB, testo oltre ~16 KB perso in silenzio): `MaximumReceiveMessageSize` a
    512 KB in `VipiStartup.AddHubOptions`, come il Lab. Test `TettoDelCircuitoTests` (E2E, legge l'opzione vera di
    `ComponentHub`). Riga aggiunta anche in `docs/guide/integration.md`: l'host di ivao.it deve metterla lui.
  - **U-051** (vLOA: nascondi AoR/frequenze e ordine delle frequenze scritti senza lock): `EnsureMineAsync` del
    documento in `ToggleAsync` e `SaveFrequencyOrderAsync`. L'editor mostra già l'`EditConflictException`.
  - **U-109** (intro di pagina salvata senza verificare `editor:page-intro:*`): `EfPageIntroStore.SalvaAsync`
    chiama `IResourceLockService.EnsureHeldAsync`, e `PageIntroZone` mostra il rifiuto senza perdere il testo.
  - **U-010** (una riga a metà ferma TUTTA la tabella, e «Fine modifica» buttava le correzioni valide): salvare
    solo le righe complete non si può (i service sostituiscono la tabella intera: saltare una riga esistente che si
    riscrive la cancellerebbe). Quindi `AirportSaveGate.Ferme` + `IMembroEditor.PercheResta`: «Fine modifica» non
    esce e dice quale tabella è ferma, nell'editor aeroporto, nel vSOP militare e nelle tre pagine ospite dei
    documenti uniti (chiede a tutti i membri PRIMA di mollare il primo lock). L'etichetta di riga e l'aiuto
    dicono il vero: finché c'è la riga a metà, la tabella non si salva.
  - **U-011** (prendere il lock non rileggeva: la prima scrittura riportava indietro il lavoro di un collega):
    evento nuovo `EditLockBar.Acquired`, solo sul gesto «Inizia modifica» e PRIMA di `LockChanged` (all'apertura
    la pagina sta ancora leggendo, e una seconda lettura sullo stesso DbContext lo farebbe saltare). Rileggono
    Trasferimenti (e chiude pannello e caselle aperte), Struttura (albero e ripieghi), ACC, Aeroporti, Confinanti.
  - **Non fatto** (resta per L3/L11): il lock di struttura è per UTENTE, quindi due schede dello stesso Admin sono
    entrambe «in modifica» e la rilettura alla presa non le protegge; niente token di versione sulle clausole.
  - **Test**: E2E 415 → **416**, Infrastructure 1626 → **1628**, Ui 1719 → **1733**. Le guardie sul sorgente
    (`RigaIncompletaNonSiPerdeTests`, `PresaDelLockRileggeTests`) sono rosse sul codice di prima. Il comportamento
    di `Acquired` (prima di `LockChanged`, mai all'apertura) è provato in bUnit.
  - **Prova dal vivo** (copia del DB di sviluppo, :5199). LIRA, Quote di transizione: riga nuova col solo QNH,
    FL90 → FL95 su un'altra → «Fine modifica» rifiuta e dice «Transition levels», FL95 NON è in archivio;
    completata la riga, FL95 e la riga nuova vanno in archivio insieme. Trasferimenti LIBB aperto in sola
    lettura, clausola 4 cambiata nel DB (140 → 370) → «Start editing» e la pagina mostra 370. Confinanti,
    «Add a pair manually»: un poligono da 41 KB arriva al server («1500 vertices»), circuito su. Zero `fail:` nel
    log. ⚠️ Un primo giro con eventi `change` sintetici da JS aveva «perso» FL90: era il mio evento, non il
    codice. Con la battitura vera il salvataggio c'è.
- ✅ **S12** lotto **L3 «Circuito che cade»** della revisione 3 (via del committente il 27-set): U-012, U-108.
  U-017 era già in L1 (S10). **U-237 non è codice**: è una domanda al committente (tetto ai circuiti anonimi con un
  `CircuitHandler`, o regola di rate limit su `/_blazor` in Cloudflare), e sta anche in L6. **Nessuna migrazione**,
  nessun codice comune: solo `Vipi.Ui`.
  - **U-012** (Struttura: un clic su un nodo mentre un'operazione è in volo faceva cadere il circuito): la pagina
    prende i servizi dal circuito, tutti sullo stesso `DbContext`. Fila di pagina rientrante (`InFilaAsync`, la
    stessa dei Trasferimenti) per apertura, `Guarded`, `Select`, ripieghi, proposte, rilettura alla presa del lock
    e dopo un'eliminazione. `Guarded` ha la sentinella PRIMA dell'await e dice se il gesto è andato: «Applica» dei
    ripieghi rilegge solo dopo un salvataggio vero, sennò butterebbe le righe non salvate. Un clic dato mentre si
    salva **aspetta il suo turno** e arriva, non si perde (le righe non sono state rese inerti: con la fila non
    serve, e il clic perso sarebbe stato un difetto nuovo).
  - **U-108** (pannello «Translation»: due clic ravvicinati su una riga, circuito giù): `ApriAsync` con la
    sentinella e il conto dei documenti toccati dalla porta del componente; dalla porta anche le riletture dopo
    «Traduci ora» e dopo un salvataggio; sentinella anche su quei due. Le scritture restano sul circuito (la regola
    in testa al file).
  - Resta, non toccato: `DeleteDialog` legge e scrive col SUO `IDeletionService` dal circuito, fuori dalla fila
    della pagina. È una finestra modale, quindi il clic sull'albero dietro non arriva; da riguardare se diventa
    non modale.
  - **Test**: Ui 1733 → **1737** (net8 e net10). `StrutturaUnaOperazionePerVoltaTests` (tre bUnit: doppio clic su
    un nodo, clic su un nodo con il trascinamento ancora in volo, due rilasci nello stesso istante) e
    `TranslationReviewPanelTests.Due_clic_ravvicinati_sulle_righe_ne_aprono_una`: un finto che conta le operazioni
    sovrapposte sul contesto. Tutti e quattro rossi sul codice di prima (2 insieme invece di 1). ⚠️ Il pannello si
    prova con due righe: dal vivo il secondo clic arriva sulla stessa riga perché il server tiene vivo il gestore
    finché il browser non conferma il disegno, bUnit lo smaltisce subito.
  - **Prova dal vivo** (copia del DB di sviluppo, :5199). Struttura: doppio clic vero su LIMM_WS2_CTR → selezionato,
    circuito su. Trascinato LIMP_APP sotto LIMM_ES5_CTR e subito due clic su LIMM_ES2_CTR → padre salvato, ES2
    selezionato. «Suggest» doppio, proposta accettata, «Apply» doppio → una riga, catena giusta. Editor LIBB,
    pannello Translation: doppio clic vero su una riga e due righe nello stesso tick → una sola aperta, col conto
    dei documenti. Controllo di chiusura del lotto: `doppio-clic.js` su 17 pagine staff (Struttura, ACC, Aeroporti,
    Confinanti, Sorgenti, Trasferimenti, Versioni, Da sistemare, Compiti, Fraseologia, Radioassistenze, Allegati,
    Spazi aerei, Audit, Diagnostica, Permessi, Chiavi API) → nessun circuito caduto. Zero `fail:` nel log. ⚠️ Su
    SQLite le chiamate «async» non cedono il turno: la corsa vera la provano i bUnit, su MariaDB non l'ho rifatta.
- ✅ **S13** **U-237** della revisione 3, tetto ai circuiti anonimi (scelta del committente il 27-set: «una soglia
  nel codice»). Solo `Vipi.Host`: nessuna migrazione, niente `deploy/`, niente codice comune.
  - `TettoDeiCircuitiAnonimi`, montato dopo `UseAuthentication`: conta le GET di trasporto su `/_blazor` ancora
    aperte (il WebSocket resta in volo per tutta la connessione) e oltre la soglia risponde 503 con `Retry-After`,
    anche alla negoziazione. Chi è entrato col VID non si conta e non si ferma. Le POST del long polling passano
    sempre. Soglia **200**, configurabile con `Circuiti:TettoAnonimi` (zero = nessun tetto). Una riga di avviso al
    minuto nel log, non una per rifiuto.
  - **Un tetto solo, globale, niente tetto per IP**: dietro Cloudflare e nginx l'IP o lo sceglie il chiamante o è
    quello del nodo di Cloudflare (stessa ragione del tetto complessivo del bridge Aurora). I circuiti staccati li
    limita già `DisconnectedCircuitMaxRetained` (25).
  - Chi resta fuori vede la pagina disegnata dal server, senza interattività: `vipi-riconnessione.js` scrive
    l'avvio fallito in console e non ricarica, quindi niente giro di ricariche che moltiplica il carico.
  - **Test**: E2E 416 → **422** (`TettoDeiCircuitiAnonimiTests`: cinque sul middleware con trasporti tenuti aperti,
    uno sul sito vero che riempie la sala e bussa a `/_blazor/negotiate`). Rossi col corpo spento (5 su 6: il
    «tetto a zero» è verde per costruzione) e col solo montaggio spento (il test sul sito). Hosting 68 e Assets 63
    invariati.
  - **Prova dal vivo** (:5199, `Circuiti__TettoAnonimi=1`): prima scheda interattiva; seconda disegnata ma senza
    circuito (503 alla negoziazione), nessuna ricarica da sola in 8 s, modale di riconnessione spenta; chiusa la
    prima, la seconda ricaricata si collega. Nel log la riga «Tetto dei circuiti anonimi raggiunto (1)», zero `fail:`.
- ✅ **S14** lotto **L4 «Procedure e sectorfile»**, fette A e B (via del committente il 27-set): U-004, U-005, U-032,
  U-033. Solo `Vipi.Infrastructure`: **nessuna migrazione** (la registro la prevedeva per U-005: non serve), niente
  codice comune.
  - **U-005** (la chiave conteneva il punto RISOLTO: un alias nuovo o un catalogo cambiato staccavano la riga dal
    suo passato, che rinasceva senza priorità, forzatura, WTC, IC, «nascosta» e col ciclo nuovo):
    `AuroraSectorfileParser.ChiaveStabile` usa il prefisso GREZZO del codice. E il riaggancio non si fida della
    chiave salvata: la **ricalcola** dai dati delle righe vecchie (nome, transition, pista), quindi le chiavi scritte
    nel formato di prima si riscrivono da sole al primo reimport.
  - **U-004** (coppie di procedure diverse con la stessa chiave: la seconda ereditava le decisioni della prima e si
    ritimbrava a ogni giro): `EfAirportRepository.Riaggancia`, una riga vecchia per una nuova, in tre passi: nome
    esatto, radice del nome (cifre come `?`: `XIB?A-OKU?R` non è `XIB?A-OKU?A`), chiave. ⚠️ Cambia di proposito la
    regola «first-wins» che un test teneva ferma: ora ogni riga tiene le sue decisioni (test riscritto).
  - **U-032** (il «Reimporta» usava il ciclo dichiarato rimasto in cache dal giro prima): la risposta della sorgente
    in `SectorfileCache` vale 5 minuti (un giro intero, non un tasto premuto ore dopo).
  - **U-033** (indice `ITALY.isc` non-2xx: catalogo ridotto a 3 file su 8 tenuto in cache in silenzio): il ripiego,
    e un catalogo vuoto, si consegnano ma non si tengono; il chiamante dopo riprova l'indice.
  - **Test**: Infrastructure 1628 → **1633** (net8 e net10). Rossi sul codice di prima: chiave uguale con e senza
    alias; decisioni per riga con chiave condivisa; nessun ritimbro nella coppia XIB5A-OKU5R/OKU6A; decisioni
    conservate col punto risolto in un altro modo; ciclo riletto dopo 6 minuti; catalogo completo dopo un 503.
  - **Prova dal vivo** (copia del DB di sviluppo, import vero da GitHub, ciclo dichiarato 2610, catalogo 3744 punti
    da 8 file): 59 scali, 2354 righe (1503 SID + 851 STAR). Arricchimenti tutti conservati (WTC 69, IC 43, priorità 2,
    nascoste 3, forzate 83, come prima). ROBO5H (LIBG) e XIB5A-OKU6A (LIRF) restano al 2608 e non passano al 2610.
    Chiavi riscritte col prefisso grezzo (`LIBG|ROBO|H||17`). Secondo giro: le 2354 righe identiche al primo.
- ✅ **S15** lotto L4, fetta C: **U-031**, l'alias dei fix vale per lo scalo da cui nasce. **Migrazione sì**
  (`AliasPerScalo`, SQLite e MySQL: `DropIndex` + `AddColumn` + `CreateIndex`, niente `DropTable`). **Codice comune
  toccato**: `Vipi.Application` (`ISidFixAliasRepository`: `GetMapAsync(icao)`, `UpsertAsync(icao, …)`,
  `SidFixAliasRow.Icao`) e `Vipi.Domain` (`SidFixAlias.Icao`).
  - Era globale: la radice risolta in uno scalo riscriveva, senza «da verificare», il punto delle procedure di un
    altro (LUMA = LUMAR a LIBD, LUMAV a LIPE), e lo creava qualunque Editor. Ora colonna `Icao`, indice unico
    (`Icao`, `Prefix`); l'import di uno scalo legge i suoi alias più quelli senza scalo, e a parità di prefisso vince
    il suo. Gli alias vecchi (senza scalo) restano validi per tutti: scelta mia, perché sono stati scritti così e
    toglierli è della pagina Sorgenti, che ora mostra la colonna «Scalo» («tutti» per i vecchi).
  - L'editor aeroporto e il vSOP militare passano lo scalo; il suggerimento della casella «alias» dice la portata
    («per gli import futuri di questo scalo (gli altri scali non lo vedono)»), e anche l'aiuto di Sorgenti.
  - Postgres (nessuna migrazione): `PostgresSchemaReconciler.IndiciRitirati` toglie `IX_SidFixAliases_Prefix`,
    che altrimenti rifiuterebbe lo stesso prefisso per due scali.
  - ⚠️ Il `Down` della migrazione ricrea l'unico su `Prefix`: fallisce se nel frattempo due scali hanno lo stesso
    prefisso. Accettato: il dietrofront in produzione non si fa con `Down`.
  - **Test**: Infrastructure 1633 → **1636** (`AliasPerScaloTests`, rossi col filtro per scalo spento).
  - **Prova dal vivo** (copia del DB, :5199): migrazione applicata all'avvio; editor LICG, DOBI7C «fix da
    verificare» → battuto DOBIX, spuntato «alias», «Fine modifica» → in archivio l'alias `DOBI → DOBIX` con scalo
    `LICG`, la riga risolta; Sorgenti mostra la riga con la colonna Airport. Zero `fail:`.
  - ⚠️ La CI di S15 è stata rossa per un **test mio di S12**, intermittente: `Due_clic_ravvicinati_sulle_righe_…`
    (net10) cercava il tasto e poi cliccava, e in mezzo un render da un altro thread cambiava l'albero
    («no event handler with ID»). Ricerca e clic ora stanno dentro `cut.InvokeAsync`, anche nei tre test della
    Struttura, che avevano la stessa forma. Riverificati rossi sul codice di prima di L3. Correzione in S16.
- ✅ **S16** lotto L4, fetta D: **U-003**, fra il changelog del ciclo nuovo e la sua entrata in vigore una procedura
  rivista non sparisce più. **Migrazione sì** (`ProcedureSostituite`, SQLite e MySQL: una `AddColumn`). **Codice
  comune toccato**: `Vipi.Domain` (`AirportProcedure.SupersededFromCycle`) e `Vipi.Application`
  (`SidRow.SupersededFromCycle`, `IsSuperseded`, `IsPublicAt`).
  - Prima: il reimport cancellava tutte le importate, la revisione nuova prendeva il ciclo dichiarato (spesso il
    prossimo) e `IsPublicAt` la nascondeva fino ad allora. In mezzo, niente (LIMF, TOP1B, 25 settembre). Ora la
    versione in vigore resta in archivio **sostituita dal** ciclo dichiarato, con tutte le sue decisioni; ognuna delle
    due si vede nel suo tratto. Vale anche per le righe che la sorgente non manda più. Regole
    (`EfAirportRepository.ConservaVersioneVecchia`): si tiene se era entrata PRIMA del ciclo dichiarato (entrata nello
    stesso ciclo è una correzione dentro il ciclo, e si toglie come prima); una già sostituita si toglie quando la
    sorgente dichiara un ciclo successivo. Una riga che la sorgente rimanda si riprende la sua versione sostituita,
    con le decisioni (è anche l'altra metà di U-005: la TOP1B LAG2L malformata per un giro).
  - ⚠️ **La forzatura non passa più** a una revisione nuova quando la vecchia resta: dal vivo, a LIRN, ALAX7G forzata
    usciva insieme ad ALAX6G ancora in vigore (due SID dello stesso punto e pista). Passa ancora nella correzione
    dentro il ciclo. Due test vecchi dicevano «la forzatura segue la revisione»: adeguati, e spiegato perché.
  - Gli editor (aeroporto e vSOP militare) non mostrano le versioni sostituite: valgono solo sulla pagina pubblica.
  - **Test**: Infrastructure 1636 → **1642**. Rossi con la conservazione spenta: versione in vigore fino al ciclo
    nuovo (anche dalla scheda, come la prova scritta nella registro), riga tolta dalla sorgente, sostituite scadute,
    riga che torna; più la forzatura nella correzione dentro il ciclo.
  - **Prova dal vivo** (copia del DB, oggi ciclo 2609, sorgente che dichiara 2610): simulate a LIRF e LIRN una
    revisione vecchia (XIB4A-OKU5R, ALAX6G) e una riga sparita dalla sorgente (ZZZZ1A). Dopo l'import: le due
    vecchie «sostituite dal 2610», le nuove dal 2610, le altre 2354 righe identiche. Editor LIRF: solo XIB5A-OKU5R,
    col WTC ereditato, «dal 2610». Pagina pubblica LIRN, pista 06: ALAX6G e ZZZZ1A sì, ALAX7G no. Zero `fail:`.
- ✅ **S17** lotto **L5 «Documenti uniti»** della revisione 3 (via del committente il 27-set): U-007, U-008, U-052.
  **Nessuna migrazione**, niente `deploy/`. **Codice comune toccato**: `Vipi.Application` (`SezioniComuni`,
  `EditingService`/`IEditingService.RimostraPrimaDiSeparareAsync`, `DocumentUnionService`: `SciogliAsync` e
  `RimuoviMembroAsync` tornano `Task<int>`, costruttore con `IEditingService` facoltativo).
  - **U-007** (la scheda «in comune» nascondeva nel vSOP sottoalberi che il civile non ha: procedure VFR/IFR,
    soglie, carte militari): `SezioniComuni.Di` riceve il profilo di ogni documento; si propongono spuntate solo le
    sezioni di DATI (`Host` nel catalogo e non nate nascoste). Le `HostAndBlocks` e quelle scritte a mano restano in
    elenco, non spuntate. Una sezione si nasconde solo se tutto quel che ha sotto c'è anche in un documento che
    resta; altrimenti resta visibile (e si rimostra, se la scheda di prima l'aveva nascosta: LIRP), e si nascondono
    le sole figlie comuni. La scheda dice accanto alla voce «resta: ha sotto contenuti solo suoi» o «+N
    sottosezioni con lei».
  - Trovati dal vivo su LIBV e corretti nello stesso lavoro: (1) la scheda si apriva con **tutti e due** i documenti
    spuntati, perché le STAR nate nascoste in entrambi contavano come «scheda già usata»: `DoveNascondere` ora
    guarda solo l'impronta (nascosta qui, visibile là); (2) le STAR erano proposte spuntate, e «tenerle» nel civile le
    MOSTRAVA: una sezione nata nascosta non è più proposta.
  - **U-008** (sciogliere lasciava nascoste le sezioni comuni: LIRS e LIRL con tutte le radici nascoste, e il
    prompt diceva «non si perde niente»): PRIMA di sciogliere, o quando esce uno della coppia vIPI/vSOP, si
    rimettono visibili nelle bozze le sezioni nascoste in un documento e visibili nell'altro
    (`SezioniComuni.DaRimostrare`). **Senza colonna nuova**, scelta mia: è l'impronta che lascia la scheda, vale anche
    per le unioni fatte prima di oggi, e lascia stare le STAR nate nascoste e ciò che si è scelto di nascondere
    dappertutto. Stessa porta di autorizzazione e lock della scheda: se manca un lock, l'unione resta in piedi.
    Prompt di scioglimento e di uscita riscritti; a schermo il conto e «nelle pagine pubbliche tornano con la
    prossima pubblicazione».
  - **U-052** (un membro col lock di un collega riprovato a ogni render: prese, ricarichi, ridisegni in giro
    continuo; non riprodotto dal vivo nemmeno dalla registro): `LockNegatiDeiMembri` ricorda i negati, che non si
    riprovano fino a un gesto (Modifica, ricarico, un membro che entra o esce); l'ospite si avvisa solo se il
    rifiuto è nuovo.
  - **Test**: Application 2978 → **2986**, Ui 1737 → **1741** (net8 e net10). Rossi con le regole spente: il piano
    dal catalogo vero (niente del vSOP sparisce se il civile non ce l'ha), la sezione con figlie solo sue, la
    rimostrata di LIRP, le proposte solo di dati (e non le STAR), `DoveNascondere` con le STAR, `DaRimostrare`,
    l'ordine nel servizio (si rimostra PRIMA di sciogliere, e l'uscita di un APP non tocca niente); il presidio su
    `UnionMembersEditor` è rosso sul componente di prima.
  - **Prova dal vivo** (copia del DB, unione 3 = vSOP e vIPI di LIBV): la scheda si apre con la sola vIPI spuntata;
    STAR, frequenze, piste e le sezioni scritte a mano non spuntate; «Piste» dice «+1 sottosezioni» dal civile e
    «resta» dal vSOP. «Hide» dal vSOP: 5 sezioni (METAR, quote, SID, regole piste, LVP), piste e STAR non toccate.
    «Dissolve»: prompt nuovo, a schermo «5 sections … visible again in the drafts», in archivio le 5 di nuovo
    visibili e le STAR nascoste in tutti e due. Zero `fail:`. U-052 non provato dal vivo.
- ✅ **S18** lotto **L6 «Superficie pubblica»** della revisione 3 (via del committente il 27-set): U-001, U-020,
  U-018 (U-237 era già in S13). Nessuna migrazione, niente codice comune, `wwwroot` sì (`vipi-aor.js`).
  - **U-001**, Profile Swapper anonimo che esauriva memoria e CPU. Scelta del committente: **la pagina resta
    pubblica**, niente login; bastano i tetti sul server. Tetti: 512 KB per file (era 4 MB), 10.000 righe per file
    contate sui byte prima di spezzare il testo (un file di soli «\r» sta in pochi KB e diventava una riga per
    carattere), **10 destinazioni in tutto** (erano 50 per selezione, senza tetto sul totale). Misura dei 26
    profili veri dei test: il più grande è 74 KB e 1.517 righe. `GetMultipleFiles` ora chiede `FileCount`: col
    numero fisso, un file in più faceva sollevare FUORI dal `try` e cadeva il circuito. `LineDiff` toglie testa e
    coda comuni e costruisce la tabella LCS solo se il mezzo sta in 250.000 celle (1 MB); oltre, il mezzo è un
    blocco sostituito, un diff giusto ma meno minimo. Il diff di una sezione per una destinazione si calcola una
    volta (prima a ogni render: una spunta, un tasto nel filtro).
  - **U-020**, XSS nel tooltip 2D dell'AoR: `vipi-aor.js` passava a `bindTooltip` il nome del volume, e Leaflet lo
    scrive con `innerHTML`. Ora passa da `esc`, come il 3D.
  - **U-018**, archivio `/vsop/api/v1/atc/sessions` aperto. Scelta del committente: **`Api:RichiediChiave` vale
    `true` nel codice** se la configurazione non dice niente. ⚠️ Dal pacchetto che porta S18 l'archivio in
    produzione risponde 401 a chi non ha chiave, anche senza toccare la configurazione. Non si ferma nessuno
    (committente, 27-set): nessuna chiave emessa, e il validatore dei tour gira ancora su Cloudflare col suo
    archiviatore, non legge il nostro.
  - **Test**: rossi sul codice di prima, poi verdi. `LineDiff_non_cresce_col_quadrato_delle_righe` (96 MB prima,
    tetto 10 MB), la ricostruzione delle due sezioni su tre taglie, i tre tetti di pagina in bUnit (12 file → 10 e
    il messaggio; 600 KB; 30.000 «\r»), il presidio sul testo di `vipi-aor.js` (ogni `bindTooltip`/`bindPopup`/
    `setContent` passa da `esc`), E2E `Senza_configurazione_l_archivio_vuole_la_chiave`. Ui 1741 → **1750** (net8 e net10), E2E 422 →
    **423**; suite intera verde.
  - **Prova dal vivo** (copia del DB): archivio anonimo **401**. Editor APP di LIBA con il volume «AMENDOLA CTR
    Z1» rinominato `<img src=x onerror=…>`: il tooltip mostra il testo, nessun `img`, niente eseguito;
    controprova sulla stessa mappa con `bindTooltip` senza `esc`, come prima, e l'`onerror` gira. Swapper: 12
    destinazioni → 10 e «At most 10 destination profiles…: 2 files were not loaded»; 600 KB → «exceeds the 512 KB
    limit»; 30.000 «\r» → «more than 10000 lines», e il file buono della stessa selezione entra; anteprima del diff
    giusta (`b=1` tolta, `b=2` aggiunta); circuito vivo per tutta la prova.
- ✅ **S19** lotto **L7 «Import IVAO»** della revisione 3 (via del committente il 27-set), fetta **A: i giri che
  timbravano verde senza aver letto** — U-002, U-024, U-128, U-129. Nessuna migrazione. **Codice comune sì**:
  `Vipi.Application` (`AirportDataImportUseCase`, `SourceMergeInputs`, `DeletionService`, `AccFacts.IsForeign`).
  Il filo che li lega: il timbro «riuscito» del giro è il penultimo giro che `DeletionService` legge per la D8. Un
  giro verde che non ha letto niente, due notti di fila, rende eliminabile ogni riga che la sorgente manda ancora.
  - **U-002**: gli ELENCHI (postazioni d'aeroporto, piste, subcenter di un ACC) passano da `IvaoHttp.GetElencoAsync`:
    404 = vuoto legittimo, ogni altro non-2xx solleva con lo status. Prima un 401/403/429/5xx era «nessuna
    postazione». I dettagli per voce restano best-effort. Il giro dei settori ha un `try` per scalo: gli altri si
    leggono, la proiezione si rifà, e il giro risulta fallito col nome degli scali mancanti (è il testo che Sorgenti
    mostra). Le pagine che chiamano gli import (editor aeroporto e militare) passano da `_shell.GuardedAsync`, che
    regge l'eccezione nuova; `AeroportiPage` e `AccAdminPage` prendono solo tre tipi: fetta D (U-029).
  - **U-024**: con «Settori» esclusa il giro non legge e **non timbra** (prima ritornava `true`).
  - **U-128**: il giro TA/piste legge l'anagrafica una volta sola; senza credenziali risale col suo tipo (il ramo
    «non configurata» del servizio, che era codice morto, ora scatta); un altro guasto lascia passare le piste e poi
    fa fallire il giro. Stesso `SourceMergeInputs.ReadAsync` del bottone, con l'anagrafica già letta.
  - **U-129**: a un ACC **estero** «Chiedi alla sorgente» non chiede niente e risponde «non si sa». Prima la sonda
    scorreva i center italiani e diceva «non c'è più». La D8 sugli esteri resta com'era (non li ritimbra il giro
    ACC ma l'import dei confinanti): non toccata, è una scelta da fare a parte se serve.
  - **Test** rossi sul codice di prima: 15 casi di status su tre elenchi + 404 e dettaglio mancante
    (`ElenchiSorgenteNonMutiTests`), il giro dei settori (`GiroSettoriNonRegalaVerdeTests`: esclusa, uno scalo rotto,
    senza credenziali), tre su `AirportDataImportTests`, due su `DeletionProbeTests`. Infrastructure 1642 →
    **1666**, Application 2986 → **2988**.
- ✅ **S20** lotto L7, fetta **B: whazzup e sessioni ATC** — U-025, U-026, U-131. Nessuna migrazione, niente codice
  comune.
  - **U-025**: il whazzup è pubblico e ora si chiede **senza token** (`IvaoHttp.SendGetPubblicoAsync`). Prima un
    segreto ruotato male o un token endpoint giù spegnevano vista live e statistiche, pur col whazzup che rispondeva.
  - **U-026**: una sessione ricomparsa con lo stesso id dopo più di 15 minuti era «nuova» e l'`Add` su una chiave
    esistente faceva cadere il `SaveChanges` di tutte, ogni minuto. `EfAtcSessionStore.ApplyAsync` carica anche le
    «nuove»: la riga trovata passa dal ramo che la riapre, col suo turno.
  - **U-131**: la fotografia porta `updatedAt` (data di generazione) invece dell'ora d'arrivo; una risposta senza
    `clients.atcs`/`clients.pilots` è un poll fallito, non «nessuno online»; il poller non ripubblica né registra una
    fotografia con data uguale o più vecchia della precedente (la cache scade da sé, T-034), salvo un salto
    indietro di oltre 10 minuti (orologio della sorgente riazzerato). **Verificato sul whazzup vero** il 27-set:
    `updatedAt` c'è, con **nove** cifre di frazione (`…15.107470159Z`), e il parser le regge su net8 e net10 (il
    test usa quel formato); `clients.atcs` e `clients.pilots` ci sono sempre; ritardo ~15 s.
  - Non fatto: la «cache negativa» del token proposta dal registro per U-025 (col whazzup senza token non serve
    più alla vista live; resta un POST fallito per giro sugli altri endpoint, che girano di notte).
  - **Test** rossi sul codice di prima: 7 in `WhazzupClientTests`, 2 in `FotografiaFermaTests` (poller), 1 in
    `AtcSessionStoreTests`. Infrastructure 1666 → **1676**.
- ✅ **S21** lotto L7, fette **C (import che perdono dati)** e **D (la pagina che cade)** — U-027, U-028, U-030, U-130,
  U-029. Nessuna migrazione. **Codice comune sì**: `Vipi.Application` (`SourceAirport.MilitaryPresenceKnown`,
  `IAccAdminRepository.SetSpecialAreasEnabledAsync` che rende le aree sparite, `ISpecialAreaImportUseCase.SpegniAccAsync`,
  `AccAdminService`, `AirportTrafficRollupUseCase`), `Vipi.Domain` (`AirportCategories.Normalize` e `Divergente`).
  - **U-030**: l'import dei confinanti non azzera più la frequenza di un subcenter estero il cui dettaglio non si è
    letto (gemello di T-007: stessa guardia di `EfAccAdminRepository`).
  - **U-027**: il consolidamento del traffico d'aeroporto ha un `try` per blocco. Uno scalo che IVAO non conosce
    (404) si salta per il resto del giro, con **una** chiamata sola, e si dice per nome nel registro. Non è un guasto.
    Ogni altro errore salva prima i blocchi letti, poi fa fallire il giro col nome dello scalo. ICAO nell'URL con
    `Uri.EscapeDataString`. Non fatto: le tre categorie statistiche fra le righe di Sorgenti (è una pagina, non il
    difetto).
  - **U-028**, scelta del committente il 27-set: **una categoria militare non scende più da sola a Civile**.
    `HasMilitaryPresence` segue la sorgente; la categoria no. «Military» falso con categoria militare = riga
    **divergente** (`AirportCategories.Divergente`). La pagina Aeroporti la mostra con «IVAO: senza presenza
    militare» e offre «Civile»: è il gesto che la chiude. Le militari restano sceglibili sulla riga divergente.
    Quando la presenza torna, la scelta è ancora lì. Un «military» **assente** dal JSON (`MilitaryPresenceKnown`
    falso) non tocca né presenza né categoria. La passata d'avvio non «ripara» più la divergenza. Rovesciati i tre
    test che presidiavano il declassamento automatico (dominio, sync, passata).
  - **U-130**: «Escludi aree» passa da `SpecialAreaImportUseCase.SpegniAccAsync`, lo stesso corpo dell'import:
    pota e apre un impatto AreaGone per ogni area che l'ACC non vede più.
  - **U-029**: pagina ACC e pagina Aeroporti, una porta sola per i gesti (`Gesto` / `Guarded`). La guardia `_busy`
    sta prima dell'await (niente doppio import sullo stesso DbContext) e c'è un `catch (Exception)` con messaggio e
    log: timeout IVAO, token rifiutato, JSON non valido e collisione col giro notturno non fanno più cadere il
    circuito. Non fatto: lo scope DI proprio e il semaforo col giro automatico (la collisione ora è un messaggio,
    non una caduta).
  - **Test**: `AccEsteroNasceSpentoTests` (U-030), due in `AirportTrafficRollupTests` (U-027), categorie su tre
    assiemi (U-028), `SpecialAreaImportTests` (U-130), presidio sul testo delle due pagine
    `GestiDegliImportNonCadonoTests` (U-029). Rossi sul codice di prima: U-027 e U-030 provati; U-028, U-130 e
    U-029 per costruzione (metodi o regole nuove; i test vecchi di U-028 passavano sulla regola opposta).
    Suite intera verde: Domain 152 → **156**, Infrastructure 1676 → **1682**, Ui 1750 → **1760**, Application
    2988, E2E 423.
  - **Prova dal vivo** (copia del DB, IVAO e token su 127.0.0.1:9 con credenziali finte). U-028: LIBA messa a
    «Solo militare» senza presenza; la passata d'avvio la lascia com'è. In pagina Aeroporti la riga mostra «IVAO: no
    military presence» e quattro voci con «Civile». Scelto «Civile» (niente vSOP, quindi nessuna conferma): il segno
    sparisce e l'archivio dice `Civil`. U-029: doppio clic su «Import from source» → **un** import solo (una riga
    `Pagina ACC: import da IVAO fallito` nel registro), dopo ~29 s a schermo «Unexpected error: No connection could
    be made… (127.0.0.1:9)», circuito vivo. ⚠️ Al primo avvio della prova l'opzione del token aveva il nome
    sbagliato: **una** richiesta di token con credenziali finte è arrivata al vero IVAO (400 «application doesn't
    exist»). Nessun dato scritto; la app è stata fermata e rilanciata subito col token locale.
- ✅ **S22** lotto **L8 «Dominio e vista rapida»** della revisione 3 (via del committente il 27-set): U-015, U-089,
  U-090, U-091, U-092, U-093/U-095, U-094. Nessuna migrazione. **Codice comune sì**: `Vipi.Application`
  (`ParsedMetar.CeilingUnknown`, `MetarParser.OraOsservazione`, `LvpValutatore`, `LvpValutazione.RvrSopraScala`,
  `AwosComposition.MetarVecchio`, `AwosView.MetarObservedUtc/MetarStale`, `AirportBackfillPlanner`,
  `AirportTrafficBackfillUseCase`). `wwwroot` sì (`vipi-awos.js`).
  - **U-015**: la vista rapida legge TA e fasce TL dalla stessa vista del documento pubblico
    (`IAirportViewDerivationService`, congelata o derivata). Prima le cercava nei blocchi di una sezione Host, che
    nello snapshot non ne ha: TA «N/A», TL «—», initial climb in piedi sopra la TA. Il TL «adesso» è la fascia del
    QNH (`AirportViewFormat.TlAdesso`), senza più ripiegare sulla prima riga della tabella.
  - **U-089**: `VV///` e gli strati con base `///` (`BKN///`, `OVC///`, `//////`) sono un soffitto **ignoto**
    (`ParsedMetar.CeilingUnknown`), non un cielo sgombro. Le LVP non si propongono da cancellare, e la riga delle
    nubi scrive «VV ///».
  - **U-090**: con tutti i gruppi RVR «P» la misura resta l'RVR, come limite inferiore («RVR above 2000 m» nel
    titolo). Prima si ricadeva sulla visibilità e si accendevano le LVP.
  - **U-091**, scelta del committente: **resta il vento medio**. Nessun cambio nel calcolo; scritto nel commento di
    `ExplainRules` e nella carta del vAWOS.
  - **U-092**: l'età del quadro si misura dall'**ora del METAR** (`ddhhmmZ` risolto in UTC dal server), non
    dall'ultima risposta. Oltre 90 minuti il server non propone né LVP né pista; il quadro va in «morto». Non fatto:
    il tetto d'età dentro il ripiego stantio del client NOAA (col controllo nel server non guida più niente).
  - **U-093/U-095**, scelta del committente: senza RVR, `P2000` solo con visibilità ≥ 1500 m o CAVOK. Sotto, `///`.
  - **U-094**: il riempimento del traffico d'aeroporto attribuisce **per istante**: la sessione chiede la sua
    finestra e tiene i movimenti avvenuti quando non c'era in frequenza nessuno più titolato. Una finestra coperta
    per intero da posizioni più titolate resta saltata senza chiamare la sorgente, come prima. Istante assente, o
    nessuno in frequenza: vale la regola della finestra, così nessun movimento si conta due volte. **Non fatto**: il
    recupero delle 198 sessioni già saltate. Serve rimettere `TrafficFilledUtc` a NULL in produzione, entro l'anno
    della sorgente: è un gesto sui dati veri, lo decide il committente.
  - **Test**: rossi sul codice di prima quelli di U-094 (GND a zero), U-093 (P2000) e i due U-089/U-090 in
    `LvpTests`; U-015 e U-092 sono funzioni nuove (`TlAdesso`, `OraOsservazione`, `MetarVecchio`). Suite intera
    verde: Application 2988 → **3008**, Infrastructure 1682 → **1683**, Ui 1760 → **1771**.
  - **Prova dal vivo** (copia del DB, METAR veri da NOAA). `/services/vsop/live/libr_twr`: TA «5000 ft», TL «FL60»
    col QNH 1021, initial climb «FL100» (prima «N/A», «—», «10000 ft»). vAWOS LIBD con
    `?test=…0400 FG VV/// 08/08…`: RVR `///` sulle due testate, nubi «VV ///», LVP accese. vAWOS LIBD vero: età
    «24m» (METAR 20:20Z letto alle 20:43Z). Con la risposta sostituita da un METAR di tre ore fa: «180m», stato
    «morto». Per la prova la scheda era nascosta, e il quadro non interroga il server a scheda nascosta (voluto):
    `document.hidden` forzato a falso solo per la prova. Zero `fail:` nel registro.
- ✅ **S23** lotto **L9 «Design su telefono e tablet»** della revisione 3 (via del committente il 27-set): U-106,
  U-107, U-251…U-255, e con loro gli NV della stessa carta (`docs/history/revisione-totale-3/design-responsive.md`)
  che la sonda ha confermato: U-085, U-086, U-087, U-088, U-201, U-202, U-203, U-205, U-206, U-211, U-212. Nessuna
  migrazione, niente codice comune. **`wwwroot` sì** (`vipi-theme.css`, `vipi-awos.css`, `vipi-aor3d.css`,
  `vipi-swapper.css`, `vipi-aor.js`, `vipi-mva.js`, `vipi-aor3d.js`, `vipi-tour.js`, `vipi-zoom.js`) e `App.razor`.
  - **La sonda** (`docs/history/revisione-totale-3/sonda-telefono.js`): telefono vero (`isMobile` + `hasTouch`),
    26 pagine a 360, 375, 390, 768 e 1024, stessa misura prima e dopo. Pagine pubbliche, somme su tutti gli assetti:
    **pagina più larga dello schermo 1625 px → 0**, **parole spezzate 671 → 67** (restano la prosa della guida e
    gli estratti di ricerca, dove `anywhere` serve), **bersagli sotto 24 px 2033 → 256**, campi sotto 16 px 43 → 11
    (tutti a 1024: la regola dei 16 px vale sotto i 900), fasce appiccicate oltre il 20% dello schermo 3 → 0, mappe
    che prendono il dito 10 → 0. Nella sonda di prima il «salta al contenuto» e i campi file sono tolti a mano, come
    in quella di dopo.
  - **Larghezze.** `minmax(min(Npx,100%),1fr)` su `.stats-cols` (U-107/U-086, +61 px a 375), `.choice-grid`
    (U-201), `#xl-cols`, `.red-top-grid`. Due pagine nuove, non nella carta: **vAWOS di uno scalo** a 375 ne misurava
    509 (colonne `1fr` = `minmax(auto,1fr)`, che non scendono sotto le tre celle QNH/temperatura/rugiada) e il
    **convertitore di coordinate** 587. Tutte e due `minmax(0,1fr)`, più `flex-wrap` sulla riga del file.
  - **U-106**: sotto i 900 px la tabella è a blocco e scorre, ma `overflow-wrap:anywhere` sulle celle ne azzerava il
    minimo: si stringeva e spezzava «LIBD_CS0_/APP», «109./95». Ora `break-word` su tutte le celle (il selettore
    pesa di più delle regole `anywhere` scritte per `table-layout:fixed`), e «5000 ft» su una riga. Viewer LIBD
    a 375: 106 → 0 parole spezzate; vSOP LIBV 59 → 1; vIPI LIBB 17 → 0. A 768 la tabella SID sta intera.
  - **U-251**: non riprodotto ai tagli standard (753, 768, 900, 1024, 1100, 1180, 1280: il pannello release sta
    nella colonna centrale). La causa è nel foglio: riga release `nowrap` e tasti `flex:none`. Rosso forzando il
    pannello a 181 px (tasti a 785 con bordo a 533), verde dopo: la riga va a capo solo quando non ci sta, e a
    larghezza normale resta di 36 px.
  - **Sovrapposizioni.** U-211: pastiglia AIRAC nel flusso sotto i 900 px, titolo a 30 px sotto i 760, «N online»
    sopra il codice ACC. U-205: `.hero .muted` bianco. U-206: `--accent` fuori da `.nav-card` → `--ivao-blue`
    (anelli di fuoco di due tasti, Profile Swapper). vAWOS: le finestrelle in basso sul telefono.
  - **U-087**: la testata della vista live non si appiccica sotto i 760 px (329 px su 812) né con l'altezza
    sotto i 520 px.
  - **U-088**: mappe AoR e MRVA con `dragging` spento sui dispositivi mobili (un dito scorre la pagina, due
    spostano e ingrandiscono); 3D con `touch-action:pan-y`, pizzico per avvicinare, alto al più il 60% dello schermo.
  - **U-085**: zoom anche nel menu «☰» (allo scaglione tb-4 la barra lo nasconde); la percentuale si aggiorna in
    tutti e due i posti.
  - **U-212**: 16 px ai campi di live, vista rapida, archivio, ricerca VID, convertitore, vAWOS.
  - **U-255**: con `pointer:coarse` bersagli di almeno 24 px senza spostare niente (padding e margine negativo, o
    un `::after` che sborda). Il tasto «Compatta» della live aveva lo stile in linea: ora è una classe.
  - **Lingua.** U-252/U-203: i testi del tour vengono dal resx, in `data-tour-testi` sul tag di `vipi-boot.js`.
    U-253/U-202: intestazioni della vista rapida dal resx («Punto»/«Salita iniz.» accanto a «Transition»/«Condition»
    in tutte e due le lingue), «Nessuna SID per la pista» dal resx, titolo dell'archivio «IVAO Italy», titolo
    dell'anteprima release. U-254: «Tutte le schermate» si genera dalle rotte dell'assembly (55 indirizzi, quelli
    con parametri non collegati) invece della lista a mano ferma alla mockup v2.
  - **Non fatto**: U-204 (intestazioni scritte a mano in inglese nelle tabelle pubbliche: lotto L11). Restano
    spezzate, per scelta, le parole della prosa (guida, estratti di ricerca: `anywhere` serve lì). Editor sul
    telefono: fuori perimetro (si usano da 1024 in su, carta del 22 agosto).
  - **Test**: `ScreensIndexTests` (2), rossi sulla pagina di prima e verdi dopo; il resto è CSS/JS, e la prova è la sonda.
    Suite intera: tutto verde (Ui 1771 → **1773**) tranne `TransientRetryHandlerTests.Un_errore_di_rete…` su
    net8, rosso di tempo a suite piena (12 s contro il timeout di 10 del client), verde tre volte da solo: fuori da
    L9, già così prima.
  - **Non provato**: il pizzico a due dita sul 3D (la logica è letta, non guidata con dita vere); il 3D a pagina
    intera tiene la sua altezza, il tetto del 60% vale per quello incassato nel documento
  - **Prova dal vivo** (copia del DB): foto a 360/375/768 di home vSOP, vAWOS LIRF, convertitore, viewer LIBD,
    vSOP LIBV, menu «☰» con lo zoom; tour in italiano e in inglese; vista rapida LIBD nelle due lingue
    («FIX · SID · Transizione · Quota iniziale · … · Condizione» e l'inglese).
- ✅ **S24** lotto **L10 «Allineamento dei documenti»** della revisione 3 (via del committente il 28-set): U-105,
  U-245, U-246, U-248, U-249 (U-009 e U-014 già chiusi nel codice da L1, S10). Nessuna migrazione di schema.
  **Codice comune sì**: `Vipi.Application` (`ReleaseService.Signature` e `Confronta`, `IDocumentMaintenance` con tre
  metodi nuovi, `ImportCategories.StarCiviliLive`). **Dati in produzione al primo avvio**: le STAR civili Frozen
  → Live (una volta sola) e le sezioni «sempre live» Frozen → Live.
  - **U-248** (le passate d'avvio toccavano solo l'ultima versione): ora curano l'ultima **e** la pubblicata
    corrente (`ConVersioniDaCurareAsync` in `EfDocumentMaintenance`, otto passate). Con una bozza aperta la
    pubblicata restava vecchia, e «Scarta bozza» faceva ripartire la bozza dalla struttura di prima (vSOP LIBA,
    STAR solo nella bozza). Il trasloco degli extra d'aeroporto resta solo sull'ultima: è un trasloco.
  - **U-245** (STAR Frozen accanto a SID Live): la regola «nasce Live» sta in un posto solo,
    `DocumentBirth.NasceLive(profilo)`, e la usa anche la manutenzione. Scelta del committente: **anche le 45
    esistenti** → `StarCiviliLiveAsync`, passata **una tantum** col registro `StarCiviliLive` (dopo, una STAR
    Frozen è la scelta di un Editor e nessuno gliela disfa).
  - **U-246**: la vLOA nasce con la validità Live, pubblico e nascosta del catalogo (`VloaStructureSeeder`); i
    blocchi della vIPI ACC seminano le figlie nella lingua del documento, con pubblico e nascosta
    (`SeminaFiglie`). Per i dati: `RiallineaSezioniSempreLiveAsync` riporta a Live meteo e validità rimaste
    Frozen (idempotente: per quelle sezioni l'editor non ha il toggle).
  - **U-249**, una regola sola: il titolo di una sezione di catalogo lo risolve **la chiave**, ovunque. Il viewer
    e l'editor lo facevano già (`TitoliDiCatalogo`); la firma di deriva (`ReleaseService.Signature`) ora
    riconosce le sezioni di catalogo per chiave, le libere e le chiavi ripetute fra sorelle per titolo, e accoppia
    le voci rimaste spaiate con lo stesso percorso di titoli (release vecchie con le sezioni «cotte»).
    L'etichetta a schermo resta il percorso dei titoli. Tolto il «passo 1-bis» della riconciliazione d'aeroporto,
    che riscriveva nel DB i titoli delle sole radici e apriva righe «da ripubblicare» invisibili (LIRL, #128).
  - **U-105**, scelta del committente: **lo sistema lui, a mano**, con «Sposta in…»: vIPI LIBB (blocco Brindisi
    CS0: le tre sezioni libere IFR dentro la IFR di catalogo) e Perugia Approach (una sola «Gestione del
    traffico»). Nel codice solo l'avviso: `TrafficoDaSistemareAManoAsync`, in sola lettura, scrive all'avvio una
    riga di avviso nel registro per ogni documento in quello stato.
  - **Test**: nuovi `AllineamentoDocumentiTests` (8), `NascitaDocumentoParitaTests` (+1, vIPI ACC in inglese),
    `ReleaseGenericFlowTests` (+3, deriva). Rossi sul comportamento di prima 6 su 7 di quelli che lo toccano (il
    settimo, la chiave diventata di catalogo con lo stesso titolo, è la rete della regola nuova e passa anche
    prima); le tre passate nuove non esistevano. `ReconcileAirportSectionsTests`: il titolo di «Frequencies» non
    si riscrive più. Suite intera verde:
    Infrastructure 1683 → **1695**, il resto invariato.
  - **Prova dal vivo**: copia del DB di sviluppo (del 15-set: senza STAR; la copia di produzione
    `vipi_rev3` dell'audit non è più su questa macchina). Primo avvio: 70 sezioni di catalogo aggiunte, fra cui 11
    STAR tutte **Live**; 25 «sempre live» riportate a Live; il registro `StarCiviliLive` scritto; le 12 validità
    Frozen rimaste stanno solo in versioni **archiviate**; nei 9 documenti con una bozza sopra la pubblicata, bozza e
    pubblicata hanno le stesse chiavi di catalogo. Secondo avvio: nessuna passata trova lavoro. Editor e viewer
    LIBD, editor vIPI LIBB e pagina versioni si aprono senza errori. L'avviso U-105 non scatta su questa copia (il
    caso c'è solo in produzione): lo provano i test.
- ✅ **S25** lotto **L11 «Il resto», fetta A — import SID e sectorfile** della revisione 3 (via del committente il
  28-set; L11 diviso in fette per area, A…I, tabella §4 del registro). U-034, U-035/U-064, U-036/U-040, U-038,
  U-039, U-111/U-161, U-132, U-133, U-134, U-171, U-173. **Resta fuori U-037** (aree TWR scritte una volta, MRVA e
  radioassistenze senza il cancello del ciclo AIRAC): chiede una colonna di provenienza e un ridisegno, si propone
  a parte. Nessuna migrazione. **Codice comune sì**: `Vipi.Application` (`IAirportRepository`,
  `AirportEditingService`, `ProcedureImporter`, `MinimaView`/`MinimaCharts` e i due fornitori Frozen,
  `NavaidImportOutcome`).
  - **U-034** (SID e transizione separate da uno SPAZIO: «SRN6A ARL2A» a LIML, «LAT1E PEM1T» a LIRL): il parser
    divideva solo sul «-», e il vSOP pubblico di LIRL stampava «LAT1E PEM» come FIX. `ParteSid` separa anche sullo
    spazio, ma solo se il primo pezzo ha la forma di un designatore: le partenze a vista di `lied.sid` («FRASCA
    DEP16») restano un nome solo. La chiave stabile si ricalcola sui due lati al riaggancio: niente migrazione.
  - **U-133** (parser `.tfl`): un commento a riga intera dentro un blocco chiudeva l'anello coi vertici visti fin
    lì, e una coppia «E…;N…» entrava invertita. Ora il commento si salta e la coppia si legge solo N/S poi E/W.
    Sui file veri il commento dentro il blocco **c'è** (lirrctr, limmfic, libb_es_ctr, lmmm, lyba): sonda sui 27
    file di `DYNAMIC_SEC` prima/dopo, ritrovano l'area LIEE_MIL_APP (183 vertici), LMMM_CTR/FSS, LYBA_CTR/WES_CTR,
    nessuna persa. Siccome i quattro laghi di `limmfic.tfl` non cadono più, lo stesso callsign in più blocchi
    tiene l'**area più grande** (vinceva l'ultimo blocco: LIMM_WS2_CTR prendeva uno spezzone del confine svizzero).
  - **U-035/U-064** (ogni giro cancellava e ricreava le importate, anche identiche: l'editor aperto scriveva su Id
    spariti sotto «Salvato»): `ReplaceImportedProceduresAsync` aggiorna **sul posto** la riga che continua, che
    tiene l'Id — anche la revisione nuova; la versione vecchia che vale ancora è la copia sostituita (U-003). Le
    scritture su una riga tolta dal reimport sollevano `EditConflictException` «ricarica» (prima tornavano mute;
    `SetImportedSidsHiddenAsync` restituiva un numero che nessuno leggeva).
  - **U-173**: `UpdateImportedSidAsync` filtra per scalo oltre che per Id. **U-111/U-161**: «Reimporta SID» chiede
    `EnsureNotOtherAsync`, la guardia del re-import completo che sta nello stesso gesto. **U-171**: l'alias del
    punto lo scriveva la pagina prima del lock; ora lo scrive il servizio dopo la riga (`aliasDalPrefisso`).
  - **U-134**: a contenuto invariato il timbro è il ciclo più vicino fra quello di prima e quello calcolato.
  - **U-038**: il giro delle procedure non timbra (solleva, `GatedImportLoop` scrive l'errore e ritenta fra
    un'ora) se fallisce almeno metà degli scali o non arriva nessuna procedura; con le SID escluse in Sorgenti non
    timbra e non chiama la sorgente. Uno scalo rotto da solo non ferma il timbro degli altri.
  - **U-039**: cache MRVA con un semaforo per carta e il guasto ricordato 2 minuti; a view-time la sezione delle
    minime arriva vuota con l'avviso «la carta non è arrivata» (distinto da «nessuna carta»); la cattura di una
    release invece rifiuta (`MinimaCharts.DaCongelare`).
  - **U-036/U-040**: il giro delle radioassistenze **stacca** le righe che la sorgente non manda più (restano coi
    loro valori, ma i campi tornano «a mano»: si correggono e si tolgono; se la sorgente le rimanda si riprendono) e
    le conta nell'esito, nella pagina e nel log. Il canale non si scrive a mano sulle righe della sorgente.
    **Dati in produzione**: al primo giro TRP|VHF|25X diventa modificabile; le tabelle alternati MIL di LICT che
    la citano vanno ripuntate a mano su TRP|VHF| (il committente).
  - **U-132**: pagina Radioassistenze, import, celle, aggiunta, eliminazione e caricamento in una fila sola; celle
    spente durante l'import; gli errori si dicono sulla riga o in testata.
  - **Test**: nuovi `GiroProcedureNonRegalaVerdeTests` (4), `MinimeSorgenteGiuTests` (Application 4, Ui 2); in più
    parser (+7), repository e servizio SID (+8), importatore (+1), cache (+2), anagrafica (+3), pagina
    Radioassistenze (+2). Ognuno rosso sul comportamento di prima (file vecchio al posto del nuovo, o ritocco
    mirato del solo comportamento per il repository). Suite intera verde, net8 e net10: Application 3008 →
    **3012**, Infrastructure 1695 → **1720**, Ui 1773 → **1777**, il resto invariato.
  - **Prova dal vivo** (copia del DB di sviluppo del 15-set): con il sectorfile irraggiungibile la vIPI LIBB si apre,
    le due sezioni MRVA mostrano l'avviso, nessun errore di circuito. Col sectorfile vero il giro procedure fa 59
    scali e 2354 righe senza errori: LIRL «LAT1E PEM1T» ha il punto LAT (prima «LAT1E PEM»), LIML SRN/MMP/TZO e
    LIMF TOP risolti; restano «da verificare» i prefissi ambigui veri (TOV, RUV, ABS, LIM, SIR). Radioassistenze: su
    148 righe della sorgente nessuna casella del canale; una TRP|VHF|25X simulata col timbro d'import viene staccata
    dal tasto «Importa dal sectorfile» («1 riga… tornata modificabile»), e da lì ha le caselle e il cestino.
- ✅ **S26** **U-037** della revisione 3 (fetta A di L11, lasciata fuori da S25; via del committente il 28-set): il
  sectorfile ha **una regola sola** — si segna la provenienza, si aggiorna quel che abbiamo scritto noi, e un cambio
  entra **dal ciclo AIRAC successivo** tenendo in vigore la versione di prima per le release del ciclo in corso.
  Era già così per le aree di settore (`SectorShapeFallbackService`, `ShapeAiracGate`); ora vale anche per torri,
  radioassistenze e carte MRVA. **Migrazione SÌ**: `SectorfileDifferito` (SQLite + MySQL; Postgres dal
  riconciliatore), solo aggiunte — cinque colonne su `Navaids` (valori in vigore, ciclo, forzatura), la tabella
  `MvaChartStates`. **Codice comune sì**: `Vipi.Domain` (`Navaid`, `MvaChartState`), `Vipi.Application`
  (`IAirportSectorRepository`, `TwrShapeRow`, `GithubTowerShapeService`, `NavaidRow.SourceAiracCycle`,
  `ShapeGateNoticeService`, `ISectorfileGateRepository`, `DeferredKind`).
  - **TWR** (niente migrazione: le colonne c'erano): l'area presa da `twrs.tfl` restava marcata come
    dell'anagrafica IVAO e non era più un bersaglio — 66 torri su 70, mai più aggiornate. Ora porta
    `ShapeSource.Sectorfile`; un'area ridisegnata entra dal ciclo successivo (in vigore quella di prima); le torri
    scritte prima si riconoscono per geometria e si segnano senza toccarle; una shape IVAO diversa dal file resta
    di IVAO. La promozione dei differiti è quella dei settori (`PromoteDueShapesAsync` copre già le TWR).
  - **Radioassistenze**: un cambio di frequenza o posizione su una riga che la sorgente mandava già entra dal ciclo
    successivo (`SourceAiracCycle`, valori `…InForce`); la cattura di una release (`GetManyAsync` dentro
    `ShapeReleaseContext`) congela i valori in vigore al suo ciclo; fuori dalla cattura valgono i correnti. Il giro
    chiude i differimenti maturati. La pagina Radioassistenze dice «valori nuovi dal ciclo X».
  - **MRVA**: `EfMvaChartStates` ricorda il **testo** di ogni file `.mva` (non la carta letta: il parser può
    cambiare, il file no). Il provider confronta il testo una volta per caricamento; dentro la cattura di una
    release dà la carta in vigore a quel ciclo. Un file che sparisce (404) non tocca il ricordo.
  - **L'avviso a chi pubblica e la forzatura** (chiesti dal committente il 28-set, dopo la prima stesura): il
    pannello release elencava solo le aree che la release porterebbe nella versione di prima. Ora elenca anche le
    radioassistenze che il documento **cita** (in una sua versione qualsiasi) e le carte MRVA dell'ente (vIPI ACC:
    l'enroute e quelle degli aeroporti della ACC; APP: quella del suo aeroporto), ognuna col suo tipo; «Pubblica
    comunque i dati nuovi» le forza tutte (`SourceForcePublished`, `MvaChartState.ForcePublished`). La forzatura
    si spegne da sé quando il ciclo arriva o la sorgente cambia di nuovo, come per le aree. Il percorso delle
    carte sta in un posto solo (`AuroraMvaProvider.PercorsoAcc/PercorsoAeroporto`). La migrazione, non ancora
    fusa, è stata rigenerata con dentro le due colonne invece di aggiungerne una seconda.
  - **Test**: `GithubTowerShapeServiceTests` (+3), `RadioassistenzeCicloAiracTests` (6), `MvaCicloAiracTests` (6),
    `SezioneRadioassistenzeTests` (+1), `ReleasePanelTests` (+1), pagina Radioassistenze (+1). Sul codice di prima
    quelli del dominio non compilano (costruttori e colonne nuove): il rosso è il comportamento che descrivono —
    provenienza mai scritta, valori e carte che entravano subito; il pannello release di prima non dice il tipo
    (rosso provato). Suite intera verde, net8 e net10: Infrastructure 1720 → **1736**, Ui 1777 → **1779**, il resto
    invariato.
  - **Prova dal vivo** (copia pulita del DB di sviluppo del 15-set, sectorfile vero, IVAO irraggiungibile): la
    migrazione si applica all'avvio; il giro dei settori d'aeroporto riconosce **66 torri su 68** come del
    sectorfile (le altre 2 hanno un'area diversa dal file e restano di IVAO; 16 cerchi di ripiego invariati), nessun
    differimento perché `twrs.tfl` non è cambiato. La vIPI LIBB si apre con le due carte, e le 7 carte lette
    finiscono ricordate senza differimento. Simulato sulla copia un valore vecchio (MNL 115.20, un testo diverso
    di `libd.mva`) e riavviato: il tasto «Importa dal sectorfile» apre il differimento di MNL al **2610** con
    115.20 in vigore, e la pagina scrive «valori nuovi dal ciclo 2610»; `libd.mva` passa al 2610 col testo di
    prima in vigore. Zero errori nel log. La cattura di una release al ciclo precedente la provano i test, non
    la prova a schermo.
  - **Prova dal vivo dell'avviso** (copia pulita, migrazione rigenerata): simulata una revisione di
    `ENRMVA/libb.mva`, l'editor della vIPI LIBB mostra nel pannello release «Dati del sectorfile non ancora in
    vigore — carta MRVA ENRMVA/libb.mva, in vigore dal ciclo 2610»; «Pubblica comunque i dati nuovi» scrive la
    forzatura (il ciclo resta), l'avviso sparisce, zero errori. La prima stesura diceva «chartMRVA …»: etichetta
    senza spazio e «MRVA» ripetuto, corretta dopo averla vista a schermo.
- ✅ **S27** lotto **L11 «Il resto», fetta B — lock, release e unioni** della revisione 3 (via del committente il
  28-set). U-053, U-054, U-055, U-056, U-057, U-058, U-139, U-141, U-142, U-143, U-144, U-145, U-146, U-147.
  **U-059** è U-051 e **U-140** è U-109, già chiusi in S11: niente da fare. Nessuna migrazione, `deploy/` no.
  **Codice comune sì**: `Vipi.Application` (`IDocumentAdminRepository.ResolveDocumentIdAsync`,
  `IEditingRepository.GetSectionCatalogPlaceAsync`, `EditingService`, `DocumentUnionService`, `AirportLockGuard`,
  `ReleaseService`, `IFrozenSectionReader`, `AnteprimaDiRelease` nuovo, `AccReleaseView`,
  `ResourceLockKeys.RichiedonoEditor`).
  - **U-053** (l'anteprima `?as=rel:N` mostrava le derivate di oggi): nuovo `AnteprimaDiRelease`, un contesto
    asincrono per chiamata che i loader aprono solo dopo che `GetPreviewAsync` ha autorizzato; dentro, il
    lettore delle congelate legge lo snapshot di **quella** release per quel bersaglio. Aeroporto, vSOP militare
    (anche radioassistenze e alternati, e ora al ciclo dell'anteprima), APP, vLOA e vIPI ACC. La vIPI ACC in
    anteprima non aveva i blocchi e derivava tutto live: ora `AccReleaseView` porta blocchi e chiave. E
    `ProgrammataAllineataAsync` confronta anche le derivate congelate (per identità di sezione, non per Id):
    una TORA corretta dopo aver programmato riapre la riga «da ripubblicare».
  - **U-054/U-139** (lingua dal pannello release): la guardia del lock risolve l'Id dalla chiave come il
    repository (prima usciva su Id nullo e il repository scriveva); la vLOA cerca l'ACC anche dalla chiave (prima
    «Documento inesistente», la lingua di una vLOA non si salvava mai).
  - **U-055**: unire, togliere, spostare e sciogliere pretendono che nessun documento dell'unione sia in mano a
    un altro (il proprio lock non ferma). Il pannello mostra già il conflitto.
  - **U-056**: `AirportLockGuard` rinnova il lock a ogni scrittura dello scalo, come la prosa.
  - **U-057/U-142**: ricerca e «Cosa è cambiato» senza il filtro `CurrentVersionId` (la vLOA 65 ne era fuori), e
    il cancello pubblico chiude anche lo scalo nascosto e l'APP disattivato, come le pagine.
  - **U-058**: la vLOA generata dalle ACC confinanti nasce in bozza (documento e versione).
  - **U-141**: elenco pubblico dei vSOP militari e ponte civile↔militare guardano documento e scalo nascosti.
  - **U-143**: «Scarta bozza» su un'unione salta il membro mai pubblicato (la sua bozza è l'unica versione) invece
    di fermare il gesto. **U-145**: «Pubblica versione» e «Scarta bozza» su un'unione in una transazione
    (`IUnitOfWork`), lock compresi.
  - **U-144**: la porta dei gesti della pagina Versioni ha la sentinella in testa e la rete generale; il
    `ReleasePanel` l'aveva già da U-017.
  - **U-146**: commenti, tasto «Sblocca comunque» e Guida dicono la regola vera (ogni Editor, e resta nel
    registro); `RichiedonoAdmin` → `RichiedonoEditor`.
  - **U-147**: `DeleteSectionAsync` rifiuta la sezione di catalogo del profilo (del documento, o del blocco ACC).
  - **Test**: `AnteprimaDiReleaseTests` (4), `MilitareNascostoTests` (3), unioni (+4), guardia admin (+2), lock
    dello scalo (+1), ricerca/novità (+3), vLOA in bozza (+1), editing (+3), programmata (+1), pagina Versioni (2).
    Tutti rossi sul codice di prima (sorgenti di `HEAD` rimessi al loro posto, tenuti solo il tipo nuovo e la firma
    del costruttore), tranne le guardie dei casi che non devono cambiare. Suite intera verde, net8 e net10:
    Application 3012 → **3016**, Infrastructure 1736 → **1754**, Ui 1779 → **1781**, il resto invariato.
  - **Prova dal vivo** (copia del DB di sviluppo del 15-set, TORA della 17 di LIBC portata a 1999 nella copia):
    l'anteprima della release 65 di LIBC mostra TORA **2000** (congelata), la bozza **1999**; l'anteprima della
    release 37 della vIPI ACC LIBB mostra le frequenze dei blocchi, che prima derivava live. Guida con la regola
    nuova; pagina Versioni con tre «Refresh» di fila senza cadute. Nel log solo IVAO irraggiungibile (voluto).
    Le altre voci (unioni, lock, ricerca, ponte militare, scarta/pubblica in transazione) le provano i test.
- ✅ **S28** lotto **L11 «Il resto», fetta C — registri e superficie anonima** della revisione 3 (via del
  committente il 28-set). Registri: U-022/U-098, U-099/U-239, U-023, U-120, U-124, U-125, U-127, U-234. Porte
  anonime: U-019, U-101, U-102, U-103, U-104/U-121, U-238, U-240, U-242, U-243; più U-113 (gli ultimi commenti
  «solo admin»). **Resta fuori U-021** (IP vero dietro Cloudflare/Plesk/Passenger): va prima misurata la catena
  in produzione. Nessuna migrazione, `deploy/` no. **Codice comune sì**: `Vipi.Domain` (`RfoLimits`),
  `Vipi.Application` (`IRfoSharedStateStore.PotaStoriaAsync`, `EditorTaskService`).
  - **Registri** (`TestoDiRegistro` nuovo): un valore da fuori — percorso, Referer, errore del portale IVAO —
    entra in una riga sola e con un tetto; messaggi e stack dentro una voce rientrano di due spazi, così a
    colonna 0 stanno solo le righe nostre. Prima un %0A scriveva voci finte e poteva zittire una firma vera
    fino a mezzanotte (U-120, U-023); dieci percorsi da 8 kB facevano una voce da 80 kB (U-127).
  - **/Error** (U-022/U-098): la nota «pagina senza eccezione» una al minuto, col conto delle taciute; 300
    richieste non fanno più ruotare il file. E risponde a tutti i metodi (U-234): un'eccezione in un PUT del
    ponte o in un POST esce 500, non 405.
  - **Ponte RFO** (U-099/U-239, U-104/U-121, scelte del committente): chi sbaglia chiave, oltre 30 al minuto
    per IP, riceve 429 senza scrivere niente; il rifiuto vale una riga di log al minuto per IP; 401 e 429 del
    ponte fuori dal registro delle richieste. Scritture: 120 al minuto per evento. Storia: ultime 100 versioni
    per evento (nella stessa transazione), e 30 giorni dopo l'ultima scrittura via tutta (giro notturno di
    `TrafficRetentionHostedService`). Il documento corrente resta.
  - **Segreti** (U-124, U-125): un file dei segreti malformato dice il numero e il difetto, non il nome; il GUID
    della chiave di DataProtection non entra in `avvisi-log.txt`; la password fra virgolette con un «;» non esce
    più in `avvio-diagnostica.txt` (`DbConnectionStringBuilder`).
  - **Porte anonime**: cache delle letture solo con le chiavi di query che le pagine leggono (U-102; il tetto per
    IP sulle pagine, l'altra metà, sta meglio al bordo e non è fatto); riconvalida delle posizioni staff una
    volta ogni 5 minuti per VID, anche con un cookie vecchio rimandato uguale (U-103); 100 circuiti staccati
    invece di 25 (U-238); regex di MarkdownLite con un tempo massimo di 1 s (U-240: una riga patologica prendeva 10 s;
    100 ms, la prima stesura, scadevano sotto carico anche su «__a__», visto nella suite intera); 304 delle immagini senza leggere il database (U-242); chiavi API false oltre il tetto senza
    query (U-243); stream live al massimo 5 per persona (U-101); incarichi solo dall'Editor, e il tasto solo a
    lui (U-019).
  - **Test**: `RegistriEPorteAnonimeTests` (14), ponte RFO (+2 e un caso in più), `StoriaDelPonteRfoTests` (2),
    riconvalida (+1), circuiti (+1), incarichi (+1), MarkdownLite (+1). Rossi col comportamento di ogni
    correzione spento (le firme nuove sono troppe per rimettere i sorgenti di `HEAD`): 25 su 25. Suite intera
    verde, net8 e net10: E2E 423 → **441**, Application 3016 → **3017**, Infrastructure 1754 → **1756**,
    Ui 1781 → **1782**, il resto invariato.
  - **Prova dal vivo** (copia del DB di sviluppo, identità senza livello VID 123456): POST e PUT su `/Error` → 200;
    `/vsop/media/<sha inesistente>` con If-None-Match uguale → 304 (senza, 404); 35 richieste al ponte con la
    chiave sbagliata → 30 × 401 poi 429, e **una** riga di log; la pagina Incarichi si apre senza il tasto
    «Nuovo incarico personale». Nel log solo IVAO irraggiungibile (voluto).
- ✅ **S29** **login IVAO: «The sign-in expired along the way» al primo login dopo un logout** (assegnato dal Master
  il 28-set, segnalato dal committente con un utente generico). Registro di produzione 28-set 10:24Z, 1.46.5: logout
  10:24:05 → `signout-callback` → **una sola** `/auth/login` 10:24:07 → `/signin-oidc` 10:24:19 = IDX21323 «Nonce was
  null», «Stato del giro recuperato: True». Quindi non il doppio avvio del 18-set (§A78): il cookie di correlazione è
  tornato, quello del nonce no — oppure IVAO ha rimandato un nonce diverso. L'handler non distingue i due casi: cerca
  il cookie del nonce che l'id_token porta, e se non lo trova il nonce è «null» in tutti e due.
  - **Correzione** (`Vipi.Host/Auth/NonceNelloStato.cs`): all'andata il nonce entra anche nelle proprietà del giro,
    cioè nello `state` (cifrato con le chiavi del sito, accettato solo col cookie di correlazione del browser); al
    ritorno, in `OnTokenValidated`, se il cookie non c'era e l'id_token porta **quel** nonce, si valida con quello.
    Un id_token con un altro nonce resta fuori, col cookie o senza. La chiave esce dalle proprietà prima del cookie di
    sessione. Ogni recupero lascia un avviso `Vipi.Auth.Ivao` («nonce recuperato dallo stato del giro»).
  - **Diagnosi**: la voce `login-*` di `errori-richieste.txt` e il log hanno una riga **Nonce** — cookie trovato o no
    (quanti in richiesta), token col nonce mandato / con un nonce DIVERSO / senza nonce. ▶ Al prossimo guasto `nonce`
    in produzione: «DIVERSO» = lato IVAO, e il recupero non lo copre. Se invece compaiono gli avvisi di recupero e
    niente guasti, era il cookie.
  - **Test**: `NonceDelLoginTests` (12), il giro intero contro un IVAO finto dentro il test (token endpoint, userinfo,
    id_token non firmato come nel flusso con code). Rosso prima della correzione: senza il cookie del nonce →
    `accesso-non-riuscito?motivo=nonce`, il sintomo di produzione. E2E 441 → **453**, suite intera verde.
  - **Prova dal vivo** (host locale su `localhost:5034`, database vuoto, portale IVAO vero, credenziali inserite dal
    committente): login → logout → login, tutti e tre riusciti. Il guasto in locale non si è ripetuto (cookie tornato,
    nessun recupero): che la causa fosse il cookie lo dirà la riga nuova in produzione.
  - Nessuna migrazione, `deploy/` no, codice comune no (solo `Vipi.Host`).
- ✅ **S30** lotto **L11 «Il resto», fetta D — circuito e doppio clic** della revisione 3 (via del committente il
  28-set). Smistamento dei 27 aperti del tema contro il codice di oggi: **già chiusi per altra via** U-046 e U-180
  (tetto SignalR a 512 KB, U-016), U-175 (U-029), U-083 (U-108), U-118 (U-001); U-114 = U-181 + U-199; U-065 e U-081
  sono lo stesso difetto e ne resta la sola parte di «Differenze» (il resto l'ha chiuso U-017). Si procede a gruppi.
  - **Gruppo 1**: **U-167** («¶ Prosa capofila/distesa» sui Coordinamenti salvava e non ricaricava: etichetta ferma,
    il secondo clic riscriveva lo stesso valore) → `OnChanged` dopo la scrittura, come ogni altro comando della riga.
    **U-197** (`EditLockBar` possiede uno scope ed è `IAsyncDisposable`, ma il suo `DisposeAsync` fermava il battito e
    basta: uno scope col suo DbContext lasciato in piedi a ogni pagina di struttura) → lo chiude a mano; presidio sul
    sorgente esteso a OGNI componente `OwningComponentBase` + `IAsyncDisposable`. **U-114/U-181/U-199** (Permessi e
    Chiavi API: lettura in fila, gesti no; doppio clic su «Salva»/«Crea» = due scritture sullo stesso contesto;
    guasti non tradotti fuori dal gestore) → sentinella prima del primo await, scrittura in `InFilaAsync`, catch
    generale col messaggio; nota dei permessi con `maxlength` 500 e rifiuto in parole nel servizio
    (`RoleAdminService.NotaMassima`, **codice comune** `Vipi.Application`).
  - **Test**: `PaginaPermessiTests` (3), `PaginaChiaviApiTests` (+2), `ProsaCapofilaRicaricaTests` (1),
    `ScopeDellEditingTests` (+1), `RoleAdminServiceTests` (+1). Tutti rossi sul codice di prima (i due doppi clic:
    2 scritture invece di 1). Ui 1782 → **1789**, Application 3017 → **3018**, net8 e net10.
  - **Gruppo 2**: **U-049** (Spazi aerei admin: servizi del circuito, cinque gesti con `_busy` alzato e mai guardato
    in ingresso e un `finally` e basta) → una porta `Gesto` per tutti: sentinella prima del primo await, catch
    generale col messaggio e una riga di log. **U-188** (Diagnostica: «Aggiorna» acceso durante «Rilancia la
    deriva», e il giro con la marcatura fuori dalla fila) → tasto spento e gestore che non parte durante la deriva;
    giro e marcatura in `InFilaAsync`. **U-179** (Glossario: il cestino toglieva al primo clic, senza traccia) →
    `InlineConfirm` con la formula nella domanda (`Gl_DeletePrompt`, it/en); `EfGlossaryStore` scrive l'audit
    (`GlossaryTerm`: Create/Update per le voci di una persona, Delete con la resa nel dettaglio; il seme resta
    muto). **U-190**, parte Glossario e pulizia immagini: i gesti in fila del Glossario passano da una porta con
    sentinella e catch, e su errore la pagina non ricarica (quel che si stava scrivendo resta); «Analizza» e
    «Cancella» della pulizia immagini con sentinella e catch. La parte Struttura di U-190 va con U-192.
  - **Test**: `SpaziAereiAdminUnGestoAllaVoltaTests` (2), `DiagnosticaUnGiroAllaVoltaTests` (2: un finto che conta
    le operazioni sovrapposte sul contesto della pagina, più il presidio sul tasto), `GlossarioGestiTests` (2),
    `MediaCleanupCardTests` (+1), `GlossarioSuDatabaseTests` (+1); `ServizioVuoto` (finto che risponde vuoto, per
    montare pagine con molti servizi). Tutti rossi sul codice di prima: il secondo gesto con 2 scritture o 2
    operazioni insieme invece di 1, le eccezioni fuori dal gestore, la voce tolta al primo clic, nessuna traccia.
    ⚠️ Il doppio clic in bUnit si prova su DUE righe: il secondo clic sullo stesso tasto trova il gestore già
    rimpiazzato dal disegno (le lambda in un `foreach` cambiano id a ogni render), dal vivo no.
    Ui 1789 → **1796**, Infrastructure 1756 → **1757**, net8 e net10. **Codice comune**: `Vipi.Infrastructure` (`EfGlossaryStore`).
  - **Gruppo 3**: **U-065/U-081** (pannello release: «Differenze» senza sentinella né catch generale, e il
    ricarico del ciclo di vita con i tasti accesi) → `ToggleDiff` con la sentinella e la rete di `Run` (chiudere
    passa sempre, un diff già letto si riapre senza leggere); durante il ricarico del ciclo di vita `_busy` acceso,
    senza spegnere quello di un gesto già in volo. **U-198** (`IProssimoAiracService` fra i servizi «sicuri» del
    presidio, ma legge e scrive il database; Versioni lo prendeva dal circuito) → tolto dai sicuri; Versioni lo
    prende dallo scope proprio, la lettura del ciclo entrante e la programmazione in blocco passano dalla fila,
    sentinella su «Ricarica» e «Programma mancanti». **U-174** (ACC: il clic su una riga leggeva le aree dal
    circuito mentre un import scriveva; «Salva limiti (N)», anche da «Fine modifica», partiva sopra un import;
    la prima lettura senza rete) → guardia e catch su `TogglePick` e `SaveAllLimits` (con un import in volo le righe
    restano pendenti e il lock non si rilascia), rete sulla prima lettura. La parte Radioassistenze di U-174 era già
    chiusa da U-132.
  - **Test**: `ReleasePanelTests` (+1, il finto delle differenze esplode con «A second operation» se due letture si
    sovrappongono), `ScopeProprioDellePagineTests` (rosso naturale su Versioni appena tolto il servizio dai sicuri),
    `GestiDegliImportNonCadonoTests` (+2, presidio sul testo come per U-029: la pagina ACC tira una dozzina di
    servizi). Rossi sul codice di prima. Ui 1796 → **1799**, net8 e net10.
  - **Gruppo 4** (editor dello scalo): **U-066** (vSOP militare, radioassistenze: la ✕ passa l'indice e l'elenco
    si leggeva dentro la fila; il secondo clic di un doppio clic toglieva la riga DOPO) → la riga si sceglie al clic
    e si ritrova per chiave, anche per «sposta». **U-163** («+ Alternato»: nome cercato a IVAO fuori dal guardiano;
    l'avviso «ICAO sconosciuto» scritto prima del salvataggio lo cancellava il guardiano entrando) → tutto dentro un
    solo `GuardAsync`, avviso dopo il salvataggio; `EfAirportNameLookup` tratta il timeout di HttpClient e una
    risposta non JSON come «IVAO non risponde» (nome sconosciuto), un annullamento vero passa (**codice comune**
    `Vipi.Infrastructure`). **U-164** (scrittura di un campo di radioassistenza in fila ma fuori dal guardiano) →
    `GuardedAsync`. **U-165** («Crea vSOP militare» dall'editor d'aeroporto senza sentinella, fuori dal tornello) →
    sentinella e `Guarded`.
  - **Test**: `GestiDegliEditorDelloScaloTests` (5, presidio sul testo: nessun test monta i due editor, il guardiano
    ha i suoi test in `DocumentEditorShellTests`), `SezioneAlternatiTests` (+3: timeout e JSON → nome sconosciuto,
    annullamento vero che passa). Rossi sul codice di prima. Ui 1799 → **1804**, Infrastructure 1757 → **1760**.
  - **Gruppo 5**: **U-070 + U-169** (pannello dell'unione: scope proprio senza fila; entrare e uscire di modifica in
    fretta faceva partire un secondo ricarico sopra il primo; i gesti prendevano tre soli tipi di eccezione, e il
    tornello dell'editor che non dà il turno dopo 30 s — pensato proprio per questo pannello — usciva dal gestore)
    → `ScopeProprioCheAspetta`: ricarico del ciclo di vita in fila, fatto solo se la chiave è ancora quella, con una
    rete che azzera la chiave (il ridisegno dopo riprova); gesto e ricarico in fila, l'avviso all'host fuori; catch
    generale. Tolto da `SenzaAttesaNoto` della terza porta. **U-082** (Trasferimenti: la barra degli ACC leggeva il
    resolver nel markup; dopo che chiunque scrive un ACC la copia si rilegge dal database, dentro il render, sul
    DbContext del circuito) → campo `_accs` riempito all'apertura, e la scelta dell'ACC lo cerca lì.
  - **Test**: `PannelloUnioneUnGiroAllaVoltaTests` (2: tre ricarichi sovrapposti sul codice di prima, l'eccezione
    fuori dal gestore), `StationResolverPrewarmTests` (+1, più severo del precedente: nel markup di una pagina
    interattiva il resolver non si legge proprio, commenti esclusi). Rossi sul codice di prima. Ui 1804 → **1807**.
  - **Gruppo 6**: **U-192** (Struttura: cliccare un nodo, anche lo stesso, rileggeva la catena di ripiego e buttava
    quella che si stava scrivendo; «Fine modifica» rilasciava il lock con la catena non salvata) → lo stesso nodo non
    fa niente; con la catena non salvata cambiare nodo chiede prima («Scarta e cambia settore» / «Resta qui»);
    `BeforeRelease` della barra del lock risponde no e dice perché. **U-190**, parte Struttura: `Guarded` prende ogni
    eccezione, «Proponi» ha la sua rete. **U-048** (allegati: `TitleMaxLength` definito e mai usato, nota di versione
    senza tetto; un salvataggio rifiutato lasciava righe `Added` nel DbContext del circuito, e ogni salvataggio dopo
    cadeva con loro) → rifiuti in parole prima di scrivere (`TitoloTroppoLungo`, `NoteTroppoLunghe`,
    `NotaTroppoLunga`: **codice comune** `Vipi.Application`), `maxlength` sulle caselle, `ChangeTracker.Clear()` su
    un `DbUpdateException` come in `EfMediaStore` (**codice comune** `Vipi.Infrastructure`).
  - **Test**: `StrutturaUnaOperazionePerVoltaTests` (+3, più il doppio clic esistente che ora legge UNA volta: il
    secondo clic trova il nodo già scelto), `BibliotecaAllegatiSuDatabaseTests` (3, nuovo: un intercettore fa fallire
    il salvataggio e il contesto deve restare pulito). Rossi sul codice di prima. Ui 1807 → **1810**,
    Infrastructure 1760 → **1763**.
  - **Prova dal vivo** (copia del DB di sviluppo del clone, :5199, utente di sviluppo): `doppio-clic.js` su 17 pagine
    staff (Struttura, ACC, Aeroporti, Confinanti, Sorgenti, Trasferimenti, Da sistemare, Radioassistenze, Allegati,
    Spazi aerei, Audit, Diagnostica, Permessi, Chiavi API, Fraseologia, Compiti, Versioni LIBB) → nessun circuito
    caduto. Glossario: il cestino apre la domanda con la formula, la voce resta fino alla conferma, «Cancel» chiude.
    Struttura, con il lock: riga aggiunta alla catena di DAAA_CTR, clic sullo stesso nodo → niente, clic su
    DAAA_MIL_CTR → la domanda; «Resta qui» tiene la catena; «Fine modifica» → no e il perché; «Scarta e cambia
    settore» → DAAA_MIL_CTR scelto, «Applica» spento; poi «Fine modifica» rilascia. Nel log zero `fail:` e zero
    «second operation». ⚠️ **Trovato dal vivo e corretto**: il perché del «Fine modifica» negato compariva solo al
    gesto dopo — la barra del lock chiama un `Func`, non un `EventCallback`, e la pagina non si ridisegnava; ora
    `InvokeAsync(StateHasChanged)`, e scartando la catena l'avviso sparisce (test di comportamento al posto del
    presidio sul testo, rosso sul commit di prima). Il pannello non si disegnava (finestra dietro): verifiche lette dal
    DOM, non da screenshot. Su SQLite le chiamate «async» non cedono il turno: la corsa vera la provano i bUnit.
- ✅ **S31** lotto **L11 «Il resto», fetta E — import da testo/XLSX** della revisione 3 (via del committente il
  28-set). Perimetro: U-042, U-043, U-044, U-045, U-050 (import), U-178 («Incolla tabella» dei Trasferimenti), e i due
  ingressi da file AIP U-119, U-136. Il resto degli «altri ingressi» (U-041, U-047, U-135, U-137, U-138: rinomina,
  eliminazione, traduzione, immagini) va con la fetta F.
  - **Gruppo 1** (tetti dell'import, **codice comune** `Vipi.Application`): **U-043** (una riga di separatori vuoti
    in coda portava la proposta a righe × ventimila colonne) → `Griglia.Colonne` conta fino all'ultima cella non
    vuota. **U-043/U-050** (una cella in XFD passava il tetto T-022 del lettore, che conta le celle vere, e la proposta
    faceva 2000 × 16 384 celle) → tetto sulle celle della PROPOSTA (`CostruttoreProposta.MaxCelle`, 200 000, righe ×
    colonne vuote comprese), controllato prima di costruire; oltre, `Proposta.Guasto` in parole e l'anteprima non si
    mostra (`ImportaTabella` porta il motivo dove si leggono i guasti del file). **U-044** (la regola delle ancore
    degli alternati provava in tempo circa cubico gli spazi Unicode non ridotti: 1 600 spazi, 8 s misurati) →
    `NormalizzaSegni` riduce OGNI spazio Unicode (non l'a-capo), e la regex ha un tempo massimo di 200 ms (scaduto:
    la riga non si spezza). **U-045** (foglio e stringhe condivise in un DOM `XDocument` intero prima di ogni tetto) →
    lettura in streaming con `XmlReader` su un flusso che smette oltre i 32 MB decompressi MENTRE legge, tetto sulle
    stringhe condivise (`MaxStringheCondivise`), cartella di lavoro e relazioni con un tetto di 1 MB; un guasto
    lascia l'elenco dei fogli.
  - **Test**: `ImportPropostaTests` (+2), `ImportAncoreTests` (+2), `ImportXlsxTests` (+2: un milione di stringhe
    condivise rifiutate con meno di 100 MB allocati; una cella in XFD che il lettore accetta e la proposta rifiuta),
    `ImportaTabellaBarraTests` (+1). Tutti rossi sul codice di prima; i test dell'XLSX che c'erano passano uguali
    sulla lettura nuova. Application 3018 → **3024**, Ui 1810 → **1811**, net8 e net10.
  - **Gruppo 2**: **U-042** (import in coda con «la prima riga è l'intestazione»: le colonne incollate prendevano il
    posto di quelle della tabella e il pareggio tagliava TUTTE le righe; tre colonne su una tabella da quattro, e la
    quarta spariva) → la regola sta in `TabellaGenerica.Importa` (**codice comune** `Vipi.Application`), usata dai due
    editor che importavano allo stesso modo (`DocumentSectionsEditor`, `DocumentBlocksEditor`): in coda le righe che
    c'erano non si toccano, colonne = massimo fra le due, intestazioni sostituite solo a colonne uguali; sostituendo,
    come prima. **U-178** («Incolla tabella» dei Trasferimenti scriveva le clausole una per una: una riga rifiutata a
    metà lasciava salvate le precedenti, invisibili, e al nuovo invio entravano due volte) → `AddClausesAsync` nel
    servizio (valida TUTTE le righe prima, e il rifiuto dice quale) e nel repository (un solo `SaveChanges`: tutte o
    nessuna) — **codice comune** `Vipi.Application` (`IAgreementService`, `IAgreementRepository`) e
    `Vipi.Infrastructure`.
  - **Test**: `ImportInTabellaGenericaTests` (4, nuovo: rossi i due casi in coda con la regola di prima, scritta
    tale e quale nel metodo nuovo), `AgreementValidationTests` (+1, sul database: riga 2 oltre il tetto → niente
    scritto e il messaggio dice la riga; corretta, tre righe una volta sola), `FilaDeiTrasferimentiTests` (+1,
    presidio: la pagina non si monta nei test). Application 3024 → **3028**, Infrastructure 1763 → **1764**,
    Ui 1811 → **1812**.
  - **Gruppo 3** (file AIP, **codice comune** `Vipi.Application`): **U-119** (AirspaceConverter codifica gli
    apostrofi due volte e il parser XML ne toglie una: 32 volumi su 1 536 «VAL D&apos;AOSTA», in pagina e nella
    chiave naturale, e la ricerca di «VAL D'AOSTA» non li trovava) → `WebUtility.HtmlDecode` una volta sui campi
    `SimpleData` e sul `<name>`, negli spazi aerei e nelle radioassistenze; una «&» vera resta «&». ⚠️ La chiave
    naturale dei 32 volumi cambia (nessuno agganciato, dice la revisione), e quelli GIÀ salvati in produzione
    tengono il nome vecchio fino al prossimo caricamento dell'AIP: si ricarica `it.kmz` dopo il pacchetto.
    **U-136** («Confronta con l'AIP» apriva sempre il file in vigore come KMZ: dopo un caricamento `.kml`, nessuna
    radioassistenza letta e il rapporto le dava tutte per mancanti) → `AirspaceNavaidReader.Leggi(byte[])` sceglie il
    lettore dai primi byte («PK» = zip) e torna null se il file non si legge; la pagina lo dice
    (`Asp_NavUnreadable`, it/en) invece di un rapporto falso.
  - **Test**: `AirspaceKmlReaderTests` (+2), `NavaidAipReportTests` (+4: KML salvato letto come KML, KMZ come KMZ,
    file illeggibile → null, nome di radioassistenza decodificato). Rossi i quattro che il difetto tocca; KMZ e «&»
    vera passavano già e restano come controllo. Application 3028 → **3034**.
  - **Prova dal vivo** (copia del DB di sviluppo autorizzata dal committente, :5199, poi cancellata): Trasferimenti
    LIRR, accordo LIRR_ES_CTR ⇄ LIBB_ES_CTR, «Incolla tabella» di tre righe con la seconda oltre il tetto →
    «Row 2: The condition: 600 characters, the maximum is 500.», pannello aperto, nel database 50 clausole prima e
    50 dopo; corretta la riga e reinviato → «Imported 3 clauses», 53 clausole, ognuna delle tre una volta sola.
    «Confronta con l'AIP» sul KMZ in vigore → 218 righe di rapporto, nessun «file non leggibile». Nel log zero
    `fail:` e zero «second operation». ⚠️ Non provati a schermo: l'anteprima di «Importa tabella» con il rifiuto
    per troppe celle (nella copia nessun documento ha una tabella generica né un vSOP militare; la prova è il test
    bUnit sul componente vero) e la decodifica dei nomi AIP (i volumi salvati si rileggono solo ricaricando l'AIP).
- ✅ **S32** lotto **L11 «Il resto», fetta F — derivazioni e dati** della revisione 3 (via del committente il
  28-set). Perimetro: d08 (U-060, U-061, U-148…U-160), d10 (U-076…U-080, U-194, U-195, U-196), U-200 (d11) e il
  resto di d06 (U-041, U-047, U-135, U-137, U-138). Smistamento sul codice di `9a7dc868` con due agenti in sola
  lettura: **già chiuse** U-159 (= U-058, S27: la vLOA generata nasce bozza) e U-160 (= U-040/U-036, S25: canale
  a mano rifiutato sulle righe importate, righe «staccate»); **in parte** U-194 (la nota della promozione è di
  S30, resta la nota LVP) e U-080 (la nascita è di S27, resta la pubblicazione); **dubbia** U-078 (tre test verdi
  dicono il contrario del meccanismo: si decide eseguendoli).
  - **Scelte del committente** (28-set): U-060 la vIPI e la vLOA **continuano a stampare** l'accordo verso un ente
    sparito, e parte una voce «da rivedere» per chi lo possiede; U-077 la passata del pubblico di catalogo gira
    **un'ultima volta** e poi un timbro la spegne; U-135 le frequenze collegate a un settore eliminato sono **da
    rivedere** (non bloccano), ripieghi e agganci AIP si tolgono nella stessa transazione; U-080 una **passata
    d'avvio** rimette il puntatore ai documenti pubblicati che non l'hanno (oggi la vLOA 65).
  - **Gruppo 1** (editor degli accordi, **codice comune** `Vipi.Application` e `Vipi.Infrastructure`): **U-154**
    (la barra «in blocco» scriveva la condizione senza il tetto delle colonne, e poteva svuotarla a una clausola
    «in ogni caso», che il pannello non salverebbe) → `SetConditionAsync` passa dagli stessi tetti di
    `ValidateClause`, il repository rifiuta la condizione vuota su una «in ogni caso» PRIMA di toccare le righe
    tracciate, `maxlength` sul campo della barra. **U-061** (eliminare una variante scioglie il gruppo rimasto di
    una; «Annulla» rimetteva l'eccezione a profondità 1 accanto a una capofila fuori dal gruppo, e il controllo
    dell'outline la rifiutava DOPO averla salvata) → la foto dell'eliminazione porta anche la posizione delle
    sorelle (`AgreementOutlineRestore.SorelleDi`, una regola sola per la riga e per il blocco), il ripristino la
    rimette a chi è ancora fuori da ogni gruppo, e l'outline si controlla in memoria prima di scrivere — anche nel
    ripristino di un accordo o di una sezione, che prima restavano salvati con l'orfano dentro.
  - **Test**: `AgreementValidationTests` (+2), `AgreementRepositoryTests` (+3, e il test dell'outline rotto ora
    chiede che non resti scritto niente), `FilaDeiTrasferimentiTests` (+2, presidio: la pagina non si monta nei
    test). Rossi sul codice di prima (U-061 con la firma nuova e le sorelle ignorate). Infrastructure 1764 →
    **1769**, Ui 1812 → **1814**, net8 e net10.
  - **Gruppo 2** (giro della deriva e anagrafica, **codice comune** `Vipi.Application` e `Vipi.Infrastructure`):
    **U-156/U-200** (ogni giro decide su un insieme letto all'inizio e riconcilia alla fine: il notturno e quello
    dopo le modifiche si chiudevano le righe a vicenda, e la riconciliazione di una pubblicazione arrivata a metà
    giro veniva disfatta — «da ripubblicare» su un documento appena pubblicato) → `ImpactDriftUseCase` un giro
    alla volta in tutto il processo (semaforo statico: ogni giro vive nel suo scope); la pubblicazione aspetta il
    giro in corso e richiude dopo di lui. Vale per un processo solo, che è il deploy di oggi. **U-157** (il canale
    è nell'identità, e il documento cita per identità: cambiarlo su una riga citata la faceva sparire in silenzio
    dalle tabelle militari) → `SetChannelAsync` rifiuta come l'eliminazione (`NavaidWrite.Citata`, in coda
    all'enum), e le due pagine lo dicono (`Nav_ChannelCited`, it/en). Scelta del Sito: rifiutare, non riscrivere
    le citazioni — è la regola che l'eliminazione ha già. Il resolver che scarta in silenzio una chiave non
    trovata resta com'è: con la porta chiusa non se ne creano di nuove.
  - **Test**: `ImpactDriftTests` (+2, un giro trattenuto a metà con un `TaskCompletionSource` nel finto),
    `SezioneRadioassistenzeTests` (+1), `PaginaRadioassistenzeTests` (+1). Rossi sul codice di prima.
    Infrastructure 1769 → **1772**, Ui 1814 → **1815**.
  - **Gruppo 3** (frasi e tabelle dei coordinamenti, **codice comune** `Vipi.Application`): **U-153** (il codice
    del mittente si ometteva se le sue LETTERE stavano nel nome: la «N» di DTTC_N_CTR dentro «TUNIS») → si omette
    solo se il nome lo porta come parola. ⚠️ Effetto visibile: il mittente «Athinai Radar West» (codice W) ora è
    «Athinai Radar West W», la forma che il ricevente aveva già — un lato e l'altro con la stessa regola; il
    file approvato della caratterizzazione cambia su quelle 20 righe. **U-152** (ponte Aurora: la condizione
    della capofila non pesava sulle eccezioni) → si valuta la riga e ogni antenato, vince l'esito peggiore; oggi
    il ponte è spento, la regola è pronta per quando si riaccende. **U-149** (in una tabella mista la capofila
    veniva dalla prima riga e nominava un ricevente solo) → capofila solo se tutte le righe dicono la stessa,
    altrimenti le frasi distese (scelta del Sito: la regola che la tabella ha già senza capofila). **U-155** (la
    vLOA leggeva gli accordi di ciascuna ACC, e un accordo di confine entrava due volte; il collasso lo
    nascondeva, ma senza punti scriveva «, ») → gli accordi si tolgono dai doppioni per Id PRIMA di espanderli, e
    il collasso non accoda un punto vuoto o già detto.
  - **Test**: `CoordinationSentenceComposerTests` (+1), `TransferMatcherTests` (+1), `CoordTableTests` (+2),
    `VloaOrdineFrequenzeTests` (+1, servizio vero su SQLite), `CoordinationCharacterizationTests` (file approvato).
    Rossi sul codice di prima. Application 3034 → **3036**, Infrastructure 1772 → **1773**, Ui 1815 → **1817**.
  - **Gruppo 4** (ciclo e snapshot delle derivate, **codice comune** `Vipi.Application`): **U-151** (una release
    programmata al ciclo entrante congela la vIPI dentro `ShapeReleaseContext.Capturing`, ma le SID/STAR fra i
    punti degli accordi si chiedevano al ciclo di OGGI) → `ProcedureReferenceResolver` legge il ciclo della
    cattura, se c'è (stesso scope del contesto); fuori, oggi come prima. **U-148** (una vIPI ACC pubblicata prima
    delle sezioni SCCAM/FIC: la vista rifiuta di derivarle, ma l'assemblatore le accodava lo stesso, e la pagina
    pubblica — e dopo S27 anche l'anteprima di release — mostrava due sezioni «Nessun settore») → dallo snapshot
    le sezioni di `AccDocumentAssembler.SoloSePubblicate` non si accodano; nella bozza sì, come prima. Scelta del
    Sito: nasconderle, la regola che il commento della vista aveva già scritto.
  - **Test**: `ProcedureReferenceResolverTests` (+1), `AccDocumentAssemblerTests` (+1). Rossi sul codice di
    prima (U-151 con la correzione spenta). Application 3036 → **3038**.
  - **Gruppo 5** (passate d'avvio e pubblicazione, **codice comune** `Vipi.Application` e `Vipi.Infrastructure`,
    tocca `Vipi.Hosting`): **U-076** (il passo delle LVP «subito dopo le Procedure generali» era un invariante e
    non un trasloco: a ogni consegna disfaceva il riordino dell'editor, da S24 anche nella pubblicata) → le LVP si
    spostano solo insieme al trasloco delle regole piste, cioè sui documenti col vecchio indice del 12-set.
    **U-077** (il pubblico di catalogo rimetteva «piloti» a ogni consegna, anche nelle archiviate) → un'ultima
    volta e poi il timbro `ImportCategories.PubblicoDiCatalogo` la spegne (scelta del committente): ⚠️ un «per
    tutti» scelto dopo l'ultima consegna si ribalta quest'ultima volta. **U-195** (la chiave «purpose» data a
    ogni radice libera «Purpose», anche con la sezione di catalogo già presente) → una sola per versione.
    **U-080** (la pubblicazione archiviava solo la versione del puntatore: un documento «Published» senza
    puntatore — la vLOA 65 — ne avrebbe tenute due «Published») → `PublishAsync` e `PublishWorkingVersionAsync`
    archiviano ogni altra pubblicata; e la passata d'avvio `RestorePublishedCurrentVersionAsync` (scelta del
    committente) rimette il puntatore ai documenti pubblicati con una sola versione pubblicata — con due non
    indovina. Dati toccati al primo avvio: il puntatore della vLOA 65; l'ultimo giro del pubblico di catalogo.
  - **Test**: `ReconcileAirportSectionsTests` (+1), `IndiceDelSodTests` (+1), `DocumentMaintenanceTests` (+2),
    `EditingRepositoryTests` (+1), `ReleaseRepositoryTests` (+1). Rossi sul codice di prima (la passata nuova con
    un corpo vuoto). Infrastructure 1773 → **1779**; Hosting 68 invariato.
  - **Gruppo 6** (scritture che cadono, **codice comune** `Vipi.Application`, `Vipi.Infrastructure`, `Vipi.Domain`):
    **U-078 FALSA** — un `false` scritto alla nascita arriva nella colonna nonostante `HasDefaultValue(true)`:
    riletto da un SECONDO contesto (il default del database è `true`, quindi è stato scritto). Resta la prova
    come presidio (`AccEsteroNasceSpentoTests`). **U-079** (un ATIS con troppe piste superava i 32 caratteri di
    `AtcSessionRunways`, e la riga non salvata restava «Added» nel contesto del giro: il salvataggio del traffico
    di tutta la divisione cadeva con lei, a ogni giro) → oltre `AtisRunways.MaxLunghezza` (la stessa costante
    della colonna) il parser non dice niente — scelta del Sito, la regola del parser «meglio niente che
    indovinare» —, e `AppendRunwayAsync` stacca la riga se il salvataggio cade. **U-194** (la nota LVP senza tetto
    sulla colonna da 2000) → `AirportLvpMinima.NotaMassima` nel modello, nel servizio (frase) e nel campo
    (`maxlength`); la nota della promozione era già di S30. **U-196** (dentro una transazione un salvataggio
    caduto e catturato buttava anche le famiglie dei salvataggi già riusciti: alla conferma il giro della deriva
    non riceveva niente) → `SegnalaModificheInterceptor` tiene due insiemi, «in volo» e «riuscite»: chi cade
    butta solo le sue.
  - **Test**: `AccEsteroNasceSpentoTests` (+1, verde anche prima: è la prova che U-078 non c'è), `AtisRunwaysTests`
    (+1), `PisteInUsoTests` (+1), `AirportLockGuardTests` (+1), `SegnalaModificheInterceptorTests` (+1),
    `EditorLvpTests` (+1, nuovo). Rossi sul codice di prima gli altri cinque. Application 3038 → **3039**,
    Infrastructure 1779 → **1783**, Ui 1817 → **1818**.
  - **Gruppo 7** (immagini, **codice comune** `Vipi.Infrastructure`): **U-137** (sostituire o togliere l'immagine
    di un blocco lasciava la vecchia nel deposito, fuori dalla quota e mai ripulita) → `UpdateBlockAsync` libera
    le foto che il blocco non cita più, dalla stessa porta della cancellazione (`DeleteOrphansAsync` ricontrolla
    tutti i posti: una foto citata altrove resta). Gemello trovato nel giro: l'**intro di pagina**
    (`EfPageIntroStore`) aveva la stessa perdita, chiusa allo stesso modo. **U-138** (la pulizia controllava le
    citazioni e POI cancellava: una foto ricaricata in mezzo — il deposito deduplica per sha, niente riga nuova —
    e citata in un blocco spariva da sotto) → dopo la cancellazione si ricontrolla, e una foto tornata in uso si
    rimette coi byte ancora in mano. Resta scoperto solo un blocco salvato DOPO il secondo controllo con una foto
    caricata PRIMA della cancellazione: millisecondi contro i minuti di prima. Senza migrazione (scelta del Sito:
    niente colonna «ultimo uso»).
  - **Test**: `MediaMaintenanceTests` (+2; U-138 con un intercettore che cita la foto nell'istante del DELETE),
    `IntroDiPaginaTests` (+1). Rossi sul codice di prima. Infrastructure 1783 → **1786**.
  - **Gruppo 8** (catalogo dei settori, **codice comune** `Vipi.Application` e `Vipi.Infrastructure`): **U-041**
    (la rinomina di un callsign lasciava indietro gli agganci AIP, che si risolvono per callsign: il settore
    tornava in silenzio alla forma di IVAO) → `EfCallsignRenameService` riscrive `SectorAirspaceBindings.Callsign`
    e, scelta del Sito, anche le scelte per callsign del profilo dei documenti (AoR e frequenze nascoste, ordine
    delle frequenze) con lo stesso riscrittore dei blocchi. **U-135** (eliminare un settore portava via in cascata
    le frequenze d'aeroporto collegate senza dirlo né marcare il documento dello scalo, e lasciava appesi ripieghi
    e agganci AIP) → i fatti del settore contano i tre legami; il piano dice le frequenze «da rivedere» (scelta
    del committente: non bloccano) e marca il documento dello scalo, e nomina ripieghi e agganci, che
    l'esecuzione toglie nella stessa transazione. `SectorFacts` cresce con tre parametri in coda, con default:
    i costruttori di prima restano validi.
  - **Test**: `RinominaSettoreTests` (+1), `DeletionRepositoryTests` (+1, fatti + piano + esecuzione). Rossi sul
    codice di prima. Infrastructure 1786 → **1788**.
  - **Gruppo 9** (traduzione, **codice comune** `Vipi.Application` e `Vipi.Infrastructure`): **U-047** (il lotto
    verso Azure si tagliava a 50 testi e non ai 50 000 caratteri per richiesta: 50 testi lunghi facevano un 400,
    guasto definitivo del giro) → il lotto si chiude al primo dei due tetti (`AzureOptions.MaxCaratteriPerChiamata`,
    45 000: un margine per il corpo JSON); un testo da solo oltre il tetto parte da solo. Scelta del Sito: niente
    salvataggio parziale dei lotti riusciti — cambierebbe il contratto del giro, e il conto dei lotti pagati
    (T-045) esce già.
  - **Test**: `AzureTranslationEngineTests` (+1, un finto che fa come Azure: 400 oltre i 50 000). Rosso sul codice
    di prima. Infrastructure 1788 → **1789**.
  - **Gruppo 10** (proiezione e confinanti, **codice comune** `Vipi.Application` e `Vipi.Infrastructure`):
    **U-150** (un settore disattivato — nascosto, o con l'ACC nascosto — teneva la frequenza del giorno in cui era
    uscito dal giro, e vIPI e frequenze collegate degli scali la leggono ancora) → la proiezione la aggiorna dal
    catalogo intero senza riattivarlo. ⚠️ Dati al primo avvio: i settori disattivati (Barca, Pioppo, Legion…)
    prendono la frequenza di catalogo; dove differisce da quella congelata, la deriva chiede di ripubblicare.
    **U-158** (tre definizioni di «settori confinanti»: la vLOA per geometria, la ricerca dei documenti da
    avvisare sull'elenco fermo all'ultimo import, e un terzo elenco nella coppia che nessuno leggeva) → una regola
    sola, `VloaConfinanti.Calcola` (geometria di oggi, la stessa soglia), usata dalla vLOA e dalla ricerca, che
    tiene l'elenco solo come «oppure» (un settore sparito non ha più il poligono); tolti i due campi morti e il
    loro ripiego sul catalogo. **U-060** (accordo verso un ente sparito: la vIPI lo stampava, la vLOA lo toglieva,
    e alla controparte non arrivava niente) → scelta del committente, **si stampa e si segnala**: la vLOA tiene
    nei coordinamenti anche i settori disattivati, e sparizione e nascondimento avvisano anche i documenti
    della controparte degli accordi (il suo documento o quello dello scalo, la vIPI ACC del suo centro, la vLOA
    della coppia). Un riparentamento no: non cambia la frase. ⚠️ Non fatto: il genere «controparte sparita» fra
    le lacune della pagina Trasferimenti (`AgreementGaps`) — la segnalazione basta a portare l'editor
    all'accordo; resta un'idea, non un difetto.
  - **Test**: `SectorProjectionTests` (+1), `DocumentImpactLookupTests` (+2), `VloaOrdineFrequenzeTests` (+1).
    Rossi sul codice di prima. Infrastructure 1789 → **1793**.
  - **Chiusura**: suite intere verdi net8 e net10 — Application **3039**, Infrastructure **1793**, Ui **1818**,
    Hosting **68**, E2E **453** (net10); CI verde su tutti e dieci i commit. **Prova dal vivo** (copia del DB di
    sviluppo autorizzata dal committente, :5199, poi cancellata): all'avvio il timbro `PubblicoDiCatalogo` è
    scritto (U-077, l'ultimo giro è passato); Trasferimenti LIBB, gruppo LGKF di due varianti — eliminata la
    seconda il gruppo si scioglie, «Undo» lo ricompone (nel database gruppo 1 su tutte e due le righe, U-061);
    il campo «free condition» della barra in blocco porta `maxlength=500` (U-154); editor LIRF, «Declare minima» →
    la nota LVP porta `maxlength=2000` (U-194); vIPI ACC LIBB e vLOA LIBB ↔ LGGG si aprono senza errori, nessuna
    sezione «Nessun settore» e nessuna cella «, ». Nel log zero `fail:` e zero «second operation». ⚠️ Non
    provati a schermo: il canale di una radioassistenza citata (U-157: nella copia nessun vSOP militare, la
    prova è il test sul database e il bUnit della pagina), la vLOA 65 e il suo puntatore (non c'è nella copia),
    e le segnalazioni U-060 (richiedono una sparizione dal catalogo: la prova è il test d'integrazione).
- ✅ **S33** lotto **L11 «Il resto», fetta G — dominio aeronautico** della revisione 3 (via del committente il
  28-set; stesso ramo, un unico caricamento con S9…S32). Perimetro: d13 aperte, U-214…U-230 (17 voci; U-015 e
  U-089…U-095 già chiuse in L8/L2). Smistamento sul codice di `5728ffd6` con due agenti in sola lettura:
  **già chiusa** U-216 (S22/U-015: `AirportViewFormat.TlAdesso` dà «—» senza QNH; resta «una funzione sola»,
  che si chiude con U-227); **da una scelta del committente** U-214 (vento ignoto e regole piste), U-217 (ATZ
  in AGL), U-219 (aeroporti gestiti da un APP); le altre ancora vere. La prova rossa del registro per U-223 era
  sbagliata (vento 250 sulla 163 è di prua): quella giusta è 070/15 sulla «16» di rotta vera 163.
  - **Scelte del committente** (28-set): U-214 senza vento noto (METAR assente, NIL, «/////KT», scaduto) le
    regole piste **non decidono**: nessuna pista, «—»; VRB sopra i 2 kt conta come vento ignoto. U-217 le quote
    AGL delle ATZ si alzano dell'elevazione dello scalo **nelle statistiche e nel 3D**. U-219 un `_APP` gestisce
    gli scali delle **TWR figlie nell'albero** dei settori proiettato. U-218/U-228 lo storico si rifà con una
    **passata d'avvio una tantum** (turni dell'anno ricalcolati, giorni aeroporto già consolidati rimessi in
    coda), poi un timbro la spegne.
  - **Gruppo 1** (TAF, **codice comune** `Vipi.Application`): **U-215** («PROB30 TEMPO periodo» apriva una riga
    PROB vuota «dall'inizio della validità» e poi un TEMPO senza probabilità) → il TEMPO subito dopo un PROB
    senza periodo né gruppi eredita la probabilità, niente riga vuota; il meteo dello scalo lo scrive
    «PROB30 TEMPO». Un «PROB40 periodo» da solo resta un gruppo PROB.
  - **Test**: `WeatherParsingTests` (+2). Rosso sul codice di prima (3 segmenti invece di 2). Application
    3039 → **3041**.
  - **Gruppo 2** (QFE, **codice comune** `Vipi.Application`): **U-226** (il QFE del vAWOS usava la retta dei
    27 ft/hPa «perché gli scali italiani sono tutti sotto i 1 500 ft», premessa falsa: 2–4 hPa di errore sugli
    scali in quota) → pressione dell'atmosfera standard all'altezza della soglia, `q·(1 − 6,8756·10⁻⁶·h)^5,2559`.
    In pianura non cambia niente (1013 a 81 ft resta 1010).
  - **Test**: `AwosCompositionTests` (+1: 990 hPa a 1796 ft → 927, la retta dava 923). Rosso sul codice di
    prima. Application 3041 → **3042**.
  - **Gruppo 3** (pannello vento del vAWOS, solo Ui): **U-225** (con vento calmo o VRB le caselle CROSS e TAIL
    dicevano «00» al primo disegno e «--» dal primo aggiornamento del JavaScript) → traverso e coda passano in
    `AwosTesto.Componenti`, che con vento assente, calmo o variabile non dà componenti; la casella scrive «--»
    come il JavaScript.
  - **Test**: `AwosVentoTests` (nuova, +4). Rosso con la logica di prima spostata tale e quale (VRB e calmo
    davano «00»). Ui 1818 → **1822**.
  - **Gruppo 4** (motore delle piste, **codice comune** `Vipi.Application`): **U-223** (regole e ripiego
    misuravano coda e traverso sull'ident×10, il pannello vento del vAWOS sulla rotta vera dell'anagrafica: su
    una «16» di 163° un 070/15 dava coda 0 alla regola e «TAIL 01» sul quadro) → `Suggest`, `EvaluateRules` ed
    `ExplainRules` prendono le rotte vere (`RunwayRow.Rotte`, `RwEdit.Rotte`; senza rotta si ripiega
    sull'ident×10) e tutti e cinque i posti che decidono la pista le passano: vAWOS, vIPI e vSOP (i loader ora
    leggono sempre l'anagrafica: la rotta è un dato fisico e la sezione Piste non la porta — scelta del Sito,
    niente campo nuovo nello snapshot, che avrebbe fatto sembrare da ripubblicare ogni aeroporto), vista
    rapida, elenco aeroporti, banco di prova dell'editor. **U-224** (con tre parallele gli arrivi andavano
    sulla «C», perché «16C» < «16L» in ordine alfabetico) → le parallele si riconoscono dal numero dell'ident (con
    le rotte vere 16L e 16R possono differire di un grado) e si ordinano per lato: arrivi a sinistra, partenze a
    destra, la centrale nel mezzo.
  - **Test**: `WeatherParsingTests` (+4: tre parallele, regola sulla rotta vera, ripiego sulla rotta vera,
    parallele a un grado di differenza), `AwosCompositionTests` (+1, il percorso del vAWOS). I primi tre rossi
    col solo parametro aggiunto e non usato; il quarto è la guardia del raggruppamento. Application 3042 →
    **3047**.
  - **Gruppo 5** (vento ignoto, **codice comune** `Vipi.Application`): **U-214** (senza vento noto — METAR
    assente, NIL, «/////KT», scaduto oltre i 90 minuti — il motore lo trattava come calmo e vinceva la prima
    regola «asciutta»: col METAR scaduto il vAWOS proponeva una pista che U-092 aveva promesso di non proporre;
    idem il VRB sopra i 2 kt) → scelta del committente, **le regole non decidono**: verdetto nuovo
    `RuleVerdict.NoWind`, `RunwaySuggestion.VentoNoto` dice quando il vento basta (calmo sì, direzione misurata
    sì, VRB sopra i 2 kt no), e i quattro posti che leggono un METAR la passano (vAWOS, vIPI/vSOP, vista rapida,
    elenco aeroporti). Il ripiego sul vento non cambia: senza direzione non proponeva già niente. Il banco di
    prova dell'editor lascia il vento noto (lo batte chi prova); la scritta «vento non noto» c'è in it/en.
  - **Test**: `AwosCompositionTests` (+6: NIL, «/////KT», METAR assente, VRB05 → nessuna pista, rossi sul
    codice di prima; 00000KT e VRB02 → la regola vale), `WeatherParsingTests` (+1, il verdetto del motore).
    `PistaMaiUsareTests.Una_regola_che_nomina_la_soglia_esclusa_continua_a_valere` passava un METAR nullo per
    comodità, cioè proprio il comportamento tolto: ora ha un vento calmo, e prova ancora le esclusioni.
    Application 3047 → **3054**.
  - **Gruppo 6** (TA e TL del vAWOS, **codice comune** `Vipi.Application`): **U-227** (il vAWOS prendeva TA e fasce
    TL dall'anagrafica viva, mentre documento e vista rapida mostrano la sezione congelata: una modifica non
    pubblicata cambiava il quadro pubblico) → estensione diretta della scelta del 17 settembre già applicata a
    regole, LVP e soglie escluse: `PisteDecisive.Transizione` porta la sezione congelata, e senza si proietta la
    tabella viva come fa il documento. Con lui si chiude il resto di **U-216** («una funzione sola»): il TL
    «adesso» ha una regola sola, `LivelloDiTransizione.Adesso` in `Vipi.Application`, che usano vAWOS, vista
    rapida e sezione del documento; `AwosComposition.TransitionLevel` (la seconda regola, sui numeri) è tolta e
    `AirportViewFormat.QnhRowMatches` delega.
  - **Test**: `PisteDalPubblicatoTests` (+2: la transizione congelata arriva, senza non si inventa; sul codice di
    prima non compilano, il campo non c'era), `AwosCompositionTests` (i due test del TL passano dalla funzione
    unica). Application 3054 → **3056**.
  - **Gruppo 7** (convertitore, i numeri, **codice comune** `Vipi.Application`): **U-220** («N-41.99» o «-41.99N»
    diventavano latitudine sud senza avvisi) → segno ed emisfero insieme fanno un token fuori intervallo, che si
    segnala; il segno da solo resta la forma di sempre per sud e ovest. **U-221** («45,4642, 9,1900»: decimali
    all'italiana con la coppia separata da «, » si spezzavano in quattro numeri) → dopo la conversione dei
    decimali le virgole rimaste valgono da separatore se sono tutte seguite da uno spazio.
  - **Test**: `CoordinateParserTests` (+4, tre rossi sul codice di prima; il quarto è la guardia del segno
    senza emisfero). Application 3056 → **3060**.
  - **Gruppo 8** (convertitore, il JSON, **codice comune** `Vipi.Application`): **U-222** (un GeoJSON `Feature` o
    `FeatureCollection` non si riconosceva: `PolygonGeometry` in un oggetto cerca solo `points/coordinates/…` in
    cima, usciva vuoto e il testo cadeva nel lettore a righe, lat/lon invertite) → `GeoJsonReader` nuovo, solo
    per il convertitore: `Feature`, `FeatureCollection`, `Polygon`, `MultiPolygon`, un'area per poligono, il
    nome da `properties.name`, i buchi scartati e segnalati come nel KML. `PolygonGeometry` resta com'è per i
    cataloghi (un anello per settore, misurato). **U-229**, metà JSON (un numero oltre il double, «1e999»,
    faceva lanciare `GetDouble` con una `FormatException` che il `catch (JsonException)` non prende, fino alla
    pagina) → `TryGetDouble` e valori finiti, il resto si scarta; sui numeri buoni AoR e statistiche non
    cambiano (Infrastructure 1793 verde).
  - **Test**: `CoordinateParserTests` (+6: Feature, FeatureCollection con MultiPolygon, buco, tre forme con
    «1e999»; tutti rossi sul codice di prima). Application 3060 → **3066**.
  - **Gruppo 9** (convertitore, il testo AIP, **codice comune** `Vipi.Application`): **U-229**, metà segnaposto
    («⟦R3⟧» scritto nel testo passava per un segnaposto del raggio e indicizzava un raggio che non c'era:
    `ArgumentOutOfRange` fino alla pagina) → le parentesi del segnaposto arrivate col testo si tolgono, e
    l'indice si controlla. **U-230** (un arco senza verso si disegnava orario in silenzio, e il verso scritto
    dopo il centro — «… centred on X anti-clockwise till point Y» — si perdeva) → il verso detto mentre l'arco
    aspetta centro o fine vale per quell'arco; senza verso si disegna ancora orario (scelta del Sito: un arco
    serve) ma si segnala come arco incompleto, «verso». Carta F1 §5 aggiornata.
  - **Test**: `AipGeometryReaderTests` (+4: arco senza verso, verso dopo il centro, due segnaposto a mano;
    tutti rossi sul codice di prima). Application 3066 → **3070**.
  - **Gruppo 10** (statistiche, turni e movimenti, **codice comune** `Vipi.Application`, `Vipi.Infrastructure`,
    `Vipi.Hosting` avvio): **U-218** (una riconnessione che si sovrapponeva di pochi secondi alla caduta — la
    sorgente chiude la sessione in ritardo — restava un turno a parte per sempre; e dal vivo una nota ancora
    aperta non più in frequenza non cedeva mai il turno) → `AtcShiftGrouper.Sovrapposizione` (5 minuti: oltre è
    una doppia connessione), la stessa tolleranza in `AtcSessionSync`, e la nota aperta che non è più in
    frequenza vale chiusa al suo ultimo avvistamento, come la chiude quel giro stesso. **U-228** (il
    consolidamento giornaliero degli aeroporti riconosceva lo stesso volo dal piano di volo, e alla
    riconnessione il pilota ne deposita uno nuovo: due arrivi; e del gruppo teneva il primo pezzo, per un
    arrivo la caduta a metà volo) → identità callsign + partenza + arrivo + verso, a pezzi distanti meno di
    3 ore; l'arrivo è il pezzo visto per ultimo, la partenza quello collegato per primo. Il riempimento a
    posteriori (U-094) non usa questa funzione. **Storico** (scelta del committente): passata d'avvio una tantum
    `IStatsMaintenance.RifaiStoricoAsync`, registro `StoricoStatistiche` — turni degli ultimi 400 giorni
    ricalcolati, giorni aeroporto già consolidati **rimessi in coda** (non cancellati: `FetchedUtc` torna al
    giorno stesso, e il consolidamento notturno li riprende dalla sorgente dal più recente, un blocco alla volta;
    un giorno che la sorgente non dà più resta col conto di prima).
  - **Test**: `AtcShiftGrouperTests` (+2), `AtcSessionSyncTests` (+2), `AirportCoverageTests` (+3); rossi sul
    codice di prima tranne le due guardie (sovrapposizione lunga, stesso callsign a ore di distanza).
    `StoricoStatisticheTests` (nuova, +1: turni ricuciti, giorno rimesso in coda con la riga intatta, seconda
    volta niente). Application 3070 → **3077**, Infrastructure 1793 → **1794**, Hosting 68.
  - **Gruppo 11** (aeroporti gestiti da un APP, solo `Vipi.Infrastructure`): **U-219** (per un `_APP` le
    statistiche accreditavano il solo ICAO del callsign: `LIBD_CS0_APP` non gestiva mai Brindisi) → scelta del
    committente, **l'albero**: gli si accreditano anche gli scali che hanno lui come padre di copertura
    (`Airport.ParentCallsign`, il campo della Struttura), figli diretti, albero di oggi come per i poligoni
    d'area; si calcola a ogni lettura, quindi cambia anche i numeri passati, niente da ricalcolare. Misurato
    sulla copia del DB di sviluppo (28-set): 31 scali su 93 hanno un padre, e tutti e 31 sono un `_APP`; gli
    altri restano al solo prefisso, come prima. ⚠️ Fuori dalla voce, e non fatto: la copertura
    del consolidamento giornaliero (`EfAirportTrafficRollupStore`) usa ancora il solo prefisso — con
    `LIRF_PN1_APP` in linea conta coperto LIRF e non LIRA.
  - **Test**: `AtcStatsQueriesTests` (+1, rosso sul codice di prima: solo LIBD). Infrastructure 1794 →
    **1795**.
  - **Gruppo 12** (quote AGL, **codice comune** `Vipi.Application`, `Vipi.Infrastructure`): **U-217** (le quote
    AGL delle ATZ si leggevano come AMSL: una torre «GND–1500 FT AGL» su un campo a 1050 ft rivendicava il cielo
    fino a 1500 ft sul mare, 450 sopra la pista, e il 3D la disegnava lì) → scelta del committente, **statistiche
    e 3D**: il risolutore delle forme mette sulla forma l'elevazione dello scalo del settore
    (`SectorShape.ElevazioneFt`), il catalogo dei volumi la passa (`SectorVolumeRow.ElevazioneFt`), e
    `ShapePart.QuoteAmsl` è la regola sola che usano attribuzione del traffico e proiezione AoR. Carta refactor
    15 §3i aggiornata. Nessun dato storico cambia (0 sessioni su quei callsign, misurato dall'audit). ⚠️ Nei
    documenti: le sezioni AoR derivate degli scali con un'ATZ in AGL cambiano banda, e la deriva può chiedere di
    ripubblicarle — è il dato corretto.
  - **Test**: `SectorVolumeMapTests` (+1), `SectorVolumeTests` (+1, la mappa), rossi coi soli campi aggiunti e
    non usati; `SectorShapeResolverTests` (+1, l'elevazione arriva dalla porta unica). Application 3077 →
    **3079**, Infrastructure 1795 → **1796**.
  - **Chiusura**: suite intere verdi net8 e net10 — Application **3079**, Infrastructure **1796**, Ui **1822**,
    Hosting **68**, E2E **453** (net10); CI verde sui commit dei gruppi. Nessuna migrazione, `deploy/` no.
    **Prova dal vivo** (copia del DB di sviluppo autorizzata dal committente, :5199, poi cancellata): all'avvio la
    passata una tantum scrive «642 sessioni con il turno corretto, 22 725 giorni aeroporto rimessi in coda» (più
    dei ~282 turni stimati dall'audit: il ricalcolo sistema anche le chiavi provvisorie lasciate dal backfill);
    vAWOS LIRF col METAR di prova — VRB05KT: CROSS/TAIL «--» e «no runway in use», 00000KT: «--» già
    nell'HTML prerenderizzato (prima «00»), 16012KT: pista dal vento 16R partenze · 16L arrivi, TL FL70; banco
    di prova dell'editor LIRF: ripiego 16R/16L sulle rotte vere; vIPI LIBD si apre (senza METAR nessuna pista in
    uso). Nel log zero `fail:` e zero «second operation». ⚠️ Non provati a schermo: l'etichetta «PROB30 TEMPO»
    (a sorgenti spente non c'è nessun TAF; la prova è il test del parser), il QFE (pannello EXT. DATA; test
    d'unità), il 3D di un'ATZ in AGL (test sulla proiezione e sul risolutore). ⚠️ In produzione, dopo il
    pacchetto: i giorni aeroporto rimessi in coda li riprende il consolidamento notturno un blocco alla volta,
    dal più recente — l'arretrato si svuota in più notti.
- ✅ **S34** lotto **L11 «Il resto», fetta H — carte e commenti falsi** della revisione 3 (via del committente il
  28-set; stesso ramo, un unico caricamento). Il registro non assegna le voci alle fette: smistate con due agenti in
  sola lettura **tutte le 52 aperte** sul codice di `4532ba78`. **Già chiuse sotto altri numeri**: U-067 (= U-077,
  S32), U-068 (= U-076, S32), U-069 (= U-108, S12; resta un catch mancante in `ApriAsync`), U-182 (= U-019, S28),
  U-244 (= U-137, S32), U-250 (S10, il timbro conta già il traffico). **In parte**: U-115 (da U-103), U-176 (da
  U-154). **I** (migrazioni all'avvio): U-096, U-097, U-100. **Altro**, che non sta in nessuna fetta: 34 voci —
  scelta del committente, **fette nuove J…M** dopo I (J editor documenti, K pagine admin, L JS e pubblico,
  M identità e il resto).
  - **Scelte del committente** (28-set): U-112 la guardia dell'identità di sviluppo diventa **una guardia vera**;
    U-122 **Render non si usa più**.
  - **Codice e commenti** (**codice comune** `Vipi.Application`, `Vipi.Infrastructure`, `Vipi.Hosting`, `Vipi.Host`):
    **U-191** (`ChangeKind`/`_kindEpoch` in Trasferimenti descrivevano una tendina del tipo che non esiste: nessun
    markup, nessun chiamante) → tolti. **U-172** (il commento della riconciliazione del VFR diceva «non la vIPI
    ACC» e due righe sotto la si trattava) → dice il vero. **U-247** («Sposta in…» aveva il tetto di profondità 3,
    mentre `DocumentSection.MaxDepth` è 5 dal 16-set e il repository accetta fino a lì; e il commento diceva
    «= MaxDepth») → il default è `DocumentSection.MaxDepth`. **U-235** (`Program.cs`: il filtro guardava solo il
    nome `StopTheHostException`, e il commento lo attribuiva a WebApplicationFactory, che da .NET 7 non lancia
    niente) → `HostAbortedException` (la lancia `dotnet ef`), il nome vecchio come ripiego, commento vero.
    **U-112** (nel Vipi.Host l'identità di sviluppo nasce solo in Development, quindi la guardia «dev identity
    fuori da Development» non scattava mai) → rifiuta anche l'identità di sviluppo su un indirizzo non loopback
    (`ASPNETCORE_URLS`/`--urls`) o sul MySQL. ⚠️ Non guarda gli endpoint scritti in `Kestrel:Endpoints`.
    **U-231** (`Un_avvio_intero_non_lascia_segnalazioni` asseriva su un report nuovo e vuoto) → tolto; al suo
    posto un E2E sull'avvio vero, `SmokeTests.L_avvio_vero_non_lascia_segnalazioni_di_manutenzione`, provato
    rosso con una passata rotta di proposito.
  - **Carte** (U-233, U-126, U-122, parti del Sito): README (il Vipi.Host è l'host di produzione, non «di
    esempio»; l'identità di sviluppo è il VID 704798, non «admin IT-AOC»; i progetti con esito si contano su
    `tests/conteggi/`, non «15»), `ci.yml` (cosa la CI NON copre: MariaDB oltre lo schema, il ramo Production,
    il pacchetto), testata della carta «vista condivisa» (online dalla 1.43.0, non «in PR»), commento dei proxy
    in `VipiStartup` e `render.yaml` marcato SUPERATO. ⚠️ **Al Master** (file suoi): `HANDOFF.md:1689` («devono
    essere 15»), `deploy/atc-ivao/LEGGIMI-DEPLOY.md:13-17` (rimanda a `LEGGIMI-AGGIORNAMENTO.md`, che è storia e
    comincia con DROP DATABASE: va rimandato a `LEGGIMI-AGGIORNARE-VIA-FTP.md`), `deploy/render/README.md` (da
    marcare superato).
  - **Test**: `SectionMoveTargetsTests` (+1, rosso; `Esclude_le_destinazioni_troppo_profonde_per_il_sottoalbero`
    fissava il tetto vecchio: ora passa 3 esplicito e prova ancora la regola del sottoalbero),
    `ProductionIdentityGuardTests` (+11: sei casi esposti rossi col solo parametro aggiunto, quattro locali, uno
    senza identità di sviluppo), `StartupMaintenanceTests` (−1), `SmokeTests` (+1). Suite intere verdi net8 e
    net10: Application **3080**, Infrastructure **1796**, Ui **1822**, Hosting **78**, E2E **454**. Nessuna
    migrazione, `deploy/` no. Prova a schermo: non serve (nessuna pagina cambia aspetto; la tendina tolta non era
    nel markup). ⚠️ Non provato: il filtro di `Program.cs` sotto `dotnet ef` (non ho lanciato una migrazione).
- ✅ **S35** lotto **L11, fetta I — migrazioni all'avvio** (via del committente il 28-set): U-096, U-097, U-100.
  - **U-096** (su MariaDB ogni DDL fa commit da sé: una migrazione interrotta a metà lasciava le prime istruzioni
    senza la riga in `__EFMigrationsHistory`, e ogni avvio dopo cadeva sulla prima già fatta; due avvii insieme
    migravano insieme). Tre pezzi, solo nel ramo MySQL: `MigrazioniRieseguibili` (nuovo, `Vipi.Infrastructure`)
    sostituisce il generatore di Pomelo in DI e nella factory di `dotnet ef` e riscrive ogni forma che Pomelo genera
    con `IF [NOT] EXISTS` (i `DROP` anche con `ALTER TABLE IF EXISTS`: al secondo giro la tabella può essere già
    rinominata; per le chiavi esterne MariaDB vuole `FOREIGN KEY IF NOT EXISTS`, provato); `TurnoDelleMigrazioni`
    (nuovo) prende `GET_LOCK('vipi-migrazioni:<db>')` sulla connessione di EF attorno a `Migrate()`, 5 minuti
    d'attesa, e ferma l'avvio se non lo ottiene; `SetCommandTimeout(10 min)` per la sola migrazione. Regola per chi
    scrive migrazioni in ADR-0007 §D5. **Prove su un MariaDB 11.4.10 in Docker** (la versione di produzione):
    rosso = storia senza `CausaDelleSegnalazioni` e `database update` → «Duplicate column name 'CauseArgsJson'»,
    verde col generatore nuovo; le 11 migrazioni dal 16-set tolte dalla storia e rieseguite → schema identico
    (`mariadb-dump --no-data`) a un database migrato una volta; migrazione con la tabella rinominata fermata dopo
    la terza istruzione e ripresa → schema identico; due `Vipi.Host` insieme su un database vuoto → senza turno il
    secondo muore con «Duplicate entry '20260805213003_InitialCreate'», col turno partono tutti e due. Nella CI un
    passo nuovo del job `mariadb-schema` rifà la prova delle 11 rieseguite. ⚠️ Visto nella prova dei due avvii
    insieme, non corretto: la passata d'avvio isolata «PubblicoDiCatalogo» del secondo processo registra un
    «Duplicate entry» (l'ha fatta il primo); è idempotente e sparisce al riavvio dopo.
  - **U-100** (`/vsop/health` era «Degraded» per costruzione dalla 1.26.1: contava anche gli avvisi permanenti del
    report, TWR a 5 NM e FSS senza poligono, e una passata d'avvio fallita non cambiava niente) → contano solo gli
    **Error** fuori dal sectorfile, come ha scelto il committente; gli avvisi restano nel corpo
    (`dataConsistencyWarnings`). Le passate d'avvio fallite e le sonde rotte sono Error: muovono il verdetto.
  - **U-097** (scelta del committente: MINOR marcata «non si torna indietro»). Nessun codice: i due file sono del
    Master, il testo gli va con l'avviso. Le tre migrazioni di questo pacchetto (`AliasPerScalo`,
    `ProcedureSostituite`, `SectorfileDifferito`) sono additive (la prima toglie solo un indice): il rollback a due
    rinomine vale ancora.
  - **Test**: `MigrazioniRieseguibiliTests` (+17: le 12 forme una volta sola, 3 intatte, il turno, la guardia su
    ogni istruzione dello script, provata rossa togliendo `UPDATE`/`DELETE` dalle forme ammesse),
    `MySqlMigrationsTests` (ricerche sulla DDL con `IF NOT EXISTS`), `VipiHealthCheckTests` (+1, rosso sul codice di
    prima). Conteggi: Infrastructure **1813**, Hosting **79**, E2E **454** (net8 e net10). Nessuna migrazione, `deploy/` no, codice comune sì (`Vipi.Infrastructure`
    DependencyInjection e due classi nuove, `Vipi.Hosting` avvio e salute). Prova a schermo: non serve (nessuna
    pagina cambia).
  - **Scelte del committente** (28-set): **U-097** una migrazione con DROP o RENAME resta **MINOR, marcata «non si
    torna indietro»**: il foglio di consegna lo dice, e il rollback «a due rinomine» non vale per quel pacchetto
    (⚠️ `Directory.Build.props:84` e `deploy/atc-ivao/LEGGIMI-AGGIORNARE-VIA-FTP.md:219` sono file del Master:
    il Sito prepara il testo e lo passa). **U-100** `/vsop/health` va in Degraded **solo per gli errori che
    danno problemi al sito** (gravità Error), non per i Warning permanenti del report di consistenza (torri a
    5 NM, FSS).
- ✅ **S36** lotto **L11, fetta J — editor documenti** (via del committente il 28-set; stesso ramo, un unico caricamento).
  Smistate le voci ancora aperte (19 mai citate da S10 in poi, più le scelte rimandate): alla J U-062, U-063, U-071,
  U-084, U-117, U-162, U-166, U-176, U-187, U-193, U-207, U-241, U-256. Restano per K/L/M: U-184 (Sorgenti, K);
  U-208, U-209, U-210, U-213 (L); U-123, U-232, U-236 (M); U-116 (scelta da chiedere); U-021 (da misurare in
  produzione); il resto di U-115.
  - **Scelte del committente** (28-set): **U-176** «Applica condizione» spento a campi vuoti, e svuotare è un gesto
    suo («Togli condizione») con la conferma del numero di righe e l'annulla. **U-241** «Pubblica ora» identica alla
    release in vigore non crea niente e lo dice; e la pubblicazione smette di caricare i payload vecchi.
  - **Gruppo 1** (**codice comune** `Vipi.Application`, `Vipi.Infrastructure`): **U-062** (la riconciliazione d'avvio
    guardava le chiavi di catalogo solo sulle radici: una radice libera «Configurazioni pista» diventava a ogni
    consegna una seconda «Regole piste» e perdeva i blocchi) → guarda tutta la versione. **U-071** (il viewer
    riconosceva per titolo a ogni profondità) → solo le radici, e solo se la chiave non c'è già nell'albero.
  - **Gruppo 2** (Trasferimenti; `Vipi.Domain` solo una costante): **U-187** tetto `AgreementClauseLimits.Pista` (80)
    sulla condizione di pista. **U-176** come da scelta; l'annulla rimette la condizione di ogni riga, raggruppata
    per valore, con la stessa porta in blocco. **U-193** `Guarded` torna `bool`: le quattro eliminazioni armano
    l'annulla su quello (con la pagina occupata un'eliminazione mai fatta lo armava), «0 righe» non lo arma, un
    ripristino fallito lo lascia.
  - **Gruppo 3**: **U-162** le celle della tabella generica si modificano dentro il tornello sul blocco corrente e col
    suo token (prima: dal blocco visto all'evento, e la seconda cella in fila era «modificata nel frattempo»).
    **U-063** il selettore delle aree regolamentate, finché un salvataggio è in volo, parte da ciò che ha già
    mandato; nel vSOP militare tabelle fisse e alternati passano una modifica, non la tabella intera. **U-166** rete
    attorno alla lettura dei riferimenti citati nell'editor.
  - **Gruppo 4**: **U-117** l'intro di pagina rilegge alla presa del lock (`Acquired`, come U-011). **U-256** negli
    editor documentali «Modifica» col lock di un altro dice chi lo tiene (`Ed_LockedByOtherNow`).
  - **Gruppo 5**: **U-084** nuovo componente `CampoTesto` (il testo lo tiene il browser; il server lo scrive solo
    quando il valore cambia da parte sua, e ricrea l'elemento solo se il diff non lo vedrebbe) in 27 campi, compreso
    `TypeaheadPicker`; i due numeri dei ripieghi in Struttura passano a `@onchange`; guardia sul sorgente contro
    `value="@…" @oninput`. ⚠️ Chi usa `CampoTesto` assegna il suo campo prima di ogni `await` e non lo trasforma
    (Diagnostica faceva `Trim` nel gestore: spostato dove si cerca). **U-207** la maniglia delle immagini misura in
    unità di layout (divide per lo zoom di `<html>`, come `rootZoom`).
  - **Gruppo 6** (**codice comune**: `IReleaseService.PublishNowAsync` ora `Task<bool>`): **U-241** come da scelta. Si
    salta solo se il payload è identico byte per byte a quello in vigore E non c'è una programmata futura (U-009:
    «Pubblica ora» serve a scavalcarla); la bozza si promuove comunque. `SaveReleaseAsync` legge quattro colonne e
    scrive gli stati cambiati sulla sola colonna (⚠️ non `ExecuteUpdate`: lasciava stantie le istanze già seguite, e
    l'annullo dopo le riscriveva — due test rossi l'hanno detto).
  - **Test**: prove rosse sul codice di prima (dettaglio nei sei commit). Suite intere verdi net8 e net10:
    Application **3082**, Infrastructure **1819**, Ui **1840**, Hosting **79**, E2E **454**. Nessuna migrazione,
    `deploy/` no, resx it/en (7 chiavi), wwwroot sì (`vipi-media.js`).
  - **Prova a schermo** sulla copia del DB (cancellata a fine prova), dal DOM perché il pannello non si disegnava:
    Trasferimenti LIRR, vista elenco, due righe → «Apply condition» spento col motivo; condizione applicata e
    annullata; «Remove condition» con la conferma «2 clausole», poi annulla → rimesse (l'etichetta del tasto di
    conferma diceva «Yes, delete»: ora «Yes, remove»). Ricerca della Diagnostica: `AGNI7G` e sei Backspace a 60 ms →
    il campo resta `AGN` dopo le risposte del server; il ✕ lo svuota. Selettore postazione della vista live: stessa
    sonda, e la scelta da elenco funziona. vSOP MIL LIBG a zoom 120%: freccia sulla maniglia 60% → 65%, salvato 65.
    «Publish now» due volte: la seconda dice «Nothing new…» e nel DB c'è una release sola. Lock scritto nel DB a
    un collega, «✎ Edit» → resta fuori e dice «Being edited by Collega Prova…». ⚠️ Non provati a schermo: U-117
    (serve una seconda identità), U-162 e U-063 (la corsa sta nei test bUnit), U-062/U-071 (dati latenti).
- ✅ **S37** lotto **L11, fetta K — pagine admin** (via del committente il 28-set; solo K, L dopo).
  - **U-184** (Sorgenti, **codice comune** `Vipi.Application`): «Salva» scriveva l'intera policy letta all'apertura
    e riportava indietro in silenzio la categoria cambiata nel frattempo da un altro amministratore.
    `IImportPolicyService.SaveChangesAsync(letta, voluta)` rilegge la policy e scrive solo le categorie toccate;
    restituisce quelle cambiate da altri e tenute, e la pagina lo dice (`Sorg_SavedKept`). Una categoria toccata
    non può essere in conflitto (due valori soli). `ImportPolicySnapshot.With` sostituisce lo switch della pagina.
  - **U-116** come da scelta del committente (variante mista): il dettaglio di un turno altrui scrive la riga
    `StatsProfile` (stessa finestra di 30 minuti) e mostra la fascia «Turno di un altro controllore» con il
    collegamento alle statistiche della persona; l'archivio mondiale resta senza audit e la sua carta lo dice.
  - **Test**: prove rosse sul codice di prima (servizio che scrive la policy intera; pagina di HEAD).
  - **Prova a schermo** sulla copia del DB (cancellata a fine prova), dal DOM: Sorgenti in due schede; B toglie la
    spunta alle SID e salva; A, senza ricaricare, toglie le Piste e salva → «Policy saved. Meanwhile another
    administrator had changed: SID…», nel DB piste e SID entrambe manuali, due righe di audit distinte.
    `/services/stats/session/63433982` (turno di un altro) → fascia «Another controller's shift» col collegamento
    a `/services/stats/user/456130` e riga `View`/`StatsProfile`/`456130` in AuditLogs.
- ✅ **S38** lotto **L11, fetta L — JS e pubblico** (via del committente il 29-set). Solo `Vipi.Ui`, nessun codice comune.
  - **U-208** vista live senza documento e senza indirizzo: la frase «apri la vIPI» riceveva `href="#"`, che Blazor
    risolve contro `<base href="/">` → hub. Senza indirizzo ora la frase è senza collegamento (`Live_NoDocBodyNoLink`).
  - **U-209** `vipi-boot.js`: il segno «caricato» lo mette `onload` (prima si scriveva prima di chiedere il file);
    `onerror` lo toglie, toglie lo `<script>` e riprova da solo dopo 2 s e 4 s, tetto 3 tentativi (anche
    `restaDaCaricare` ignora gli esauriti, o l'osservatore non si spegnerebbe). Simulazione in Node salvata in
    `docs/history/revisione-totale-3/sim-boot.js` (prima: una richiesta sola; dopo: ritenta; con 99 guasti: 3).
  - **U-210** landing dell'ACC: le tre liste in evidenza sono `<li><a href>` invece di `<li onclick>`; nel tema il
    `<a>` riempie la riga (stessa area di clic) e ha il contorno al fuoco da tastiera.
  - **U-213** «Cosa è cambiato»: orario con `VipiTime.DayZ` e `data-utc` (prima UTC senza «Z»).
  - **Test**: rossi tutti e quattro sulle sorgenti di prima. Suite intere verdi: Ui **1847** (net8 e net10), Assets
    63, E2E 454. Nessuna migrazione, `deploy/` no, resx it/en 1 chiave, wwwroot sì (`vipi-boot.js`, `vipi-theme.css`).
  - **Prova a schermo** sulla copia del DB (cancellata a fine prova), dal DOM: landing LIRR, cinque righe `<a href>`,
    nessun `li[onclick]`, il collegamento largo quanto la riga; Tab vero → riga successiva con `:focus-visible` e
    contorno 2px. «What changed»: `15 Sep 2026 · 04:44Z` con `data-utc`, e `vipiApplyOreLocali` aggiunge «· 06:44
    UTC+2» (nel pannello nascosto `requestAnimationFrame` non scatta da solo). vAWOS: da /services/vsop, prima
    richiesta di `vipi-awos.js` dirottata su un file che non c'è, navigazione enhanced a /services/vawos/libc →
    seconda richiesta, orologio che scorre, lo `<script>` fallito tolto, nessuna richiesta dopo l'arrivo.
    ⚠️ U-208 non riproducibile coi dati: `IcaoFromCallsign` ricava lo scalo da ogni callsign con «_», quindi
    l'indirizzo manca solo in un caso latente; resta il test bUnit.
- ✅ **S39** lotto **L11, fetta M — il resto** (via del committente il 29-set). Codice comune: `Vipi.Application`
  (`IModificheInAttesa.PrendiSubito`), `Vipi.Infrastructure` (`DerivaDopoLeModificheHostedService`), `tools/`.
  - **U-123** `tools/prepara-pacchetto.ps1`: la seconda rete cerca **chiavi con un valore** invece dei nomi (una chiave
    nota non vuota e non segnaposto, `Password=` con valore, `rfo_` + 40 caratteri, chiave privata, key-ring), e
    guarda anche il ramo `docs/` e i `.md`. Prima fermava sempre `appsettings.json` (nomi con valori vuoti) e lasciava
    passare il file del ponte RFO e tutto `docs/`. Trovato strada facendo: con **un** file dichiarato `$percorsi`
    era una stringa e «stringa + array» concatenava i percorsi (`@()`). Prova dei cinque casi in
    `docs/history/revisione-totale-3/prova-rete-segreti.ps1` (prima: 1 FERMO, 2 e 3 PASSA, 5 FERMO; ora come
    atteso). Passata su `deploy/` e `docs/` (327 file): resta solo `registro.json`, che nomina «BEGIN PRIVATE KEY»
    per descriverlo e non entra in nessun pacchetto. Guida `preparare-un-pacchetto.md` aggiornata.
  - **U-232** porte provate tutte: `PorteTutteLeScrittureTests` prende per riflessione ogni metodo dei sette servizi
    delle pagine di struttura (55 scritture, 21 letture; l'eccezione voluta `RecomputeFromArchiveAsync` col suo
    perché); `LockDelleScrittureStrutturateTests` ogni `Save…` di APP e vSOP militare, con la guardia che un'altra
    scrittura debba chiamarsi `Save` o essere dichiarata; `PorteDelleAnagraficheTests` dal livello subito sotto la
    soglia (`DivisionStaff` per le porte da Editor) e la controprova alla soglia della classifica. Le quattro
    mutazioni (lock tolto da `DeleteClauseAsync`, `EnsureAsync` in `SaveRegulatedAsync` dell'APP, glossario a
    `DivisionStaff`, classifica a `Editor`) ora fanno rosso: `docs/history/revisione-totale-3/mutazioni-u232.sh`.
    ⚠️ La vIPI ACC resta ai casi a mano: le sue scritture verificano prima che la sezione sia del documento.
  - **U-236** come da scelta del committente: allo spegnimento `StopAsync` prende la finestra aperta e fa il giro nel
    tempo concesso dall'host; un giro già partito finisce invece di interrompersi al segnale di arresto.
  - **Test**: rossi sul codice di prima (U-236 servizio di HEAD; U-232 le quattro mutazioni; U-123 lo script
    vecchio). Suite intere verdi: Application 3084, Infrastructure **1984**, Hosting 79 (net8 e net10), E2E 454.
    Nessuna migrazione, `deploy/` no, nessuna UI (niente prova a schermo: il comportamento è di processo e di script).
- ✅ **S40** rosso intermittente segnalato dal Master dopo la fusione (29-set): `TranslationReviewPanelTests.
  Due_clic_ravvicinati_sulle_righe_ne_aprono_una`, rosso su net8 nella corsa intera della soluzione (Release,
  `--no-build`), verde da solo. Non riprodotto qui (suite Ui 6 volte, e 4 sotto carico con Application e
  Infrastructure in parallelo); l'unica dipendenza dal tempo era il finto, con `Task.Delay(40)` nel conto e 3 s
  di attesa. Ora il conto resta fermo su un `TaskCompletionSource` finché il secondo clic non è passato (un giro a
  vuoto sul dispatcher lo garantisce), attese a 10 s, e le due righe si aspettano prima di cliccare. Controprova:
  tolta la sentinella `_busy` da `ApriAsync`, il test è rosso (`Conti` 2) invece di piantarsi. Solo test.
  ⚠️ `StrutturaUnaOperazionePerVoltaTests` (stesso commit `334267c0`) ha la stessa forma a tempo: non è segnalato
  rosso, resta da rifare allo stesso modo se lo diventa.
- ✅ **S41** diagnostica della 1.47.0 (29-set, file scaricati dal committente in `diagnostica/`). `/vsop/health`
  «Degraded» = un solo errore, «Transfer with no fallback» su LIMM: `LIMM_WS2_CTR → LSAG_TST_CTR`. Scelta del
  committente: «Ginevra si gestisce lo spazio aereo svizzero, WS2 quello italiano più Lugano» → il rilievo non conta
  un settore di un ACC **estero** come chi copre il punto (`CoverageFallbackContext.AccDi`, prefissi della divisione
  passati ad `Analyze`; `ConsistencyReportService` legge `IOptions<DivisionOptions>`). Codice comune `Vipi.Application`.
  Test +1 rosso sul codice di prima; Application **3085**, Infrastructure 1984, Hosting 79, E2E 454. Nessuna UI.
  Dagli stessi file: passate d'avvio 1.47 tutte riuscite; U-236 visto al lavoro («allo spegnimento», 23 segnalazioni);
  Azure Translator 401 dal 27-set 09:18Z (segreti, non codice); U-105 Perugia Approach sez. 5716 da fare a mano.
- ✅ **S42** login di un utente nuovo (29-set 09:16Z): «The sign-in expired along the way», motivo `nonce`, al
  «riprova» entra. Registro: «Cookie del nonce: non trovato (1 in richiesta); token con un nonce DIVERSO da quello
  mandato» — non il cookie perso del 28-set (quello lo recupera `NonceNelloStato`), ma la pagina di **consenso** di
  `sso.ivao.aero/authorize`, che al primo accesso di un membro a un client rimanda avanti state, redirectUrl e PKCE
  ma **non il nonce**. Stessa causa misurata sull'hub IVAO Italy (SkyMistery/Ivao-Italy-Hub, PR 174, nota
  `2026-09-28-il-nonce-e-il-consenso-di-ivao.md`), stessa cura: `HandleIvaoRemoteFailure` su un guasto `nonce`, con
  lo stato letto e senza il segno `vipi.secondo-giro` (nelle proprietà, quindi nello state cifrato), rifà il
  challenge con lo stesso ritorno e `IsPersistent`; un secondo guasto va alla pagina come prima. Il segno esce in
  `OnTicketReceived`. Il nonce resta validato; `RelaxProtocolValidation` resta la via di fuga in config, spenta.
  Test +7 (giro intero col finto IVAO: riparte ed entra, estraneo anche al secondo giro resta fuori; la decisione
  `DeveRipartire`), 4 rossi senza la correzione; E2E **461**. Da provare sul server: un VID mai entrato nel client
  (o revocando il consenso dal profilo IVAO) entra al primo clic; nel registro «Secondo giro: False» e poi «si
  riparte una volta».
- ✅ **S43** giro di sei punti del committente (29-set) sulla porta della vSOP:
  1. «Cosa è cambiato» esce dalle schede pubbliche di `/services/vsop` e va nella sezione **Staff** (la pagina resta
     raggiungibile dal suo indirizzo).
  2. `/services/vsop/mil`: al pubblico, accanto a «Pubblicato», usciva «Nessun documento». L'ultimo ramo della
     colonna Stato era un `else` nudo legato ai tasti dello staff e scattava per ogni non Editor.
  3. Barra in alto: un'altezza sola per i comandi (`--tb-ctl` 34px; misurati prima 32/34/36/38) e, da `tb-3`, la
     lente è un collegamento a `/services/vsop/search` (prima toccarla non faceva niente). Verificato a schermo a 1900,
     1000 e 375px su un database vuoto. Carta `2026-08-22-topbar-misurata.md` aggiornata.
  4. Nascosti nei collegati (verifica): i «Documenti collegati» filtravano documento nascosto e release, e i link nel
     testo possono puntare solo agli allegati; ma due buchi — la vIPI ACC elencava anche un APP disattivato, e nei
     posti **congelati** di una release uno scalo nascosto o un APP disattivato dopo la pubblicazione restava fra i
     collegati. Ora `DocumentiCollegati.PaginaAperta` al disegno (struttura in cache, 2 minuti) e `PerAcc` sui soli
     APP attivi. Codice comune `Vipi.Application`. Resta, minore: `PubblicatoAsync`/`GetCivilEditionAsync` (ponte
     civile↔militare) non escludono una release `Superseded`.
  5. Nascosti e non pubblicati nella ricerca (verifica): no. Cancello `PublicDocumentGate` a ogni ricerca, testo
     solo dalla release in vigore, sezioni nascoste fuori dall'indice; lo stesso per «Cosa è cambiato». Già coperto
     da `SearchAndChangesTests`.
  6. La Guida per ruolo: la parte «Modificare» (e le anteprime di bozza, spostate lì) solo a chi può modificare
     (`IsEditor`), e lo stesso confine nella ricerca (`GuideSearchCatalog.AncorePubbliche`: l'elenco è dei pubblici,
     un capitolo nuovo nasce riservato). Codice comune `Vipi.Application` (SearchService).
- ✅ **S44** il piè di pagina del sito (29-set, committente, con davanti quello dell'hub): `SitoFooter` in
  `SopLayout`, quindi su ogni pagina tranne il vAWOS (layout suo, `AwosLayout`); non si rende quando un host
  aggancia il modulo senza la nostra barra, né in stampa. Marchio, a che cosa serve il sito, l'avviso di simulazione;
  i collegamenti di IVAO (ivao.aero e la pagina della wiki con regole, regolamento e privacy, in una scheda nuova —
  le tre pagine dell'hub su ivao.aero rispondono 404; un link solo all'indice, scelta del committente); in
  fondo diritti e «Parte della International Virtual Aviation Organisation». La **versione** esce dalla barra e va
  qui, allo **staff** (chi può modificare; prima ai soli admin), con la stessa classe `ver-chip`. Su pagina corta il
  piè resta in fondo alla finestra. Verificato a schermo a 1500 (scuro, IT/EN) e 375px; `/services/vawos` senza.
  Test +5 (`PieDiPaginaTests`); Ui **1863**.
  Poi (S46, stesso giorno): i link legali passano alla wiki di IVAO (le pagine su ivao.aero rispondono 404); in fondo
  «Realizzato da Carmine (704798)» col link al profilo IVAO; il piè prende il colore della barra (`--ivao-blue`),
  per uniformità, in entrambi i temi. Test +1; Ui **1870**.
- ✅ **S45** scheda di uno scalo con vIPI **e** vSOP nell'elenco aeroporti di un'ACC (29-set, committente): il clic
  fuori dalle due voci apre il documento principale per categoria — la vIPI su uno scalo civile (anche con presenza
  militare), il vSOP su un campo militare (anche aperto al civile). Prima il riquadro non si cliccava, e dove si
  apriva un solo documento vinceva sempre la vIPI (anche nei «in evidenza» della landing ACC, che usano la stessa
  regola `AeroportoInElenco.Href`). Un collegamento `.apt-main` steso sotto il contenuto, le voci sopra: niente `<a>`
  annidati. Impilamento dei clic provato in Edge (ICAO, nome, meteo, badge, angolo → principale; voci → la loro).
  Test +6; Ui **1869**.
- ✅ **S47** il vAWOS in uno schermo, con una pista come con tre (29-set, committente): prima una pista lasciava
  spazio vuoto sopra e sotto il vento con un riquadro fisso da 420px, e con due o tre piste la pagina scorreva. Il pannello del
  vento non scendeva sotto i 204px delle sue tre righe. Ora `.awos` è alto 100vh (con `min-height: max-content` come
  rete) e il pannello vento è lo stesso in tutti e due gli impianti: `container-type: size`, minimo 96px, e sotto i
  204px d'altezza (`@container`) le tre righe diventano **una fila** (DIR SPEED · EXTREMES GUST · CROSS TAIL) con i
  caratteri legati ad altezza e larghezza. Pista sola: il vento prende l'altezza che resta, fino a 480px. Più piste:
  colonne fisse a `clamp(…, 14vw, 270px)` e colonna visibilità/nubi più compatta. Nuovo `awos-wcorpo` attorno alle
  tre righe (JS invariato). Provato in Edge su copie statiche di LIBF/LIRP/LIRF col foglio nuovo: nessuno scorrimento
  e nessun pannello tagliato a 1900×920, 1536×730, 2560×1300 (e a 1366×650 e 1280×600 con una o due piste); con tre
  piste sotto i ~700px la pagina scorre di poco invece di tagliare; telefono senza scorrimento orizzontale. Test
  invariati; Ui **1870**.
- ✅ **S48** la vIPI e il vSOP sono dello **scalo**, non di una posizione; le posizioni sparite da IVAO escono da sole
  (29-set, committente). Il caso: a LIBG e LIRE IVAO ha tolto la TWR il 21-set (l'APP fa da torre, «Tower/Approach»).
  Il nostro catalogo non potava mai, quindi la torre fantasma restava nelle frequenze della vIPI. E non si poteva
  eliminare: la regola D6 («la torre cade solo con lo scalo») la proteggeva, e il documento le veniva riagganciato
  a ogni apertura dell'editor. Dal 25-ago il legame vero era già `Airport.DocumentId`; restava il legame vecchio sui settori.
  Ora: (1) `EnsureDocumentAsync` sgancia invece di riagganciare DEL/GND/TWR; (2) il giro d'avvio
  `LinkAirportDocumentsAsync`, dopo il ponte, sgancia i settori che portano la vIPI del loro scalo (sulla copia del
  29-set: 70 settori in 46 scali; restano legati solo gli APP non remotizzati al loro documento); (3) via la D6,
  l'«unica torre» di `DeleteSectorAsync` e la `{ICAO}_TWR` inventata quando uno scalo non ha posizioni; (4) l'import
  toglie dal catalogo d'aeroporto le posizioni che IVAO non manda da due giri (`SogliaEliminazione`), solo se la risposta
  non è vuota, mai le manuali, figli al nonno, riga nel registro (sulla copia usciranno solo `LIBG_TWR` e `LIRE_TWR`).
  La proiezione spegne il settore e lo segnala; la vIPI dello scalo ora riceve la segnalazione passando dal settore
  (`DocsForCallsignsAsync`), e la deriva segnala la sezione Frequenze congelata da ripubblicare. Badge «no TWR» in
  Aeroporti: filtro neutro, non più un avviso. Le frequenze restano derivate dal catalogo, come nella vIPI ACC.
  Test +8 (import, ponte, generazione, segnalazione; i 4 del comportamento nuovo ROSSI sul codice di prima), 4
  riscritti sulla regola nuova. Infrastructure **1992**. Migrazione no. Codice comune `Vipi.Application`
  (DeletionRules, StructureEditModels, StaleCatalogRow). Resta com'è il catalogo ACC (non pota).
- ✅ **S49** enti ATC, fase 1 (29-set, committente, ramo `fix/enti-atc`): la vIPI APP è di un **ente** (`AtcUnit`:
  codice stabile = chiave di pubblicazione e indirizzo, nome, ACC, modo, documento; posizioni IVAO per nome, la
  prima è la principale), non del settore APP. Casi: Pratica di Mare vuole `LIRE_TWR` (torre che fa l'APP) e non
  `LIRE_APP`; Palermo remotizzato non deve riscrivere la vIPI. Trovato e chiuso un guasto vero: spuntare
  «remotizzato» su un APP con vIPI la rendeva irraggiungibile (descrittore → aeroporto con ICAO vuoto). Ponte
  d'avvio `LinkAppUnitsAsync` (copia 29-set: 18 enti), tutti i punti «è una vIPI APP» dall'ente, derivazione dalla
  posizione principale, vista live per posizione dell'ente, `?app=` posizione → codice, rinomina IVAO che non
  riscrive più la chiave APP, pannello «Ente» nell'editor. Scelta: la pagina APP non chiude più quando una
  posizione sparisce (si nasconde il documento). Migrazione `EntiAtc` (SQLite+MySQL, additiva). Provato a schermo
  sulla copia del 29-set travasata in SQLite (la guardia vieta l'identità dev su MySQL). Carta
  `docs/feature/2026-09-29-enti-atc.md` (fasi 2 e 3). Test +6 (Infrastructure 1997, Application 3098), 10 file di test
  portati al modello nuovo. Codice comune `Vipi.Application`, `Vipi.Domain`.
- ✅ **S50** enti ATC, fase 2: «Remotizza» (29-set, committente: «gli app remotizzati si spostano nella vIPI di ACC e
  lì rimangono»; ramo `fix/enti-atc`). Riquadro «Ente» → «Sposta nella vIPI dell'ACC»: l'albero intero della vIPI APP
  (sezioni, flag, contenuti) si copia sotto un gruppo APP nuovo nella bozza della vIPI ACC
  (`IEditingRepository.CopyVersionIntoBlockAsync`), il blockmeta prende membri = posizioni dell'ente, ordine e
  collegamenti delle frequenze, `UnitId`; l'ente passa a `InAccVipi`, la vIPI APP esce dall'unione, si nasconde e
  restituisce il lock. Lock della vIPI ACC preso per il gesto (rifiuta se è di un altro). Dopo: `?app=` ed editor APP
  portano alla vIPI ACC, vista live sul gruppo (anche da una torre), elenco APP e documenti collegati la trattano da
  remotizzata. Niente migrazione (`Mode` c'era; blockmeta in JSON). Provato a schermo su Palermo con la copia del
  29-set: 15/15 sezioni e 18/18 blocchi identici, vista live «Palermo Radar» dopo la pubblicazione della vIPI di Roma
  (nella copia la vIPI di Roma è nascosta, come in produzione). Test +4 (Infrastructure 2000, Application 3099).
- ✅ **S51** enti ATC, fase 3: pulizia (29-set, committente; ramo `fix/enti-atc`). La derivazione della vIPI APP parte
  da **tutte** le posizioni dell'ente (`AppDocumentIdentity.Posizioni`), non dalla sola principale: dominio =
  unione dei domini, antenati posizione per posizione, ★ su ogni posizione dell'ente, scalo di ogni posizione;
  vale per frequenze, coordinamenti, AoR, configurazioni e minime. Via le ultime letture degli APP dal settore:
  `ScopeOf`, «Nuovo documento» (solo l'ente dice «ha già un documento»), e `CreateDocumentAsync` che rifiuta un APP
  non remotizzato nello scope. Restano di proposito il ponte, gli orfani (vIPI ACC) e il vSOP militare. Test +3
  (Infrastructure 2003), tutti ROSSI sul codice di prima; uno portato alla regola nuova (sceglieva `LIRP_APP` come
  «primo settore libero»). Niente migrazione. Codice comune `Vipi.Application`. Opzionale non fatto: vIPI ACC
  legata all'ACC. Carta `docs/feature/2026-09-29-enti-atc.md` §5.
- ✅ **S52** revisione delle fasi 1–3 degli enti ATC (29-set, committente: «rivedi il lavoro… fai finta di non averlo
  scritto tu»; ramo `fix/enti-atc`). Tre revisori indipendenti, rilievi verificati sul codice: due gravi, otto medi,
  una decina lievi. Scelte del committente: **A** «Sposta» in due tempi (copia nella bozza ACC, la vIPI APP resta
  pubblica e si nasconde da sola quando la vIPI ACC col gruppo va in vigore: `ConcludiSpostamentiAsync` dopo la
  pubblicazione e nel giro delle release); **B** un ACC con enti che hanno una vIPI APP non si elimina (frase), gli
  enti vuoti se ne vanno con lui. Gravi: ordine dei ponti d'avvio (una vIPI APP diventava vIPI dello scalo),
  «Sposta» senza transazione (due gruppi riprovando). Medi: codice come posizione altrui, lock nel riquadro «Ente»,
  pagina dell'ACC, segnalazioni di un ente spostato, vIPI APP nascosta fuori da Gestione documenti, scelte salvate
  per nominativo (avviso), rifiuti tardivi. `EfUnitOfWork` ripulisce il tracker al rollback. Test +19 (Application
  3102, Infrastructure 2014, Ui 1875), una guardia dei nomi aggiornata (`WhereCitedAsync` è una lettura); i test
  rossi sul codice di prima dove compilavano contro di esso (ponti, codice-posizione, ACC con enti, lock), gli altri
  usano API nuove. Niente migrazione. Codice comune `Vipi.Application`, `Vipi.Hosting`. Carta §6.
  **Provato a schermo** sulla copia del 29-set (SQLite dalle migrazioni + travaso): 18 enti all'avvio, nessuno scalo
  con la vIPI di un ente; Pratica passata a `LIRE_TWR` dal riquadro e ancora in pagina ACC sotto `LIRE_TWR`;
  `LIRE_APP` rifiutato a Catania («è il codice di Pratica Tower»); «Sposta» di `LIBG_APP` → gruppo nella bozza di
  Brindisi, vIPI APP ancora pubblica, riquadro «copiata…» senza tasto; pubblicata la vIPI di Brindisi NASCOSTA →
  niente conclusione; resa visibile e «Pubblica ora» → ente `InAccVipi`, vIPI APP nascosta, `?app=LIBG_APP` → vIPI
  di Brindisi col gruppo, Grottaglie ancora in «Bozze & versioni» come Nascosto. Log senza errori.
- ✅ **S53** pagina «Enti ATC» (29-set, committente: «fai la pagina di amministrazione degli enti»; ramo
  `fix/enti-acc`). `/services/vsop/admin/units`, voce del menu accanto ad Aeroporti (Editor). Per ACC: ente e
  codice, posizioni (principale in testa, «non su IVAO» se nessun settore attivo ha quel nominativo), dove vive il
  contenuto (vIPI propria · copiato nella bozza della vIPI ACC · gruppo nella vIPI ACC · senza documento), stato del
  documento com'è in «Bozze & versioni», link all'editor giusto. Sola lettura e pagina statica (le posizioni si
  cambiano dal riquadro «Ente», dove c'è il lock). `IAtcUnitOverviewService`; `SpostamentiInCorsoAsync` in un giro
  per ACC. Test +1 Infrastructure (2015), Ui 1878 (guardie: menu 17/12 voci, pagina senza circuito). Codice comune
  `Vipi.Application`.
- ✅ **S54** «Sostituisci con…» (29-set, committente: «un domani LIRN_US0_APP diventerà LIRR_US0_APP e non vorrei
  esploda tutto»; ramo `fix/enti-acc`). Se IVAO rinomina la STESSA riga, la rinomina automatica (26-ago) fa già tutto.
  Se toglie la vecchia e ne crea una nuova (identità, o catalogo, diversi), tutto restava sul settore vecchio. Ora
  dagli orfani di Struttura si sceglie il settore nuovo e si preme «Sostituisci con…» (`ISectorSubstitution`, in
  `EfCallsignRenameService`): PER NUMERO passano accordi (forma canonica e versi delle sezioni ribaltati se i lati si
  scambiano), blocchi (scope/da/a), parti vLOA, figli, documento, link di frequenza (anche nel profilo); il nuovo
  prende il padre del vecchio (settore e riga di catalogo) se non ne ha; PER NOME la stessa riscrittura della
  rinomina (estratta in `RiscriviRiferimentiAsync`: gerarchia, ripieghi, agganci AIP, profili, chiavi di release
  ACC, posizioni degli enti, segnalazioni, gruppi APP e configurazioni nei blocchi) + alias + avviso «rinominato»
  ai documenti + audit. Rifiuta prima di scrivere: accordo che il nuovo ha già con lo stesso ente, accordo fra i
  due, due documenti, due enti diversi, nuovo spento. Transazione, lock della struttura, Editor. Il selettore
  degli orfani c'è ora per tutti (non solo per chi porta un documento). Guida (IT/EN): tolto il «forse rinominato
  in…» che non esisteva più dal 26-ago. Test +4 (+5 guardie lock/porte): Infrastructure 2024.
- ✅ **S55** enti anche per gli APP della vIPI ACC (29-set, committente: «estendere gli enti agli APP di ACC»;
  ramo `fix/enti-acc`). Ogni gruppo APP della vIPI ACC con membri ha il suo ente: vive nella vIPI dell'ACC
  (`InAccVipi`, niente documento proprio), codice = il primo membro libero, nome = titolo del gruppo, legato al
  gruppo dalla sua chiave (`AtcUnit.GroupKey` = `grp:…`, la stessa in bozza, pubblicata e release). I MEMBRI restano
  la verità (li gestisce l'editor della vIPI ACC) e diventano le posizioni dell'ente: all'avvio
  (`LinkAccGroupUnitsAsync`, dopo gli enti delle vIPI APP) e a ogni `SaveBlockMetaAsync` di un gruppo. Un membro già
  di un altro ente, o che ne è il codice, resta suo; un ente con la vIPI APP ancora in vigore (spostamento in corso)
  si lega al gruppo ma non si tocca. La vista live ritrova il gruppo per chiave, poi per ente d'origine, poi per
  membro. Effetti: la pagina «Enti ATC» li elenca, rinomine e «Sostituisci con…» li seguono, le segnalazioni vanno
  alla vIPI ACC (S52). **Migrazione** `EntiGruppiAcc` (SQLite+MySQL, additiva: colonna + indice unico (AccId,
  GroupKey); in MySQL l'indice su AccId si toglie DOPO aver creato il composto, o MariaDB rifiuta). Test +4:
  Infrastructure 2028. Codice comune `Vipi.Application`, `Vipi.Domain`, `Vipi.Hosting`.
  **S53–S55 provati a schermo** sulla copia del 29-set: all'avvio 18 enti dalle vIPI APP e 7 dai gruppi APP (fra cui
  «Napoli APP» con LIRN_US0_APP); pagina «Enti ATC» con 25 enti per ACC; simulato IVAO che spegne LIRN_US0_APP e crea
  LIRR_US0_APP, «Sostituisci con…» da Struttura → 3 figli (LIRI_I_TWR, LIRM_APP, LIRN_TWR) e padre LIRR_US_CTR passati
  al nuovo, gruppo APP della vIPI di Roma e posizione dell'ente riscritti, alias annotato. Log senza errori.
- ✅ **S56** richieste dal campo, canale utente → staff (29-set, committente: riapre `piano-segnalazioni.md` con tre
  decisioni: nome «richiesta dal campo», secondo canale dopo, sviluppatore con login admin). Ramo
  `fix/richieste-campo` (sopra `fix/enti-acc`, per non litigare sullo snapshot delle migrazioni). Cinque fette:
  (1) `FieldRequest` + `EditorTask.FromRequestId`, migrazione `RichiesteDalCampo` (SQLite+MySQL, additiva; `Status`
  32 su MySQL, guardia degli indici); (2) `IFieldRequestService`: solo da connessi, 5 aperte e 10 al giorno per VID,
  2000 caratteri, il rilascio IN VIGORE registrato all'invio, presa in carico → incarico legato, chiusure con
  risposta obbligatoria, doppione col rimando; (3) pagina `/services/vsop/requests` (modulo, «le mie», coda dello
  staff), voce del menu; (4) link «Segnala» accanto ai titoli delle sezioni radice nelle cinque famiglie, SOLO in
  vista pubblica e `noprint` — un link e non un'isola, per non aprire un circuito a ogni lettore; (5) le richieste
  NUOVE in «Da fare» e nel banner dell'editor (`WorkOrigin.Campo`, `WorkAction.ApriRichiesta`, testo di chi scrive
  stampato com'è; prese in carico → le rappresenta l'incarico). Test +5 Infrastructure (2033), +1 Application
  (3103), +2 Ui (1884) e guardie (menu 18/13; campi con `CampoTesto`). Codice comune `Vipi.Application`,
  `Vipi.Domain`.
  **Provato a schermo** sulla copia del 29-set, impersonando con `DevIdentity` (VID 111111 senza posizioni staff, poi
  704798): «Segnala» nelle vIPI APP e d'aeroporto in vista pubblica (assente in bozza per lo staff); modulo con
  documento e sezione giusti, niente coda per il non staff; invio → #1 col rilascio in vigore (3); in «Da fare»
  come «da rileggere» col testo e il tasto «Rispondi»; presa in carico → incarico legato (App/LICC_APP); chiusura
  senza risposta rifiutata, con risposta chiusa; l'utente legge «risolta» e la risposta. Log senza errori.
  Poi, decisione del committente: **chiudere la richiesta chiude anche il suo incarico** (prima restava in «Da fare»
  dimenticato). Prova estesa, rossa sul codice di prima.
- ✅ **S57** vAWOS: in uno schermo anche nell'Edge del committente, e senza TEST METAR (30-set, committente: «vedi
  vAWOS che devo ancora scrollare per vedere tutto» e «test metar andrebbe tolto»; ramo `fix/vawos-schermo`).
  (1) Dalle sue schermate, a 1920×917 visibili, il quadro misurava ~1003px con LICB (una pista) come con LICG (due),
  coi blocchi pieni di spazio vuoto: l'altezza non la spingeva il contenuto (S47 regge), la imponeva `100vh`, che in
  quell'Edge valeva più della finestra. Nel browser integrato, in locale e in produzione, 100vh = 917 e non scorre:
  il difetto lì non si riproduce. `.awos` prende `100dvh` (l'altezza visibile), con `100vh` sopra come ripiego; lo
  stesso nel `min-height` del telefono. (2) Via il tasto TEST METAR, il suo pannello, la pastiglia e il `?test=`
  della pagina e del modulo JS; il bollettino finto resta SOLO all'API (`/services/vawos/api/{icao}?test=`, staff),
  dove lo usa `mai-usare-verifica.js`. Test +2 Ui (1886, presidi sul sorgente, rossi sul codice di prima).
  **A schermo** (copia del DB, 1920×917): LICB e LICG stanno intere, RVR comprese; in barra GO, DAY, LOCAL REP.,
  ATIS MSG, EXT. DATA. ⚠️ Da confermare nell'Edge del committente dopo il pacchetto.
- ✅ **S58** vAWOS ancorato alla finestra, bandierina «segnala», switch errore/suggerimento (30-set, committente, con la
  1.50.0 online: «l'awos è ancora così»; «invece di segnala… un flag all'altezza del titolo di ogni sezione»; «uno switch
  tra errore e suggerimento con lo stesso stile dello switch della lingua»; ramo `fix/vawos-segnala`).
  (1) S57 non è bastato: nell'Edge del committente LIBN misurava ancora ~1003px su 917, col vento centrato in uno spazio
  vuoto. Nel browser integrato la stessa pagina di produzione misura 917 e il suo contenuto naturale 384; l'Edge di
  questa macchina da qui non si avvia (headless, profilo a parte), quindi la causa esatta non è misurata. Tolti allora
  TUTTI i punti in cui l'altezza la decide il browser: `.awos` è `position: fixed; inset: 0` (è la finestra, in
  qualunque motore) con `overflow-y: auto`; via `height: 100vh/100dvh` e la rete `min-height: max-content`; le righe
  dei blocchi a più piste da `minmax(min-content, 1fr)` a `minmax(220px, 1fr)`, e un minimo di 250px al blocco a pista
  sola. Sul telefono il quadro torna nel flusso. Misurato: LIBN a 917 e 640, LICG a 917 e 700, LIRF (tre piste) a 917
  interi; LIRF a 700 scorre di 9px DENTRO il quadro (la rete).
  (2) `ReportLink` è una bandierina (icona `flag`, nuova nel set) con `title` e `aria-label` «Segnala un errore o un
  suggerimento su questa sezione», anche sulle SOTTO-sezioni: `ReportHrefOf` ora scende da `DocumentSectionsView`/
  `SectionNode` a `SectionBody` e da `AccSectionBody` (vIPI ACC). Nel `summary` delle figlie sta dentro lo span del
  titolo, o il summary la metteva a metà riga. Stile `.req-link` nel foglio; tolta la chiave `Req_Report`.
  (3) Nel modulo delle richieste il tipo si sceglie con `.req-kind`: la forma di `.lang-ctrl` (guscio e due segmenti),
  coi colori della pagina (guscio `--surface-muted`, scelto `--ivao-blue`), due tasti con `aria-pressed`.
  Test +2 Ui (1888): bandierina anche sulle figlie, switch; presidio del vAWOS riscritto. Provato a schermo sulla copia
  (LIBD: 16 bandierine in linea coi titoli; switch che commuta). ⚠️ Da confermare nell'Edge del committente.
- ✅ **S59** profili per l'evento (30-set, committente: «una sezione a /services… attivabile in prossimità degli eventi.
  Io carico i profili per postazione… un posto per caricare un link dal drive»; ramo `fix/profili-evento`). Carta
  `docs/feature/2026-09-30-profili-evento.md`. Scelte del committente: file e link; interruttore più date; le voci
  restano da un evento all'altro; gestione allo staff di divisione. `EventKit` + `EventKitItem`, **migrazione**
  `ProfiliEvento` (SQLite+MySQL, solo additiva). `/services/event` SSR statica per il pubblico, isola
  `EventKitManager` per lo staff; endpoint `/services/event/file/{id}/{nome}` (allegato, nosniff, no-store, tetti per
  IP, fuori dalla cache anonima). Hub: sezione «Evento in corso» col nome, sopra gli strumenti, solo quando si vede
  (risposta tenuta 30 s, svuotata a ogni scrittura); scheda «Pacchetto dell'evento» sempre nella sezione staff.
  Test: App 3125, Infra 2039, Ui 1895, E2E 463. Codice comune `Vipi.Application`, `Vipi.Domain`, `Vipi.Hosting`,
  `Vipi.Infrastructure`, `Vipi.Host`. **A schermo** su copia del DB: da staff pannello, «Acceso», link Drive e file .cpr,
  scaricamento con le intestazioni giuste; da VID 111111 pagina pubblica col nome e hub con la sezione.
- ✅ **S60** piè di pagina: il sito di IVAO Italia (30-set, committente: «nel footer metti anche il sito di Ivao
  Italia https://it.ivao.aero/»; ramo `fix/footer-ivao-italy`). Voce «IVAO Italia» / «IVAO Italy» fra IVAO e la
  wiki, scheda nuova come le altre. Test del piè di pagina aggiornato (conteggio invariato, Ui 1888). A schermo in
  italiano: tre collegamenti nell'ordine giusto.
- ✅ **S61** pagina dei cookie (30-set, committente: «metti una paginetta cookie con link a piè di pagina»; ramo
  `fix/pagina-cookie`, sopra S60). Il sito scrive solo cookie tecnici (`vipi.auth` 7 giorni a scorrimento, i due del
  giro OpenID Connect, `.AspNetCore.Culture` un anno, `.AspNetCore.Antiforgery.*` di sessione): niente banner di
  consenso, una pagina `/services/cookies` (SSR statica, IT/EN) che li elenca, dice delle preferenze nell'archivio
  locale e delle tessere di Esri (verificato: nessun `Set-Cookie`), e rimanda alla privacy di IVAO. Link «Cookie» in
  fondo al piè di pagina, accanto ai diritti. ⚠️ L'elenco è scritto a mano: il presidio lega nome e durata di
  `vipi.auth` a `VipiStandaloneAuthExtensions`. Test Ui 1892. A schermo in italiano, inglese e a 375px (niente
  scorrimento di lato).
- ✅ **S62** richieste dal campo: eliminare e pulizia automatica (30-set, committente: «come amministratore… eliminare
  delle segnalazioni? Ne ho fatte alcune di test» e «si eliminano in automatico dopo 3 mesi? IT-HQ è d'accordo»; ramo
  `fix/richieste-pulizia`, sopra S61). (1) `IFieldRequestService.EliminaAsync`, solo **Admin**: toglie la richiesta,
  aperta o chiusa, e chiude prima il suo incarico se era ancora aperto. Nella coda dello staff il tasto «Elimina» con
  la conferma sul posto, solo all'Admin. (2) `FieldRequestRules.MesiDiConservazione = 3`: il giro notturno di
  conservazione (`TrafficRetentionHostedService`, la stessa domanda «che cosa non serve più tenere») toglie le
  richieste **chiuse** da più di tre mesi, contati dalla **chiusura**. Le aperte restano a qualunque età (decisione
  mia, detta al committente: sono lavoro che aspetta una risposta). Una riga sotto la coda lo dice. Test +2
  Infrastructure (2035). Codice comune `Vipi.Application`, `Vipi.Infrastructure`. A schermo da Admin: richiesta
  scritta, «Elimina» → «Conferma: elimina» → sparita, esito «Richiesta #1 eliminata».
- ✅ **S63** correzioni a mano degli spazi aerei (30-set, committente: «da /services/vsop/admin/airspace rendere
  modificabile il tipo, la base, il tetto e la classe… quando se ne importa uno nuovo, se ci sono incongruenze il
  programma lo segnala nella pagina, con la possibilità di marcarle come ok e farle sparire»; ramo
  `fix/correzioni-spazi-aerei`). Carta `docs/feature/2026-09-30-correzioni-spazi-aerei.md`. ⚠️ La premessa «l'indice è
  il nome» non regge: la chiave è `FAMIGLIA|NOME|BASE|TETTO` e gli agganci la citano, quindi la correzione **non** si
  scrive sulla riga. Sta in `AirspaceVolumeCorrections`, con la chiave del file e i valori che il file aveva allora.
  **Migrazione** `CorrezioniSpaziAerei` (SQLite+MySQL, solo additiva). Si sovrappone in lettura in `EfAirspaceCatalog`
  ed `EfSectorAirspaceBindings` (regole pure in `AirspaceCorrections`). Dopo un caricamento: il file ha cambiato un
  campo corretto / dice già così / il volume non c'è più; il volume si ritrova per chiave, poi per nome se unico, e
  confermando gli agganci passano alla chiave nuova. Pagina: matita → modulo sotto la riga, pastiglia «corretto»,
  filtro «Corretti a mano», blocco «Da controllare» in cima con «Va bene» e «Prendi il file». Test: App 3125 → 3144,
  Infra 2041 → 2052, Ui 1899 → 1904. Codice comune `Vipi.Application`, `Vipi.Domain`, `Vipi.Infrastructure`.
  **A schermo** su copia del DB (file vero, 1 536 volumi): AMENDOLA CTR Z1 (agganciato a LIBA_APP) corretto a FL115 e
  classe D → pastiglia «corretto», aggancio intatto; «file nuovo» simulato nella copia col tetto a FL110 → blocco «Da
  controllare» (ritrovato per nome, aggancio scoperto); «Va bene» → voce sparita, FL115 tenuto, LIBA_APP di nuovo con
  le due zone. «Torna al file» con conferma «Sì, torna al file» (prima diceva «Sì, elimina»). Italiano e 375px senza
  scorrimento di lato. Seconda prova, **caricamento vero dalla pagina**: il KMZ in vigore rizippato con il tetto di Z1
  a FL110, passato a «Carica il file» (ciclo 2611) → «Da controllare» giusto, «Va bene» ok; «Metti in vigore» del file
  vecchio → la correzione risalta fuori, «Prendi il file» la toglie e LIBA_APP torna con le due zone.
  Due difetti visti lì e corretti: (1) la riga d'attesa diceva sempre «Sto leggendo il file» — ora ogni gesto dice il
  suo («Un momento...», «Aggiorno gli agganci e ricalcolo i confinanti...»); (2) su SQLite la rotella non compariva
  mai (23 s di pagina muta: le query finiscono subito e Blazor non ridisegna) — `Gesto` cede il passo una volta prima
  del lavoro. ⚠️ Un gesto che sposta agganci impiega 15–25 s sulla copia: è il ricalcolo dei confinanti, lo stesso
  dell'aggancio. Fusa in `main` (2f51875e), **online in 1.52.0** (§A139).
- ✅ **S64** API degli aeroporti (30-set, committente: «un'API mediante la quale si possono richiedere le info su un
  aeroporto, nel caso specifico tutte le info sulle SID»; per un programma di un altro reparto o divisione IVAO). Ramo
  `fix/api-aeroporti`. Carta `docs/feature/2026-09-30-api-aeroporti.md`. `GET /vsop/api/v1/airports`, `/{icao}`,
  `/{icao}/sids` e `/{icao}/stars` (`?runway=`), in `Vipi.Hosting/ApiAeroporti.cs`. **Vista pubblica** (decisione del
  committente): la stessa `ResolveForViewAsync(icao, useFrozen: true, edizione)` della pagina e il cancello del vAWOS
  (`AwosGate`), vIPI civile se pubblicata altrimenti vSOP. Chiave **sempre** obbligatoria, permesso nuovo `aeroporti`
  (`ApiEndpoints`, voce della pagina chiavi in `.resx`), 60/min per chiave. Celle «—» → `null`; `initialClimb` come
  nel documento (FL sopra la TA) più `initialClimbFt` e `initialClimbByApp`. **Dal vivo** su copia del DB: porta
  401/403/200/404, 10 scali, LIBD `?runway=07` identico cella per cella alla tabella della pagina (20 righe), LIRS dal
  vSOP 10 su 10. Visto lì e corretto: «MIL — LIBG …» nei nomi (anche nella tendina vAWOS), `AwosGate.NomeDalTitolo`
  toglie ora «MIL» come parola intera. Test: Hosting 79 → 98, E2E 463 → 465, App 3144 → 3145. Codice comune
  `Vipi.Domain` (ApiEndpoints), `Vipi.Application` (AwosGate). Niente migrazione.
  Sullo stesso ramo, un rosso a tempo di S63 segnalato dal Master (CI di `0f79bae9`):
  `SpaziAereiAdminUnGestoAllaVoltaTests` «no event handler with ID '11'». Il `Task.Yield` di `Gesto` manda la ripresa
  sul pool; se parte tardi il test sblocca il finto prima che lo aspetti, il primo gesto ridisegna e il secondo clic
  (già accodato) trova il gestore buttato. Riprodotto a comando (pausa nel finto: vecchio rosso 3/3, nuovo verde 3/3);
  ricerca e clic ora dentro `cut.InvokeAsync`, come dice il metodo. Solo il test: la pagina è giusta.
- ✅ **S65** vista live: campi militari e «delegato» (30-set, committente: «nella visione live non compaiono in
  nessun modo gli aeroporti militari senza vIPI, nonostante nelle vSOP ci siano tutte le info» e «LIMF_WW0: LIMF appare
  delegato anche senza settori sotto»). Ramo `fix/live-militari`. (1) La vista live conosceva solo la vIPI civile in
  tre punti: chip degli scali (`LiveStationParts.AirportChipsAsync`, `Kind == Airport`), postazione d'aeroporto
  (`AirportLiveStation`: «nessuna vIPI» e link a una vIPI inesistente), pannello rapido (`AirportQuickPanel`: solo
  `BuildAirportVipiAsync`). Ora vIPI se pubblicata, altrimenti vSOP, con la regola in un posto solo:
  `AwosGate.Edizione` (era scritta anche in `PisteDalPubblicato` e nell'API degli aeroporti). Il pannello legge il
  vSOP, TA/TL dalla sua release, tasto «Apri vSOP completo». In più le SID del pannello escono dalla STESSA vista del
  documento (congelata se la release la congela): prima si derivavano dal vivo e su LIRS il pannello diceva Cat
  «A,B,C,D,E» dove il vSOP pubblicato dice «—». (2) `LIMF_WW0_APP` ha `AirportIcao = LIMF`: è una posizione dello scalo,
  e il chip era `Delegated = Local.Count > 0`, quindi chi guardava da lì vedeva LIMF «delegato» a sé stesso (il padre
  di LIMF è `LIMF_WN0_APP`, figlio di WW0: LIMF entra nei chip di WW0). Ora delegato = una posizione dello scalo online
  che non è chi guarda e non sta sopra di lui (`LiveStationParts.Delegato`, `ScaloDelegatoTests`, rossi 2 su 5 con la
  regola vecchia). **A schermo** su copia del DB con `Ivao:FakeOnlineCallsigns`: da `LIBD_CS0_APP` (posizione di LIBD,
  come WW0 di LIMF) LIBD non più delegato; da `LIMC_ANE_APP` compare il chip LIMN (solo vSOP) col pannello pieno e il
  link `/mil`; `LIRS_TWR` senza avviso, «Documento esteso» → `/mil?icao=LIRS`, 20 SID come il vSOP. Nella copia LIRS e
  LIMS non hanno settore padre (non compaiono come chip da nessuna area: dato), e le piste di LIRS sono «03/21» in
  anagrafica e «03L/21R» nelle SID, quindi il filtro sulla pista suggerita dice «Nessuna SID per la pista 21» (dato).
  Test: App 3150 → 3155. Codice comune `Vipi.Application` (AwosGate, Live, PisteDalPubblicato).
- ✅ **S66** pagina Chiavi API (30-set, committente: «mettili tutti nella pagina chiavi API, e sistema il form: il flag è a
  centro pagina e il nome schiacciato nell'angolino»). Ramo `fix/pagina-chiavi-api`. Sezione «Indirizzi delle API» per
  permesso, con metodo, indirizzo completo del sito (`NavigationManager.BaseUri`), descrizione ed esempio, più i due
  header e i codici di risposta. Gli indirizzi stanno in UN posto, `ApiRotte` (Domain), e le rotte vere li usano
  (`MapGet(ApiRotte.Sessioni)`, `MapPost(ApiRotte.Trasferimenti)`, `ApiAeroporti.Radice = ApiRotte.Aeroporti`): la
  pagina non può dare un indirizzo a cui il server non risponde. Guardia in `SharedResourceIntegrityTests`: ogni
  indirizzo ha la sua descrizione in due lingue, ogni permesso almeno un indirizzo. Il form: `.field input{width:100%}`
  del tema allargava anche le caselle; ora `.api-eps`/`.api-ep` in `vipi-theme.css`, casella a sinistra del nome.
  **A schermo** su DB vuoto: spunte allineate, sezione leggibile, 375 px senza scorrimento di lato, inglese, creazione
  di una chiave «Aeroporti» funzionante. Test: Ui 1904 → 1905. Codice comune `Vipi.Domain` (ApiRotte).
- ✅ **S67** login obbligatorio (30-set, committente su segnalazione delle Public Relations: «il sito aperto a tutti
  senza login si espone a furto dati da parte di bot»). Ramo `fix/login-obbligatorio`. Carta
  `docs/feature/2026-09-30-login-obbligatorio.md`. Decisioni: senza login solo la porta `/services` con «Entra con
  IVAO»; entra qualunque account IVAO; «account attivo» prima si misura. `CancelloDelLogin` (Host/Auth), dopo
  `UseAuthentication` e i file statici: chiuso tutto quello che non è in `Liberi` (porta, giro del login, sonde, API
  con chiave, ponte RFO, /Error); pagina da browser → 302 al login con `returnUrl`, il resto (circuito `/_blazor`,
  fetch, POST) → 401. `VipiAuth:LoginObbligatorio` (default true, vale solo col login acceso). `AccessoConLogin` dice
  alla porta di mostrare solo «Entra con IVAO». `DiagnosticaErrori.RegistraCampiDelProfilo`: al primo login dopo
  l'avvio, i soli NOMI dei campi di `/v2/users/me` in `errori-richieste.txt`. **A schermo** col login acceso e
  un'autorità finta (`ivao.invalid`): `/` → porta, porta con il solo accesso (IT/EN, 375 px), documenti, ricerca e
  vAWOS → 302 al login col ritorno giusto, sonde 200/204, API e ponte RFO 401 dalla loro porta, `/_blazor` 401.
  Test: E2E 465 → 497 (`CancelloDelLoginTests`), Ui 1905 → 1908. **Col login IVAO vero** (committente, localhost:5034,
  copia DB cancellata): link a LIRF → IVAO → di nuovo su LIRF, tutto normale. Misura del profilo: nessun campo
  «attivo/sospeso» (elenco dei nomi nella carta §5); resta il login riuscito.
- ✅ **S68** registro degli accessi (30-set, committente: «registrare il nome di chi fa almeno un accesso e mostrarlo
  nella pagina delle statistiche»; poi «vedi se ora bisogna aggiornare i cookies»). Ramo `fix/registro-accessi`, sopra
  S67. Carta `docs/feature/2026-09-30-registro-accessi.md`. Prima si salvava il nome del solo staff IT (roster). Ora
  `AccessiAlSito`, una riga per VID: nome, divisione, ACC, primo/ultimo accesso, giorni. **Migrazione**
  `RegistroAccessi` (SQLite+MySQL, additiva). Scrive `StaffLoginTrackingMiddleware` (ogni 5 min per VID); potatura a
  12 mesi una volta al giorno; divisione dal claim `divisionId` (nuovo, `CurrentUser.Division`). Pagina
  `/services/stats/logins`, solo admin (servizio `EnsureAdmin`), SSR con ricerca `?q=`, link da Statistiche di
  divisione. Informativa `/services/cookies`: libera dal cancello, `vipi.auth` riscritto, sezione «Che cosa registriamo
  quando entri». A schermo su DB vuoto. Test: Domain 160, App 3158, Infra 2055, Ui 1915, E2E 498.
- ✅ **S69** i `WaitFor` di bUnit a tempo (30-set, segnalato dal Master: `CorrezioniSpaziAereiPaginaTests.La_matita…`
  rosso su `313794dc`, run 36711964233, verde al secondo giro). Il messaggio completo diceva «Check count: 0, render
  count: 4»: nel secondo di default l'asserzione non era stata nemmeno provata — il controllo di bUnit non aveva avuto
  il turno sul runner carico. Stessa famiglia di `DiagnosticaUnGiroAllaVoltaTests` e `PannelloUnioneUnGiroAllaVoltaTests`
  (cartellino), e qua e là il timeout era già stato alzato a mano a 3 s. Cura unica: `AttesaDiBunit`, inizializzatore del
  modulo in `Vipi.Ui.Tests` che porta `TestContextBase.DefaultWaitTimeout` a 10 s, più una guardia che lo verifica.
  Non rallenta (la suite resta a 4–5 s: `WaitFor` esce alla prima verifica buona) e nessun test aspetta apposta un
  `WaitFor` che scade. Il pool esaurito come causa l'ho provato a comando e NON riproduce: resta la spiegazione di
  bUnit stesso. Ramo `fix/attesa-bunit`, in fila su `fix/registro-accessi` (stessa riga dei conteggi Ui). Ui → 1916.
- ✅ **S70** «I miei dati» (30-set). Il committente ha girato a IVAO le domande sul registro degli accessi: titolare
  IVAO, coperto dalla loro policy, legittimo interesse ok, durata libera, **diritti degli utenti gestiti da noi dal
  sito**. Decisione: solo vedere; per cancellare «Richieste dal campo». Pagina `/services/my-data` (SSR): la propria riga
  (VID dall'utente corrente, `IRegistroAccessi.MieiAsync`, mai da parametro), rimandi alle statistiche ATC e ai dati
  staff, strada per la cancellazione. Link nel piè di pagina e dall'informativa. Ramo `fix/miei-dati`, in fila su
  `fix/attesa-bunit`. A schermo su DB vuoto (anche 375 px). Test: App 3159, Infra 2056, Ui 1922.
- ✅ **S71** il titolo dei documenti si cambia (30-set, committente: il titolo della vIPI di LIML è «MIlano Linate»).
  Il titolo si scriveva solo alla nascita (per uno scalo `vIPI — {ICAO} {nome in anagrafica}`) e nessuna pagina lo
  cambiava. Ora «Titolo» nell'elenco Documenti (`VersioniPage`), a chi può gestire il documento: modulo sotto la
  testata, spazi ripuliti, vuoto e oltre 200 caratteri rifiutati, stessi cancelli di «Nascondi» (almeno Editor, nessun
  lock altrui), audit col titolo di prima (`DocumentAdminService.SetTitleAsync`, `EfDocumentAdminRepository`). Vale
  subito nell'elenco, nell'API degli aeroporti e nel vAWOS; pagina pubblica e ricerca leggono il titolo della release
  e cambiano alla prossima pubblicazione (visto a schermo: la nota sotto il campo diceva il contrario per la ricerca,
  corretta). **A schermo** su copia del DB (conservata su richiesta del committente): LIML rinominata, vAWOS «LIML —
  Milano Linate». Nella copia anche il **vSOP MIL di LIML** ha «MIlano». Ramo `fix/titolo-documento`, in fila su
  `fix/miei-dati`. Test: Infra 2056 → 2063; otto finti di test allineati all'interfaccia.
- ✅ **S72** nuova veste delle statistiche ATC (30-set, committente: «ripensare la grafica… prima la progettazione»).
  Tavole in Claude Design approvate, carta [2026-09-30-statistiche-nuova-grafica](../feature/2026-09-30-statistiche-nuova-grafica.md).
  Primo pezzo: nome breve «Mario R.» nel registro degli accessi (migrazione `NomeBreveAccessi`). Secondo: pagina
  personale (testata col nome, numeri con la media della divisione, mappa giorno × ora di nuovo qui). Trovato per
  strada: la mappa della divisione non si era mai colorata (`cov-q@q` letterale). Ramo `fix/statistiche-grafica`,
  in fila su `fix/titolo-documento`. Terzo: la pagina della divisione (nomi brevi in classifica, primi dieci più la
  propria riga, aeroporti subito sotto i numeri). A schermo su copia del DB. Test: Domain 167, App 3160, Infra 2064,
  Ui 1925.
- ✅ **S73** pagina dell'ACC al buio (30-set, committente): intorno all'AIRAC un quadratino bianco (il bordo
  `--on-dark-soft` è quasi bianco anche nel tema scuro → bordo trasparente, stesso spessore); Aeroporti, Avvicinamenti
  e vLoA con tre colori diversi per bordo al passaggio e «Vedi tutti» → tutti col colore di Aeroporti (le classi
  `c-app`/`c-vloa` vivono solo lì). Solo CSS. A schermo su copia del DB. Ramo `fix/vsop-notte`, in fila su
  `fix/statistiche-grafica`.
- ✅ **S74** conservazione delle statistiche ATC (30-set, committente: «ci sono dati conservati oltre i 12 mesi?»).
  Sì: il riassunto mensile per VID e callsign (`AtcMonthRollup`) non scadeva mai. Ora **dieci anni** a mesi interi
  (`AtcMonthRollupRetentionUseCase`, nella potatura notturna). Corretti il sottotitolo della divisione («oltre, la
  sorgente non conserva» era vero solo per IVAO) e «I miei dati», che ora dice dodici mesi per esteso e dieci di
  totali mensili. `modello-dati.md` ha la regola in una riga. Ramo `fix/riassunto-dieci-anni`, in fila su
  `fix/vsop-notte`. Nessuna migrazione. Infra 2064 → 2066.
- ✅ **S75** ricerca (30-set, committente, con schermata): 1) un blocco strutturato (aeroporti alternati di un vSOP MIL)
  usciva nell'estratto come JSON grezzo → l'indice tiene i soli valori di testo, senza chiavi, campi tecnici
  (`Key`, `Id`, sha…) e doppioni (`IndiceDelleRelease.Leggibile`); 2) ordine di importanza: titolo del documento,
  titolo di sezione, di sotto-sezione, testo, e la Guida in coda (prima stava in cima) e fuori dal tetto dei 50.
  Si raccolgono tutti i risultati e si taglia dopo. Guida del sito aggiornata. Provato sui dati veri della copia
  (configurazioni e gruppi APP leggibili, «Brindisi» in ordine); la copia non ha il blocco degli alternati di
  LIBN, quel caso è coperto dal test. Ramo `fix/ricerca-ordine`, in fila su `fix/riassunto-dieci-anni`.
- ✅ **S76** scheda «Prenotazioni ATC e FRA» in `/services` (30-set, committente): porta a https://atc.ivao.aero/,
  secondo collegamento esterno dopo The Eye, subito dopo di lui, stesse regole (`external`, scheda nuova,
  `noopener`). `ServicesHomeTests` conta due esterni. Ramo `fix/card-atc-ivao`, in fila su `fix/ricerca-ordine`.
- ✅ **S77** segnalare un problema su qualunque pagina (30-set, committente): bandierina in barra accanto alla
  Guida e voce nel ☰, link al modulo delle richieste con la pagina (`?p=`), come le sezioni. Colonna
  `FieldRequest.PageUrl` (migrazione `PaginaDelleRichieste`), ripulita a solo percorso del sito. Carta
  `piano-segnalazioni.md` §11. Poi, sempre su richiesta: le richieste APERTE per VID passano da 5 a 10, come il
  tetto delle 24 ore. Ramo `fix/segnala-pagina`, in fila su `fix/card-atc-ivao`.
- ✅ **S79** disconnessioni mentre si legge (30-set, committente, coi file di `diagnostica/`). Analisi: processo
  spento con SIGTERM ogni ~minuto per ore di notte, più processi Passenger insieme, metà dei circuiti sotto il
  minuto ma solo il 2% morto col processo. Fatto: registro `disconnessioni-*.tsv` dal beacon del browser +
  scheda in Diagnostica + `registro-del-giorno.py`; niente riquadro sulle pagine di lettura (avviso discreto);
  punto di lettura tenuto alla ricarica. Carta [2026-09-30-disconnessioni](../feature/2026-09-30-disconnessioni.md).
  Ramo `fix/disconnessioni`.
- ✅ **S80** testi (30-set, committente): la cancellazione dei dati si chiede a **IVAO HQ**, che la gira alla
  divisione («I miei dati» ora rimanda alla procedura IVAO di cancellazione dell'account, wiki FAQ membri, non al modulo); «Richieste dal campo» →
  **«Campo richieste»**; il campo del modulo → «Cosa ci vuoi segnalare?»; statistiche: «Presenze» → **«Voli
  visti»** e una riga che spiega voli visti contro movimenti (pagina personale e dettaglio del turno), testi
  degli aeroporti gestiti e di «Da dove vengono e dove vanno» riscritti. Ramo `fix/testi-dati-statistiche`.
- ✅ **S81** vista live: la finestra «Trasferimenti» solo allo staff di divisione (30-set, committente: «feature in
  sviluppo»). Agli altri resta la riga col titolo e la sola etichetta «In sviluppo» (senza frase, committente), che non si apre (nessun contenuto nel markup).
  Test Ui 1930 → 1932. Ramo `fix/trasferimenti-staff`.
- ✅ **S82** crediti nel piè di pagina (1-ott, committente): sotto «Parte della IVAO», su riga sua, «Realizzato da
  Carmine (704798) · Testato da Nicola (201143) e Carmine (704798)»; ogni nome al profilo IVAO del membro.
  Ramo `fix/crediti-test`.
- ✅ **S83** SID nella ricerca (1-ott, committente: «se cerco ALAXI non mi dà Napoli»). Le procedure non sono nel
  testo pubblicato: la barra di ricerca ora chiede SID e STAR alla stessa vista della pagina
  (`IProcedureCercabili`, memoria di 10 minuti) e le aggancia alla loro sezione (se nascosta, niente). Una regola
  sola (`CercaProcedura.Combacia`) per ricerca e vista live: codice ALAX7G, nome completo ALAXI 7G con o senza
  spazio, fix, transition. Vista live: nota radio sopra le SID con l'esempio dalla prima SID dello scalo («AGNI7G si
  dice AGNIS 7G (AGNIS seven golf)»). A schermo su LIRN (copia del DB). App 3161 → 3171, Infra 2074 → 2075.
  Poi, stesso ramo (committente, con schermate): campo «Cerca un punto o una SID» e selettore di postazione della
  vista live con bordo, angoli e anello degli altri campi; nel piè di pagina marchio e titolo «IVAO» alla stessa
  altezza e misura; il «Compatta» tocca solo `#vipi-main` (non barra, piè di pagina, titolo della pagina — prima il
  titolo «IVAO» del piè di pagina, un <h2>, passava a 23px). Ramo `fix/sid-ricerca`.
- ✅ **S84** vista live più compatta, e da telefono/tablet (1-ott, committente, con schermate). **Testata su una
  riga**: briciole, titolo, pallino della postazione, avviso di simulazione al centro, ATC online, selettore.
  **Avviso**: «…REAL LIFE **OPERATIONS**» e non più NAVIGATION, ovunque (copre ogni operazione reale; R8 in
  `regole-lingua.md`). **«Nessuna vIPI pubblicata»** chiuso, si apre sul titolo. **«Sopra di te» → «Enti limitrofi»**
  («chi ti assorbe se chiudi, a chi trasferisci il traffico»). **Documenti in scheda nuova** (Documento esteso, vIPI,
  vSOP): chi li apre dalla vista live la vuole tenere. **vSOP accanto alla vIPI** nel pannello dello scalo quando ci
  sono tutti e due. Sulle postazioni d'aeroporto niente «Documento esteso» né vAWOS in testata (li porta il pannello).
  **Pannello dello scalo**: chip delle piste, TA/TL/vento/piste suggerite e tasti su una riga; l'ICAO accanto al titolo
  del riquadro; nota radio e ricerca SID sulla stessa riga. **Compatta sempre accesa** nella vista live e solo lì
  (tasto tolto; prima, accesa, restava addosso a tutto il sito via localStorage). 🔴 Trovato strada facendo: le
  regole `:where(.vipi-root) .vipi-dense …` non scattavano MAI (la classe è su `<html>`, antenato della radice):
  riscritte `.vipi-dense :where(.vipi-root) …`, stessa specificità. **Ora Z nella barra in alto**, a tutti e su ogni
  pagina; da telefono la barra è ☰ · ATC · 🔍 · ora Z · «● Live». **Telefono** (`.pw-600`, gradino nuovo in
  `pwSoglie`): titolo piccolo e pallino, enti limitrofi chiusi dietro l'etichetta, valori due per riga, frase radio
  a icona, SID senza «condizione» (si apre toccando il nome: un `<button>`, non la riga — lo pretende
  `StructureAccessibilityTests`), tabella SID fissa a tutta larghezza (la regola del telefono, U-106, la faceva
  scorrere). **Tablet in verticale** (601–900): come il telefono per testata, margini e riquadri chiusi, ma enti
  limitrofi aperti, colonna condizione, frase radio intera, quattro valori in riga. Frequenze, gruppi e trasferimenti
  partono chiusi da telefono e tablet (`data-chiuso-telefono`, con una chiave di persistenza loro). A schermo su
  LIRN, LIML, LIBD, LIRR (copia del DB) a 1280, 768 e 375. Test Ui 1932 invariati. Ramo `fix/sid-ricerca`.
- ✅ **S85** callout «Importante» dei documenti con l'ottagono col punto esclamativo (`octagon-alert`) invece della X
  dello stop, che accanto a «Importante» diceva «vietato» (1-ott, committente). Vista e anteprime degli editor; la X
  resta ai messaggi d'errore dell'interfaccia. Ramo `fix/sid-ricerca`.
- ✅ **S86** riconnessione «discreta» sulle pagine pubbliche interattive (1-ott, committente: «le persone non se ne
  devono accorgere nemmeno il 90% delle volte; l'avviso solo se serve ricaricare a mano, e nelle pagine di lavoro
  sì»). Terzo modo accanto a «silenziosa» (documenti SSR) e riquadro (lavoro): `[RiconnessioneDiscreta]` su vista
  live, ricerca, novità, spazi aerei, elenco vSOP, statistiche di divisione → `data-riconnessione="discreta"`
  (`ModoRiconnessione.Di`). Lì niente riquadro; al circuito rifiutato (processo rinato) la pagina si ricarica DA
  SOLA, in silenzio e allo stesso punto, senza la bandierina del «gesto perso»; l'avviso discreto in basso compare
  solo a tentativi finiti (rete assente) o se le ricariche automatiche non risolvono, con la frase «la pagina non si
  aggiorna più finché non la ricarichi». Editor, admin, richieste, attività, versioni: invariati. Nel dubbio una
  pagina NON è discreta. Provato dal vivo sulla vista live di LIRN: server spento e riacceso, ricarica muta allo
  stesso scroll, nessun avviso. Test Ui 1932 → 1944; E2E 507 verdi. Ramo `fix/sid-ricerca`.
- ✅ **S87** vIPI d'aeroporto: tasto «vSOP militare» accanto a «Stampa» quando il vSOP è pubblicato (1-ott,
  committente), lo specchio del «vIPI civile» che il vSOP ha nello stesso posto. Stessa condizione della voce nella
  colonna di destra (`_haMilitare`). A schermo su LIML (c'è) e LIRN (non c'è). Ramo `fix/sid-ricerca`.
- ✅ **S88** ricerca rapida nella vista live (1-ott, committente): chip «🔎 Cerca» per APP e ACC; trova gli scali con
  vIPI/vSOP pubblicati di tutta la divisione (aperti nel pannello dello scalo col loro ACC) e le aree regolamentate
  (mappa + tabella di attivazione che segue le chip). Mappe nate a larghezza 0 ora si reinquadrano. Carta
  `docs/feature/2026-10-01-ricerca-vista-live.md`, con le prossime ricerche proposte. App 3171 → 3180. Ramo `fix/sid-ricerca`.
  Poi (committente, provato sulla copia di produzione): il campo di ricerca sta direttamente in coda alle chip, al
  posto della chip «Cerca»; tolta la scritta «Vista rapida — il mio settore o…».
- ✅ **S89** ricerca della vista live, secondo giro (1-ott, committente): postazioni per callsign/nome/frequenza con
  chi le copre (topologia globale), punti delle SID/STAR pubblicate di tutti gli scali, punti di trasferimento di
  tutti gli ACC (solo staff di divisione), radioassistenze con un punto sulla mappa (`data-points` in vipi-aor.js).
  La proposta «settori» resta proposta (carta §5). Scheda gialla dei cambi: ✕ al posto di «scarta». App 3180 → 3188.
  Poi (committente): i punti delle SID/STAR in coda, dopo le radioassistenze e prima delle aree.
- ✅ **S90** review della vista live prima di pubblicare (1-ott, committente). Corretti: (1) elenco vSOP e statistiche di
  divisione NON più a riconnessione discreta (hanno «Crea» e «pubblica»: un clic perso lì in silenzio sembrerebbe
  riuscito); (2) 🔴 la ricerca ha una MEMORIA CONDIVISA di processo (`MemoriaRicercaLive`, 5 minuti, un cancello per
  elenco): dieci utenti che cercano insieme caricano una volta, prima ognuno rileggeva accordi di tutti gli ACC e
  procedure di tutti gli scali a ogni ricerca; (3) topologia globale in memoria (1 minuto) invece di ricostruirla a ogni
  clic; (4) il dettaglio di una postazione si ricalcola a ogni giro del feed; (5) le sole cifre («128») cercano anche
  i nomi (area P128), solo le cifre col punto sono soltanto frequenza; (6) verificata a schermo la finestra Trasferimenti
  in compatta (36 righe, una riga ciascuna); (7) pannello senza documento senza «vista rapida» in italiano fisso, e
  nella ricerca ICAO/nome/ACC accanto a «Risultati». App 3190. (8) deciso col committente: sulle postazioni
  d'aeroporto (TWR/GND/DEL) il campo sta in testata accanto alla postazione, e i risultati prendono il posto della vista
  rapida dello scalo.
  Ramo `fix/sid-ricerca`.
- ✅ **S91** documenti uniti: ogni documento tiene la SUA regola di lingua (1-ott, committente: «se unisco un documento
  bloccato e uno bilingue si applica solo una regola delle due», LIRP: vIPI bilingue + vSOP solo inglese). Prima la
  lingua della pagina era della porta, e il membro ne prendeva etichette, intestazioni e prosa generata (vSOP inglese
  con le tabelle in italiano; dal vSOP, vIPI tradotta con le intestazioni inglesi). Rimedio in due tempi: il
  caricamento di ogni membro sta in un blocco `ReadingLanguageContext.Rendering` (dentro decide il membro, alla
  chiusura torna la porta; tolto `fissaLaPagina`); il corpo riceve la sua lingua per cascata e i 30 componenti del
  corpo ereditano `ComponenteDelDocumento` (`L` per cascata; `ValidityStamp` con `Scegli`). Gettone «solo in
  inglese» anche sotto il titolo del membro. Guardia che scende dai tre corpi e rifiuta un `@inject … L`. Carta
  `2026-09-03-documenti-uniti.md` §3. Test Ui 1944 → 1947 (3 rossi sul codice di prima). A schermo su copia del DB
  (LIBV, vSOP bloccato in inglese): dalla vIPI in italiano il vSOP ha «Field data / pilots only / No rows»; dal
  vSOP la vIPI ha «FREQUENZA / PISTA». Ramo `fix/lingua-unione`.
- ✅ **S92** editor di un documento unito: la lingua si imposta documento per documento (1-ott, committente via
  Master, LIRP). Il pannello di pubblicazione aveva una sola riga «Lingua di pubblicazione», che scriveva sulla porta:
  ora una riga per membro (titolo, lingua, «solo in questa lingua»), salvata per ID del documento. Documento solo:
  invariato. Test `ReleasePanelTests` 3 (rossi sul codice di prima); Ui 1947 → 1950. A schermo su copia (editor LIBV):
  la casella del vSOP cambia solo il vSOP, quella della vIPI solo la vIPI, e reggono al ricarico. Ramo
  `fix/lingua-editor-unione`.
- ✅ **S93** contatore delle aperture e i più letti sulla pagina dell'ACC (1-ott, committente). Una riga per documento
  e per giorno (`AperturaDocumento`, migrazione additiva `ApertureDocumenti`), +1 su ogni richiesta della pagina
  PUBBLICA (vIPI d'aeroporto, vSOP militare, APP, vLoA; niente bozze, anteprime, editor). Sulla pagina dell'ACC i tre di
  ogni scheda sono: prima gli «in evidenza» a mano, poi i più aperti negli ultimi 90 giorni, poi per nome; lo scalo somma
  vIPI e vSOP; il numero accanto alla voce solo allo staff. Pagine elenco invariate. Carta
  `2026-10-01-aperture-documenti.md`. Test App 3190 → 3193, Infra 2075 → 2080, Ui 1947 → 1952. A schermo su copia
  (LIBB, con un cookie per spegnere la cache anonima): LIBR 3 aperture e LIBD 2 salgono in cima, la bozza di LIBC non
  conta. Ramo `fix/aperture-documenti`.
- ✅ **S94** due ritocchi (1-ott, committente). (1) `/services`: scheda esterna «Discord di divisione»
  (https://discord.ivao.it/) accanto a «Prenotazioni ATC e FRA», icona nuova `chat`; i collegamenti esterni contati
  passano a tre. (2) Tabella SID del documento sul telefono: «Transition» finiva sopra «Initial climb» (colonna ~68px);
  sotto i 760px di schermo l'intestazione è «Tran.» (`<abbr title="Transition">`). A schermo su copia: a 390px «Tran.»
  finisce 16px prima di «Initial climb», su desktop resta «Transition». Ui 1955 → 1956. Ramo `fix/discord-transition`.
- ✅ **S95** controllare con un account dell'evento (1-ott, committente). Durante un evento si controlla con VID dati
  dall'organizzazione e la vista live non trovava nessuno. Lo staff scrive i VID degli account nel pannello di
  `/services/event` (colonna `EventKits.VidEvento`, migrazione additiva `VidAccountEvento`); mentre l'evento si vede e
  la lista non è vuota, in `/services` accanto ai profili c'è «Controlli con un account dell'evento?» →
  `/services/event/account`: VID in lista e online adesso → la vista live usa quel VID fino alla fine dell'evento (max
  12 h), torna al proprio se l'account cade, chi cambia l'evento manda fuori tutti, audit «EventAccount». Scelte del
  committente: chiunque entrato, nessuna esclusiva, lista dentro l'evento dei profili, porta nell'hub e non nella vista
  live. Carta `2026-10-01-account-evento.md`. App 3193 → 3202, Infra 2080 → 2081, Ui 1956 → 1962. A schermo su copia
  (utente 123456 non staff, ATC finti LIBD_TWR=704798 e LIBD_APP=704799, lista «704798 LIBD_TWR»): scheda nell'hub,
  999999 e 704799 rifiutati, 704798 → `/services/vsop/live/LIBD_TWR`, LIBD_APP resta chiusa; da staff la riga
  «LIBD_APP 704799» si rifiuta dicendolo, la lista giusta si salva e regge al ricarico. Ramo `fix/vid-evento`.
  Poi (committente): sopravvive a un RIAVVIO del sito — chi usa che cosa si salva anche nella tabella
  `AccountEventoInUso` (seconda migrazione additiva) e all'avvio si ricarica; le voci scadute restano fuori.
  Poi (committente): la lista dei VID si cancella da sola 7 giorni dopo la fine dell'evento, o alla data scritta dallo
  staff nella scheda (colonna `EventKits.VidSvuotaUtc`, terza migrazione additiva); pulizia `VidEventoPulizia` ogni ora.
- ✅ **S97** coordinamenti e struttura, cinque passi (4-ott, committente: «dobbiamo tornare a rivedere i coordinamenti e
  la sector-structure») — fuso e **online in 1.57.0** (8-ott, §A149). Carte
  [`2026-10-04-copertura-unica.md`](../feature/2026-10-04-copertura-unica.md) (motore, banco, sposta, avviso 4b) e
  [`2026-10-06-sezioni-condivise.md`](../feature/2026-10-06-sezioni-condivise.md) (clausole condivise e ordine: vale
  il §10 e il §11, i §3–§5 sono il primo giro). Ramo `fix/copertura-unica`, cancellato dopo la fusione. Piano deciso con lui: (1) un solo motore di copertura, (2) banco di prova in Struttura,
  (3) banco sui trasferimenti, (4) sposta sezione/clausole fra accordi + avviso «quota fuori banda», (5) sezione
  condivisa fra più accordi (Trapani ⇄ SU per i GAT e ⇄ MIL per gli OAT; nel documento una tabella per accordo).
  Principio: lo scritto comanda, la geometria avvisa (i trasferimenti degli APP avvengono anche un po' fuori).
  - ✅ **Passo 1 — un solo motore di copertura.** Il difetto: a Milano «WS2+ES2+WS5» e «WS2+ES2» non uscivano giuste
    insieme, qualunque padre si desse a ES5, perché la tabella delle configurazioni (`AorService`) risaliva i soli
    padri e le righe di ripiego con la fascia le leggevano solo i trasferimenti, dal lato di chi riceve. Ora
    `FallbackChain.Holders` (chi tiene un settore, fascia per fascia) la usano AoR, tabella delle configurazioni
    (un settore diviso per quota sta sotto tutti e due gli aperti, con la fascia), chi CEDE un trasferimento (alla
    quota di ogni punto: `TransferResolution`, pura) e il filtro «non passare a te stesso» della vista live (decide
    il ricevente risolto, non più «è un mio discendente chiuso»). `Topology.Bands` porta le bande dei cataloghi.
    **Codice comune** `Vipi.Application` (`Aor/`, `Content/`, `Live/`) e `Vipi.Infrastructure` (`TopologyBuilder`).
    Niente migrazione, niente `deploy/`. A tabella dei ripieghi vuota non cambia niente (S1–S10 dell'AoR verdi
    senza toccarli). Rossi sul codice di prima: 8. App 3208 → 3233, Infra 2083 → 2084. ▶ Le vIPI ACC vanno
    ripubblicate per vedere la tabella giusta nel documento pubblico. Aperto: `UnificationRule` resta (zero righe,
    nessun editor): toglierla è una migrazione che cancella una tabella, slice a parte.
  - ✅ **Passi 2 e 3 — il banco di prova.** In fondo a Struttura, sezione «Banco di prova» (chiusa di suo): scelto
    un ACC si aprono e chiudono settori d'area e avvicinamenti, e sotto escono «chi tiene cosa» (con la fascia se
    un settore si divide; chi raccoglie da fuori; quel che non raccoglie nessuno) e i trasferimenti dell'ACC con
    cedente e ricevente veri, evidenziati dove non sono quelli scritti. Non ha un motore suo
    (`CoverageBenchService` → `FallbackChain.Holders` + `ResolveForAccAsync`), non scrive, non chiede il lock;
    fuori dall'elenco tutto è aperto; scenari pronti = configurazioni della vIPI pubblicata. Link «⚗ Banco di
    prova» dai Trasferimenti (`?bench=<ACC>`). Guida `#struttura` (IT/EN): la catena di ripiego — che non c'era
    scritta — e il banco. **Codice comune** `Vipi.Application` (`Content/CoverageBench.cs`, DI). App 3233 → 3241,
    Ui 1962 → 1969. A schermo su un database nuovo e inventato (struttura di Milano, un accordo ES5 → LIPP): le
    due configurazioni escono giuste; con ES5 chiuso e WS5 aperto il punto a FL350 lo cede WS5 e quello «as
    coordinated» lo cede ES2 (senza quota la riga con la fascia non si valuta). 🔴 Per strada: Struttura dà 500 se
    un import non è mai riuscito (`SogliaTimbro`, data 0001-01-01) — segnalato a parte, non corretto qui.
  - ✅ **Passo 4 — spostare fra accordi.** Nei Trasferimenti: ⇢ sulla testata di una sezione la sposta intera,
    «⇢ Sposta…» nella barra delle clausole scelte sposta quelle. Si indica «chi cede → chi riceve» (i campi partono
    da quelli di adesso) e il lavoro va nell'accordo di quella coppia, che nasce se non c'è; le clausole entrano
    nella sezione gemella (stesso traffico, stessi scali). Il verso si ricalcola sui lati canonici dell'accordo di
    arrivo, i gruppi di varianti prendono numeri nuovi e si spostano interi, l'annulla rimette i POSTI di prima
    (`AgreementMoveUndo`) e toglie quel che era nato solo se è rimasto vuoto. **Codice comune**
    `Vipi.Application` (`AgreementMove.cs`, porte) e `Vipi.Infrastructure` (`EfAgreementRepository`). Niente
    migrazione. Guida `#accordi` (IT/EN). Infra 2084 → 2102 (12 suoi, più 6 dei presidi che provano OGNI scrittura
    degli accordi contro ruolo e lock: le tre nuove ci sono entrate da sole, verdi), Ui 1969 → 1974. A schermo su database inventato:
    clausola a FL350 da ES2 ⇄ LIPP a ES5 ⇄ LIPP (accordo creato) e annulla; sezione intera verso WS5 e annulla.
  - ✅ **Sulla copia di produzione** (6-ott, copia del 1° ottobre in un MariaDB dello scratchpad; l'interfaccia no,
    serve il login vero: ho fatto girare il motore dalle porte delle pagine, adesso e coi soli padri). 28
    configurazioni in 11 blocchi: cambiano 2 tabelle, la stessa — LIMM «Conf 2 b» (WS2 + WS5), pubblicata e bozza:
    ES5 passa da WS2 a WS5. Le altre 26 identiche. 232 punti di trasferimento: zero cedenti diversi da prima (ES5 e
    WS5 in produzione non cedono ancora niente). 🔴 Ha smentito la regola di 4b: in produzione ES2 e WS2 sono
    SFC–UNL, quindi «FL350 fuori dalla banda di ES2» è falso; va confrontato con il settore più specifico che tiene
    quel cielo a quella quota. `UnificationRules`: zero righe in produzione. Carta §9.
  - ✅ **Passo 5 — sezioni condivise fra più accordi** (6-ott). Carta
    [`2026-10-06-sezioni-condivise.md`](../feature/2026-10-06-sezioni-condivise.md). Trapani ha coordinamenti che
    valgono uguali verso `LIRR_SU` (GAT) e `LIRR_MIL` (OAT); una sezione stava in un accordo solo. Deciso col
    committente: collegata, non copiata — modificarla cambia in tutti, toglierla da un accordo la stacca da quello,
    «Stacca» ne fa una copia, nel documento una tabella per accordo. Tabella nuova `AgreementSectionShares`
    (**migrazione additiva** `SezioniCondivise`, due provider), col verso sulla presenza. `ListByAccAsync` dà a ogni
    accordo le sezioni di casa e le ospiti: chi legge (documenti, vista live, matcher, banco) non cambia. Il
    contenuto si distrugge solo con l'ultima presenza: tolta dall'accordo di casa, o eliminato quell'accordo, la
    casa passa al primo ospite. Pagina: etichetta «⛓ condivisa con …», ⛓ condividi, ✂ stacca, ✕ che toglie da
    questo accordo, annulla per ogni gesto; vista a elenco con chiave (accordo, clausola). **Codice comune**
    `Vipi.Domain`, `Vipi.Application`, `Vipi.Infrastructure`. Guida `#accordi` (IT/EN). App 3241 → 3242, Infra
    2102 → 2132, Ui 1974 → 1985. A schermo su database inventato: condividi, altro accordo, elenco a 6 righe,
    togli e annulla, stacca e annulla. Non aperto a schermo il documento reso con una sezione condivisa.
  - ✅ **Via le regole di unificazione** (6-ott, carta del passo 5 §7 e §9). `UnificationRule` era un secondo modo
    di dire chi tiene chi: nessun editor, zero righe in sviluppo e in produzione. Tolti entità, `Topology.Rules`,
    il passo in `AorService`, la lettura in `TopologyBuilder`; **migrazione distruttiva**
    `ViaLeRegoleDiUnificazione` (una `DropTable`, due provider), separata da quella additiva. Trovato togliendola:
    `AgreementSectionShare` mancava fra le entità che segnalano «Coordinamenti» in `ModificheInAttesa` —
    condividere una sezione non avrebbe rimesso «da rivedere» i documenti. **Codice comune** come sopra. App
    3242 → 3241, Infra 2132 → 2131 (i casi che provavano il motore tolto).
    **Sulla copia della produzione del 1° ottobre** (seconda base, buttata dopo): sei migrazioni applicate, la
    tabella aveva zero righe e non c'è più; le due sezioni vere di Trapani (`LIRR_SU_CTR ⇄ LICT_APP`, 19 clausole)
    condivise con `LIRR_MIL_CTR` — accordo creato alla prima, riusato alla seconda, stessi id di clausola nei due
    accordi, 19 punti derivati per parte.
  - ✅ **Passo 5 rifatto: si condivide la CLAUSOLA, non la sezione** (7-ott). Il committente ha provato il primo
    giro: «deve essere possibile condividere anche la singola clausola… se esiste una sezione uguale si linka a
    quella, non se ne crea una nuova». Carta del passo 5, **§10**. Tabella `AgreementClauseShares` (clausola →
    sezione ospite di un altro accordo); `AgreementSectionShares` se ne va (**migrazione `ClausoleCondivise`**, due
    provider: crea l'una, cancella l'altra — che in produzione non è mai esistita). Nell'accordo di arrivo la
    clausola entra nella sezione con stesso traffico/verso/scali, che nasce solo se manca. Un gruppo di varianti
    viaggia intero; i numeri di gruppo nuovi sono unici in tutto l'archivio. ✕ guardando un accordo toglie da
    quello; in elenco, e per una variante sola di un gruppo condiviso, elimina ovunque (la conferma lo dice).
    Annulla come stato: la fotografia della clausola ricorda dov'era. Via `RemoveSectionAsync`,
    `DetachSectionAsync`, `UndoPresenceAsync` e il verso per presenza. Trovato rifacendolo: l'annulla
    dell'eliminazione in blocco esplodeva con la prima clausola condivisa in elenco (sorelle doppie).
    **Codice comune** `Vipi.Domain`, `Vipi.Application`, `Vipi.Infrastructure`. Venti mutazioni, venti rosse.
    Sulla copia della produzione: 7 migrazioni, Trapani ⇄ MIL a clausole (1, poi 12 nella sezione già nata, poi 6).
    A schermo su database inventato: condividi nella sezione che c'era, togli e annulla, stacca e annulla, elenco.
  - ✅ **4b — l'avviso «quota di un altro settore»** (7-ott, carta della copertura §10). Non «quota fuori dalla
    banda del settore scritto» (ES2/WS2 sono SFC–UNL: non scatterebbe mai) ma «su quel punto, a quella quota, c'è
    un settore più specifico che pende da quello scritto e tiene quel cielo»: lo dice la geometria
    (`AgreementLevelCheck`, puro), solo per gli enti d'area, mai sul confine esatto, mai per l'altro capo
    dell'accordo. Voce del cruscotto delle lacune col tasto ⇢ che prepara lo spostamento; non sposta da solo.
    **Codice comune** `Vipi.Application`. Sulla copia della produzione: 3 avvisi su 198 clausole (Zagabria
    `LDZO_CTR`/`LDZO_S_CTR` su AIOSA, Milano `WS2`/`ES2` su NELAB).
    App 3241 → 3256, Infra 2131 → 2142, Ui 1985 → 1988.
  - ✅ **Secondo giro del 7-ott: il tasto dove lo si cerca, l'accordo intero, l'ordine** (carta del passo 5, §11).
    Il committente non aveva trovato come condividere una clausola sola (il gesto stava solo nella barra delle
    scelte): ora **⛓ è sulla riga**, oltre che sulla sezione, e c'è **⛓ Condividi… sull'accordo intero**
    (`ShareAgreementAsync`: si cambia uno dei due enti, ogni sezione va nella sezione uguale dell'altro accordo,
    un annulla solo). E ha chiesto «diversi modi di ordinarli, tipo quello alfabetico»: ogni sezione ha un
    **ordine dichiarato** (`AgreementSection.ClauseOrder`: a mano · alfabetico per punto · per quota), salvato,
    che vale nella pagina, nei documenti e nella vista live — ed è quel che mette le clausole ospiti al loro posto
    invece che in coda. L'ordine scritto a mano non si tocca (`StoredOrder`). **Migrazione additiva
    `OrdineDelleClausole`** (una colonna, default `Manual`), due provider. **Codice comune** `Vipi.Domain`,
    `Vipi.Application`, `Vipi.Infrastructure`. La suite ha fermato una colonna con default senza lunghezza su
    MySQL (`MySqlStringLengths`). App 3256 → 3263, Infra 2142 → 2150, Ui 1988 → 1991. A schermo su database
    inventato: i tre gesti, annulla compreso.
- ✅ **S98** un import mai riuscito non è un giro dell'anno 1 (4-ott, il difetto trovato per strada in S97) — fuso e
  **online in 1.57.0** (8-ott). Ramo `fix/import-mai-riuscito`, costruito SOPRA `fix/copertura-unica` @ `cf603201`
  (stessi conteggi, stesso registro).
  - **Difetto**: database nuovo e sorgente IVAO irraggiungibile → Struttura rispondeva 500
    (`ArgumentOutOfRangeException` in `SogliaTimbro.Calcola`).
  - **Causa**: il primo tentativo fallito crea la riga in `ImportStates` (`MarkFailureAsync`) con `LastSuccessUtc` a
    `default(DateTime)` — la colonna non è nullable — e `EfImportStateStore.GetLastSuccessAsync` la restituiva tale e
    quale: `0001-01-01` al posto di «mai riuscito». Chi ci toglie un margine lancia.
  - **Non era solo Struttura** (letti tutti i chiamanti): Pendenti (`PendingOverviewService`, stessa sottrazione su
    `AirportDirectory`); il giro della deriva (`ImpactDriftUseCase`, che di `SogliaTimbro` aveva una COPIA della
    formula, e falliva ogni notte); lo storico ATC, che dopo un primo fallimento non ripartiva più
    (`InizioFinestra` lanciava a ogni ritentativo, e `primoGiro` risultava falso). I cancelli «già fatto» delle
    riconciliazioni non c'entrano: per quelle chiavi un fallimento non si registra mai.
  - **Rimedio**: (1) alla sorgente, `GetLastSuccessAsync` dice `null` se la riga c'è ma nessun giro è riuscito — è il
    contratto che l'interfaccia aveva già scritto; (2) rete in `SogliaTimbro.Calcola`: una data da cui il margine non
    si toglie è «non lo sappiamo»; (3) la deriva usa `Calcola` invece della copia (tolto `MargineDelTimbro`).
    **Codice comune** `Vipi.Application` (`Abstractions/IImportStateStore`, `Content/SogliaTimbro`,
    `Content/ImpactDriftUseCase`) e `Vipi.Infrastructure` (`EfImportStateStore`). Niente migrazione, niente `deploy/`.
  - **Test**: rossi sul codice di prima 2 (`SogliaTimbroTests`, puro, con la stessa eccezione dello stack;
    `ImportStateStoreTests`, che leggeva `0001-01-01`). App 3241 → 3244, Infra 2102 → 2103, net8 e net10.
  - **Prova**: host isolato su database nuovo con `Ivao__BaseUrl=http://127.0.0.1:9`: con `Acc` a `0001-01-01` e
    `AirportSector` riuscito (lo stato del difetto) Struttura risponde 200 e il giro `ImpactDrift` riesce. Solo via
    HTTP (il prerender, dove nasceva il 500), non in un browser; Pendenti non provata a schermo.
- ✅ **S99** falso «Trasferimento senza ripiego» su LIMM, che tiene `/vsop/health` in Degraded (8-ott, assegnato dal
  Master con la 1.57.0 online; pacchetto previsto 1.57.1 — **non lo è più: c'è una migrazione**). Ramo
  `fix/senza-ripiego-falso`, da `main` @ `ad490b3e`. Il committente ha dato la regola e l'ha allargata: vedi «Com'è
  finita», in fondo a questa voce. Le righe qui sotto sono quel che si sapeva prima di parlargli.
  - **Il rilievo** (produzione, unico «grave» in Diagnostica): ACC LIMM, «Chiuso il ricevente il traffico va su
    UNICOM, ma quel punto lo copre qualcun altro: manca un ripiego (LIMM_WS2_CTR → LIMM_ES2_CTR)».
  - ⚠️ **Come si legge**: la freccia è «**ricevente** → chi copre il punto», non cedente → ricevente. Una clausola
    ha `LIMM_WS2_CTR` come ricevente; chiuso lui la catena non porta a nessuno (è radice), ma con tutti gli **altri**
    aperti la geometria dà quel punto a `LIMM_ES2_CTR`, che da WS2 pende.
  - **Dove nasce**: `ConsistencyReportService.Analyze`, blocco «4-septies» (il commento del Master dice
    «4-quinquies»): `RisalitaScala.FinisceSubitoSuUnicom`, poi `rinvio.Con(SenzaDiLui(tutti, ricevente)).Risolvi(…)`.
    La sonda toglie il **solo** ricevente e lascia aperti i settori che ne dipendono.
  - **Il committente**: «secondo me è un errore, WS% non può essere aperto se non è aperto il WS2» — lo scenario
    «WS2 chiuso e un suo settore aperto» non esiste, quindi non manca nessun ripiego.
  - **Correzione candidata, da NON scrivere prima della sua risposta**: chiuso il ricevente, un settore che da lui
    pende non conta come «qualcun altro» (o si chiude con lui). ⚠️ «Il figlio non apre senza il padre» non è vero in
    generale — un APP sta aperto col suo CTR chiuso — ma per un ricevente CTR la sonda guarda solo i CTR (filtro di
    rango di `CoverageFallback`): la regola riguarderebbe i soli CTR che pendono da un CTR.
  - **Da capire**: il codice della sonda e dei suoi ingressi (`ConsistencyReportService`,
    `EfConsistencyReportRepository`, `RisalitaScala`, `CoverageFallback*`) **non è cambiato** con la 1.57.0, e il
    2 ottobre la salute era Healthy. O sono cambiati i dati di Milano, o c'entra un pezzo indiretto (topologia, catena
    di ripiego). Sulla copia del 1° ottobre il 4b di S97 dava `NELAB FL150` scritto per WS2 e tenuto da ES2, ma lì
    WS2 **cedeva**: può essere lo stesso punto o un altro.
  - **Chiesto al committente**: (1) «WS%» era WS5 o ES2 — quali settori di Milano aprono solo con WS2 aperto; (2) se
    la regola vale per tutti gli ACC o solo per alcune coppie (nel secondo caso va dichiarata in Struttura); (3) se
    dopo la 1.57.0 ha toccato accordi o struttura di Milano; (4) una copia fresca della produzione da Diagnostica,
    per riprodurre il rilievo e vedere quale clausola lo fa scattare (quella di S97 è stata cancellata).
  - Sulla stessa schermata, solo avvisi, non muovono la salute e non sono in questo lavoro: «CoP senza posizione»
    (LIBB: UKOVA, LIMM: GEN) e «Area fantasma» LI R40x sulla clausola #28 di LIBB.
  - **Com'è finita (8-ott).** Il committente: non è «il figlio non apre senza il padre» — ES5 apre solo con WS5,
    che non è suo padre; LIMF_WW0 esclude LIMF_WN0, che è suo figlio: «la gerarchia non ci aiuta». E ha proposto di
    **dichiarare in Struttura le configurazioni possibili di ogni gruppo di settori** e riportarle da sole nel
    documento. Fatto così; nessun vincolo fra gruppi («no»). Carta: `docs/feature/2026-10-08-configurazioni-possibili.md`.
    - **Che cosa c'è**: il modello puro `ConfigurazioniPossibili` (un elenco parla dei soli settori che nomina,
      «tutti chiusi» è sempre previsto, un gruppo senza elenco non ha vincoli; le regole «apre solo con / mai
      insieme a / da solo» si **ricavano** e si mostrano); la tabella `SectorConfigurationSets`, una riga per
      gruppo (settori d'area di un ACC, o un ente con le sue posizioni), col suo servizio sotto il lock della
      struttura; in **Struttura** la sezione «Configurazioni possibili» (lo stesso editor che stava nel documento,
      con «Applica») e il banco di prova che prende da lì gli scenari e dice «non prevista»; la **Diagnostica**
      (sonda di «Trasferimento senza ripiego» e scala di risalita) che, chiuso un settore, chiude anche chi senza
      di lui non può stare aperto; il **documento** (vIPI ACC e vIPI APP) che le legge dalla struttura — sezione
      `configurations` diventata derivata, in sola lettura negli editor — e il **travaso** all'avvio.
    - **Le release già uscite non cambiano**: leggono il `BodyJson` del loro snapshot. Quelle nuove portano un
      segno (`DocReleasePayload.ConfigurazioniDallaStruttura`) e leggono la voce congelata, o la struttura se la
      sezione è Live. Dal documento non si cancella niente (carta §5 e §5-bis).
    - 🔴 **«L'elenco è completo»: un elenco vincola solo se lo si dichiara** (aggiunto l'8-ott, dopo la prova
      vera). La prima stesura faceva vincolare ogni elenco, e il travaso portava come vincoli quelli che nei
      documenti erano esempi: sulle sessioni vere Milano, Padova e Bologna stanno in una configurazione scritta
      il 100% del tempo, Roma il 2% (EW da solo il 42%), Venezia il 2%, Torino il 5%. Al rilascio la scala di
      risalita di Roma avrebbe detto UNICOM. Ora ogni elenco ha la casella (`SectorConfigurationSet.IsExhaustive`),
      il travaso li porta **tutti spenti**, e le conseguenze si mostrano al condizionale finché non è accesa
      (carta §3-bis). ⚠️ Quindi il rilievo di Milano **non sparisce col rilascio**: sparisce quando il committente
      accende l'elenco dei settori d'area di LIMM.
    - **Codice comune**: `Vipi.Application` (`Aor/Topology`, `Content/*`, `Diagnostics`). **Migrazione sì**:
      `20261008093938_ConfigurazioniPossibili` (SQLite) / `20261008093953_…` (MariaDB), solo `CREATE TABLE`
      (rigenerata sul ramo per la colonna della casella: quella di prima non è mai uscita dal ramo). Niente `deploy/`.
    - **Test**: Application 3266 → 3299, Infrastructure 2151 → 2184, Ui 1991 → 2000, net8 e net10; E2E 507.
    - **Prova sulla copia di produzione** dell'8 ottobre (MariaDB isolato, build di questo ramo): la migrazione
      passa; il travaso porta in Struttura gli elenchi di **8 gruppi** (LIMM, LIRR, LIPP, LIBB d'area; gli enti
      LIMF_WW0_APP, LIPZ_SE0_APP, LIPE_W_APP, LIBD_CS0_APP) e al riavvio dopo nessuno. `/vsop/health`, riavviando
      con l'elenco di Milano **vuotato**: «1 errori nel report di consistenza» — il rilievo di produzione,
      riprodotto; con l'elenco travasato: zero errori. ⚠️ La prova va fatta col **sectorfile acceso**: le
      coordinate dei punti vengono da lì (`CopPositionsProvider`), e spento la sonda è cieca — il primo giro, col
      sectorfile spento, non distingueva i due casi. ⚠️ Sul banco la salute resta Degraded per «Cache ATC online
      non aggiornata»: è l'API IVAO spenta apposta, e in `VipiHealthCheck` viene **dopo** il conteggio degli errori.
    - **Secondo giro sulla stessa copia, con la casella e col login vero** (il committente è entrato nel browser
      della chat): migrazione e travaso, 8 gruppi tutti spenti, salute «1 errori nel report di consistenza» come
      in produzione; in Struttura, preso il lock, accesa la casella sui settori d'area di LIMM e applicato;
      Diagnostica senza il rilievo, `/vsop/health` **Healthy** al rinnovo della cache del report. L'anteprima
      della vIPI Milano mostra le tabelle delle configurazioni dei due blocchi, prese dalla Struttura. ⚠️ La vIPI
      pubblica di Milano risponde «non disponibile» perché in produzione il documento è **nascosto**: non è di
      questo lavoro.
    - **Prova a schermo** (host isolato su database nuovo, Milano inventata seminata: 5 CTR, 3 APP, l'ente
      Torino–Genova; browser vero, misure dal DOM): in Struttura, preso il lock, la sezione «Configurazioni
      possibili» mostra i due gruppi (i settori d'area senza il MIL; l'ente con le sue tre posizioni); scritte le
      quattro di Milano le conseguenze dicono ES2 e WS5 «solo con WS2», ES5 «solo con WS2, ES2, WS5», e «Applica»
      le scrive; a Torino con le tre del documento esce «WN0 apre solo con LIMJ_WS0» e «LIMJ_WS0 non da solo», e
      aggiunte {WN0} e {WS0} spariscono — **prima** di applicare. Il banco di prova elenca le nove configurazioni
      come scenari pronti e, chiuso WS2 a mano, dice «Non è una configurazione prevista — LIMM: ES2 + ES5 + WS5».
      Nell'editor della vIPI ACC la sezione Configurazioni mostra le quattro tabelle dalla Struttura, in modifica
      il rimando a Struttura e nessun campo. Nessun errore in console.
    - ⚠️ **Visto a schermo, da sapere**: il banco parte da «tutti aperti», e con un elenco completo che ha
      un'esclusione (WW0 e WN0) quello scenario è per forza «non previsto»: l'avviso c'è fin dall'apertura.
      Chiesto al committente (8-ott): «lascia così».
    - **Terzo giro, stessa copia, stesso login**: a Torino–Genova aggiunte {WN0} e {WS0} e accesa la casella —
      le conseguenze perdono «WN0 solo con LIMJ_WS0» prima di applicare; il **banco** su LIMM elenca le nove
      configurazioni, con «Conf 2» (ES2 + WS2) non avvisa, chiuso WS2 a mano dice «non prevista dall'elenco
      completo — LIMM: LIMM_ES2_CTR». **Pubblicata la vIPI Milano** dall'editor: la release nuova (#2, AIRAC 2610)
      porta il segno `ConfigurazioniDallaStruttura` e quattro voci congelate in più (22 contro 18), una per
      blocco — quella di Torino con le **cinque** configurazioni della Struttura, mentre il `BodyJson` rimasto
      nel documento ne ha ancora tre; la release di prima (#1) non ha segno e tiene il suo `BodyJson`. **vIPI APP
      propria** (Bologna, `LIPE_W_APP`): l'anteprima mostra le tre tabelle dalla Struttura, l'editor in modifica
      il rimando e nessun campo. Nessun errore in console.
    - **Non provato**: la vista pubblica di una release nuova con un documento visibile (Milano in produzione è
      nascosto: la release è stata letta dal database, non dalla pagina); il rilievo con la build 1.57.0 sulla
      stessa copia (si è riprodotto con questa build e l'elenco spento, che percorre lo stesso codice di prima).
    - **Resta al committente, in produzione dopo il pacchetto**: (1) accendere «L'elenco è completo» sui settori
      d'area di **LIMM** — è il gesto che chiude il rilievo; (2) a Torino–Genova aggiungere {WN0} e {WS0} da soli
      (le conseguenze lo mostrano: «WN0: apre solo con LIMJ_WS0»), e solo dopo accendere; (3) Roma e Venezia:
      lasciare spento, o riscrivere l'elenco; Padova e Bologna tornano con la realtà e si possono accendere;
      (4) ripubblicare le vIPI ACC.
    - **Chiuso l'8 ottobre** («va bene così, chiudi»): build Release senza avvisi, suite degli assiemi toccati
      verdi, CI verde. Fuso dal Master lo stesso giorno e **online con la 1.58.0** dall'8 ottobre sera (§A150);
      il ramo `fix/senza-ripiego-falso` non c'è più. La copia di produzione usata per le prove è stata
      **cancellata** dallo scratchpad il 9 ottobre, su «sì» del committente (dati, log, MariaDB isolato).
    - **Per chi riprende il tema** — quel che non è stato fatto, tutto in carta §7: la vista live che dice
      «configurazione non prevista»; un rilievo di Diagnostica per un settore cancellato dai cataloghi e rimasto
      in un elenco; i settori fra cui un gruppo sceglie, calcolati in due posti; i gruppi APP senza membri, che non
      si travasano. E una cosa da ricordare prima di provare la sonda dei trasferimenti dal vivo: **il sectorfile
      va lasciato acceso**, perché le coordinate dei punti vengono da lì.
- ✅ **S100** accordi: l'ordinamento col verso, in albero e in elenco, e i tasti di riga che non escono più dal
  bordo (9-ott, chiesto dal committente con due foto). Fuso e **online in 1.59.0** dal 10-ott (§A151); il
  committente l'ha guardato online e ha confermato le scelte del filone («sì, vanno bene»).
  - **Cosa chiedeva**: (1) il selettore d'ordine della sezione «adeguato alla UI» — era il `select` nudo del
    browser, bianco nel tema scuro accanto a tasti che non lo sono; (2) ordinare **anche in elenco**: per
    mittente, ricevente, tipo, punti, quota; (3) **ogni** ordinamento anche al contrario (A→Z e Z→A), in tutte
    e due le viste; (4) «la cosa grafica delle icone»: la colonna dei tasti di riga tagliata a destra.
  - **Cos'era**. In elenco si ordinava già — cliccando le intestazioni — ma niente lo diceva (la freccia compare
    solo sulla colonna che sta già ordinando) e il committente non l'ha trovato. In albero il verso non c'era:
    `_sortDesc` valeva solo in elenco. L'ordine **salvato** della sezione (7 ottobre, nato con le clausole condivise)
    aveva tre valori e nessun verso. I tasti di riga erano glifi — ↗ ⑂ ↳ ⧉ ⛓ ✎ — presi ognuno dal font che
    capitava: larghezze diverse, separati dagli spazi del markup, in una colonna a `table-layout:fixed`. Il
    commento nel foglio lo prevedeva («un tasto in più = 44px, e lo fa in silenzio»): col settimo tasto (la
    condivisione, 7-ott) la misura non era stata rifatta, l'ultimo usciva e la tabella scorreva di lato.
  - **Cos'è ora**.
    - `XferSortChip` (nuovo): chiave (un `select` vero, senza la veste del browser) + verso (un tasto: **A→Z** /
      **Z→A**, per la quota **1→9** / **9→1**), con la faccia di un `.btn.ghost`. Lo stesso pezzo nei due posti:
      la **barra** (come si guarda: «Ordina», ora anche in elenco, con mittente · ricevente · aeroporto · tipo
      in più) e la **testata della sezione** (l'ordine salvato). Su «a mano» il verso resta al suo posto, spento.
    - Tendina della barra e intestazioni dell'elenco leggono e scrivono lo **stesso** stato (`_sort`,
      `_sortDesc`): due maniglie, una verità. Tornando in albero una chiave solo-elenco cade su «manuale» e il
      verso si azzera.
    - **Il verso dell'ordine salvato è salvato**: `AgreementClauseOrder` ha due valori in più, in coda —
      `PointsDescending`, `LevelDescending`. ⚠️ La colonna è **testo** (per nome; `varchar(32)` su MySQL):
      **nessuna migrazione**. `AgreementClauseOrdering` ha `KeyOf` / `IsDescending` / `Reverse`.
    - **Chi non ha la chiave resta in fondo in tutti e due i versi** — niente punti, niente quota — nell'ordine
      salvato e nella vista: capovolgere non porta in testa le righe ancora da scrivere. (Prima, in elenco, il
      verso opposto per quota le metteva per prime.) Un gruppo di varianti si muove intero e dentro **non** si
      capovolge. In elenco la quota ora si confronta in piedi (FL e ft sulla stessa scala), come nell'ordine salvato.
    - Tasti di riga e tasti senza parole della testata: icone del set (`Icon`: `arrow-up-right`, `split`,
      `corner-down-right`, `copy`, `link`, `pencil`, `x`; in testata anche `arrow-right-left`, `arrow-right`,
      `scissors`), quadrati 28×26 in una riga flessibile (`.xt-actrow`). La larghezza della colonna è un
      **conto**: n × 28 + (n−1) × 4 + 18 → 208px in albero (6 tasti), 240px in elenco (7). Le due pastiglie di
      riga (⛓ condivisa, ⑂ varianti) portano lo stesso segno del tasto.
    - Voci della tendina di sezione accorciate («per punto», «per quota»): con «alfabetico (punto)» il comando
      era largo 200px e a 1366 la ✕ della testata andava a capo.
  - **Codice comune**: `Vipi.Domain` (`AgreementClauseOrder`, due valori in coda) e `Vipi.Application`
    (`AgreementClauseOrdering`). Niente migrazione, niente `deploy/`. ⚠️ **Tornare a una versione precedente
    dopo che qualcuno ha salvato un verso opposto** non si può senza rimettere «a mano» quelle sezioni: il
    codice di prima non conosce i due nomi nuovi e leggendo la colonna si ferma.
  - **Test**: App 3299 → 3308 (verso opposto per punto e per quota, vuoti in fondo, gruppo intero, i nomi
    salvati che non cambiano), Infra 2184 → 2185 (il verso si salva, si rilegge, arriva a documenti e vista live,
    e tornando a mano l'ordine scritto c'è), Ui 2000 → 2012 (`XferSortChipTests`: il comando, e il filo con la
    pagina). net8 e net10; suite intera verde, conteggi identici all'atteso.
  - **Prova a schermo** (app locale su una copia del database, Edge guidato; LIBB ⇄ LGGG_W_CTR): tema scuro e
    chiaro, 1860 e 1366px, italiano e inglese. Colonna dei tasti: tutti 28×26, l'ultimo 9px dentro il bordo,
    scorrimento laterale **0** in albero e in elenco. Comando alto quanto i tasti accanto (37px in barra, 22 in
    testata). Barra in albero: punti A→Z e Z→A, quota. Sezione «Sorvoli»: per punto nei due versi, salvato,
    **ritrovato dopo un ricarico**, maniglie di trascinamento via con l'ordine dichiarato e tornate «a mano».
    Elenco: mittente, ricevente, tipo, punti, quota nei due versi; clic su un'intestazione → la tendina la
    segue. Nessun errore in console. Non provato: la stampa, e il comando con la tastiera sola.
  - **Non toccato, e si vede**: i glifi della barra (⊞ ⊟ ¶ ▤ ☰) e quelli nei pannelli (⇢ ⧉ nel cruscotto, «⛓
    Condividi…»); la Guida dice ancora «il tasto ⛓» — il segno ora è la catena del set, stessa cosa disegnata.
- ✅ **S101** il motto della divisione nel piè di pagina (9-ott, chiesto dal committente: «it takes time»). Fuso e
  **online in 1.59.0** dal 10-ott (§A151); visto online e confermato, minuscolo compreso.
  - **Dove**: sotto il marchio «ATC Services · IVAO Italy», prima delle due frasi di descrizione, su una riga
    sua — corsivo, un filo più piccolo del marchio, nello stesso bianco. Gli avevo proposto quel posto (è
    l'unico punto del piè di pagina in cui parla la divisione; la striscia in fondo, con diritti e crediti, è
    già piena e andrebbe a capo) e ha detto «mettilo lì».
  - **Com'è fatto**: `DivisionOptions.Motto` (sezione `Division`, default «it takes time», scritto com'è, in
    minuscolo): è della divisione come il nome, e **non si traduce** — per questo non sta nei `.resx`. La riga
    porta `lang="en"`, o in una pagina italiana un lettore di schermo lo leggerebbe all'italiana. Motto vuoto =
    la riga non c'è. ⚠️ È una riga che il piè di pagina dell'hub IVAO Italy non ha: le altre frasi restano le sue.
  - **Codice comune**: `Vipi.Application` (`DivisionOptions`, una proprietà). Niente migrazione, niente `deploy/`.
  - **Test**: Ui 2012 → 2014 (`PieDiPaginaTests`: il motto sta fra il marchio e la prosa, una volta sola, con
    `lang`; una divisione senza motto non ha la riga). Suite intera verde.
  - **Prova a schermo** (app locale su un database **nuovo e vuoto**, Edge guidato; `/services`): tema scuro e
    chiaro, italiano e inglese, 1366 e 390px. Una riga sola, a 4px dal marchio e 12 dalla prosa, nessuno
    scorrimento laterale; il piè di pagina cresce di una riga (350px a 1366).
- ✅ **S102** archivio ATC: ogni riga dice **dove** sta la postazione (10-ott, chiesto dal committente con la
  segnalazione del validatore dei tour). Fuso e **online in 1.60.0** dal 10-ott sera (§A152). ▶ Resta la **prova
  del validatore** sull'archivio, con la sua chiave.
  - **La segnalazione**: «Il nuovo archivio non dà lat/lon […] niente centerpoint, che qui è quello che fa
    funzionare il prefiltro a 400 NM e i cerchi di TWR/GND/DEL senza chiamare IVAO». Senza, il validatore
    avrebbe scaricato da IVAO la forma di ogni postazione aperta nella finestra del volo (~100 per tre ore), e
    si stava scrivendo un ripiego locale (ICAO dal callsign + navdata; da chiedere solo CTR e FSS).
  - **Cos'era**: il whazzup porta il centro di ogni ATC nel `lastTrack` (79 su 79 il 10 ottobre) e
    l'adattatore lo leggeva solo per i piloti. Nessuna chiamata in più.
  - **Cos'è ora**: `latitude` e `longitude` in coda a ogni riga di `GET /vsop/api/v1/atc/sessions`, gradi
    decimali, **`null`** quando non si sa. I dieci campi di prima restano uguali. Dettaglio, regole («in
    coppia o niente», lo 0,0 esatto scartato, si scrive la prima volta e non si sposta) e la prova dal vivo:
    carta `docs/feature/2026-08-28-archivio-atc-mondiale.md` §11.
  - ⚠️ **Per il validatore**: è un **punto**, non l'area (per un CTR può stare lontano dal bordo); e **manca**
    sulle righe scritte prima del carico (dal 1° settembre), su quelle dello storico e su qualche connessione
    che il whazzup dà senza posizione (1 su 90 nella prova). Il suo ripiego locale serve ancora, per quelle.
  - **Migrazione sì**: `CentroDelleSessioniAtc`, SQLite e MySQL, due `AddColumn` nullable su `AtcSessions`
    (additiva: il codice di prima gira sullo schema nuovo). **Codice comune**: `Vipi.Domain` (`AtcSession`),
    `Vipi.Application` (`SourceAtcConnection`, `AtcSessionUpsert`, `AtcArchiveRow`), `Vipi.Infrastructure`
    (`IvaoWhazzupClient`, `EfAtcSessionStore`, `EfAtcArchiveQueries`). Niente `deploy/`.
  - **Test**: App 3308 → 3309, Infra 2185 → 2198, E2E 507 → 508 (il JSON sul filo). Suite intera verde.
  - **Prova dal vivo**: host su database nuovo, poller sul whazzup vero, 89 righe aperte su 90 col centro.
    Non provata la migrazione su una copia del database vero né su MariaDB. La pagina staff
    `/services/stats/world` non mostra il centro (non chiesto).
  - **Com'è finita**: il Master l'ha riprovato sul publish col whazzup vero (96 sessioni aperte su 96 col centro)
    e la migrazione, che qui non era stata provata sui dati veri, **è passata in produzione** (MariaDB): Schema 0
    confermato dal committente il 10-ott sera. **Non fatto, e da fare solo se il validatore lo chiede**: riempire
    le righe scritte prima del carico col centro di una sessione più recente dello stesso callsign (sarebbe un
    dato dedotto in mezzo a dati osservati); un filtro lato server «vicino a un punto».
- ✅ **S103** i **NOTAM della divisione** in testa ai documenti pubblici (12-ott, chiesto dal committente: «in cima
  ai documenti, in una sezione ben visibile, i NOTAM che interessano quell'aeroporto, fino a quando non scadono»).
  Fuso e **online in 1.61.0** dal 12-ott (§A153). ⚠️ Le righe qui sotto raccontano la
  prima stesura; **le vLOA sono poi state tolte** e il resto è stato visto a schermo: vedi «Seguito» in fondo alla voce.
  - **La sorgente** (provata il 12-ott): `GET /v2/divisions/IT/notams/all`, pubblico, 4 voci, 3 KB. Tiene gli
    **scaduti** in elenco; `?now=true` sulla divisione è rotto (dà i 166 NOTAM del mondo); i nostri non cominciano
    tutti per `IT-`; i «PERM» scadono il 31 dicembre. Carta `docs/feature/2026-10-12-notam-sui-documenti.md` §1.
  - **Le regole del committente**: aeroporto, vSOP e APP → il NOTAM riguarda lo scalo; vIPI ACC → riguarda l'ACC, o
    lo scalo di un APP che contiene; da **7 giorni prima** dell'inizio, con dal/al in evidenza; solo nella versione
    pubblica. **Scelta del filone, da confermare**: vLOA → riguarda **tutte e due** le parti (`AmbitoNotam`).
  - **Com'è fatto**: un giro ogni 30 minuti (`NotamImportHostedService`, `Ivao:NotamImportMinutes`) copia l'elenco
    nella tabella `Notams`; **chi è in vigore lo decide la data, alla lettura** (`NotamInVista`), così un NOTAM
    sparisce al suo minuto anche con la sorgente muta. Riquadro `NotamBox`, un componente per le cinque sedi; riga
    «NOTAM» in Sorgenti, senza spunta.
  - **Migrazione sì**: `NotamDellaDivisione`, SQLite e MySQL, una `CREATE TABLE` (additiva). **Codice comune**:
    `Vipi.Domain` (`Notam`), `Vipi.Application` (`INotamSource`, `INotamStore`, `AmbitoNotam`, `NotamInVista`,
    `NotamImportUseCase`, `ImportCategories.Notam`, `ImportAnagrafica.Notam`), `Vipi.Infrastructure`
    (`IvaoNotamClient`, `EfNotamStore`, `IvaoOptions`, `ImportSchedule`). Niente `deploy/`.
  - **Test**: App 3309 → 3338, Infra 2198 → 2225, Ui 2014 → 2039 (net8 e net10). Suite intera verde, build
    Release `--no-incremental` pulita. Presi dai test: lo spazio mancante fra le due date («00:00Zal 1 gen») e la
    cadenza che la pagina Sorgenti non conosceva.
  - **Prova dal vivo**: host su database nuovo, sorgente **finta locale** che serve il corpo **vero** scaricato
    quel giorno più un NOTAM inventato «in arrivo» (nessuna chiamata a IVAO). Le 153 migrazioni SQLite passano da zero; il
    giro parte a 50 secondi dall'avvio, **senza token**, e scrive 5 righe; Sorgenti dice «NOTAM · aggiornata ·
    prossimo fra 30 minuti». Seminati `LIRR` e `LIRQ`, pubblicata la vIPI di LIRQ dall'editor: sulla pagina
    pubblica il riquadro c'è, coi due NOTAM (uno in vigore, uno in arrivo), in italiano e in inglese, tema chiaro
    e scuro, a 375px; in **bozza** e in **anteprima di release** non c'è. Dal telefono è uscito un ritocco (la
    pastiglia si allargava a tutta la riga).
  - ⚠️ **Non visto a schermo**: il riquadro su **vIPI ACC, APP, vSOP e vLOA** (nel database nuovo non c'erano quei
    documenti: le quattro pagine rispondono, ma senza documento non lo disegnano — lì reggono i presidi sul
    sorgente e le regole provate in `NotamSuiDocumentiTests`); la **stampa**; la migrazione su **MariaDB**; il
    giro contro **IVAO vero** dentro l'host (il corpo vero sì, la chiamata vera l'ho fatta a mano con `curl`).
  - **Non fatto** (carta §4): i NOTAM degli altri scali serviti da un APP; l'area disegnata; un tasto «rileggi
    adesso»; un avviso a chi redige quando un NOTAM cambia un documento.
  - **Seguito, lo stesso giorno** (insieme a S104): il committente ha risposto «per le vLOA non prevediamo nulla
    per ora» → **tolto** il riquadro dalle vLOA (`VloaListPage` e `VloaDocumentView` tornano com'erano) e tolta
    la regola `AmbitoNotam.Accordo`; un test dice che quelle due sedi non lo montano. Con il suo ok, la prova è
    stata rifatta su una **copia del database di sviluppo** (cancellata a fine prova): LIRN aeroporto (uno in
    vigore e uno in arrivo; uno a nove giorni non c'è), LIBG vSOP, LICC_APP, vIPI ACC di LIBB e di LIMM (LIMM coi
    due NOTAM **veri**), bozza e vLOA senza riquadro, lo scaduto ITW004/26 da nessuna parte; e la **stampa**, sul
    PDF di Edge (il riquadro esce aperto sotto l'intestazione). Le 29 migrazioni che mancavano alla copia sono
    passate. La CI di S103 è verde, col job `mariadb-schema`. Resta non visto: il giro contro IVAO vero dentro
    l'host (la sorgente della prova era finta e locale, col corpo vero).
- ✅ **S104** i NOTAM **nella vista live** (12-ott, chiesto dal committente: «dato che sono importanti, finiscano
  anche nella pagina live»: una chip rossa «! NOTAM» fra il nome della postazione e il campo di ricerca, che si
  vede se un NOTAM riguarda l'ente e apre sotto una sezione dove leggerlo come nel documento). Fuso e **online in
  1.61.0** dal 12-ott (§A153). ⚠️ Il pannello che nasceva al clic è poi diventato una sezione sempre presente e
  chiusa: vedi S106.
  - **La regola**: la stessa del documento di riferimento, dichiarata dal descrittore del tipo di postazione
    (`LiveView.AmbitoNotam`): TWR/GND/DEL → lo scalo; APP → lo scalo del suo ente; CTR → l'ACC più gli scali degli
    APP della sua vIPI (gli stessi blocchi che usa la pagina del documento).
  - 🔴 **Solo a documento pubblico** (deciso dal committente, lo stesso giorno). La prima stesura mostrava la chip
    anche senza documento online (avevo letto «si vede qui se c'è nel relativo documento pubblico» come «stessa
    regola»): lui ha risposto «solo a documento pubblico». Ora `LiveViewService` mette i NOTAM nel modello solo se
    il documento di riferimento ha una release in vigore e non è nascosto (`LiveViewService.Pubblico`, una
    domanda per tutti i tipi). ⚠️ Non bastava `NoDocument`: per un APP col documento proprio dice «non esiste»,
    non «non è pubblicato». Conseguenza: un APP dentro la vIPI di un ACC non pubblicata non ha la chip, anche se
    il suo scalo ha la vIPI online. Riprovato sulla copia del database: via la chip da `LIRR_TS_CTR`,
    `LIRR_NE_CTR` e `LIRN_US0_APP` (vIPI di LIRR non pubblicata); invariate le altre e i documenti.
  - **Com'è fatto**: i NOTAM li legge `LiveViewService` dopo la composizione e li mette in `LiveView.Notam`; la
    pagina non tocca l'archivio (e i finti dei suoi test restano com'erano). Chip = un tasto, subito dopo lo
    stato della postazione; pannello = lo stesso `NotamBox` dei documenti coi NOTAM già aperti (`Aperti`), in
    fondo alla pagina, che nasce al clic e a cui la pagina scorre (`vipiScrollToId`). La riga sotto il titolo del
    riquadro ora dice «Avvisi della divisione, in vigore o in arrivo» (prima «che riguardano questo documento»).
  - **Nessuna migrazione in più**, nessun `deploy/`. **Codice comune**: `Vipi.Application` (`LiveModels`,
    `LiveViewService`, i tre `*LiveStation`, `AmbitoNotam.Nessuno`).
  - **Test**: App 3338 → 3332 (via i sette delle vLOA, uno nuovo) → **3344** (`NotamNellaVistaLiveTests`: la
    regola «è pubblico?»); Ui 2039 → 2047 (`LivePageNotamTests`, i presidi sui descrittori e sulle vLOA) →
    **2048** (il presidio «solo a documento pubblico»). Infra 2225 invariato. Suite intera verde, build Release
    pulita.
  - **Prova dal vivo** (copia del database di sviluppo, da staff): `LIRN_GND` — la chip sta fra «LIRN_GND · chiuso»
    e il campo di ricerca, dove il committente ha messo la freccia; premuta apre in fondo i due NOTAM aperti e la
    pagina ci scorre. Chip presente su LIRN_TWR, LIRN_US0_APP (APP nella vIPI di ACC: scalo LIRN), LICC_APP,
    LIMM_WS2_CTR (i due veri), LIBB_ES_CTR, LIRR_TS_CTR (vIPI non pubblicata: i due dell'ACC); assente su
    LIML_TWR e LIBA_APP (il suo era scaduto).
  - ⚠️ **Non visto**: la chip che compare da sola a un tick live mentre la pagina è aperta (il modello si
    ricompone a ogni tick, ma non l'ho aspettato a schermo); la vista live da telefono.
- ✅ **S105** nella **vIPI di ACC** il NOTAM di uno scalo sta **dentro il blocco dell'APP** (12-ott sera, chiesto
  dal committente dopo aver letto com'era: «se il blocco compare dentro l'APP a cui si riferisce è meglio. E se
  compare lì allora darà anche nella pagina live di quell'ente»). Non era nel pacchetto 1.61.0: **online in
  1.62.0** dal 12-ott notte (§A154).
  - **Com'era** (S103): un riquadro solo in testa alla vIPI di ACC, coi NOTAM dell'ACC e quelli degli scali dei
    suoi APP mescolati.
  - **Com'è**: in testa i soli NOTAM dell'**ACC**; **sotto il titolo di ogni blocco APP** quelli dello scalo dei
    suoi membri (`AmbitoNotam.BloccoApp`). Un NOTAM che nomina l'ACC **e** lo scalo sta in tutti e due i posti;
    uno del solo scalo sta solo nel blocco. Una lettura sola dell'archivio per testa e blocchi
    (`INotamDeiDocumenti.PerAsync` con più ambiti).
  - **Vista live**: l'APP remotizzato mostra i NOTAM **del suo blocco** (prima: del solo proprio scalo); i CTR
    come prima, tutto il documento. Resta «solo a documento pubblico».
  - ⚠️ **Da sapere**: è il *blocco*, non l'APP — se un blocco tiene insieme APP di scali diversi, la chip di
    ognuno conta i NOTAM di tutti. Nella copia di sviluppo `LIMF_WN0_APP` (Torino) conta il NOTAM di Genova perché
    stanno nello stesso «Nuovo gruppo APP». Carta `docs/feature/2026-10-12-notam-sui-documenti.md` §7.
  - **Nessuna migrazione**, niente `deploy/`. **Codice comune**: `Vipi.Application` (`AmbitoNotam.BloccoApp`,
    `INotamDeiDocumenti`, `ApproachLiveStation`), `Vipi.Infrastructure` (`NotamDeiDocumenti`).
  - **Test**: App 3344 → 3347, Infra 2225 → 2226, Ui 2048 → 2050. Suite intera verde, build Release pulita.
  - **Prova dal vivo** (copia del database di sviluppo, sorgente finta locale): vIPI di Milano con IT-A002/26 e
    IT-A003/25 in testa e IT-A002/26 dentro il blocco dell'APP di Genova — dati **veri**; vIPI di Brindisi con un
    NOTAM inventato sul solo scalo di Bari dentro «Brindisi CS0» e non in testa; bozza senza riquadri; chip su
    `LIBD_CS0_APP` (1), `LIBB_ES_CTR` (2), `LIMJ_WS0_APP` (1), `LIMM_WS2_CTR` (2), nessuna su `LIRN_US0_APP`
    (vIPI di LIRR non pubblicata).
- ✅ **S106** la sezione NOTAM **negli editor** e, nella vista live, **sempre in fondo e chiusa** (12-ott sera, due
  richieste del committente: «la sezione NOTAM deve essere visibile nell'editor, come lo è la sezione METAR/TAF» e
  «nella visuale live la sezione NOTAM deve essere sempre visibile in fondo al documento ma compressa. Se si clicca
  sul pulsante NOTAM si apre e la finestra scorre al NOTAM»). **Online in 1.62.0** dal 12-ott notte (§A154).
  - **Editor**: una nota «NOTAM dal vivo» (non c'è niente da compilare, in bozza non si vede) e sotto il riquadro
    com'è nel documento pubblico, sempre presente — senza NOTAM lo dice. In testa alla colonna negli editor
    d'aeroporto, vSOP e APP (slot nuovo `BeforeSections` di `DocumentSectionsEditor`); nell'editor della vIPI di
    ACC in testa e dentro ogni blocco di gruppo APP. Componente `NotamNellEditor`, scope proprio che aspetta.
    ⚠️ Non è una sezione del documento come il meteo: non sta nell'indice, non si sposta, non entra nella release.
  - **Vista live**: la sezione è un `details.acc-item` come le altre, **sempre** in fondo e **chiusa** a ogni
    apertura (niente `data-persist`); senza NOTAM dice che non ce ne sono (conto 0). La chip **apre** e scorre
    (`vipiApriDettaglio`): non è più un interruttore. Il margine sopra lo misura il JavaScript sulla testata
    appiccicata — col numero fisso l'intestazione della sezione finiva coperta (visto a schermo).
  - **Nessuna migrazione**, niente `deploy/`. **Codice comune**: nessuno oltre S105. Toccati `vipi-ui.js`,
    `vipi-theme.css` e i due `.resx`.
  - **Test**: Ui 2050 → 2065 (`NotamNellEditorTests`, `LivePageNotamTests` riscritti). App e Infra come S105.
    Suite intera verde, build Release pulita. Presi dai presidi: `TerzaPortaTests` ha fermato il componente
    dell'editor finché non ha avuto la base che aspetta le letture in volo.
  - **Prova dal vivo** (copia del database di sviluppo): `LIRN_GND` con la sezione chiusa in fondo («NOTAM 2»), la
    chip che la apre e la porta sotto la testata; `LIML_TWR` e `LIRR_TS_CTR` con la sezione a 0 e senza chip;
    editor di LIRN (due NOTAM sopra «METAR & TAF»), di LIML («nessuno»), del vSOP di LIBG, di LICC_APP, della
    vIPI di Milano (testa e blocco APP).
  - ⚠️ **Non visto**: lo scorrimento in un browser vero (nel pannello della chat l'animazione parte solo quando il
    pannello disegna: la posizione d'arrivo è giusta, il movimento non l'ho potuto guardare); la vista live da
    telefono; l'editor della vIPI di ACC mentre si aggiunge un APP a un blocco.
- ✅ **S107** il **banco di prova** mostra tutti i trasferimenti, e le configurazioni si compongono (12-ott notte,
  committente con davanti l'accordo `LIMM_WS2_CTR ⇄ LIMJ_WS0_APP`: «vorrei rivedere il meccanismo del test bench
  per testare la copertura: ci sono dei trasferimenti che non compaiono»). **Online in 1.62.0** dal 12-ott
  notte (§A154); il committente, visti numeri e schermata: «va bene così».
- ✅ **S108** nel **banco di prova** si chiudono anche gli **altri centri** (16-ott, il committente col banco nuovo
  online: «nel test bench mancano i trasferimenti tra ACC»; fra tre letture ha scelto «chiudere l'altro ACC»; visto il
  riquadro: «sì, va bene»). **Online in 1.63.0** dal 16-ott (§A155).
  - **La causa**: i trasferimenti fra ACC erano in elenco (a Padova 12 verso Roma e 10 da Roma), ma fuori dall'ACC
    tutto era aperto per costruzione: restavano sempre «come scritto», da tutti e due i banchi.
  - **Fatto**: riquadro «Altri enti degli accordi», un blocco per centro — i capi degli accordi che non sono
    settori dell'ACC, tutta la loro catena di ripiego, chi raccoglie da fuori un settore dell'ACC, e il gruppo
    intero di un centro che ha configurazioni, coi suoi tasti (`CoverageBench.AltriEnti`, `BenchScope.Neighbours`).
    Partono aperti; «Tutti chiusi» chiude solo l'ACC; ogni centro ha «Chiudi tutti / Apri tutti». Un altro ente
    aperto che non raccoglie niente non fa riga in «chi tiene cosa». «Non prevista» resta dei soli settori dell'ACC.
  - **Nessuna migrazione**, niente `deploy/`. **Codice comune**: `Vipi.Application` (`CoverageBench.cs`:
    `AltriEnti`, `SenzaAltriEntiVuoti`, `BenchNeighbour`, `BenchScope.Neighbours`, `SimulateAsync` con un parametro
    in più). Toccati `vipi-theme.css`, i due `.resx`, la Guida (Struttura, nelle due lingue).
  - **Test**: App 3357 → 3362, Ui 2068 → 2074. Sei mutazioni, una alla volta, fanno cadere ciascuna almeno un test.
    Suite intere verdi.
  - **Prova a schermo** sulla copia di produzione del 12 ottobre (rimontata per la prova, cancellata subito dopo):
    a Padova, chiusa Roma NE, le 16 clausole fra `LIPP_SW1` e `LIRR_NE` passano a `LIRR_NE1_CTR`; a Milano, chiusa
    Firenze, `WS2`/`ES2 → LIRQ_NN0_APP` passano a `LIRR_NE_CTR`. Italiano e inglese. Carta
    `docs/feature/2026-10-04-copertura-unica.md` §12.
  - ⚠️ **Non visto**: il telefono, il tema chiaro; la pagina online col login vero.
  - **La causa**: il motore la clausola la risolveva sempre (sulla copia di produzione di quella sera: Milano, 103
    punti in 40 flussi, i sette di Genova in ogni scenario). La nascondeva il banco: di suo mostrava i **soli punti
    che cambiano mano**; i tasti delle configurazioni erano **un elenco solo** e ognuno chiudeva il resto dell'ACC
    («Conf 2» dell'area chiudeva i dodici avvicinamenti: 80 punti «cambiati», di cui 51 `WS2 → WS2`); e «a sé
    stesso» contava come cambio.
  - **Fatto** (i tre punti proposti e accettati: «vai, proviamo con i tre suggerimenti tuoi»): i tasti sono **una
    riga per gruppo** e cambiano i soli settori del loro gruppo (`CoverageBench.ConPreset`); la tabella ha **una
    riga per clausola, tutte**, con l'esito — come scritto, raccolto da un altro, a sé stesso, non coperto
    (`CoverageBench.Trasferimenti`); il filtro è a tre tasti col conto (Tutte di suo, Cambiano mano, Non coperte);
    «a sé stesso» è attenuato e fuori dai cambi, con la regola della vista live. Il riquadro nasce aperto.
  - **Non toccato**: il motore (`TransferResolution`, `FallbackChain`, `ResolveForAccAsync`) e la partenza da
    «tutti aperti», decisa l'8 ottobre — avevo chiesto se partire dalla prima configurazione di ogni gruppo, non ha
    risposto, resta com'era. A Milano «tutti aperti» è «non previsto» per Milano West: il banco lo dice subito.
  - **Nessuna migrazione**, niente `deploy/`. **Codice comune**: `Vipi.Application` (`CoverageBench.cs`:
    `BenchScope.Groups` al posto di `Presets`, `BenchPresetGroup`, `BenchTransferRow`, `BenchTransferState`).
    Toccati `vipi-theme.css`, i due `.resx`, la Guida (Struttura, nelle due lingue).
  - **Test**: App 3347 → 3357, Ui 2065 → 2068. Cinque mutazioni, una alla volta, fanno cadere ciascuna almeno un
    test. Suite intere verdi.
  - **Prova**: sulla copia di produzione del 12 ottobre (MariaDB privato nello scratchpad) il motore dalle stesse
    porte del banco — Milano 46 clausole, la tabella degli scenari è nella carta; **a schermo** sugli stessi dati,
    con le sole tabelle di struttura e accordi travasate in un SQLite di prova, in italiano e in inglese. Carta
    `docs/feature/2026-10-04-copertura-unica.md` §11.
  - ⚠️ **Non visto**: il telefono, il tema chiaro; la pagina sulla copia MariaDB col login vero.
- ✅ **S109** (**online in 1.65.0** dal 17-ott, §A157; la 1.64.0 non è mai uscita) revisione delle **configurazioni
  possibili** (16-ott, il committente: «nelle possible configurations
  per Milano manca quello con ANE ecc nonostante ci sia nel documento. Puoi fare una revisione del meccanismo?»).
  - **Cosa c'era**: niente di perso. Sulla copia di produzione del 12 ottobre (rimontata col suo ok, cancellata
    subito dopo) il blocco «Milano APP» della vIPI di Milano ha la sezione Configurazioni **vuota**, in bozza e
    nella pubblicata del 29 settembre. Quello che si vede nel documento è «Tutti i settori»: la scelta che la
    **mappa AOR** si dà da sola quando un gruppo non ha configurazioni (`AccDerivationService.DeriveAorViewAsync`,
    `AppDocumentService`) — ANE + ANW + ASW + MAR + LIME_ADE + LIML_LAR. Non è una configurazione, e la Struttura
    giustamente non ce l'ha.
  - **Il resto del meccanismo, controllato sugli stessi dati**: ogni documento con configurazioni scritte ha la
    sua riga in Struttura (otto travasati, più LIMP_APP e LIPX_ES0_APP scritti a mano); nessun elenco nomina un
    settore che non sia più del suo gruppo. Il travaso riconosce l'ente di un gruppo dalla sola chiave, il
    documento anche dall'ente di «Remotizza»: oggi senza effetti (non resta niente da travasare), lasciato.
  - **Fatto**: (1) «Tutti i settori» era scritto in italiano nel servizio, anche nella pagina inglese: ora ha una
    chiave fissa (`AccConfigSelection.TuttiISettori`) e il nome lo mette `AccAor.razor` (`Aor_AllSectors`), anche
    sulle sezioni AOR già congelate; (2) in Struttura un gruppo **senza elenco scritto** dice che intanto il
    documento mostra «Tutti i settori» e che non è una configurazione (`Cfgs_DocShowsAll`, con e senza lock;
    conta lo scritto, non la copia di lavoro).
  - **Nessuna migrazione**, niente `deploy/`. **Codice comune**: `Vipi.Application` (la costante in
    `AccVipiModels.cs`, usata da `AccDerivationService` e `AppDocumentService`). Toccati i due `.resx`.
  - **Test**: Ui 2074 → 2078 (`AorTuttiISettoriTests`, due in `StructureConfigurationsTests`); App 3362 invariato.
    Suite Ui e App intere verdi, soluzione compilata senza avvisi.
  - **Prova a schermo** su un database nuovo seminato (ACC LIMM, ente Milano APP senza elenco), in inglese:
    l'avviso c'è senza lock e col lock, resta con una riga aggiunta e non applicata, sparisce dopo «Applica».
  - ⚠️ **Non visto**: la mappa AOR di un documento vero in inglese (coperta dal test bUnit); il telefono.
  - **Resta al committente**: scrivere in Struttura le configurazioni di Milano APP (quali, lo sa lui).
- ✅ **S110** (**online in 1.65.0** dal 17-ott, insieme a S109) il **convertitore di coordinate** perde l'arco
  con «centred on**:**» (17-ott, il committente con un
  limite laterale di Torino–Genova: «l'arco e quello dopo non lo disegna e non lo converte»).
  - **La causa**: i due punti attaccati facevano il pezzo `ON:`, e il vocabolario del lettore AIP cerca frasi
    intere fra spazi: «CENTRED ON» non si trovava, l'arco restava senza centro (segnalato «arco incompleto»), e
    il centro e la fine entravano come vertici qualunque. Lo stesso arco senza i due punti era l'esempio di
    settembre (carta F1 §0), e lì funzionava.
  - **Fatto**: in `AipGeometryReader` il punto e i due punti **in fondo** a un pezzo si tolgono (dentro restano:
    `44:37:01N`). E le «righe lette» ora sono vere: prendevano la riga del primo angolo di ogni gruppo, e nove
    vertici uno per riga ne valevano una («3 di 14» su dodici righe di coordinate); ogni angolo ricorda la sua riga,
    e una coppia spezzata su due righe (come nel PDF) ne conta due.
  - **Nessuna migrazione**, niente `deploy/`. **Codice comune**: `Vipi.Application` (`AipGeometryReader.cs`).
  - **Test**: App 3362 → 3364 (`AipGeometryReaderTests`: il testo del committente intero, e la coppia spezzata);
    tutti e due **rossi** sul lettore di prima. Suite App intera verde, soluzione compilata senza avvisi.
  - **Prova a schermo** sulla pagina del convertitore (host di sviluppo, database nuovo): nessun avviso, 53 punti,
    «Arcs converted: 1», «lines read: 12 of 14», e sulla mappa la curva a nord-ovest verso Bra.
  - Riga in carta F1 §8 (trappole note).
- ✅ **S111** (**online in 1.67.0** dal 18-ott, §A159; la 1.66.0 non è mai uscita) le **sezioni da scrivere**: in
  ogni tipo di documento, quante hanno qualcosa e quante sono ancora
  vuote (18-ott, il committente: «mi hanno chiesto di mettere in ogni tipo di file un indicatore di quante delle
  sezioni obbligatorie non siano mai state toccate e quante invece ci sia almeno scritto o messo qualcosa»). Carta
  `docs/feature/2026-10-18-sezioni-da-scrivere.md`.
  - **Deciso con lui**: contano le sezioni **editoriali** del catalogo (le scrive una persona; le derivate si
    riempiono dai dati); il numero sta nell'**editor** e nella pagina **Versioni**; le **nascoste** non contano.
    Scelte del filone, scritte in carta: «toccata» = adesso dentro c'è qualcosa, sulla versione di lavoro; la vIPI di
    ACC per blocco; fuori i contenitori, le coordinate delle soglie, le aree del blocco Aerovia (in automatico) e i
    due versi dei coordinamenti della vLOA.
  - **Fatto**: `SezioniDaScrivere` (puro: quali sezioni, quando un blocco ha contenuto — un JSON conta solo se ha
    un valore dentro una lista, così segnaposto, intestazioni senza righe e `variant` restano vuoti);
    `EfSezioniDaScrivere` (una passata su tutti i documenti, come lo stato della traduzione); il riquadro
    `SezioniDaScriverePanel` nei cinque editor, sopra le Versioni, che si rilegge a «Fine modifica»; in Versioni una
    pastiglia sulla riga solo quando qualcosa manca, e il riquadro compatto nel pannello del documento. Due righe
    nella Guida (voce «Indice laterale e salvataggio»).
  - **Trovato sui dati veri**: le due sotto-sezioni «Coordination» della vLOA passavano per editoriali (nel
    catalogo non hanno una natura scritta): ogni vLOA aveva due vuote che nessuno può scrivere. Escluse nel conto,
    non nel catalogo — lì la natura derivata accenderebbe l'interruttore Live/Frozen. Test rosso prima.
  - **Nessuna migrazione**, niente `deploy/`. **Codice comune**: `Vipi.Application` (`SezioniDaScrivere.cs`, parole
    chiave della Guida in `GuideSearchCatalog.cs`). Toccati i due `.resx` e la Guida.
  - **Test**: App 3364 → 3389, Infra 2226 → 2229, Ui 2078 → 2082.
  - **Prova** sulla copia di produzione del 12 ottobre (rimontata col suo ok, cancellata subito dopo): 94 documenti
    su 94 in 94 ms; vIPI Milano 4 di 20, Roma 1 di 20, vSOP Cameri 11 di 28, la maggior parte dei vSOP militari
    completi, vIPI d'aeroporto spesso «0 di 0» perché hanno nascosto Procedure generali e Carte (Napoli). **A
    schermo** sugli stessi dati travasati in un SQLite di prova (solo struttura e documenti, senza i nomi dei lock):
    Versioni con la pastiglia su 45 righe e il riquadro compatto; i cinque editor (Milano, Amendola APP, Taranto,
    Cameri, vLOA LIBB–LDZO); a «Fine modifica» il conto passa da 4 a 5 dopo un paragrafo aggiunto; italiano e inglese.
  - ⚠️ **Non visto**: il telefono, il tema chiaro; la pagina online col login vero.
- ✅ **S112** (**online in 1.67.0** dal 18-ott) nella **barra dello staff**, accanto a «Campo richieste», il numero delle richieste **ancora aperte**
  (18-ott, il committente: «in questa barra in alto su Requests possiamo mettere un contatore che ci dice quante ce ne
  sono sospese?»).
  - **«Sospese» = aperte**: nuove o prese in carico, le stesse che la coda dello staff mostra di base. A zero il
    numero non c'è. Pastiglia piccola coi colori d'avviso, e il tooltip dice cosa conta.
  - 🔴 **La barra fino a oggi non leggeva il database, apposta**: gira su ogni pagina admin mentre la pagina carica i
    suoi dati, e sul `DbContext` del circuito sarebbero due letture insieme. Il conto si legge in uno **scope della
    chiamata**, aperto e chiuso dentro il caricamento (come `DocumentSectionsEditor`), con una rete: un guasto lascia
    la voce senza numero. Solo a chi vede la voce (Editor in su); gli altri non fanno nessuna lettura.
  - **Codice comune**: `Vipi.Application` (`IFieldRequestRepository.CountAllOpenAsync`). Nessuna migrazione, niente
    `deploy/`. Toccati i due `.resx` e `vipi-theme.css`.
  - **Test**: Ui 2082 → 2086 (`AdminNavTests`: il numero sulla sua voce, anche sulla pagina corrente, niente a zero,
    nessuna lettura per chi non vede la voce).
  - **A schermo** su un database nuovo con tre richieste inventate (nuova, presa in carico, risolta): «Campo
    richieste 2», in italiano, col tema scuro e chiaro. ⚠️ La pagina delle richieste non ha la barra (la usano anche
    gli utenti): lì il numero non c'è. Non visto: il telefono.
- ✅ **S113** (**online in 1.67.0** dal 18-ott) lo stesso numero **accanto alla chiave** della barra in alto, per gli **admin** (18-ott, il committente:
  «si può mettere il contatore anche qui per chi è admin?»).
  - Il numero è un **collegamento suo, alle richieste**; la chiave resta la porta ai permessi — un numero di richieste
    che portasse ai permessi le farebbe cercare dove non sono. Nel menù ☰ (schermo stretto) la voce «Campo richieste»
    col numero, sotto «Permessi».
  - Si legge in `SopLayout.CaricaAsync`, cioè **prima** del disegno della pagina (il layout ha già pagato due volte
    le query incrociate con quelle della pagina, 24 agosto 2026), e in uno **scope della chiamata**. Solo agli admin:
    gli altri non fanno nessuna lettura. Con una rete: un guasto lascia la chiave senza numero.
  - **Test**: Ui 2086 → 2087 (`BarraInAltoTests`, sul sorgente come gli altri della barra: il layout non si disegna
    in bUnit). **A schermo** su un database nuovo con tre richieste inventate: «2» sull'angolo della chiave a 1900 e
    1000px, il clic porta alle richieste; a 375px chiave e voce del menù col numero.
- ✅ **S114** (**online in 1.68.0** dal 20-ott) correzione di S111: una sezione **senza testo proprio ma con le sottosezioni scritte** non è vuota (18-ott,
  il committente: «segna come empty section delle sezioni che non hanno testo proprio ma hanno solo sottosezioni. Non
  sarebbe corretto»).
  - **Prima**: contavano i soli blocchi della sezione. **Ora** (`SezioniDaScrivere.Piena`): ha qualcosa se ce l'ha
    lei o una sua sottosezione **visibile**, a qualunque profondità e di qualunque tipo — anche una sezione libera
    aggiunta sotto. Vuota resta solo se è vuoto tutto quel che ha sotto; una sottosezione nascosta non basta. Carta
    §4.
  - **Codice comune**: `Vipi.Application` (`SezioniDaScrivere.cs`). Nessuna migrazione, niente `deploy/`.
  - **Test**: App 3389 → 3390, rosso prima della correzione (0 invece di 2). Solo logica: l'interfaccia non cambia.
    ⚠️ Non provato sui documenti veri (la copia di produzione è stata cancellata a fine S111).
- ✅ **S115** (**online in 1.68.0** dal 20-ott, migrazione `TorreRadar` passata) la **torre radar** nelle vIPI d'aeroporto e nei vSOP (18-ott, il committente: una sezione che dica se la
  torre è dotata di radar; se sì, almeno una sotto-sezione con la tecnica operativa dello scalo; unica sugli scali con
  vIPI e vSOP). Carta `docs/feature/2026-10-18-torre-radar.md`.
  - **Deciso dal committente**: una sezione sola **fra Piste e SID** (nel vSOP nello stesso punto dei Dati generali),
    la tecnica **nasce chiusa**, e il testo sta **una volta sola nell'anagrafica** — «la torre di uno scalo militare e
    civile è SEMPRE una sola». Del filone: tre stati (sì, no, **non indicato**, che è quello di tutti gli scali di
    oggi); la tecnica c'è solo col sì, né nel corpo né nell'indice (`TorreRadar.Filtra`); dal sì al no il testo
    resta da parte, tornare a «non indicato» lo cancella e chiede conferma; testo a righe, tetto 8000.
  - **Dati**: due colonne nullable su `Airports` (`RadarTower`, `RadarTowerTechnique`). **Migrazione sì**
    (`TorreRadar`, additiva, sui due provider). Le sezioni ai documenti già scritti le aggiunge l'avvio
    (`AddMissingCatalogSections`), anche nella versione pubblicata: i documenti pubblicati finiscono fra i «da
    ripubblicare», come per le LVP.
  - **Unioni**: stessa chiave `radartower` nei due profili, dato dell'anagrafica: la scheda «sezioni in comune» la
    propone spuntata. Nel vSOP si scrive solo su un campo senza vIPI civile, come LVP e regole piste.
  - ⚠️ `SectionNode` rendeva **ogni** sotto-sezione del documento aperta, scritto a mano: ora una figlia può nascere
    chiusa se lo dice il catalogo (oggi solo la tecnica).
  - **Codice comune**: `Vipi.Application` (catalogo, viste, `TorreRadar.cs`, servizio d'anagrafica, `TitoliUfficiali`,
    `SezioniDaScrivere`). Niente `deploy/`. Toccati i due `.resx`.
  - **Dopo averla vista sulla copia di produzione** (committente, stesso giorno): la frase nei callout del sito —
    verde col radar, rosso senza, giallo se non indicato — e la sezione **nasce nascosta** dappertutto, anche nei
    documenti già scritti («poi le mostriamo man mano che le sistemiamo»), come le STAR; nelle unioni quindi non
    è proposta spuntata. Sulla copia: migrazione passata, 68 documenti con la sezione nascosta.
  - **Poi, stesso giorno**: il titolo diventa **«Radar di torre»** (in inglese «Tower radar»), e nella **vista live**,
    accanto all'ICAO della vista rapida aeroporto, la pastiglia «Radar di torre ↗» se la torre ne è dotata **e** la
    sezione si vede nel documento pubblicato: apre la vIPI/vSOP in una scheda nuova, alla sezione (`TorreRadar.Ancora`,
    `AirportQuickPanel`, `LivePage`). Provata a schermo su una postazione inventata; la variante della vista d'area no.
  - **Test**: App 3390 → 3415, Infra 2229 → 2232, Ui 2087 → 2100.
  - **Non fa**: la tecnica non si traduce (testo d'anagrafica, come la nota LVP); niente formattazione.
  - **A schermo** su un database nuovo con due scali inventati (LIRQ civile, LIPI solo militare): editor e anteprima
    della vIPI col sì (frase, tecnica chiusa a due righe, indice fra Piste e SID) e col no (tecnica sparita da corpo e
    indice, testo rimasto in archivio); editor e anteprima del vSOP. Non visti: l'unione, il telefono, la pagina
    pubblica dopo una pubblicazione (carta §6).
- ✅ **S116** (fuso in `main` il 20-ott, §A161, nessun pacchetto) i sei avvisi di vulnerabilità NuGet del restore (19-ott, assegnato dal Master): NU1902/NU1903 su
  `System.Security.Cryptography.Xml` 8.0.4 (4 «high») e `System.Security.Cryptography.Pkcs` 8.0.1 (1 high, 1
  moderate), solo in `tests/Vipi.E2E.Tests`.
  - **Da dove**: l'host tira `Microsoft.AspNetCore.DataProtection.EntityFrameworkCore` 8.0.*, che porta
    `DataProtection` 8.0.31 → `Cryptography.Xml` 8.0.4 → `Pkcs` 8.0.1. L'host è un progetto **Web**: ha implicito il
    framework condiviso `Microsoft.AspNetCore.App` e da .NET 10 il restore **pota** i pacchetti che quel framework
    contiene già — nel suo lock e nel publish non ci sono. E2E usa l'SDK semplice: il framework a runtime ce l'ha
    (avvia l'host in-process), ma il restore non lo sapeva e teneva le versioni 8 nel grafo.
  - **Rimedio**: `<FrameworkReference Include="Microsoft.AspNetCore.App" />` in E2E — si dichiara quel che è vero, e
    il restore fa la stessa potatura dell'host. Scartato un riferimento diretto a versioni corrette: sarebbe una
    versione da inseguire a mano, per pacchetti che a runtime non si caricano comunque (vince il framework).
  - **Il lock**: rigenerato con l'SDK 10.0.401 togliendo **solo** le 45 voci che NuGet pota (tutte del framework
    condiviso, Cryptography.Xml e Pkcs comprese) e i loro rimandi, **senza cambiare nessuna versione**. Un
    `--force-evaluate` pieno l'avrebbe fatto da sé, ma ri-risolve anche le versioni mobili (`8.0.*`) e portava EF a
    8.0.32, fuori passo coi lock di `src/`. Verificato con `restore --locked-mode`: zero avvisi.
  - ⚠️ **Trovato in passata, NON toccato (è `src/`)**: al prossimo ri-calcolo dei lock di `src/` EF Sqlite 8.0.32
    vuole `SQLitePCLRaw.lib.e_sqlite3` ≥ 2.1.13, e `Vipi.Infrastructure` la fissa a 2.1.12 → NU1605 (declassamento).
  - Solo `tests/`: nessun pacchetto. Build Release della soluzione a 0 avvisi; conteggi invariati.
- ✅ **S117** (fuso in `main` il 20-ott, §A161, nessun pacchetto: `libe_sqlite3.so` identica) il NU1605 su SQLite trovato in S116 (20-ott, assegnato dal committente via Master). **Codice comune**:
  `src/Vipi.Infrastructure`.
  - **Il guasto, latente**: `Vipi.Infrastructure` (e `Vipi.Application.Tests`) fissavano `SQLitePCLRaw.lib.e_sqlite3`
    **2.1.12** con un riferimento diretto, contro CVE-2025-6965. In NuGet il diretto vince: al primo ri-calcolo dei
    lock EF Core Sqlite 8.0.32 chiede bundle 2.1.13 → lib ≥ 2.1.13, e il pin lo teneva sotto → NU1605,
    declassamento, errore. Oggi i lock sono a 8.0.31 e non scattava.
  - **Rimedio: tolti i due pin.** Il commento del pin stesso diceva «rimuovere quando EF Core tirerà da sé una
    versione non vulnerabile»: EF Core Sqlite 8.0.31 chiede già bundle 2.1.12 (e 10.0.12, usato da
    Application.Tests su net10, pure). Scartati il pin a 2.1.13 (lo stesso tappo, un passo più in là) e il pin
    mobile `2.1.*` (un riferimento in più da tenere, per un pericolo che l'audit NuGet già sorveglia — se un giorno
    servisse, il commento nel csproj dice che la cura è quella).
  - **I lock**: con le dipendenze cambiate NuGet ri-risolve il progetto da capo e trascina le versioni mobili (EF
    8.0.32, Extensions 10.0.13, SQLite 2.1.13) — cioè cambia la produzione, e solo in metà dei lock. Allora: tolta
    **solo** la voce del pin (lib.e_sqlite3 da Direct a Transitive, e la riga nella voce `vipi.infrastructure`) in
    14 lock, versioni invariate; la forma confrontata con una rigenerazione completa di NuGet. `restore
    --locked-mode` della soluzione: zero avvisi. Il nativo arriva ora da EF → bundle 2.1.12 → **lib 2.1.12**: la
    stessa versione di prima, **nel publish non cambia niente**.
  - **Il ri-calcolo dei lock regge**: `restore --force-evaluate` di tutta la soluzione (SDK 10.0.401) passa senza
    errori né avvisi — EF 8.0.32 con SQLite 2.1.13, Extensions 10.0.13. Fatto per prova e NON committato: muovere le
    versioni di produzione è una decisione a parte.
  - ⚠️ Visto in passata, NON toccato (è del Lab): il lock di `src/Vipi.SectorLab.Core` porta ancora tutto il grafo
    di `vipi.infrastructure`, che il progetto non referenzia (solo Sectorfile e Application): lock vecchio dal
    commit `64a33fb0`. Il `--locked-mode` non se ne accorge; una rigenerazione lo accorcerebbe da 38 a 7 voci.
- ✅ **S118** (21-ott, chiesto dal committente) la **tecnica operativa** del «Radar di torre» è fatta di **blocchi**:
  «non ci deve essere un paragrafo fisso, ma ci deve essere la possibilità solo di inserire paragrafi, callout ecc,
  come per il resto. Per migrare i dati già inseriti mettili in un paragrafo». Carta
  `docs/feature/2026-10-18-torre-radar.md` §7.
  - **Catalogo**: `radartower:technique` passa da resa dalla pagina a blocchi; il padre resta della pagina col solo
    sì/no. Editor e lettura sono quelli comuni (paragrafo, callout, tabella, immagine, allegato), e i blocchi passano
    dal traduttore. `RadarTowerRow` è il solo sì/no; tolti l'area di testo, il tetto di 8000 e la conferma del
    ritorno a «non indicato» (non porta via più niente). Senza il «sì» la tecnica resta fuori dal documento come
    prima, i blocchi tornano col «sì», e l'editor del sì/no lo dice.
  - **Trasloco**: `IDocumentMaintenance.TecnicaRadarNeiBlocchiAsync` all'avvio, dopo `AddMissingCatalogSections`:
    via i segnaposto (in editor sarebbero tabelle senza colonne), il testo dell'anagrafica in **un paragrafo** nella
    vIPI e nel vSOP dello scalo (ultima versione e pubblicata corrente), colonna svuotata. **Migrazione: no** — la
    colonna `Airports.RadarTowerTechnique` resta e non si scrive più; si toglie in una consegna dopo questa.
  - **Release già uscite**: la pagina pubblica legge la fotografia, dove il testo sta nella vista congelata:
    `TorreRadar.Filtra` ne fa un paragrafo se la sezione non ha blocchi scritti, fino alla pubblicazione seguente.
  - **Codice comune**: `Vipi.Application` (catalogo, `TorreRadar.cs`, viste, servizio d'anagrafica,
    `SezioniDaScrivere` solo commento). Niente `deploy/`. Toccati i due `.resx`.
  - **Test**: App 3415 → 3418, Infra 2232 → 2235, Ui 2100 → 2099 (Hosting 93, Domain 167 invariati), sui due
    framework. I test nuovi del trasloco e delle release vecchie non compilano sul codice di prima (metodo e
    comportamento non c'erano).
  - **A schermo**, host locale su un database nuovo con LIRQ inventato, sì e un testo a due righe nell'anagrafica
    come l'avrebbe lasciato la 1.68.0, più un segnaposto nella sezione: al riavvio il registro dice «3 righe
    toccate», nell'editor la tecnica è un paragrafo con le due righe e «+ Block» offre paragrafo, callout, tabella,
    immagine, allegato; aggiunto un callout; col «no» compare la frase; l'anteprima bozza mostra il verde, il
    paragrafo con l'a capo e il callout. **Non visti**: una release vecchia letta dopo l'aggiornamento (provata nei
    test), il vSOP, l'unione, il telefono.
- ✅ **S119** (21-ott, chiesto dal committente) le **API dei settori** per gli altri programmi della divisione:
  gerarchia dei settori e coordinamenti fra settori. Carta `docs/feature/2026-10-21-api-settori.md`.
  - **Deciso dal committente**: si legge la **Struttura viva** (non i documenti pubblicati); i coordinamenti escono
    come sono scritti e, con `?online=`, anche **risolti**; il primo cliente è un'app della divisione.
  - **Rotte**: `GET /vsop/api/v1/accs`, `…/accs/{acc}/sectors` (padre anche in un altro centro, banda, catena di
    ripiego), `…/accs/{acc}/coordinations[?online=A,B]`. Permesso nuovo `settori` nella pagina delle chiavi; chiave
    sempre obbligatoria; 60 richieste al minuto per chiave.
  - **Scelte del filone**: solo centri italiani visibili (nascosto o estero = 404); settori attivi; «online» = solo
    quelli dati, come nella vista live (non come nel banco, dove chi sta fuori dallo scenario conta aperto);
    enumerazioni come parole. Una porta di lettura apposta (`ISettoriPerApi`): i servizi della Struttura che
    elencano i settori sono degli admin, e il banco di prova vuole un Editor.
  - **Codice comune**: `Vipi.Application` (`SettoriPerApi.cs`, solo l'interfaccia e i record). Niente migrazione, niente
    `deploy/`. Toccati i due `.resx`.
  - **Test**: Hosting 93 → 102, Infra 2235 → 2237, E2E 508 → 510 (App 3418, Ui 2099 invariati).
  - **Dal vivo** su un database nuovo con dati inventati e una chiave di prova: le quattro rotte a 200 con la forma
    della carta, il ripiego e la risalita che risolvono come il motore, 404 per un centro nascosto, 401 senza chiave
    (carta §6). **Non visto**: sui dati veri (nessuna copia del database chiesta), e con un'app vera dall'altra parte.
- ✅ **S120** (21-ott, chiesto dal committente dopo la 1.69.0 online) **via la colonna** `Airports.RadarTowerTechnique`:
  migrazione `TogliTecnicaRadar` sui due provider (solo `DropColumn`). **Migrazione sì, distruttiva**: prima di
  lanciarla la colonna dev'essere vuota (`SELECT Icao FROM Airports WHERE RadarTowerTechnique IS NOT NULL` → nessuna
  riga). Tolti anche il trasloco della 1.69.0 (`TecnicaRadarNeiBlocchiAsync`, già girato) e i suoi test; resta la
  lettura delle release vecchie. Carta `docs/feature/2026-10-18-torre-radar.md` §8. Niente `deploy/`.
- ✅ **S121** (21-ott, chiesto dal committente) **allegati nei callout**: sotto il testo di un callout uno o più
  allegati della biblioteca, come nel blocco «Allegato» (link o incorporato, altezza, rotazione). JSON del callout
  `{"title":…,"allegati":[…]}` (`CalloutJson`); 🔴 `SectionPayload.EEditoriale` riconosceva un callout solo col titolo
  da solo, e con gli allegati sarebbe passato per payload (sparito dall'editor). Editor `CalloutAllegatiEditor` nei due
  editor di blocchi; nelle pagine `ExtraBlock.CalloutJson`. Carta `docs/feature/2026-10-21-allegati-nei-callout-e-link.md`.
- ✅ **S122** (21-ott, chiesto dal committente) **link nel testo**, ovunque si scrive: tasto «Link» nella barra del testo
  e sotto le tabelle, con un indirizzo web o un allegato della biblioteca; le parole selezionate diventano il testo.
  `[testo](https://…)` nel renderer (`MarkdownLite`, regola in `LinkWeb`): solo http/https assoluti, scheda nuova,
  `noopener noreferrer`, indirizzo in stampa; nelle celle i soli link (`MarkdownLite.SoloLink`); la traduzione non
  tocca l'indirizzo. Il test che vietava ogni link non-allegato cambiato apposta (gli schemi vietati restano, di più).
  Guida aggiornata. Le note dei dati strutturati spariscono con S123.
  - **Codice comune** (S121+S122): `Vipi.Application` (`CalloutJson`, `LinkWeb`, `SectionPayload`, `ExtraBlock`,
    `PageIntro`, `TextProtector`). Niente migrazione, niente `deploy/`. Toccati i due `.resx`, `vipi-theme.css`,
    `vipi-print.css`, `vipi-editor.js`.
  - **Test**: App 3418 → 3446, Ui 2099 → 2116 (Infra 2233, Hosting 102, E2E 510 invariati).
  - **A schermo** su un database nuovo con uno scalo inventato e una voce di biblioteca di prova: allegato in un
    callout, link web al posto delle parole selezionate, link a un allegato in una cella; l'anteprima li mostra.
    Non visti: stampa, telefono, documento tradotto.
- ✅ **S123a** (21-ott, chiesto dal committente: le note «devono sparire, dove voglio scrivere testo seleziono
  paragrafo») **via la nota delle LVP e le note delle regole piste**. `lvp` e `runwayrules` diventano «scheda +
  blocchi» (`HB`) nella vIPI d'aeroporto e nel vSOP; tolti i campi negli editor e dai modelli d'editor; il segnaposto
  delle sezioni rese dalla pagina non si mostra più come tabella vuota nell'editor. Trasloco all'avvio
  `NoteDelloScaloNeiBlocchiAsync`: la nota delle LVP → un paragrafo di `lvp`, le note delle regole → un elenco in
  `runwayrules` (`- #3 Notte: …`), nella vIPI e nel vSOP; colonne svuotate. Le release già uscite mostrano ancora la
  nota della loro fotografia. **Migrazione: no** (le colonne si tolgono in una consegna dopo). Carta
  `docs/feature/2026-10-21-via-le-note.md`. **Codice comune**: `Vipi.Application` (catalogo, interfaccia
  manutenzione). Test: Infra 2233 → 2236, Ui 2116 → 2118. A schermo su DB nuovo: trasloco, editor e anteprima.
  Restano S123b (tabelle delle aree) e S123c (trasferimenti: prima l'elenco al committente).
- ✅ **S123b** (21-ott, stesso giro) **via le note delle tabelle delle aree**: spazi aerei dell'AoR (vIPI APP, anche
  militare, e blocchi della vIPI ACC) e aree di lavoro e BOAT del vSOP militare. Le note stanno nel JSON del payload:
  **niente migrazione dello schema**. `aor` diventa `HB` nei profili APP e dei blocchi ACC (`AccSectionBody` mostra ora
  anche i blocchi dell'AoR); via i campi nota in `AorAirspaceTable` e `MilWorkingAreas` (colonna solo se una riga ne
  ha una: le release di prima). Trasloco all'avvio `NoteDelleAreeNeiBlocchiAsync`: un paragrafo per sezione,
  `- NOME: nota`, e JSON senza note; un payload con la sola classe non si riscrive a ogni avvio. Carta §3. Test:
  Infra 2236 → 2238, Ui 2118 → 2119. **Non visto a schermo** (servono forme del sectorfile e aree IVAO): provato coi
  test, sui payload scritti dai serializzatori veri. S123c: le domande per la copia di produzione sono in carta §4.
- ✅ **S123c** (21-ott sera) **via nota e descrizione dei trasferimenti**. Lette prima sulla copia di produzione 1.70.0
  (montata e cancellata subito): 0 note di coppia, 5 descrizioni (elenco in carta §4). Il committente: «togli … senza
  portarle nei documenti: le due frasi di Milano le riscrivo io». Via i campi da pagina Trasferimenti, navigatore,
  ricerca, modelli, repository e da `description` dell'API dei settori. **Migrazione sì, distruttiva**:
  `TogliNoteTrasferimenti` (`CoordinationAgreements.Note`, `AgreementSections.Description`), il testo si perde apposta.
- ✅ **S124** (21-ott sera, chiesto dal committente) la **tecnica operativa** del Radar di torre **nasce aperta** nelle
  vIPI e nei vSOP: esce da `SectionCatalog.InitiallyCollapsedKeys` (resta solo «regulated»). Test cambiati apposta
  (Application e Ui), conteggi invariati. Carta torre radar §9.
- ✅ **S125** (21-ott sera, in coda dal Master dopo la 1.70.0) **`tools/conta-test.sh` non dà più «MANCA» falsi** sui
  riepiloghi spezzati. Nella corsa 39593831601 la testa «Passed! … Duration: 6 s» aveva incollato in coda
  l'annuncio «Test run for …/Vipi.E2E.Tests.dll (…)», e quel «.dll (» la faceva credere completa: «MANCA» su
  Application net10 e un «NUOVO» senza senso. Ora «Test run for» si porta a capo come i riepiloghi incollati, e le
  teste senza coda aspettano in fila la prima riga che comincia con « - », oltre qualunque riga. Nuovo
  **`tools/conta-test-prova.sh`** (gira per primo in CI): i sei modi in cui il riepilogo è uscito rotto (14-set,
  23-set ×2, 21-ott, due teste in fila), letti con `conta-test.sh --leggi`. Sulla lettura di prima i casi del 21-ott e
  delle due teste danno ROTTO, sulla nuova tutti ok; sul log vero del 21-ott la nuova vede tutti i 18 assiemi.
  **Codice comune** (`tools/`, `.github/workflows/ci.yml`).
- ✅ **S126** (21-ott sera, in coda dal Master) **`DiagnosticaUnGiroAllaVoltaTests` non cade più a tempo**. Le due
  cadute (18 e 21 ottobre, run 39593831601) avevano la stessa firma: «Check count: 1, render count: 1» dopo 3 s. Il
  primo caricamento della pagina è una dozzina di letture in fila, e col pool dei thread occupato dalle altre classi
  non stava nei 3 s **scritti nel test**, che vincevano sui 10 della suite (`AttesaDiBunit`). Riprodotto in locale
  occupando il pool per circa 5 s: coi 3 s cade 2 volte su 2 con la stessa firma, coi 10 passa 2 su 2. Tolti i «3 s» a
  mano anche dalle altre tre classi della famiglia (Audit, Ricerca, Struttura: 13 attese), che non erano ancora cadute.
  Classi toccate 5 volte su 5 verdi su net8 e net10, suite Ui intera verde (2119 per TFM, conteggi invariati).
- ✅ **S127** (**online in 1.72.0** dal 22-ott, §A165; chiesto dal committente) **testo comune delle torri radar**: due callout uguali per tutti gli
  scali con torre radar (obbligo di leggere le linee guida, con l'allegato; i cinque usi consentiti del radar alla
  TWR), scritti una volta e mostrati in testa alla «Tecnica operativa» di ognuno. Ragionato prima col committente:
  testo **condiviso**, non copiato; **congelato** con la release (sua scelta), e quando cambia gli scali pubblicati
  vanno in «Da fare» come da ripubblicare (`ImpactKind.CommonTextChanged`); lo modificano **solo gli admin**, dal
  riquadro grigio in testa alla sezione di qualunque scalo. Nessuna migrazione: una riga di `SharedBlocks`. Il
  catalogo non cambia. Carta `docs/feature/2026-10-22-testo-comune.md`. Provato a schermo su DB nuovo (LIRQ): la prova
  ha trovato il paragrafo dello scalo fra i due callout comuni (`SectionBody` leggeva gli ordini negativi come
  «sconosciuti»), corretto con test rosso prima. Non visti: vSOP militare, pagina inglese, unione, allegato nel callout.
- ✅ **S128** (**online in 1.73.0** dal 22-ott, §A166; committente: «la parte comune di torre radar non sapevo dove si traducesse»): le frasi del
  **testo comune** delle torri radar nel pannello **«Traduzione»** dell'editor di ogni vIPI/vSOP con la «Tecnica
  operativa», in coda e segnate «testo comune»; le corregge **solo un admin** (servizio e pannello), e la correzione
  vale per tutte le torri. Prima le traduceva la macchina senza nessun posto dove rileggerle. Carta
  `2026-10-22-testo-comune.md` §5; Guida alla voce «Testo comune».
  - Solo nei documenti italiani (il testo comune è in italiano); stessa segmentazione del giro che traduce.
  - **Codice comune**: `Vipi.Application` (`DocumentTranslationReview`, `RigaDaRivedere.Comune`). Nessuna migrazione,
    niente `deploy/`. Toccati i due `.resx`, `TranslationReviewPanel`, `GuidaPage`.
  - Test: App 3460 → 3466, Ui 2122 → 2124. A schermo su DB nuovo (LIRQ): righe segnate, correzione da admin salvata
    come umana, anteprima inglese tradotta.
  - Nello stesso giro il committente aveva segnalato la sezione che non si vedeva sui vSOP senza vIPI: riprodotto su
    dati inventati (LIPI) e invece si vede — era un suo errore, chiuso senza modifiche.
- ✅ **S129** (**online in 1.74.0** dal 23-ott, §A167; 23-ott, committente: «vorrei le regole di scelta della pista e se la torre è radarizzata o no»): la
  scheda dell'API aeroporti (`GET /vsop/api/v1/airports/{icao}`) porta `radarTower` (`null` = non indicato) e
  `runwayRules`. Ogni regola ha il testo del documento e accanto le soglie una per una: coda, traverso, superficie,
  orario locale, giorni, parità, stagione. Si leggono dalla vista derivata, quindi seguono la release come la pagina.
  Le release di prima del 12 settembre hanno il solo testo: lì le soglie escono `null`. Niente nota per regola: è
  in pensione da S123a, e un campo nato per sparire non si dà a chi integra. Carta `2026-09-30-api-aeroporti.md` §6.
  - Nessuna migrazione, niente `deploy/`, niente codice comune (solo `Vipi.Hosting` e i due `.resx`: la descrizione
    della rotta nella pagina chiavi).
  - Test: Hosting 102 → 107; E2E `ChiaviApiTests` verdi. Dal vivo con curl su una copia del DB: 401 senza chiave,
    LIBD sì, LIRS (solo vSOP) no, LIBC non indicato con una regola completa, LIBR da release vecchia col testo e le
    soglie `null`.
- ✅ **S130** (**fuso** senza pacchetto, §A168; 23-ott, assegnato dal committente tramite il Master): `NoaaWeatherClientTests.
  Richieste_Concorrenti_Sullo_Stesso_Icao_Fanno_Una_Sola_Fetch` reso stabile. Nella suite intera sotto carico era
  caduto due volte (19-ott net8 dopo 6 s, 23-ott net10 dopo 8 s), con tutti e 16 i report vuoti.
  - **Causa, riprodotta**: il banco costruiva il client col tetto di produzione della sorgente principale (5 s).
    Quando la risposta del gate arrivava oltre quel tetto, il fetch condiviso finiva vuoto e tutti i chiamanti
    accodati ricevevano quel report. Rosso riprodotto aprendo il gate 1,5 s dopo un tetto di 1 s: 16 report vuoti su
    16, con le 2 chiamate giuste. Era il sintomo esatto.
  - **Il client è giusto e non si tocca**: un NOAA che non risponde entro il tetto dà un report vuoto a TTL corto, ed
    è voluto. Lo sbaglio era del banco, che provava la coalescenza misurando anche il tempo vero.
  - **Correzione**: le opzioni del banco (`Opzioni()`) alzano quel tetto a 120 s per tutta la classe. Nessun banco
    prova quel tetto: lo prova `La_Scorta_Aspetta_Meno_Della_Principale` direttamente su `WeatherOptions`. Le
    asserzioni restano le stesse (2 chiamate, METAR per tutti). Ricontrollato con un carico finto di 6 s: verde su
    net8 e net10.
  - Solo `tests/`: niente `src/`, niente pacchetto. Conteggi invariati.
- ✅ **S131** (**fuso** senza pacchetto, §A168; 23-ott, assegnato dal committente tramite il Master): E2E `RegistroAvviiTests.
  Lhost_vero_conta_la_richiesta_e_la_scrive_nella_riga_darresto` reso stabile. Era caduto nella suite intera con
  `Assert.NotNull(arresto)` alla riga 450, e da solo passava.
  - **Causa, riprodotta, e non era il carico**: il test segnava dove finiva `diagnostica/avvii.txt` col NUMERO di
    righe, e dopo il giro faceva `Skip(n)`. Il file della cartella `bin` cresce di corsa in corsa: oltre le 2 000
    righe il primo AVVIO lo pota alle ultime 1 000 (`RegistroAvvii.Pota`). Quando quell'AVVIO era l'host del test,
    lo `Skip` saltava tutto il file potato. Nel file della corsa caduta la riga d'ARRESTO del test c'era, giusta
    («richieste 1, svegliato da /vsop/health»), subito dopo la potatura delle 14:11:39Z. Rosso riprodotto portando
    il file a 2 010 righe e lanciando il test da solo, con la stessa asserzione.
  - **Il registro è giusto e non si tocca**: potare all'avvio è voluto. Gli E2E girano in fila, quindi non c'erano
    altri host in mezzo.
  - **Correzione**: il punto di partenza si segna con l'ULTIMA RIGA di prima del giro, che la potatura tiene, e si
    legge da lì in poi. Se quel segno sparisse il test lo dice, invece di leggere l'arresto di un altro giro. Le
    asserzioni restano le stesse (riga ARRESTO, richieste non 0, svegliato da /vsop/health). Verde col file sopra il
    tetto, da solo e con la classe intera.
  - Solo `tests/`: niente `src/`, niente pacchetto. Conteggi invariati.
- 🟢 **S132** (26-ott, committente in chat: «mi confermi che via API oltre alle regole torniamo la pista in uso?» —
  non la tornavamo): la scheda `GET /vsop/api/v1/airports/{icao}` porta `runwayInUse` (partenza, arrivo, fonte
  `rule`/`wind`/`none`, regola con `position` e `name`, il METAR e la sua ora). Carta `2026-09-30-api-aeroporti.md` §7.
  - **Lo stesso calcolo della pagina** (`PistaInUso.Calcola`, con gli stessi argomenti di `AirportMemberLoader` e
    `MilMemberLoader`): regole della sezione mostrata, poi il vento più in prua senza le soglie «mai», sulle rotte
    vere. METAR dalla stessa porta (`IWeatherProvider`, con la stazione di riferimento).
  - **Due scelte mie, dette in carta**: (1) niente ATIS, perché l'API è la vista del documento; il vAWOS lo mette
    prima delle regole, la pagina no. (2) Niente tetto all'età del METAR, come la pagina: si dà il bollettino con la
    sua ora, e chi chiama decide. Una release di prima del 12-set decide sulle regole vive e la `position` esce null.
  - Nessuna migrazione, niente `deploy/`, niente codice comune (solo `Vipi.Hosting` e i due `.resx`: la descrizione
    della rotta nella pagina chiavi). Cambio additivo.
  - Test: Hosting 107 → 111 (rossi prima: la scheda non aveva il campo); E2E `ChiaviApiTests` e
    `CancelloDelLoginTests` verdi. Dal vivo su DB nuovo (LIMC inventata: 17L/17R/35L/35R, regola «Nord» coda ≤ 5 kt,
    METAR vero 15003KT): 401 senza chiave; con la chiave `rule`, 35L/35R, `position` 1 — la pagina pubblica dello
    stesso scalo marca le stesse piste con la stessa regola.
- 🟢 **S133** (28-ott, committente in chat: «vorrei rivedere il sistema di gestione di cosa manca e cosa è modificato
  nei documenti, deve essere più user friendly […] oggi mi risulta abbastanza scomodo»; approvata la proposta, «lo
  stile della UI deve combaciare con quello del resto del sito»). Carta `2026-10-28-stato-dei-documenti.md`.
  - **Fetta 1, confronto sul testo**: la firma di sezione del confronto fra copie porta le righe di testo
    (`TestoDelConfronto`) e la visibilità; prima contava i blocchi, e una frase riscritta in un paragrafo esistente non
    era un cambiamento. La tabella delle differenze mostra le righe tolte e aggiunte. Conseguenza accettata dal
    committente: più righe «da ripubblicare».
  - **Fetta 2, la scheda del documento** (`SchedaDocumento`): da completare, rispetto al pubblico, la prossima
    programmata (confronto nuovo, `DriftFromScheduledAsync`) e, nella pagina Documenti, da rivedere. Nei cinque editor
    sopra le Versioni e nel pannello della pagina Documenti; prende il posto del riquadro «Sezioni da scrivere».
  - **Fetta 3, il cruscotto**: nella pagina Documenti chip che contano e filtrano (da fare, da completare, da
    pubblicare, programmata indietro, da rivedere; `?lavoro=`) e quattro colonne fisse in fondo a ogni riga, al posto
    delle tre pastiglie che comparivano dove capitava. I due confronti per tutto l'elenco vengono dalla tabella nuova
    `DocumentComparisons` (una riga per documento), scritta dal giro della deriva e dalla scheda.
  - **Fetta 4, le sezioni facoltative**: pagina admin «Sezioni da scrivere» (`/services/vsop/admin/required-sections`),
    un interruttore «Facoltativa» per tipo di documento e sezione; vuota, una facoltativa non conta più. Tabella
    `OptionalSections`.
  - **Due migrazioni, tutte e due additive**: `AggiungiConfrontiDocumenti` (crea `DocumentComparisons`) e
    `AggiungiSezioniFacoltative` (crea `OptionalSections`); non toccano altro. Niente `deploy/`. Codice comune:
    `Vipi.Application` (`ReleaseService`, `ImpactDriftUseCase`, `SezioniDaScrivere`).
  - **Provato a schermo** su DB nuovo con dati inventati (LIRQ): editor, pagina Documenti, programmata allineata e
    indietro, la frase riscritta nello stesso blocco, sezione facoltativa, tema chiaro e scuro, 375 px. La prova ha
    trovato tre cose, corrette (carta §4). Non visti: dati veri, gli altri quattro editor, un documento unito.
  - ⚠️ **Al primo giro in produzione** il confronto sul testo aprirà righe «da ripubblicare» su ogni documento il cui
    testo è cambiato dall'ultima pubblicazione senza che cambiassero i blocchi: è voluto (D3), ma il numero può
    sorprendere. La colonna «Da pubblicare» si riempie al primo giro dopo l'avvio (o aprendo la scheda).
- ✅ **S134** (**online in 1.77.0**, §A171; 4-nov, committente in chat: «vorrei che l'elenco delle sezioni da scrivere pending sia anche in un
  elenco in section to write, sopra l'elenco dove flegghi se una sezione è obbligatoria o facoltativa […] se clicco
  sull'elemento si espande e mi fa vedere quali (se clicco sul nome mi apre l'editor del documento)»). Carta
  `2026-10-28-stato-dei-documenti.md` §6.
  - In cima alla pagina admin «Sezioni da scrivere», sopra le tabelle delle facoltative, «Documenti con sezioni
    vuote»: una riga per documento che ne ha (titolo → editor, ambito, numero delle vuote), che si apre e dice quali,
    con «scrivi →» che porta alla sezione nell'editor. Spenta una facoltativa, l'elenco si rifà subito.
  - Stesso conto della scheda e della colonna «Da completare» (`ISezioniDaScrivereService.QuadroAsync`), stessi
    documenti e ordine di Documenti (`IDocumentAdminService.ListAsync`). Solo `Vipi.Ui` (pagina, `.resx`, tema):
    niente migrazione, niente `deploy/`, niente codice comune.
  - Test: Ui 2139 → 2142 (`SezioniDaScrivereDocumentiTests`, rossi prima). Provato a schermo su DB nuovo (LIRQ, LIRP
    inventati): riga aperta, facoltativa che toglie una sezione, nome e «scrivi →» che aprono l'editor sulla sezione,
    375 px. Non visti: dati veri, una vIPI di ACC a blocchi dal vivo.
- 🟢 **S135** (22-dic, committente in chat: «pulizia delle note») **via le colonne delle note e il codice rimasto**,
  l'ultimo passo di S123. Migrazione `TogliNoteDelloScalo` sui due provider: `DropColumn` di `AirportLvpMinima.Note` e
  `AirportRunwayRules.Note`. **Migrazione sì, distruttiva**: prima del carico le due domande della carta (§5) non
  devono dare righe. Tolti i due traslochi della 1.71.0 coi loro test, i campi nota da righe, valutazione e payload, i
  due metodi delle note del vSOP; le release di prima del 21 ottobre mostrano ancora le loro note (test nuovi sul JSON
  vecchio). Carta `docs/feature/2026-10-21-via-le-note.md` §5. **Codice comune**: `Vipi.Application`, `Vipi.Domain`.
  Niente `deploy/`.
  - Test: Infra 2258 → 2247 (tolti i test di traslochi, tetto e scrittura delle note), gli altri invariati.
  - Migrazione provata su SQLite fermo a `AggiungiSezioniFacoltative` con le note piene: via le due colonne, soglie e
    regole intatte. A schermo sullo stesso database (LIRQ inventato): editor, regola e minimi modificati e salvati, prova
    delle regole, pubblicazione, pagina di lettura. Non visti: MariaDB (la CI o la consegna), vSOP militare e AoR a
    schermo, una release vera con le note.
- 🟢 **S136** (22-dic, committente in chat: «nelle statistiche atc, quelle di tutta la divisione, dai la possibilità di
  filtrare per tipo di postazione […] e per postazione […] Se hai altre idee proponile pure»; approvati anche il filtro
  per aeroporto o ACC e l'ordine della classifica). Ramo `fix/statistiche-filtri`, da `main` e non da S135, perché possa
  uscire senza la sua migrazione. Carta `2026-09-30-statistiche-nuova-grafica.md` §5.
  - Sotto i periodi: chip del tipo (DEL, GND, TWR con AFIS, APP con DEP, CTR, FSS) e un campo solo che prende una
    postazione (`LIRF_TWR`), un aeroporto (`LIRF`) o un ACC coi suoi scali (`LIRR`). Vale per numeri, mesi, tipi,
    copertura, classifica, «sei n° su…» e postazioni; non per il traffico degli aeroporti (staff). Ogni postazione
    dell'elenco apre la sua classifica. Tutto sta nell'indirizzo (`t`, `c`, `o`).
  - Classifica per ore, turni o movimenti. Elenco e posizione vengono ora da una derivazione sola (`ClassificaAsync`).
  - Regola in `StatsFilter` (`Vipi.Application`, codice comune); le rinomine e i mesi riassunti seguono il filtro.
    Niente migrazione, niente `deploy/`.
  - **«Le tue posizioni»** nella pagina personale (stesso giorno, committente: «aggiungi anche «le tue posizioni» nella
    pagina personale»): il posto per ore in ogni tipo e in ogni postazione su cui si è controllato («3° su 28»). Si vede
    anche a classifica spenta, perché non dice niente degli altri; il collegamento alla classifica c'è solo per chi la
    può aprire. Una lettura sola (`PlacementsAsync`), stesso ordine della classifica filtrata.
  - **Il primo di ogni postazione** (committente: «aggiungi anche il primo di ogni postazione»): nell'elenco «Per
    postazione» della divisione, chi ci ha più ore, col nome breve o il solo VID, e su quante persone. Sempre per ore,
    qualunque sia l'ordine della classifica (`LeadersAsync`). Lo vede chi vede la classifica.
  - **La classifica del mese** (committente: «aggiungi anche la classifica del mese»): riquadro sotto la classifica, mese
    di calendario UTC scorribile (`m=2026-11`), coi posti guadagnati o persi sul mese prima e chi è nuovo. Segue tipo,
    postazione e ordine della pagina, non il periodo (`MonthRanking`).
  - Test: Infrastructure +7, Ui +14. Provato a schermo su DB nuovo con 900 sessioni inventate: scuro 1280 px, chiaro
    375 px. Non visti: dati veri, la tendina dei suggerimenti aperta.
- 🟢 **S137** (22-dic, committente in chat: «mi metti la possibilità di filtrare i campi sid nelle vIPI dei vari
  aeroporti?»). Ramo `fix/sid-filtri`, da `main` @ `e8b254e1`.
  - Sopra la tabella SID del documento pubblico: ricerca (punto, codice, nome completo o transition, la stessa regola
    della vista rapida) e una tendina per FIX, Transition, Type, Cat. e WTC. I filtri si sommano fra loro e con la pista,
    che ha ora anche «Tutte». Vale anche per le STAR e per i documenti militari: il componente è lo stesso (`AirportSids`).
  - 🔴 In Cat. e WTC «—» vuol dire «per tutte»: filtrando per categoria C la riga senza categoria **resta**, come già
    quella senza pista. Regola in `FiltroProcedure`, pura.
  - Una tendina c'è solo se nella colonna c'è da scegliere, e si decide su tutte le righe, non su quelle filtrate. I
    filtri sono una scelta di lettura: non si salvano, non stanno nell'indirizzo e non si stampano i comandi.
  - Solo `Vipi.Ui`: niente migrazione, niente `deploy/`, niente codice comune.
  - Test: Ui +5. Provato a schermo su DB nuovo con 23 SID inventate: filtri combinati, ricerca e cancellazione, scuro
    1280 px, chiaro 375 px. Non visti: dati veri, STAR, un documento militare, la stampa.
- 🟢 **S138** (22-dic, committente in chat: «Poi fai in modo di ordinare le sid in base al nome o a qualche altro parametro
  utile»). Ramo `fix/sid-ordine`, costruito sopra `fix/sid-filtri` (S137).
  - Le intestazioni della tabella SID/STAR del documento ordinano: pista, FIX, nome, transition, initial climb, type,
    categoria e WTC. Un clic crescente, due decrescente, tre torna l'ordine del documento (punto e priorità dello staff).
  - L'initial climb si ordina come numero, FL compresi; «—» sta in fondo nei due versi. Regola in `OrdineProcedure`, pura.
  - È una scelta di lettura come i filtri: non si salva e non tocca il documento. Solo `Vipi.Ui`: niente migrazione,
    niente `deploy/`, niente codice comune. Test: Ui +4.
  - **Difetto trovato a schermo**: con la pista in uso senza procedure sue la sezione si apriva vuota, nessuna pista accesa
    (sulle STAR capita). Ora parte da «Tutte». Provato: SID e STAR, scuro 1280 px, chiaro 375 px, dati inventati.
- 🟢 **S139** (22-dic, committente in chat: «ora mi dai la stessa possibilità anche nelle tabelle delle sid in airport quick
  view nella modalità live?»). Ramo `fix/sid-vista-rapida`, da `main` @ `dd3006db`.
  - Le tendine per colonna e l'ordine dalle intestazioni (S137–S138) anche nella tabella SID della vista rapida, accanto
    alla ricerca e alle chip della pista che c'erano già. Cambiando scalo si riparte puliti.
  - La tabella è uscita dal pannello in un componente suo (`SidRapide`), che si può provare; le tendine e le intestazioni
    sono due pezzi soli (`TendineProcedure`, `TestataProcedura`) usati anche dal documento (`AirportSids`).
  - Da telefono le tendine stanno dietro il tasto «Filtri»: lì lo spazio sopra la tabella era già stato tolto a tutto.
  - Si può filtrare per Type anche se qui la colonna non c'è: la tendina accesa dice perché mancano righe.
  - Solo `Vipi.Ui`: niente migrazione, niente `deploy/`, niente codice comune. Test: Ui +5 (`SidRapideTests`).
  - Da telefono l'intestazione è «Tran.» come nel documento (committente: «aggiungi anche «Tran.» sul telefono»): la
    parola intera finiva addosso a «Initial climb», già prima di questo lavoro.
  - Provato nella vista live di LIRF_TWR con 23 SID inventate: filtri, ordine e pista insieme, tutto fermo dopo un battito
    del feed, scuro 1280 px, chiaro 375 px. Non visti: dati veri, la vista d'area, il pannello aperto dalla ricerca.
- 🟢 **S140** falsi «Trasferimento senza ripiego» di LIBB, LIRR e LIPP, che tengono `/vsop/health` in Degraded (22-dic,
  assegnato dal Master con la 1.78.0 online). Ramo `fix/ripiego-altro-acc`. Tutte e tre le righe sono **false**:
  - **LIBB e LIRR** (`LIBB_ES_CTR` → `LIRR_NC`/`NE`/`TS_CTR`): chiuso Brindisi la sonda trovava Roma sui punti di confine.
    Il committente: quel traffico va su UNICOM. È la regola di Ginevra (29 settembre) fra ACC italiani: **corretta la
    sonda**, un settore di un altro ACC non è un ripiego mancante. Chi lo vuole lo dichiara con un ripiego.
  - **LIPP** (`LIPP_CE1_CTR` → `LIPP_SW1_CTR`): il committente, SW1 apre «solo con CE1». L'elenco di Padova in Struttura lo
    dice già (visto in produzione), ma era segnato come esempi e quindi non vincolava: **è un dato**. Il committente ha
    confermato che le quattro configurazioni sono tutte e ha chiesto al filone di accendere «L'elenco è completo» in
    produzione («sì, sono tutte e quattro, accendilo tu»): fatto il 22-dic alle 17:58Z, la riga di LIPP è sparita.
  - **Non c'entrano** UKOVA e BARBI (un punto senza posizione non dà mai questo rilievo) né l'anello doppio di
    `LIRR_TS_CTR` (riparato in lettura).
  - **Da quando**: non accertato. Il registro non ha modifiche di gerarchia dopo il 10 ottobre; restano gli accordi o le
    forme dei settori lette da IVAO.
  - Codice comune `Vipi.Application` (`ConsistencyReportService`). Niente migrazione, niente `deploy/`. Test: Application +2.
- 🟢 **S141** (22-dic, committente in chat: sull'AWOS «quando si clicca sulla freccia questa ruota, se corrisponde alla pista
  in uso è verde, altrimenti è giallo. Ora servono tre click»). Ramo `fix/awos-freccia`, da `main` @ `0ee33b31`.
  - Il clic girava fra tre stati (automatica, testata sinistra, testata destra): uno dei tre cambiava il colore e non la
    direzione. Ora sono due, e ogni clic ruota la freccia.
  - Verde è la direzione della pista in uso, giallo l'altra. Girata a mano e poi raggiunta dalla pista in uso, la freccia
    torna automatica da sola e «manual» sparisce dalla riga.
  - Arrivi e partenze su testate opposte: il verde segue le partenze, come prima. Nessuna pista in uso sulla striscia:
    grigia, un clic la gira in giallo, il secondo la riporta grigia.
  - Solo `Vipi.Ui` (`vipi-awos.js`): niente migrazione, niente `deploy/`, niente codice comune. Test: Ui +1, un presidio
    sul sorgente (il JavaScript qui non lo esegue nessun test).
  - Provato su DB nuovo, LIRF col METAR vero (07 in uso, 16R/34L no): quattro clic per striscia e una rilettura uguale;
    25 in uso, testate opposte e cambio di pista cambiando la risposta dell'API nella pagina. Non visti: ATIS vero, telefono.
- 🟢 **S142** (22-dic, committente in chat: «nelle varie pagine delle statistiche atc, dai la possibilità di collassare le
  varie sezioni?»). Ramo `fix/statistiche-richiudibili`, costruito sopra `fix/awos-freccia` (S141).
  - Ogni sezione si chiude e si riapre dal titolo: sette nella pagina personale (anche di un altro), otto nella divisione,
    due nel dettaglio del turno. Nascono aperte e il browser ricorda la scelta. Restano fisse la testata con i numeri e i
    filtri; archivio ATC e accessi hanno una tabella sola e non cambiano.
  - Un componente solo, `StatsSezione` (`<details>` nativo). Nella testata niente comandi: la ricerca per VID e i tasti del
    mese sono scesi nel corpo, perché dentro un `<summary>` un clic chiuderebbe la sezione.
  - **Difetto trovato a schermo, nello script comune** (`vipi-ui.js`, `wireCollapse`): cambiando periodo la navigazione
    enhanced rimetteva l'`open` del server e salvava «aperta» sopra la scelta. Vale per ogni `data-persist` su pagina
    statica: ora all'arrivo si rimette lo stato ricordato. Non a ogni tick della vista live, dove annullerebbe un clic.
  - Solo `Vipi.Ui`: niente migrazione, niente `deploy/`, niente codice comune. Riga nella Guida. Test: Ui +2.
  - Provato su DB nuovo: chiudere, cambiare periodo, ricaricare, i tasti dentro le sezioni; scuro 1280 px, chiaro 375 px.
    In locale l'host risponde `blazor-enhanced-nav: Allow` (maiuscolo) dalla seconda richiesta e Blazor ricarica la pagina
    intera: per provare l'enhanced l'intestazione è stata corretta nella pagina. In produzione è `allow`. Non vista: la stampa.
- 🟢 **S143** (22-dic, regressione della S142 trovata dal Master sul pacchetto 1.80.0). Ramo `fix/etichette-titolo`, da
  `main` @ `c90ecbee`. Da telefono la pagina di divisione con «Tutto» scorreva di lato (543 px su 375).
  - L'avviso «Il consolidamento è ancora in corso…» era passato dentro il titolo, e `.sx-tag` non va a capo: il titolo
    allargava la pagina. Ora ogni etichetta accanto a un titolo richiudibile (avviso, filtro, mese in corso) va a capo.
  - Era sfuggito perché la S142 è stata provata a 375 px solo sulla pagina personale: le pagine toccate si misurano tutte
    (`scrollWidth`), coi dati che fanno comparire gli avvisi.
  - Solo `vipi-theme.css` e un test (Ui +1, presidio sul foglio). Niente migrazione, `deploy/`, codice comune.
  - Provato a 375 px con «Tutto», italiano e inglese, filtro `LIZZ_AEW_CTR · CTR`, dettaglio del turno: 375. E a 1280 px.
- 🟢 **S144** (23-dic, assegnato dal committente tramite il Master): `ImportGrigliaTests.Righe_e_celle_senza_chiusura_si_
  leggono_in_tempo_lineare` reso stabile. Caduto una volta il 22-dic nella suite intera (net8), `TimeoutException` dopo 5 s.
  - **Causa, riprodotta in due modi**: il limite di 5 s stava attorno a un `Task.Run` e contava anche l'attesa. Col pool dei
    thread pieno la lettura non parte mai; con quattro fili a vuoto per core parte subito e su net8 dura oltre 5 s (60 ms da
    sola). Stessa eccezione in tutti e due i casi: quale dei due sia stato il 22 non si può dire.
  - **Cura**: si misura la CPU del solo filo del test (`QueryThreadCycleTime` / `clock_gettime`) e si confrontano due lavori
    della stessa taglia, sedici tabelle da 250 righe e una da 4 000. Confrontarli con l'orologio non bastava: su net8, a CPU
    contesa, 4 rossi falsi su 4.
  - **Provato**: 433 confronti fra calma, pool pieno e CPU contesa, rapporto massimo 2,1 e nessun rosso (soglia 4). Con la
    lettura quadratica di prima della T-023 il rapporto è 14–16: la guardia resta, e il rosso arriva in ~20 s.
  - Solo test, conteggi invariati: non va in un pacchetto.
- ▶ Alla ripresa: `git merge main` (il ramo resta indietro dopo ogni fusione dell'integratore). Guardare `da-fare.md` e i lotti di S9.
  Al 18-ott: tutto fuso e online fino a **S113** (1.67.0); **S114** pronto su `sito/lavori` ma **in attesa** — il
  committente: «aspettiamo, fondiamo quando ci sarà altra roba»: si lavora sopra lo stesso ramo, e col prossimo
  lavoro pronto si avvisa il Master con la punta nuova (S114 esce insieme). Aperte dal 16–18 ottobre: le
  configurazioni di Milano APP da scrivere in Struttura (S109); da guardare online col login la nota di S109, il
  convertitore sul limite di Torino–Genova (S110), le sezioni da scrivere (S111) e il numero delle richieste aperte
  (S112–S113); se `DiagnosticaUnGiroAllaVoltaTests` ricade in CI, la sua attesa di 3 s va allungata (§A159);
  **S96** (tabellone) in pausa su `fix/tabellone`, che alla ripresa va allineato — conflitti attesi sui conteggi, sui
  `.resx`, su `vipi-theme.css` e su questo registro. Si lavora da `sito/lavori`, un ramo
  `fix/<cosa>` per lavoro. ⚠️ Due lavori che toccano questo registro, i `.resx` o `vipi-theme.css` nello stesso punto si costruiscono
  IN FILA, uno sopra l'altro, o il Master trova conflitti. Aperte: il primo evento vero in `/services/event`; in
  produzione, la prima correzione in Spazi aerei e il KMZ successivo (S63); le vIPI ACC da ripubblicare e i tre
  avvisi «quota di un altro settore» da guardare (S97); gli elenchi delle configurazioni da dichiarare completi
  in Struttura, LIMM per primo (S99); la prova del validatore dei tour sull'archivio ATC (S102); la riga «NOTAM» in
  Sorgenti, il riquadro sui documenti e la chip nella vista live da guardare online, e le tre scelte del filone su
  S105/S106 (in testa a questa pagina). Resta al committente LIRE/LIBG (aspetta il
  SOD). ⚠️ In Spazi aerei i gesti che spostano agganci rifanno i confinanti: 15–25 s (S63), da guardare se diventa un
  fastidio. Futuro: vIPI ACC legata all'ACC
  (`lavori-aperti.md`, Sito), secondo canale delle richieste (`piano-segnalazioni.md` §10, strada B-1).
- Conteggi del filone: di solito `tests/conteggi/Vipi.Ui.Tests.txt`.
