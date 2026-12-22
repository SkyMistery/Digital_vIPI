// Interattività di consultazione (pagine SSR statiche): toggle settori AoR + selettore configurazioni.
// Ricollegato a ogni navigazione via 'enhancedload' (vedi App.razor).

// Il verso dello scorrimento, secondo chi guarda: 'smooth' o 'auto'.
//
// ⚠️ Non è una rifinitura. Chi ha chiesto al sistema di ridurre le animazioni lo ha fatto per un motivo —
// per una parte delle persone un contenuto che scorre da solo dà nausea o innesca un'emicrania — e il
// foglio di stile da solo non ci arriva: `behavior:'smooth'` è una stringa scritta nel JS, e nessuna
// media query la spegne. Il pendant CSS sta in fondo a vipi-theme.css.
//
// Fuori dall'IIFE e in cima al file: la chiamano anche vipi-aor.js e vipi-editor.js. Si rilegge a ogni
// chiamata invece di ricordarsela: la preferenza si può cambiare mentre la pagina è aperta.
window.vipiScorrimento = function () {
    try {
        return window.matchMedia && window.matchMedia('(prefers-reduced-motion: reduce)').matches
            ? 'auto' : 'smooth';
    } catch (e) { return 'smooth'; }
};

(function () {
    // ⚠️ Qui c'era `wireAor` (con `setSector` e `applyConfig`), tolto il 13 settembre 2026 (T-043): riagganciava
    // chip e configurazioni con `onclick` IN PARALLELO a `onAorClick` di vipi-aor.js, che le gestisce per delega.
    // Due gestori per clic: nel ripiego SVG la chip non commutava (le due inversioni si annullavano), e una
    // configurazione scelta nel blocco N spegneva le chip del PRIMO blocco. I suoi bersagli (`#cfg-ops`) non
    // esistono più nelle pagine vere.

    function wireExpand() {
        // Espandi/Comprimi tutto su un blocco
        document.querySelectorAll('.exp-ctrl button').forEach(function (b) {
            b.onclick = function () {
                var blk = b.closest('.block'); if (!blk) return;
                blk.querySelectorAll('details').forEach(function (d) { d.open = b.getAttribute('data-exp') === 'open'; });
            };
        });
        // Espandi/Comprimi i flussi di una singola sezione
        document.querySelectorAll('.sub-exp a').forEach(function (a) {
            a.onclick = function (e) {
                e.preventDefault(); e.stopPropagation();
                var det = a.closest('details'); var open = a.getAttribute('data-exp') === 'open';
                if (open) det.open = true;
                det.querySelectorAll('details').forEach(function (d) { d.open = open; });
            };
        });
        // Espandi/Comprimi per gruppo (fino al prossimo .coord-group)
        document.querySelectorAll('.grp-exp a').forEach(function (a) {
            a.onclick = function (e) {
                e.preventDefault();
                var open = a.getAttribute('data-exp') === 'open';
                var n = a.closest('.coord-group') ? a.closest('.coord-group').nextElementSibling : null;
                while (n && !n.classList.contains('coord-group')) {
                    if (n.tagName === 'DETAILS') { n.open = open; n.querySelectorAll('details').forEach(function (d) { d.open = open; }); }
                    n = n.nextElementSibling;
                }
            };
        });
    }

    // Porta un elemento a schermo sotto la top-bar. ⚠️ Si MISURA DOPO che il layout si è assestato: aprire un
    // <details> fa scattare un `toggle`, che è messo in coda e può cambiare l'altezza di quello che sta SOPRA —
    // sull'editor ACC apre un blocco e la fisarmonica ne chiude un altro. Misurando subito, il bersaglio finiva
    // a −249px (misurato, saltando dall'indice a una sezione del blocco chiuso). Due giri di rAF: il primo
    // lascia svuotare la coda dei task, il secondo misura sul layout definitivo.
    function scrollAfterLayout(el, behavior) {
        function porta(behavior) {
            var bar = document.querySelector('.topbar');
            var off = (bar ? bar.getBoundingClientRect().height : 62) + 14;
            var delta = el.getBoundingClientRect().top - off;
            if (Math.abs(delta) < 4) return true;              // già al posto giusto: non muovere niente
            window.scrollTo({ top: window.pageYOffset + delta, behavior: behavior || 'auto' });
            return false;
        }
        // Due giri di rAF: il primo lascia svuotare la coda dei task (i `toggle` messi in coda dall'apertura),
        // il secondo misura sul layout definitivo. Poi una scaletta di correzioni: ciò che sta sopra può ancora
        // cambiare altezza — una mappa AoR che si inizializza all'apertura del suo <details>, un render Blazor
        // in arrivo. Ogni giro si ferma da solo appena il bersaglio è al suo posto. ⚠️ Con una correzione sola
        // il bersaglio atterrava a 25px dal bordo, cioè sotto la top-bar: misurato, ne servono due.
        requestAnimationFrame(function () {
            requestAnimationFrame(function () {
                if (porta(behavior)) return;
                var ritardi = [120, 380, 800];
                (function ritenta(i) {
                    if (i >= ritardi.length) return;
                    setTimeout(function () { if (!porta('auto')) ritenta(i + 1); }, ritardi[i]);
                })(0);
            });
        });
    }

    // Apre l'elemento (se <details>) e tutti i <details> che lo contengono, così un deep-link "#id" verso una
    // sezione collassata (Guida, editor) la mostra invece di atterrare su un pannello chiuso. Ritorna l'elemento.
    function openDetailsFor(el) {
        var d = el;
        while (d && d !== document.body) {
            if (d.tagName === 'DETAILS' && !d.open) d.open = true;
            d = d.parentElement;
        }
        return el;
    }

    // Al caricamento con un hash (es. arrivo da un "?" HelpHint in nuova scheda su /services/vsop/guide#editor-release):
    // apre la sezione target e scorre con l'offset della top-bar. Anche su hashchange nella stessa pagina.
    var hashLandingWired = false;
    function wireHashLanding() {
        function land() {
            var id = location.hash ? location.hash.slice(1) : '';
            if (!id) return;
            var el = document.getElementById(id);
            if (!el) return;
            openDetailsFor(el);
            scrollAfterLayout(el, 'auto');
        }
        land();
        if (hashLandingWired) return;
        hashLandingWired = true;
        window.addEventListener('hashchange', land);
    }

    var anchorsWired = false;
    function wireAnchors() {
        // Con <base href="/"> i link "#id" verrebbero risolti come "/#id" (→ home).
        // Delegazione su document: cattura anche gli ancoraggi resi DOPO il load da Blazor (InteractiveServer).
        if (anchorsWired) return;
        anchorsWired = true;
        // Fase di CATTURA + stopImmediatePropagation: gira PRIMA dell'intercettore di navigazione di Blazor
        // (che altrimenti, vista la <base href="/">, risolverebbe "#id" come "/#id" e andrebbe in home).
        document.addEventListener('click', function (e) {
            var a = e.target && e.target.closest ? e.target.closest('a[href^="#"]') : null;
            if (!a) return;
            var id = a.getAttribute('href').slice(1);
            if (!id) return;

            // 🔴 SI FERMA SEMPRE, anche se il bersaglio non c'è (ancora). Fino al 9 settembre 2026 qui
            // c'era `var el = ...; if (!el) return;` PRIMA di `preventDefault`, cioè la protezione si
            // sfilava proprio nel caso in cui serve: se la sezione non è nel DOM, il clic prosegue,
            // l'intercettore di Blazor risolve «#id» contro la `<base href="/">` e la pagina se ne va
            // IN HOME — che è esattamente il guasto che queste righe esistono per impedire, scritto due
            // righe più su. Segnalato dal campo riordinando i membri di un'unione: durante il ricarico dei
            // membri la sezione bersaglio non è ancora resa, e il salto porta via l'editor.
            //
            // ⚠️ E dal 1.18.1 la finestra è più LARGA, non più stretta: i caricamenti dei membri passano
            // uno per volta dal tornello, quindi il DOM resta incompleto più a lungo.
            //
            // ⚠️ Un «#ancora» che non trova il bersaglio deve NON FARE NIENTE. Non fare niente è il
            // comportamento giusto: il bersaglio o arriva col render dopo, o quel link è morto — e in
            // nessuno dei due casi la risposta è portare via chi stava lavorando.
            e.preventDefault();
            e.stopImmediatePropagation();

            var toc = a.closest('.toc');
            if (toc) { toc.querySelectorAll('a').forEach(function (x) { x.classList.remove('active'); }); a.classList.add('active'); }

            var el = document.getElementById(id);
            if (!el) return;      // ⚠️ dopo l'arresto, non prima: la voce resta marcata, la pagina resta ferma
            openDetailsFor(el);   // se il target è una sezione collassata (Guida), aprila prima di scorrere
            scrollAfterLayout(el, vipiScorrimento());
            history.replaceState(null, '', location.pathname + location.search + '#' + id);
        }, true);
    }

    // Il menu «+ Blocco» degli editor si comporta come un menu: si chiude al clic su una voce e al clic fuori.
    //
    // ⚠️ `open` di un <details> e' stato del DOM, non del markup: dopo che Blazor ha aggiunto il blocco e
    // ri-renderizzato, il menu resterebbe spalancato sotto la sezione. E chiuderlo dal C# vorrebbe dire
    // passare per JS a ogni clic. Una delega sola, in cattura, vale per tutti gli editor e per le sezioni
    // che ancora non esistono.
    var blockMenuWired = false;
    function wireBlockMenu() {
        if (blockMenuWired) return;
        blockMenuWired = true;
        document.addEventListener('click', function (e) {
            var dentro = e.target && e.target.closest ? e.target.closest('details.blk-add') : null;
            document.querySelectorAll('details.blk-add[open]').forEach(function (d) {
                // Il clic sul proprio <summary> lo gestisce il browser (apre/chiude): non toccarlo, o si
                // riaprirebbe subito dopo essere stato chiuso.
                if (d === dentro && e.target.closest('summary') === d.querySelector('summary')) return;
                d.open = false;
            });
        }, true);
    }

    // Il menu-sezioni degli editor ACCETTA il rilascio: `preventDefault` sul `dragover` delle voci.
    //
    // ⚠️ Perche' non lo fa Blazor. `EditorToc.razor` scriveva `@ondragover:preventDefault="true"`, e quel
    // modificatore NON basta da solo: Blazor installa il proprio listener globale per un evento soltanto
    // quando un componente vi registra un GESTORE, e per `dragover` non ce n'era nessuno — solo il
    // modificatore, che restava lettera morta. Misurato il 27 agosto 2026 sull'editor ACC: `dragstart` e
    // `dragenter` arrivavano (la voce si illuminava davvero), `dragover` arrivava con
    // `defaultPrevented=false`, e il `drop` non arrivava MAI. Senza un bersaglio che accetta, il browser
    // annulla il trascinamento — nessun errore, nessun segno: il gesto semplicemente non faceva niente.
    //
    // La strada in-framework sarebbe un gestore `@ondragover` finto, ma `dragover` scatta a ogni movimento
    // del mouse: sarebbe un giro sul circuito e un re-render del menu una decina di volte al secondo,
    // proprio durante il gesto. Qui basta un listener, installato una volta (stessa scelta di wireBlockMenu
    // e delle chip AoR), e il `drop` resta di Blazor.
    var tocDropWired = false;
    function wireTocDrop() {
        if (tocDropWired) return;
        tocDropWired = true;
        document.addEventListener('dragover', function (e) {
            if (e.target && e.target.closest && e.target.closest('.toc-drag a[draggable="true"]')) e.preventDefault();
        }, true);
    }

    // La freccetta che apre la riga di dettaglio di un'area (MilWorkingAreas, 16 settembre 2026): attivazione
    // e descrizione stanno in un <tr> gemello, subito sotto quello dell'area.
    //
    // ⚠️ Perche' non un <details>. Il dettaglio deve occupare TUTTA la larghezza della tabella, e nel modello
    // di una tabella l'unica cosa che lo fa e' una riga con un `colspan`: un <details> dentro una cella si
    // aprirebbe dentro quella colonna. Un <tr> in piu' non e' apribile da solo, quindi la commutazione sta
    // qui — non nel C#, perche' la pagina del lettore e' SSR STATICA e nessun `@onclick` ci gira sopra.
    //
    // ⚠️ La verita' e' `aria-expanded` sul bottone, non una classe: e' la stessa cosa che legge un lettore di
    // schermo, e due verita' divergono. Delega sola, installata una volta: le righe le rifa' Blazor a ogni
    // scelta d'area nell'editor, e un listener per bottone sarebbe da riattaccare ogni volta.
    var righeAreaWired = false;
    function wireRigheArea() {
        if (righeAreaWired) return;
        righeAreaWired = true;
        document.addEventListener('click', function (e) {
            var b = e.target && e.target.closest ? e.target.closest('.milarea-exp') : null;
            if (!b) return;
            var riga = b.closest('tr');
            var det = riga && riga.nextElementSibling;
            if (!det || !det.classList.contains('milarea-more')) return;
            var apri = b.getAttribute('aria-expanded') !== 'true';
            b.setAttribute('aria-expanded', apri ? 'true' : 'false');
            det.hidden = !apri;
        });
    }

    // Sospende la persistenza del collasso: l'apertura in massa per la stampa non deve riscrivere le preferenze
    // dell'utente (vedi wirePrint).
    var suppressPersist = false;

    // `riallinea` = si arriva da una navigazione (vipiWireUi). La navigazione enhanced tiene il nodo e gli rimette
    // l'`open` del server: cambiando periodo nelle statistiche le sezioni chiuse si riaprivano, e il `toggle` che ne
    // segue salvava «aperta» sopra la scelta di chi legge (S142, 22 dicembre 2026, visto a schermo). Si rimette lo
    // stato ricordato PRIMA che quel `toggle` arrivi: così salva quello giusto. Non lo fa `vipiWireCollapse`, che la
    // vista live chiama a ogni tick: fra un clic e il suo `toggle` annullerebbe il clic.
    function wireCollapse(riallinea) {
        // <details data-persist="key">: ricorda aperto/chiuso in localStorage tra le navigazioni.
        document.querySelectorAll('details[data-persist]').forEach(function (d) {
            // T-070 (revisione del 13 settembre 2026): il segno in PROPRIETÀ, non in `data-persist-wired` — la
            // navigazione enhanced cancella l'attributo e tiene il nodo, e ogni navigazione aggiungeva un altro
            // ascoltatore `toggle` allo stesso <details>.
            var agganciato = d._persistWired;
            if (agganciato && !riallinea) return;
            d._persistWired = true;
            var key = 'vipi-collapse:' + d.getAttribute('data-persist');
            // `data-chiuso-telefono` (vista live, 1 ottobre 2026): da telefono il riquadro PARTE chiuso, e quello che
            // il telefono apre o chiude lo ricorda il telefono, con una chiave sua — aprire le frequenze sul telefono
            // non deve lasciarle aperte sul monitor, né il contrario. «Telefono» = il riquadro della pagina largo
            // al massimo 760 unità di layout, la stessa misura di `.pw-760` (lo zoom una @media non lo vede).
            var tel = d.hasAttribute('data-chiuso-telefono');
            if (tel) { var w = d.closest('.wrap'); tel = !!w && w.clientWidth > 0 && w.clientWidth <= 760; }
            if (tel) key += ':tel';
            d._persistKey = key;                 // sul nodo: la navigazione può riusarlo per un'altra sezione
            var saved = null;
            try { saved = localStorage.getItem(key); } catch (e) { }
            if (saved === null && tel) saved = '0';
            if (agganciato) {
                if (saved !== null && !suppressPersist && d.open !== (saved === '1')) d.open = saved === '1';
                return;
            }
            // ⚠️ Chiudere qui fa partire un `toggle` (asincrono, dopo l'aggancio qui sotto): non è un gesto di chi
            // legge e non va salvato come tale. Il segno si mette solo se lo stato cambia davvero, o il primo
            // gesto vero verrebbe ingoiato.
            if (saved !== null && d.open !== (saved === '1')) { d._persistAuto = true; d.open = saved === '1'; }
            d.addEventListener('toggle', function () {
                if (d._persistAuto) { d._persistAuto = false; return; }
                if (suppressPersist) return;
                try { localStorage.setItem(d._persistKey, d.open ? '1' : '0'); } catch (e) { }
            });
        });
    }

    var printWired = false;
    function wirePrint() {
        // Stampa: una sezione collassata (CollapsibleBlock, collasso persistito) resterebbe fuori dal foglio.
        // Apriamo tutti i <details> prima di stampare e ripristiniamo esattamente quelli che erano chiusi.
        // Il CSS d'autore da solo non basta: in Chrome il contenuto di un <details> chiuso è nascosto dallo
        // user-agent (content-visibility su ::details-content). Il foglio vipi-print.css tiene comunque le
        // regole di ripiego per i browser che non segnalano la stampa.
        if (printWired) return;
        printWired = true;
        var closed = [];
        // Chrome segnala la stampa DUE volte (beforeprint e il passaggio a media 'print'): senza questa guardia
        // la seconda apertura ripartirebbe da una pagina già espansa, raccogliendo un elenco vuoto — e dopo la
        // stampa le sezioni che l'utente aveva chiuso resterebbero aperte (verificato live).
        var expanded = false;

        function stampTime() {
            // L'intestazione PrintMeta porta l'ora di render lato server: qui la sostituiamo con quella reale di
            // stampa (UTC, stesso formato), così una pagina rimasta aperta a lungo non stampa un orario vecchio.
            var now = new Date().toISOString().slice(0, 16).replace('T', ' ') + 'Z';
            document.querySelectorAll('.print-meta [data-print-time]').forEach(function (el) {
                el.textContent = now;
            });
        }

        // Mappe AoR: a schermo il contenitore è alto 340px, su A4 sono ~90 mm di cui gran parte mare. Le
        // riduciamo per la stampa. Non basta il CSS: Leaflet tiene la propria dimensione in memoria, quindi
        // cambiare l'altezza da foglio di stile RITAGLIA la mappa invece di riadattarla. Serve invalidateSize()
        // + il refit sui settori accesi, che vipi-aor.js espone su `_leafletMap` / `_aorRefit`.
        // Una misura sola (260px ≈ 69 mm). Qui ce n'erano due, perché le aree regolamentate portavano una
        // MINIATURA A TESTA (.area-map, decine su una ACC) da rimpicciolire a parte: dal 27 agosto 2026 la
        // sezione ha una mappa sola, come l'AoR, e il caso non esiste più.
        var PRINT_MAP_H = 260;

        // Larghezza della cornice della mappa AoR principale, dedotta dalle PROPORZIONI dell'area inquadrata.
        // Perché serve: `fitBounds` sceglie lo zoom che fa stare i bounds in ENTRAMBE le dimensioni. In una
        // cornice larga e bassa (703 × 200) un AoR alto e stretto come LIBB è limitato dall'altezza, quindi lo
        // zoom scende e il foglio esce con mezzo Mediterraneo attorno a un poligono minuscolo. Dando alla
        // cornice la forma dell'AoR, il poligono la riempie; il margine auto la centra nel foglio.
        function frameWidth(el, m, h) {
            var b = el._aorBounds;
            if (!b || !m.project) return null;
            var z = 6;   // zoom qualsiasi: serve solo il RAPPORTO fra le due proiezioni Mercator
            var nw = m.project(b.getNorthWest(), z), se = m.project(b.getSouthEast(), z);
            var dy = Math.abs(se.y - nw.y);
            if (dy < 1) return null;
            var w = Math.round(h * (Math.abs(se.x - nw.x) / dy)) + 30;   // +30 = margine attorno al poligono
            var max = el.parentElement ? el.parentElement.clientWidth : w;
            return Math.max(170, Math.min(w, max || w));
        }

        function resizeMaps(toPrint) {
            document.querySelectorAll('.aor-leaflet').forEach(function (el) {
                var m = el._leafletMap;
                if (!m) return;   // fallback SVG (nessun Leaflet): scala già da sé
                if (toPrint) {
                    // Altezza calcolata, non il rettangolo: con lo zoom di pagina attivo il rect è scalato, e
                    // 'beforeprint' scatta prima che il media passi a print (quindi prima del reset dello zoom).
                    // Misure da ripristinare sull'elemento, non in un array indicizzato che si disallineerebbe
                    // se Blazor rirenderizzasse la pagina fra apertura e ripristino.
                    el._printPrevH = el.style.height;
                    el.style.height = PRINT_MAP_H + 'px';
                    var w = frameWidth(el, m, PRINT_MAP_H);
                    if (w) {
                        el._printPrevW = [el.style.width, el.style.margin];
                        el.style.width = w + 'px';
                        el.style.margin = '0 auto';
                    }
                } else {
                    if (el._printPrevH === undefined) return;
                    el.style.height = el._printPrevH;
                    el._printPrevH = undefined;
                    if (el._printPrevW) {
                        el.style.width = el._printPrevW[0];
                        el.style.margin = el._printPrevW[1];
                        el._printPrevW = undefined;
                    }
                }
                m.invalidateSize(false);
                if (el._aorRefit) el._aorRefit();
            });
        }

        function expand() {
            if (expanded) return;
            expanded = true;
            stampTime();
            closed = [];
            suppressPersist = true;
            document.querySelectorAll('details:not([open])').forEach(function (d) {
                // Il `?` di aiuto e il tour non vanno in stampa: aprirli sposterebbe il layout per nulla.
                if (d.classList.contains('help-hint')) return;
                closed.push(d);
                d.open = true;
            });
            suppressPersist = false;
            // Le immagini editoriali nascono `loading=lazy`: quelle sotto la piega non sono ancora state scaricate
            // e in stampa uscirebbero come riquadri vuoti (visto misurando: 2x2 px). Si passa a eager prima che il
            // browser fotografi la pagina. Idempotente: al secondo giro non c'è più nessun lazy da convertire.
            document.querySelectorAll('.doc-img img[loading="lazy"]').forEach(function (img) {
                img.loading = 'eager';
                if (!img.complete && img.decode) { img.decode().catch(function () { }); }
            });
            // Dopo l'apertura: una mappa dentro un <details> chiuso ha dimensione zero e invalidateSize() non
            // avrebbe niente da misurare.
            resizeMaps(true);
        }

        function restore() {
            if (!expanded) return;
            expanded = false;
            resizeMaps(false);
            suppressPersist = true;
            closed.forEach(function (d) { d.open = false; });
            closed = [];
            suppressPersist = false;
        }

        window.addEventListener('beforeprint', expand);
        window.addEventListener('afterprint', restore);
        // Safari non emette beforeprint/afterprint: il cambio di media 'print' è l'equivalente.
        var mq = window.matchMedia && window.matchMedia('print');
        if (mq && mq.addEventListener) {
            mq.addEventListener('change', function (e) { if (e.matches) { expand(); } else { restore(); } });
        }
    }

    // Espandi/comprimi tutti i <details> di uno scope. Bottone dentro un <details> → agisce sui discendenti di
    // quel nodo (il nodo resta aperto); bottone di sezione (fuori dai details) → l'intero blocco `.coord-wrap`.
    // onclick inline: funziona anche su pagine InteractiveServer, senza dipendere dal wiring a enhancedload.
    window.vipiDetails = function (btn, open) {
        var scope = btn.closest('details') || btn.closest('.coord-wrap');
        if (!scope) return;
        // Mantieni il bottone (quindi la sezione) alla stessa posizione a schermo: comprimendo, il contenuto
        // sopra si accorcia e la pagina scorrerebbe; compensa con uno scrollBy della differenza.
        var before = btn.getBoundingClientRect().top;
        scope.querySelectorAll('details').forEach(function (d) { d.open = open; });
        var after = btn.getBoundingClientRect().top;
        window.scrollBy(0, after - before);
    };

    // Porta in vista un elemento per id (usato dall'editor struttura: scroll al primo match di ricerca).
    // ---- Quota di una fascia appiccicata, MISURATA ----
    // Chi sta sotto una testata appiccicata (es. il `thead` di una tabella) deve saperne l'altezza per non
    // finirle sotto. In CSS non è esprimibile: quell'altezza cambia da sola — un messaggio che compare, la
    // riga che va a capo su schermi stretti. Qui si misura e si scrive in una variabile CSS.
    // La variabile si mette sull'AMBITO (di norma il `.wrap` della pagina), non su <html>: cambiando pagina
    // l'elemento sparisce e con lui il valore, invece di restare buono per una pagina che non c'entra.
    var stickyOffsets = [];

    function measureStickyOffset(t) {
        var scope = t.scope ? document.querySelector(t.scope) : document.documentElement;
        if (!scope) return;
        var el = document.querySelector(t.sel);
        if (!el) { scope.style.removeProperty('--' + t.varName); return; }
        // Il nodo può essere stato ricreato (navigazione fra pagine): l'osservatore va riagganciato.
        if (t.el !== el) {
            if (t.ro) { t.ro.disconnect(); }
            t.el = el;
            if (window.ResizeObserver) {
                t.ro = new ResizeObserver(function () { measureStickyOffset(t); });
                t.ro.observe(el);
            }
        }
        // Per difetto, non per eccesso: un pixel di sovrapposizione non si vede (la fascia sta sopra), un pixel
        // di buco lascia passare le righe — ed è esattamente ciò che si stava correggendo.
        var h = Math.floor(el.getBoundingClientRect().height / rootZoom());
        scope.style.setProperty('--' + t.varName, h + 'px');
    }

    window.vipiStickyOffset = function (selector, varName, scopeSelector) {
        var t = stickyOffsets.filter(function (x) { return x.sel === selector && x.varName === varName; })[0];
        if (!t) { t = { sel: selector, varName: varName, scope: scopeSelector || null, el: null, ro: null }; stickyOffsets.push(t); }
        measureStickyOffset(t);
    };

    window.addEventListener('resize', function () { stickyOffsets.forEach(measureStickyOffset); });

    // ---- I «?» si aprono dove c'e' posto ----
    // Il popover di HelpHint nasce agganciato a sinistra del suo «?». Va bene finche' il «?» sta a sinistra:
    // quello della barra del lock sta all'ESTREMA DESTRA della testata, e il popover finiva 210px fuori
    // schermo — misurato, uguale su tutte e tre le pagine che montano EditLockBar.
    // Non e' esprimibile in CSS: dipende da dove si trova il «?» in quel momento, e la barra si sposta con la
    // larghezza della finestra. Si misura all'apertura e si ribalta, come farebbe un menu.
    // ⚠️ Classi PROPRIE (`help-flip`, `help-up`): la classe `left` puo' averla messa chi ha scritto la pagina,
    // e toglierla qui gli cancellerebbe una decisione presa a mano.
    function placeHelpPop(d) {
        var pop = d.querySelector('.help-pop');
        if (!pop) { return; }
        d.classList.remove('help-flip');
        d.classList.remove('help-up');
        pop.style.removeProperty('margin-left');
        if (!d.open) { return; }

        var vw = document.documentElement.clientWidth;
        var vh = document.documentElement.clientHeight;
        var r = pop.getBoundingClientRect();

        // Fuori a destra → si apre verso sinistra. `getBoundingClientRect` e `clientWidth` parlano la stessa
        // lingua (pixel di finestra) anche sotto zoom, quindi il confronto regge; ciò che si SCRIVE invece va
        // in unita' di layout — vedi rootZoom.
        if (r.right > vw - 8) {
            d.classList.add('help-flip');
            r = pop.getBoundingClientRect();
        }
        // Se anche ribaltato esce a sinistra (popover piu' largo dello spazio), lo si riporta dentro.
        if (r.left < 8) {
            pop.style.marginLeft = Math.round((8 - r.left) / rootZoom()) + 'px';
            r = pop.getBoundingClientRect();
        }
        // Fuori sotto → si apre verso l'alto, ma solo se sopra c'e' piu' spazio: sotto una testata appiccicata
        // ribaltare in alto vorrebbe dire finire sotto la testata, che e' peggio del bordo dello schermo.
        // ⚠️ Solo se il «?» e' DAVVERO a schermo: aperto da codice mentre sta mille pixel piu' in giu', "sotto"
        // e "sopra" non vogliono dire niente e si finirebbe per ribaltare al contrario quello che l'utente
        // vedra' quando ci arrivera' scorrendo.
        var dr = d.getBoundingClientRect();
        var aVista = dr.bottom > 0 && dr.top < vh;
        if (r.bottom > vh - 8 && aVista && dr.top > r.height + 14) { d.classList.add('help-up'); }
    }

    // `toggle` non fa bolla: si ascolta in fase di CATTURA, così un solo gestore vale per tutti i «?» della
    // pagina, compresi quelli che Blazor disegnera' fra un minuto.
    document.addEventListener('toggle', function (e) {
        var d = e.target;
        if (d && d.classList && d.classList.contains('help-hint')) { placeHelpPop(d); }
    }, true);

    // La finestra cambia larghezza mentre un «?» e' aperto: il posto giusto puo' essere cambiato.
    window.addEventListener('resize', function () {
        var aperti = document.querySelectorAll('details.help-hint[open]');
        for (var i = 0; i < aperti.length; i++) { placeHelpPop(aperti[i]); }
    });

    window.vipiScrollToId = function (id) {
        var el = document.getElementById(id);
        if (!el) return;
        el.scrollIntoView({ behavior: vipiScorrimento(), block: 'center' });
    };

    // Apre un <details> e lo porta in vista: la chip «! NOTAM» della vista live, che sta in testata mentre la sua
    // sezione sta in fondo alla pagina. Apre soltanto — chiudere è il gesto di chi legge, sull'intestazione.
    // `block: 'start'` e non 'center': una sezione appena aperta è alta, e centrarla ne manderebbe l'intestazione
    // fuori dallo schermo.
    //
    // ⚠️ Il margine sopra si MISURA, non si scrive nel foglio di stile: in alto la pagina è coperta dalla barra del
    // sito e dalla testata appiccicata della vista, che va a capo e cambia altezza con la larghezza. Con un numero
    // fisso (90px, poi 130) l'intestazione della sezione finiva sotto la testata — visto a schermo: la testata
    // arrivava a 152px. Si sommano `top` e altezza di ciò che resta appiccicato: tutt'e due in unità di layout,
    // come `scroll-margin`, quindi il conto regge anche con lo zoom di pagina (vedi `rootZoom` più sotto).
    window.vipiApriDettaglio = function (id) {
        var el = document.getElementById(id);
        if (!el) return;
        el.open = true;
        var coperto = 0;
        var fasce = document.querySelectorAll('.topbar, .reduced-top');
        for (var i = 0; i < fasce.length; i++) {
            var stile = getComputedStyle(fasce[i]);
            if (stile.position !== 'sticky' && stile.position !== 'fixed') continue;
            coperto = Math.max(coperto, (parseFloat(stile.top) || 0) + fasce[i].offsetHeight);
        }
        el.style.scrollMarginTop = Math.ceil(coperto + 12) + 'px';
        el.scrollIntoView({ behavior: vipiScorrimento(), block: 'start' });
    };

    // Porta in vista un pannello di editing quando il suo PIEDE non lo è. Il bersaglio è il piede e non il
    // riquadro: un pannello che comincia a schermo ma finisce sotto la piega ha il Salva fuori campo, ed è
    // esattamente il caso misurato (pannello a 757 px, alto 906, viewport 1000 → Salva a 1609).
    // Serve a schermo stretto, dove la griglia lista+pannello collassa a una colonna e il pannello sta dopo
    // tutta la lista, e serve anche a schermo largo con la pagina in cima. Se il piede è già visibile non
    // muove niente: uno scorrimento non richiesto su una pagina ferma è peggio del problema che risolve.
    // Il pannello è STICKY: scorrere la pagina sposta anche lui, quindi una correzione sola non basta e
    // scrollIntoView manca il bersaglio (misurato: lasciava il piede fuori di 15 px). Due o tre passate
    // convergono, e se il piede è già a posto la prima esce subito senza muovere niente.
    // Adatta un riquadro allo spazio che resta sotto di lui: altezza = fondo dello schermo meno dove comincia.
    //
    // Serve alle pagine a colonne indipendenti (editor trasferimenti), dove ogni colonna deve scorrere per conto
    // proprio DENTRO lo schermo e la pagina non deve scorrere affatto. In CSS puro non si esprime: un
    // calc(100vh - N) richiede di sapere N, e N è tutto ciò che sta sopra — barra dell'applicazione, briciole,
    // testata, barra ACC, barra dei filtri, e l'avviso del lock che compare e sparisce. Misurato a schermo il
    // valore vero era 398 px dove la stima diceva 250: la pagina scorreva di 148.
    //
    // Si rimisura a ogni chiamata (l'editor la chiama a ogni render) e al ridimensionamento della finestra.
    // Sotto la soglia in cui la griglia collassa l'altezza fissa va TOLTA: lì il riquadro sta dentro una pagina
    // che scorre, e bloccarlo creerebbe due barre di scorrimento annidate.
    // ---- Zoom di pagina: due unità di misura diverse ----
    // `vipi-zoom.js` applica `zoom` su <html>. Da lì in poi convivono DUE spazi: `getBoundingClientRect` (e
    // `window.innerHeight`) parlano in pixel di finestra, mentre tutto ciò che si SCRIVE in CSS — `top:`,
    // `height:` — è in unità di layout, cioè pixel di finestra diviso lo zoom. Misurare in uno e scrivere
    // nell'altro è il difetto che faceva comparire una striscia di righe sopra l'intestazione appiccicata
    // (a zoom 1.2 erano 17px; a 0.8 l'intestazione finiva sotto la fascia).
    function rootZoom() {
        var v = getComputedStyle(document.documentElement).zoom;
        var z = parseFloat(v);
        if (typeof v === 'string' && v.indexOf('%') >= 0) { z = z / 100; }
        return !z || isNaN(z) || z <= 0 ? 1 : z;
    }

    var fitMin = 320;          // sotto questa altezza il riquadro è inutilizzabile: meglio far scorrere la pagina
    var fitTargets = [];

    // ⚠️ La misura vale fin dove arriva il RIQUADRO: quello che gli sta sotto non lo vede. Su /services/vsop/admin/audit
    // erano i 18px di padding del `.wrap` e si sono chiusi nel foglio di stile; dove sotto c'è invece
    // CONTENUTO — le due colonne chiuse in fondo a «I miei incarichi» — il foglio non basta, perché
    // quell'altezza dipende da quante colonne chiuse ci sono. `reserveSel` è la risposta: gli elementi che
    // indica si tolgono dallo spazio disponibile. Facoltativo: chi non lo passa si comporta esattamente come
    // prima.
    function riserva(reserveSel) {
        if (!reserveSel) return 0;
        var tot = 0;
        var nodi = document.querySelectorAll(reserveSel);
        for (var i = 0; i < nodi.length; i++) {
            var r = nodi[i].getBoundingClientRect();
            if (r.height <= 0) continue;
            var st = getComputedStyle(nodi[i]);
            tot += r.height + (parseFloat(st.marginTop) || 0) * rootZoom() + (parseFloat(st.marginBottom) || 0) * rootZoom();
        }
        return tot;
    }

    function fitOne(sel, collapseBelow, cap, reserveSel, cssVar) {
        var el = document.querySelector(sel);
        if (!el) return;
        if (cssVar) {
            if (window.innerWidth <= collapseBelow) { el.style.removeProperty(cssVar); return; }
            var topV = el.getBoundingClientRect().top + window.pageYOffset - document.documentElement.scrollTop;
            // ⚠️ Lo spazio si divide per le RIGHE della griglia, e le righe si contano — non si sanno.
            // `repeat(auto-fit, minmax(...))` manda i figli a capo quando la finestra si stringe: dando a
            // ognuno l'altezza piena, due righe di colonne ne occuperebbero il doppio e la promessa «sta in
            // una schermata» salterebbe proprio dove serve di piu'. Le righe si riconoscono dall'offsetTop.
            var cime = [], k;
            for (k = 0; k < el.children.length; k++) {
                var t = Math.round(el.children[k].offsetTop);
                if (cime.indexOf(t) < 0) cime.push(t);
            }
            var righe = Math.max(1, cime.length);
            var gapV = parseFloat(getComputedStyle(el).rowGap) || 0;
            var liberoV = (window.innerHeight - topV - riserva(reserveSel)) / rootZoom() - 18;
            // floor e non round: arrotondando per eccesso il riquadro sfora di 1px, e 1px di scorrimento
            // e' comunque una barra di scorrimento.
            var hV = Math.floor((liberoV - (righe - 1) * gapV) / righe);
            // fitMin vale per RIGA: sotto quella soglia il riquadro e' inutilizzabile e si lascia scorrere
            // la pagina, che e' il comportamento giusto su schermo basso o con molte righe di colonne.
            if (hV >= fitMin) el.style.setProperty(cssVar, hV + 'px'); else el.style.removeProperty(cssVar);
            return;
        }
        var prop = cap ? 'maxHeight' : 'height';
        var altra = cap ? 'height' : 'maxHeight';
        el.style[altra] = '';
        if (window.innerWidth <= collapseBelow) { el.style[prop] = ''; return; }
        var top = el.getBoundingClientRect().top + window.pageYOffset - document.documentElement.scrollTop;
        // Lo spazio che avanza si misura in pixel di finestra e si SCRIVE in unità di layout: sotto zoom i due
        // numeri non coincidono (vedi rootZoom). I 18px di respiro restano unità di layout, come li ha pensati
        // il foglio di stile.
        var h = Math.round((window.innerHeight - top - riserva(reserveSel)) / rootZoom() - 18);
        el.style[prop] = h >= fitMin ? h + 'px' : '';
    }

    window.vipiFitViewport = function (selector, collapseBelow, reserveSel) {
        var below = collapseBelow || 0;
        if (!fitTargets.some(function (t) { return t.sel === selector; })) fitTargets.push({ sel: selector, below: below, res: reserveSel });
        fitOne(selector, below, false, reserveSel);
    };

    // Come vipiFitViewport, ma scrive `max-height` invece di `height`: il riquadro sta alto quanto il suo
    // contenuto e si accorcia SOLO quando non ci starebbe.
    //
    // ⚠️ Quale delle due serve dipende da cosa c'è dentro, e la differenza si vede a occhio. `height` è giusto
    // dove il contenuto è più alto dello schermo per mestiere (il registro di audit, l'elenco aeroporti): lì
    // stirare il riquadro E far scorrere l'interno è tutto guadagno. È sbagliato dove il contenuto è corto e
    // FISSO: su /services/vsop/admin/sources le sei righe lasciavano mezzo riquadro di bianco perché il riquadro era
    // stato stirato a tutto lo schermo. «La pagina non scorre» non è l'obiettivo: l'obiettivo è che ciò che si
    // guarda stia a schermo, e con `max-height` lo si ottiene senza inventare vuoto.
    window.vipiCapViewport = function (selector, collapseBelow, reserveSel) {
        var below = collapseBelow || 0;
        if (!fitTargets.some(function (t) { return t.sel === selector; })) fitTargets.push({ sel: selector, below: below, cap: true, res: reserveSel });
        fitOne(selector, below, true, reserveSel);
    };

    // Come vipiCapViewport, ma scrive lo spazio disponibile in una CUSTOM PROPERTY (`--vipi-inner-h`) invece
    // che sull'elemento.
    //
    // ⚠️ Serve perché le altre due non sanno fare questo caso: un contenitore a GRIGLIA con `max-height` non
    // rimpicciolisce i suoi figli — le colonne restano alte quanto il loro contenuto e il riquadro ritaglia
    // invece di far scorrere. La misura va presa sul contenitore (che sa dov'è la sua cima) e APPLICATA ai
    // figli, e in CSS l'unico modo di passarla è una variabile. La usano le colonne dei coordinamenti live:
    // `#xl-cols` riceve la variabile, `.xl-krows` ci mette il proprio `max-height`.
    window.vipiCapInner = function (selector, collapseBelow, reserveSel) {
        var below = collapseBelow || 0;
        var v = '--vipi-inner-h';
        if (!fitTargets.some(function (t) { return t.sel === selector && t.cssVar === v; }))
            fitTargets.push({ sel: selector, below: below, res: reserveSel, cssVar: v });
        fitOne(selector, below, false, reserveSel, v);
    };

    function fitAll() { fitTargets.forEach(function (t) { fitOne(t.sel, t.below, t.cap, t.res, t.cssVar); }); }

    window.addEventListener('resize', fitAll);
    // ⚠️ Aprire o chiudere un <details> sposta ciò che sta SOTTO senza passare da un resize: chi si misura
    // dallo spazio che resta va rifatto. `toggle` non fa bolla, quindi si ascolta in cattura.
    document.addEventListener('toggle', function () { requestAnimationFrame(fitAll); }, true);

    // ---- La topbar sceglie il suo scaglione MISURANDOSI ----
    //
    // Fino al 22 agosto 2026 lo sceglievano tre media query (1500/1300/900). Non ha funzionato, e la ragione
    // e' di metodo: ⚠️ una media query misura la FINESTRA, mentre il problema e' la larghezza della BARRA. Le
    // due cose non sono la stessa, perche' quanto la barra pretende dipende da sei cose che una `@media` non
    // vede — login si'/no, lunghezza della stringa staff (chi ha quattro incarichi pesa il doppio di chi ne
    // ha due), numero di ACC, lingua, ZOOM di pagina (che arriva a 1.8) e stato della ricerca. Tarate su una
    // configurazione sola, le soglie erano giuste soltanto li': la barra si rompeva gia' a 1940, cioe' 440px
    // sopra la prima soglia. Carta: docs/feature/2026-08-22-topbar-misurata.md.
    //
    // Le regole di ogni scaglione sono le stesse di prima e stanno dov'erano, in vipi-theme.css: qui si
    // decide solo QUANDO valgono. Le classi sono cumulative (tb-3 implica tb-1 e tb-2).
    // tb-1 spazi + badge staff a icona · tb-2 sottotitolo e nomi dei comandi via · tb-3 la ricerca si chiude
    // · tb-4 forma telefono. Oltre tb-4 non c'e' piu' niente da togliere: la barra e' gia' logo + ricerca + «☰».
    // ⚠️ Sono QUATTRO e non tre perche' il gradino contava: tenendo «la ricerca si chiude» insieme alle
    // etichette, un solo scaglione buttava via 500px e a 1440 la barra passava da sfondare a essere mezza
    // vuota. Se un gradino e' piu' alto di quanto serva, non e' una scaletta.
    var TB_MAX = 4;
    // Isteresi, e serve solo nel verso che MOSTRA di piu': salire di scaglione si fa appena serve, scendere
    // solo con margine. Senza, la barra sbatte fra due assetti sul pixel di confine mentre si trascina il bordo.
    var TB_SLACK = 40;
    var tbLevel = 0;
    var tbSettledAt = 0;
    var tbQueued = false;
    var tbObserved = null;

    function tbApply(bar, lvl) {
        for (var i = 1; i <= TB_MAX; i++) bar.classList.toggle('tb-' + i, i <= lvl);
    }

    // Quanto MANCA perche' la barra stia, a questo scaglione. Due addendi, e il secondo non e' un di piu':
    // ⚠️ `scrollWidth == clientWidth` da solo MENTE. La ricerca ha `flex-shrink:1`, quindi cede fino al suo
    // minimo PRIMA che la barra sfori: a quel punto la barra «sta» e il segnaposto dice «Cerca Co…». Il
    // difetto si e' solo spostato, ed e' lo stesso inganno che in fase di taratura aveva fatto leggere 306px
    // liberi a 1280 — misurati con la ricerca chiusa.
    function tbDeficit(bar, lvl) {
        // ⚠️ `scrollWidth`/`clientWidth` parlano in unita' di LAYOUT: lo zoom di pagina non li tocca, al
        // contrario di `getBoundingClientRect` (vedi rootZoom). Qui e' proprio quel che serve, e non c'e'
        // niente da convertire.
        var d = bar.scrollWidth - bar.clientWidth;
        if (lvl >= 3) return d;      // da tb-3 la ricerca e' un'icona: non ha un minimo da difendere
        var search = bar.querySelector('.top-search');
        if (!search) return d;
        var min = parseFloat(getComputedStyle(bar).getPropertyValue('--tb-search-min'));
        if (!min || isNaN(min)) return d;
        return d + Math.max(0, min - search.clientWidth);
    }

    function tbFit() {
        var bar = document.querySelector('.topbar');
        if (!bar) return;
        // ⚠️ Mai rimisurare mentre la ricerca ha il fuoco: da tb-2 il campo aperto e' `position:fixed`, esce
        // dal flusso, e la barra sembra piu' stretta di quanto sara' quando si richiude. Rifare i conti li'
        // vorrebbe dire far saltare il campo sotto le dita di chi sta scrivendo.
        var a = document.activeElement;
        if (a && a.closest && a.closest('.topbar .top-search')) return;

        // ⚠️ Si riparte SEMPRE dal livello 0 e si sale. Misurare lo scaglione corrente e indovinare il
        // prossimo e' lo stesso errore di prima con un altro vestito: l'unico stato di cui si puo' dire
        // qualcosa di vero e' quello applicato. Costa tre riflow, una volta per ridimensionamento.
        var lvl = 0;
        tbApply(bar, 0);
        // ⚠️ Lo spazio disponibile e' `bar.clientWidth`, NON `documentElement.clientWidth`, e sbagliarlo e'
        // costato un difetto che la griglia ha preso: sotto zoom i due numeri divergono — a 1920 con zoom 1.4
        // la barra ha 1371 unita' di layout mentre `documentElement` continua a dire 1920 — e l'isteresi,
        // confrontando l'uno con l'altro, diventava un CRICCHETTO: saliva di scaglione allo zoom e non
        // scendeva piu', tanto che a 1440 la barra era gia' in forma telefono. La misura del fit e quella
        // dell'isteresi devono stare nella stessa unita', che e' quella della barra.
        var w = bar.clientWidth;
        for (; lvl < TB_MAX; lvl++) {
            if (lvl > 0) tbApply(bar, lvl);
            if (tbDeficit(bar, lvl) <= 0) break;
        }
        if (lvl >= TB_MAX) { lvl = TB_MAX; tbApply(bar, lvl); }

        // ⚠️ L'isteresi frena SOLO la barra che si allarga di poco, e il «di poco» va misurato dall'ultimo
        // assestamento. Frenare sempre e' un difetto che la verifica ha preso: allungando la stringa staff a
        // larghezza ferma la barra saliva a tb-1 e, rimessa la stringa corta, NON tornava a tb-0 — perche' la
        // larghezza non era cambiata e il margine non poteva maturare. Un calo dovuto al CONTENUTO non ha
        // niente da frenare: non c'e' nessun bordo che si sta trascinando.
        if (lvl < tbLevel && w > tbSettledAt && w - tbSettledAt < TB_SLACK) {
            lvl = tbLevel;               // troppo poco margine per rimostrare: si resta dov'eravamo
            tbApply(bar, lvl);
        } else {
            tbSettledAt = w;
        }
        tbLevel = lvl;
    }

    function tbSchedule() {
        if (tbQueued) return;
        tbQueued = true;
        requestAnimationFrame(function () { tbQueued = false; tbFit(); });
    }

    // Il badge live e' un'isola interattiva: quando ti colleghi in frequenza il suo testo cambia, la barra si
    // allarga e ⚠️ NESSUN `resize` viene emesso. Da qui l'osservatore.
    // ⚠️ Solo `childList`/`characterData`: gli ATTRIBUTI restano fuori dall'osservazione, o le classi che
    // scriviamo noi rientrerebbero da sole e il giro non finirebbe piu'.
    function tbWatch() {
        var bar = document.querySelector('.topbar');
        if (!bar || bar === tbObserved) return;
        tbObserved = bar;
        new MutationObserver(tbSchedule).observe(bar, { childList: true, characterData: true, subtree: true });
        bar.addEventListener('focusout', tbSchedule);
    }

    window.vipiFitTopbar = function () { tbWatch(); tbFit(); };

    // ---- E anche i RIQUADRI scelgono il loro scaglione misurandosi ----
    //
    // Stessa malattia della topbar, stessa cura, un anno di distanza: ⚠️ una `@media` misura la FINESTRA,
    // mentre lo zoom di questa applicazione è `zoom` sull'`<html>` — la finestra non cambia e la soglia non
    // scatta mai. Misurato il 27 agosto 2026 su /services/vsop/admin/tasks a 1600px: a zoom 1.8 il riquadro
    // ha 889 unità di layout (sotto la soglia di 900) e `matchMedia('(max-width:900px)')` risponde ancora
    // NO. Le due colonne restavano affiancate a 526 e 277px invece di impilarsi.
    //
    // ⚠️ Perché non `@container`, che è la cura usata per il viewer (`.wrap:has(> .doc-layout)`):
    // `container-type` porta con sé `contain:layout`, che rende il riquadro contenitore anche per i
    // discendenti `position:fixed`. Sulle pagine admin il `DeleteDialog` è un `.del-card` fisso, centrato
    // sullo SCHERMO, e vive dentro la riga di una tabella: contenendo il `.wrap` finirebbe centrato su un
    // riquadro alto migliaia di pixel, cioè fuori dallo schermo. Le pagine di lettura quel dialogo non ce
    // l'hanno, ed è per questo che là il contenimento si può.
    //
    // Le classi sono cumulative (pw-760 implica pw-900 e pw-1080) e le regole di ogni scaglione stanno dove
    // stavano, in vipi-theme.css: qui si decide solo QUANDO valgono.
    // ⚠️ Le soglie sono quelle che c'erano: non si è colta l'occasione per «razionalizzarle» (1200 e 1180
    // sono vicine ma governano due pagine diverse, e ognuna era stata misurata dov'è).
    // 600 (1 ottobre 2026): separa il TELEFONO dal tablet in verticale nella vista live — a 768 il riquadro è 753, e
    // con 760 soltanto il tablet prendeva la forma da telefono pur avendo il doppio dello spazio.
    var pwSoglie = [1200, 1180, 1080, 900, 760, 600];
    function pwFit(el) {
        // ⚠️ `clientWidth` del RIQUADRO, non di `documentElement`: in Edge 151 quello della radice non è in
        // unità di layout sotto `zoom` e risponde con i px di finestra — una misura presa da lì dice che
        // non succede niente.
        var w = el.clientWidth;
        if (!w) return;                              // riquadro non ancora disegnato: non si decide al buio
        for (var i = 0; i < pwSoglie.length; i++) el.classList.toggle('pw-' + pwSoglie[i], w <= pwSoglie[i]);
    }
    function pwWire() {
        document.querySelectorAll('.wrap').forEach(function (el) {
            pwFit(el);
            // ⚠️ L'attributo resta — serve al selettore di `pwSchedule` — ma NON è più la guardia (T-070): la
            // navigazione enhanced lo cancella tenendo il nodo, e ogni navigazione attaccava un altro
            // ResizeObserver allo stesso riquadro. La guardia è l'osservatore stesso, in una proprietà.
            el.setAttribute('data-pw', '1');
            if (el._pwRo) return;
            // L'osservatore prende TUTTO quel che un `resize` non emette: lo zoom, una colonna che compare,
            // un pannello che si apre di fianco.
            if (window.ResizeObserver) { el._pwRo = new ResizeObserver(function () { pwFit(el); }); el._pwRo.observe(el); }
            else el._pwRo = true;
        });
    }
    // ⚠️ Non basta agganciarsi una volta all'avvio, e costa un giro di misure scoprirlo: su una pagina
    // `InteractiveServer` il riquadro che si vede NON è quello che c'era al `DOMContentLoaded` — Blazor lo
    // rifà quando il circuito parte, e il nuovo nasce senza osservatore. A finestra stretta (860px) le
    // colonne restavano affiancate mentre a zoom 1.8 si impilavano: stesso codice, due esiti, perché nel
    // secondo caso a rimisurare era l'osservatore del riquadro VECCHIO, ancora vivo.
    var pwPending = false;
    function pwSchedule() {
        // ⚠️ Il segno di «già agganciato» è un ATTRIBUTO e non una proprietà, perché serve qui: questa
        // domanda gira a ogni render e dev'essere un selettore, non una lettura di `clientWidth` — che
        // costerebbe un ricalcolo di layout ogni volta che una tabella si aggiorna.
        if (pwPending || !document.querySelector('.wrap:not([data-pw])')) return;
        pwPending = true;
        requestAnimationFrame(function () { pwPending = false; pwWire(); });
    }
    function pwWatch() {
        var host = document.querySelector('main') || document.querySelector('.vipi-root') || document.body;
        if (!host || host.__vipiPwHost) return;
        host.__vipiPwHost = true;
        new MutationObserver(pwSchedule).observe(host, { childList: true, subtree: true });
    }
    window.vipiFitPanes = function () { pwWatch(); pwWire(); };
    window.addEventListener('resize', pwWire);

    window.addEventListener('resize', tbSchedule);   // e lo zoom ne emette uno apposta (vipi-zoom.js)
    // I font web cambiano le misure: al primo giro `scrollWidth` e' quello del ripiego, non quello vero.
    if (document.fonts && document.fonts.ready) document.fonts.ready.then(tbSchedule);

    var searchKeyWired = false;
    function wireSearchKey() {
        // "/" mette a fuoco la barra di ricerca in header (se non stai già digitando).
        if (searchKeyWired) return;
        searchKeyWired = true;
        document.addEventListener('keydown', function (e) {
            if (e.key !== '/' || e.ctrlKey || e.metaKey || e.altKey) return;
            var t = e.target;
            if (t && (t.tagName === 'INPUT' || t.tagName === 'TEXTAREA' || t.isContentEditable)) return;
            var input = document.querySelector('.top-search input');
            // A barra stretta il modulo non si rende e la ricerca è il collegamento alla sua pagina: si va lì.
            if (!input || !input.offsetParent) {
                var go = document.querySelector('.top-search-go');
                if (go && go.offsetParent) { e.preventDefault(); location.href = go.href; }
                return;
            }
            e.preventDefault();
            input.focus();
            input.select();
        });
    }

    // Modalità compatta: classe su <html> (non su .vipi-root, che Blazor ricostruisce). Dal 1 ottobre 2026 non è più
    // una scelta: la vista live è SEMPRE compatta e le altre pagine mai (committente: «si legge bene, chi ha bisogno
    // zooma tutto»). Prima era un tasto ricordato in localStorage, e acceso dalla vista live restava addosso a TUTTO il
    // sito, dove nessun tasto lo spegneva. La chiave vecchia si cancella, così non resta in giro.
    function applyDense() {
        try { localStorage.removeItem('vipiDense'); } catch (e) { }
        document.documentElement.classList.toggle('vipi-dense', !!document.querySelector('.wrap.live'));
    }

    // Orologio UTC: i controllori ragionano in Z. Aggiornato dal browser, non dal server (nessun tick sul circuito).
    var clockTimer = null;
    function wireUtcClock() {
        function tick() {
            var now = new Date();
            var t = ('0' + now.getUTCHours()).slice(-2) + ':' + ('0' + now.getUTCMinutes()).slice(-2) + ':'
                  + ('0' + now.getUTCSeconds()).slice(-2) + 'Z';
            document.querySelectorAll('[data-utc-clock]').forEach(function (el) { el.textContent = t; });
        }
        tick();
        if (clockTimer) return;
        clockTimer = setInterval(tick, 1000);
    }

    // Riaggancia SOLO la persistenza del collasso. Serve alle pagine InteractiveServer (vista live) che
    // ricostruiscono i <details> a ogni tick: senza questo, dopo il primo aggiornamento il collasso non
    // verrebbe più ricordato. Idempotente (wireCollapse salta quelli già agganciati); non si chiama
    // vipiWireUi perché wireHashLanding riscorrerebbe la pagina a ogni render.
    window.vipiWireCollapse = function () { wireCollapse(false); };

    var tabWired = false;
    function wireTabInCasella() {
        // Il TAB dentro una casella marcata `data-tab-testo` scrive una TABULAZIONE invece di cambiare campo.
        //
        // ⚠️ Serve dove la tabulazione E' il dato: nell'import delle tabelle si incolla — o si scrive a mano —
        // una riga «colonna<TAB>colonna», e il tasto che la produce, in un modulo, porta al campo dopo. Chi
        // scriveva a mano non aveva nessun modo di mettere quel carattere.
        //
        // ⚠️ Ma il TAB e' ANCHE il modo di girare una pagina con la sola tastiera, e una casella che se lo
        // tiene tutto e' una trappola: ci si entra e non si esce piu'. Quindi due vie d'uscita, tutt'e due
        // standard: SHIFT+TAB torna indietro sempre, ed ESC arma l'uscita — il TAB successivo esce. Lo dice
        // anche la riga d'aiuto sotto la casella: una scorciatoia che non si vede non esiste.
        if (tabWired) return;
        tabWired = true;
        document.addEventListener('keydown', function (e) {
            var t = e.target;
            if (!t || t.tagName !== 'TEXTAREA' || !t.hasAttribute('data-tab-testo')) return;

            if (e.key === 'Escape') { t.dataset.tabEsce = '1'; return; }
            if (e.key !== 'Tab' || e.ctrlKey || e.altKey || e.metaKey || e.shiftKey) return;

            // Uscita armata da ESC: questo TAB cambia campo, e l'arma si scarica.
            if (t.dataset.tabEsce === '1') { delete t.dataset.tabEsce; return; }

            e.preventDefault();
            // `insertText` e' una modifica come quelle di chi scrive: tiene l'annulla (CTRL+Z) e segna il
            // campo come toccato, cosi' il `change` alla perdita di fuoco parte davvero. `setRangeText` e'
            // il ripiego dove non c'e'.
            var scritto = false;
            try { scritto = document.execCommand('insertText', false, '\t'); } catch (err) { scritto = false; }
            if (!scritto) {
                var i = t.selectionStart, j = t.selectionEnd;
                t.setRangeText('\t', i, j, 'end');
            }
            t.dispatchEvent(new Event('input', { bubbles: true }));
        });
    }

    // ── Il giro dei riquadri allegato ────────────────────────────────────────────────────────────────
    //
    // Chi redige sceglie l'orientamento di PARTENZA (sta nel JSON del blocco e arriva qui come
    // `data-att-rot`); chi legge lo cambia sul momento con i due tasti, come nel visualizzatore PDF del
    // browser. Il giro di chi legge vive SOLO in questa pagina: non si salva, non torna nel documento e non
    // sopravvive al ricaricamento -- e' un'occhiata, non una modifica.
    //
    // ⚠️ Sta in JS e non in Blazor perche' i documenti pubblici sono SSR STATICO: li' un `@onclick` non
    // scatterebbe mai. Cosi' i tasti funzionano identici nel documento pubblico e nell'anteprima dell'editor.
    //
    // ⚠️ E qui non si misura NIENTE: lo scambio larghezza/altezza a un quarto di giro lo fanno le unita' di
    // container query nel foglio di stile (`100cqw`/`100cqh`). Una prima versione misurava il riquadro da
    // qui, e aveva un difetto che non si vede a occhio: un riquadro che NASCE dopo -- un render interattivo
    // dell'editor, una navigazione -- si sarebbe disegnato prima della misura, cioe' storto, fino al primo
    // ridimensionamento della finestra. Tolta la misura, e' tolta la classe intera.
    var rotWired = false;
    function wireAttRotate() {
        if (rotWired) return;
        rotWired = true;

        // Delegato sul documento: i riquadri nascono e muoiono a ogni navigazione «enhanced» e a ogni
        // render dell'editor, e un handler per elemento andrebbe riagganciato ogni volta -- o, peggio,
        // agganciato due volte, e allora un clic girerebbe di mezzo giro.
        document.addEventListener('click', function (e) {
            var b = e.target && e.target.closest && e.target.closest('[data-att-rot-btn]');
            if (!b) return;
            // ⚠️ Il riquadro si trova per NOME (`aria-controls`), non con un `closest`: i tasti stanno
            // FUORI dal riquadro (dentro c'e' la barra di Google, che ha il proprio tasto in alto a
            // destra), quindi un `closest('.att-embed')` torna null e il clic non fa NIENTE. Costato un
            // giro il 6 settembre 2026: il DOM era giusto, i tasti c'erano, e non giravano.
            var box = document.getElementById(b.getAttribute('aria-controls') || '');
            if (!box) return;

            var ora = parseInt(box.getAttribute('data-att-rot'), 10) || 0;
            var passo = parseInt(b.getAttribute('data-att-rot-btn'), 10) || 0;
            // ⚠️ Il modulo di JS tiene il segno del dividendo: -90 % 360 fa -90, non 270. Il +360 raddrizza.
            box.setAttribute('data-att-rot', ((ora + passo) % 360 + 360) % 360);
        });
    }

    window.vipiWireUi = function () {
        wireExpand();
        wireAnchors();
        wireCollapse(true);
        wireBlockMenu();
        wireTocDrop();
        wireRigheArea();
        applyDense();
        wireUtcClock();
        wireSearchKey();
        wireTabInCasella();
        wirePrint();
        wireAttRotate();
        wireHashLanding();   // deep-link "#id" verso sezioni collassate (Guida) → apri + scorri
        wireLightbox();      // clic su un'immagine del documento → finestra a dimensioni originali
        window.vipiFitTopbar();
        window.vipiFitPanes();
    };

    // ---- Immagini a dimensioni originali -----------------------------------------------------------
    //
    // Un'immagine nel documento è larga quanto la colonna, e da quando l'editore può stringerla (5 settembre
    // 2026) può essere larga anche il 30% di quella: una carta di avvicinamento, lì dentro, non si legge. Il
    // clic la riapre com'è davvero.
    //
    // ⚠️ Nessun giro dal server. Le pagine dei documenti sono rese in SSR statico con isole interattive: una
    // finestra che avesse bisogno del circuito Blazor non si aprirebbe affatto sulle pagine pubbliche, che
    // sono proprio quelle dove si legge. E l'immagine è già nella cache del browser — l'URL è lo stesso, non
    // esiste una versione ridotta: la finestra non chiede un byte in più.
    //
    // ⚠️ Una delega sola su `document`, in bolla e non in cattura: i blocchi immagine nascono e muoiono a
    // ogni render di Blazor, e agganciare ogni figura vorrebbe dire riagganciarle tutte a ogni giro.
    var lightboxWired = false;
    function wireLightbox() {
        if (lightboxWired) return;
        lightboxWired = true;
        document.addEventListener('click', function (e) {
            var b = e.target && e.target.closest ? e.target.closest('button.img-zoom') : null;
            if (!b) return;
            var img = b.querySelector('img');
            if (!img || !img.getAttribute('src')) return;
            e.preventDefault();
            apriLightbox(img, b);
        });
    }

    function apriLightbox(img, bottone) {
        // Una sola alla volta: un doppio clic non deve impilare due veli.
        if (document.querySelector('.lb-backdrop')) return;

        // ⚠️ `naturalWidth` e non gli attributi width/height: quelli sono la misura SALVATA al caricamento, e
        // un'immagine che il browser non ha ancora scaricato li ha comunque. Se però il naturale non c'è
        // ancora (lazy sotto la piega, clic da tastiera prima del download) si ripiega sugli attributi, che
        // sono la stessa misura scritta nel documento.
        var w = img.naturalWidth || parseInt(img.getAttribute('width') || '0', 10) || 0;
        var h = img.naturalHeight || parseInt(img.getAttribute('height') || '0', 10) || 0;

        var testi = {
            chiudi: bottone.getAttribute('data-lb-close') || 'X',
            adatta: bottone.getAttribute('data-lb-fit') || 'Fit',
            piena: bottone.getAttribute('data-lb-full') || '1:1'
        };

        var velo = document.createElement('div');
        velo.className = 'lb-backdrop';
        velo.setAttribute('role', 'dialog');
        velo.setAttribute('aria-modal', 'true');
        velo.setAttribute('aria-label', img.getAttribute('alt') || testi.piena);

        var barra = document.createElement('div');
        barra.className = 'lb-bar';

        var misura = document.createElement('span');
        misura.className = 'lb-size';
        misura.textContent = w && h ? (w + ' × ' + h + ' px') : '';

        // ⚠️ Si apre a dimensioni ORIGINALI, che è quel che si è chiesto guardando l'immagine. Ma una foto da
        // 4000px su uno schermo da 1400 si aprirebbe su un angolo, e chi la apre non sa che il velo scorre:
        // il tasto «Adatta» è la via d'uscita, e il primo stato lo dice mostrando l'altro.
        var tasto = document.createElement('button');
        tasto.type = 'button';
        tasto.className = 'btn ghost lb-mode';
        tasto.textContent = testi.adatta;

        var chiudi = document.createElement('button');
        chiudi.type = 'button';
        chiudi.className = 'btn ghost lb-close';
        chiudi.textContent = testi.chiudi;
        chiudi.setAttribute('aria-label', testi.chiudi);

        barra.appendChild(misura);
        barra.appendChild(tasto);
        barra.appendChild(chiudi);

        var piano = document.createElement('div');
        piano.className = 'lb-scroll';
        var grande = document.createElement('img');
        grande.className = 'lb-img';
        grande.src = img.getAttribute('src');
        grande.alt = img.getAttribute('alt') || '';
        if (w) grande.style.width = w + 'px';
        piano.appendChild(grande);

        velo.appendChild(barra);
        velo.appendChild(piano);

        var adattata = false;
        function commuta() {
            adattata = !adattata;
            velo.classList.toggle('lb-fit', adattata);
            grande.style.width = adattata ? '' : (w ? w + 'px' : '');
            tasto.textContent = adattata ? testi.piena : testi.adatta;
        }
        tasto.onclick = function (ev) { ev.stopPropagation(); commuta(); };

        // Chiudere: il velo, la ✕, Esc. Il clic sull'immagine NON chiude — ci si clicca sopra per scorrerla.
        var attivoPrima = document.activeElement;
        var scorrimentoPrima = document.body.style.overflow;
        function chiudiTutto() {
            document.removeEventListener('keydown', suTasto, true);
            velo.remove();
            document.body.style.overflow = scorrimentoPrima;
            // ⚠️ Il fuoco torna da dove è partito: senza, dopo la chiusura il tabulatore ricomincia dall'inizio
            // della pagina e chi naviga da tastiera perde il segno.
            if (attivoPrima && attivoPrima.focus) { try { attivoPrima.focus(); } catch (err) { } }
        }
        function suTasto(ev) {
            if (ev.key === 'Escape') { ev.preventDefault(); ev.stopImmediatePropagation(); chiudiTutto(); }
        }
        chiudi.onclick = chiudiTutto;
        velo.onclick = function (ev) { if (ev.target === velo || ev.target === piano) chiudiTutto(); };
        document.addEventListener('keydown', suTasto, true);

        // ⚠️ Dentro `.vipi-root` e non nel <body>: TUTTO il foglio di stile di casa passa da lì — i token dei
        // colori, e soprattutto `.btn`, che è dichiarato `:where(.vipi-root) .btn`. Appesa al body, la
        // finestra usciva coi due tasti nudi del browser. `.vipi-root` non ha transform né filter, quindi
        // `position:fixed` continua a riferirsi alla finestra e non a lui.
        (document.querySelector('.vipi-root') || document.body).appendChild(velo);
        document.body.style.overflow = 'hidden';
        chiudi.focus();

        // Se la misura non si sapeva (immagine non ancora scaricata), la si scrive quando arriva.
        if (!w || !h) {
            grande.onload = function () {
                w = grande.naturalWidth; h = grande.naturalHeight;
                misura.textContent = w + ' × ' + h + ' px';
                if (!adattata && w) grande.style.width = w + 'px';
            };
        }
    }

    document.addEventListener('DOMContentLoaded', function () {
        window.vipiApplyZoom && window.vipiApplyZoom();
        window.vipiWireUi();
    });

    // ⚠️ E anche SUBITO, senza aspettare DOMContentLoaded: questo file e' caricato in fondo al <body>, quindi
    // qui la topbar c'e' gia' — e da quando gli scaglioni non sono piu' media query, fra il primo disegno e
    // la prima misura la barra sta al livello 0. Misurare adesso e' ciò che tiene quel divario dentro un
    // fotogramma invece di regalarlo alla rete.
    window.vipiFitTopbar();
    window.vipiFitPanes();
})();

// Consegna un file al browser a partire da uno stream .NET (Aurora Profile Swapper).
// Perche' non base64: lo zip dei profili aggiornati passerebbe come UNA stringa dentro un messaggio di
// interoperabilita', gonfiata di un terzo e tenuta in memoria tre volte (stringa, decodifica, blob). Con
// DotNetStreamReference i byte arrivano come sono. L'URL si revoca, o il blob resta appeso alla pagina
// finche' non si cambia scheda.
window.vipiScaricaFile = async function (nome, streamRef) {
    const buffer = await streamRef.arrayBuffer();
    const url = URL.createObjectURL(new Blob([buffer], { type: 'application/zip' }));
    const a = document.createElement('a');
    a.href = url;
    a.download = nome;
    document.body.appendChild(a);
    a.click();
    a.remove();
    setTimeout(function () { URL.revokeObjectURL(url); }, 10000);
};

// Copia un testo negli appunti. Torna true/false: chi chiama deve poter dire «copiato» solo se e' vero.
// ⚠️ `navigator.clipboard` non esiste fuori dai contesti sicuri (http:// su un indirizzo che non e'
// localhost), e li' il ripiego e' la vecchia textarea nascosta piu' `document.execCommand`. Senza, il tasto
// Copia sarebbe morto proprio sulle macchine di prova.
window.vipiCopiaTesto = async function (testo) {
    try {
        if (navigator.clipboard && window.isSecureContext) {
            await navigator.clipboard.writeText(testo);
            return true;
        }
    } catch (e) { /* si prova il ripiego */ }

    try {
        const ta = document.createElement('textarea');
        ta.value = testo;
        ta.setAttribute('readonly', '');
        ta.style.position = 'fixed';
        ta.style.opacity = '0';
        document.body.appendChild(ta);
        ta.select();
        const ok = document.execCommand('copy');
        ta.remove();
        return ok;
    } catch (e) {
        return false;
    }
};

// Consegna un testo come file. Gemello di vipiScaricaFile, ma il testo non ha bisogno di uno stream .NET:
// e' gia' una stringa, e passarla come tale costa meno di un DotNetStreamReference.
window.vipiScaricaTesto = function (nome, testo) {
    const url = URL.createObjectURL(new Blob([testo], { type: 'text/plain;charset=utf-8' }));
    const a = document.createElement('a');
    a.href = url;
    a.download = nome;
    document.body.appendChild(a);
    a.click();
    a.remove();
    setTimeout(function () { URL.revokeObjectURL(url); }, 10000);
};
