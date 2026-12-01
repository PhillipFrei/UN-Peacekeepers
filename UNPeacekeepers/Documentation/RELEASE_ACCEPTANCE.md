# AP 8 – Technische Gesamtprüfung und Laufzeitabnahme
Version 0.3.6 Alpha / RimWorld 1.6. Basis für die statische Abschlussprüfung: ac6f5f5373c6fbf4dd6cfc3ce30635db5b1b6b5b (AP7). Kein neuer Spielmechanik-Auftrag, keine Veröffentlichung auf Steam.

## Verbindlicher Soll- und Ist-Abgleich
| Paket | Implementierungsnachweis (Quellcode) | Laufzeit |
|---|---|---|
| AP1 | UNNotice, UNNativeDialog: gespeicherte Briefkennung, native Standard-/Entscheidungsbriefe, Archiv, semantische Farben, alter Text bleibt erhalten | offen |
| AP2 | UNNoticeTarget, UNCrimeMonitor, PrisonMonitor, UNPollutionMonitor, UNUltimatum, UNMissionSites, UNMissionManager: echte Ziele, gespeicherte Batches, Questverweise, Filter | offen |
| AP3 | UNNotice, UNConvention, UNContact, PrisonMonitor, Authorization, DE/EN: reale Gunstwerte, Sammelberichte, Freigaben, Rehabilitation | offen |
| AP4 | UNUltimatum, UNMilitaryNotice, UNContact: Auslieferung, Festnahmestatus, native Incident-Zuordnung ohne Doppelbrief | offen |
| AP5 | UNQuestDisplay, UNMissionSites, UNSupplyOrders, UNUltimatum: native Questdetails, sieben reguläre Typen, Zusatzauftrag, Altversorgung, Ultimatum, Snapshots | offen |
| AP6 | UNMissionManager, UNMissionSites: tatsächliche Einzelbuchungen, Silberledger, Bonuskerne, Abschlussberichte | offen |
| AP7 | UNCentralWindow, UNRadio, UNContact, UNSettings, UNActionIcons: vier Reiter, Funkpflicht, bestehende Schalter und Symbole, Tooltips | offen |
| AP8 | Zusätzliche Fehlerisolation bei Briefzielen und Genfer Gunstbeobachtung; aktualisierte Dokumentation und Paketprüfungen | offen |

Die letzte Prüfung verglich die GitHub-Änderungen gegenüber 48830873c9fdf7351bbc530565f37930db44df31: vor AP8 wurden an Defs nur der neue Genfer LetterDef ergänzt; keine Ausrüstungs-/Balancing-Defs, Paket-ID, Mechanik-Policy oder Texturen geändert. Alle bisherigen AP-Prüfungen bleiben in tools/verify_content.py. Die CI umfasst außerdem Regeln/Regression, Kompilierung und Basis-ZIP-Prüfung. Das CI-Basisarchiv ist NICHT der freigegebene Installationsstand: 20 ältere PNGs müssen mit den verifizierten genehmigten Dateien ersetzt werden (26-Asset-Manifest, Preview und neue DLL beibehalten). Details in DEVELOPMENT_RULES und tools/finalize_approved.py. Der tatsächlich erfolgreiche AP8-Run und finale ZIP-Hash sind im Auslieferungsbericht nachzuhalten; diese Datei behauptet keinen noch ausstehenden Run als bestanden.

## Ingame-Abnahme (alle Punkte offen, Mac M3)
- [ ] Neue Spielwelt: UN verfügbar, zehn Delegierte nach Wartezeit, Briefsymbol UN-Emblem, Sprung, später entscheiden, speichern/laden, Unterzeichnen oder Ablehnen; einmalige tatsächliche Gunst, Archivtext. Auch alter offener Zustand und vorübergehend fehlende Fraktion, geschlossene Basis, Abreise nach einem Tag.
- [ ] Native Standardbriefe und Entscheidungen bei kurzen/längeren Texten, 2 UI-Skalierungen, DE/EN, native Archivhistorie, fremde/Vanilla-Briefe unverändert. Kein zweites Overlay. Emblem im Inhalt nur bei ausreichend Platz.
- [ ] Batches für Verstoßarten, Wiederholungen, 1 Stunde, alte offene Texte, Ziele gültig/zerstört, Gefängnis und Umwelt, Gunstgrenzen, Freischaltungen/Rehabilitation. Keine Doppelmeldungen bei Save/Load.
- [ ] Ultimatum erfüllt/abgelaufen, Shuttle vor/nach Frist; Festnahme bestätigt/nicht bestätigt/Tod; Intervention an/aus, Verstärkung verfügbar/gesperrt, native Incident-Zuordnung. Bei nicht eindeutig zuordenbarem Brief bleibt Vanilla erhalten.
- [ ] Alle sieben Missionsarten: Lieferung, Medizin, Evakuierung, Befreiung, Schutz, Intervention, Elite-Festnahme; Ziele, Fortschritt, Frist, Sprung, Abschluss, Fehler, Abbruch, Karte entladen, Save/Load, kein doppelter Abschluss. Zusatzauftrag, Altversorgung und Ultimatum separat.
- [ ] Funk: tatsächlicher Kolonist, Strom, Interaktionszelle, gesperrte Annahme aus Questbuch/Archiv, Angebotswechsel. Zentrale offline nur Übersicht und aktive Questlinks; vier Reiter.
- [ ] Gunst an Grenzen, unterstützte Fraktion, Silberbasis + Überlauf, Bonuskerne, Blockierung und unsichere Zustellung, native Landekapsel und Questlink. Keine erneute Buchung nach Laden; Versand bedeutet nicht Empfang.
- [ ] Beide Einstellungswege, alle drei Schalter unabhängig, Defaults, 25–500%-Regler; Schrift, Scrollen, lange Namen, Tooltips, Symbole, Tab-Wechsel. Waffen und Schilde unverändert.
- [ ] Vollständige Nutzer-Modliste inklusive optionaler Hospitality-Integration, rote Fehler in Player.log prüfen. Altes Spiel nur als Kopie testen.
- [ ] Testbelege pro Fall: Spielstand, Screenshot, Beobachtung und Log; keine Freigabe als im Spiel getestet ohne diese Belege.

Der ausführlichere Repository-Testplan liegt unter docs/v0.3.6-ingame-checklist.md. Dieses Dokument ist auch im installierten Mod verfügbar. Native Archiv-Aufbewahrungsgrenzen, native UI-Metriken und nicht nachweisbare historische Daten bleiben ausdrücklich Einschränkungen. Kein Downgrade eines mit neuer DLL gespeicherten Teststands.

## AP9 – separate Ingame-Abnahme
- [ ] Fraktionsübersicht und Funkpartner: Weltkugel mit Olivenkranz statt Schild; native Fraktionsfarbe kann das weiße Zeichen einfärben. Fraktion bleibt hidden, es werden keine neuen Siedlungen erzeugt.
- [ ] Weltkarte: sofern UN-Siedlungen existieren, deren Symbol prüfen; Missionsorte anderer Fraktionen bleiben unverändert.
- [ ] UN-Zentrale, neuer und gespeicherter Genfer Brief sowie Zusatzauftragsbrief: richtiges Emblem. Emblem im Briefinhalt nur gemäß aktuellem Layout; AP10 behebt die im AP8-Screenshot sichtbaren Abstände und Schriftgrößen.
- [ ] Native Standardbrief-Prioritätssymbole und funktionale Gizmos unverändert.
- [ ] 26 bisherige Ressourcen + 1 neues Emblem; 20-PNG-Overlay weiterhin erforderlich. Alle Spielregeln unverändert. AP10–14 offen.

## AP10 – erneute visuelle Ingame-Abnahme (offen)
- [ ] Genfer Brief nach AP10 öffnen: Kranz im Fenster, sichtbarer großer Titel, drei Medium-Abschnitte, grünes +20/rotes −20, konsistente Innenabstände, vier lesbare zentrierte Aktionen ohne große Lücke. Unterzeichnen/Ablehnen/Aufschieben/Sprung und erneutes Öffnen aus Archiv unverändert.
- [ ] Kurze und lange normale UN-Briefe und Zusatzaufträge: Titel, Emblem, Abschnitte, Farbwerte, native Aktionen, unabhängige Scrollbereiche bei Überlänge. Kleine Fenster fallen notfalls auf Vanilla zurück.
- [ ] Zentrale in 4 Reitern: Gunstzahl deutlich größer, weiße Grundtexte, mittige Reiter/Tasten, kompakte Wertezeilen; alle bisherigen Informationen und Links vorhanden.
- [ ] Questbuch und Funk: alle sieben Typen, angebotene und aktive Quests, Zustände, Fortschrittsbalken, native Navigation, Rückkehr und Annahmesperre. Einstellungen beide Wege, Slider/Checkboxen/Reset; keine neuen Einstellungen. DE/EN, lange Namen, zwei UI-Skalierungen, Fremdmod-Dialoge unverändert. Andere Mods mit Patches an Dialog_NodeTree.DoWindowContents prüfen.
- [ ] AP11 Scrollperformance separat, AP12–14 Kampf und Gesamtprüfung separat. CI/Referenz-DLL-Prüfung ist kein Ingame-Beleg.

## AP11 – Performance-Abnahme (offen)
- [ ] Auf dem Mac M3 denselben Testspielstand mit AP10 und AP11 (Kopien) verwenden; gleiche UI-Skalierung und Spielgeschwindigkeit. Übersicht, Gefängnis, Verlauf und Regelwerk jeweils bei Pause und 1×/3× durchgehend mit Mausrad/Trackpad und Scrollbalken bewegen. Ruckler, Reaktion, Scrollposition und Player.log vergleichen.
- [ ] Viele Gefangene und bis zu 300 Verlaufseinträge: bei Scrollen dürfen keine wiederholten teuren Weltabfragen pro GUI-Event auftreten; keine fehlenden Zeilen oder abgeschnittenen Texte. Bei Pause Werte ändern (z.B. Bettzuweisung), Reiter wechseln und innerhalb weniger Sekunden aktualisierte Anzeige prüfen.
- [ ] Gunst, Fristen, neue/abgeschlossene Aufträge, Prognose und Versandstatus stimmen nach dem Refresh mit den tatsächlichen Spielwerten überein. Questlinks und Anführerwahl bleiben funktionsfähig. Sprache/UI-Skalierung ändern, Fenster schließen/öffnen, Spielstand neu laden.
- [ ] Keine Änderung an der tatsächlichen Bewertungslogik, Grafikressourcen oder AP10-Design; keine globalen Performance-Patches. Gemessene FPS/Framezeiten nur mit realem Ingame-Beleg angeben.

## AP12 – Ingame-Abnahme (offen)
- [ ] Delegation, Besucher, Verstärkung: gezielter Angriff per Schuss/Fehlschuss und Nahkampf, Gunst +20→−30→−80, −100-Grenze; verbündete UN −75. Ein Angriffsbefehl mit mehreren Projektilen nur einmal, neuer Befehl sofort erneut; speichern/laden während Angriff.
- [ ] Fremdfraktion, zufälliger Treffer, automatisches Feuer gegen hostile UN, unabhängig bestrafte Konventionsverstöße; keine doppelte UN-Angriffsbuchung. Mod-Waffen separat prüfen.
- [ ] Nativer kritischer Brief, Zielnavigation, Archiv, Verlauf, tatsächliche Gunst, neue Rohpunkte und bestehende Interventions-/Ultimatumgrenzen. UN-Gegenwehr erst AP13.

## AP13 – Ingame-Abnahme (offen)
- [ ] Delegation bei +100/+20 Gunst gezielt beschießen (auch Fehlschuss), Nahkampf, Geschützturm; auch bei weiterhin neutraler Beziehung sofortige lokale Gegenwehr. Unbeteiligte bleiben ohne zusätzliche lokale Zielmarkierung. AP12 Gunst separat prüfen.
- [ ] Besucher (Vanilla/Hospitality), Verstärkung, Intervention, Festnahme: Angriff auf eigene Gruppe löst Abwehr aus; native funktionierende Kampfaufträge und Gefangenentransport werden nicht überschrieben; keine Änderung von Missionsbedingungen. Keine absichtliche zusätzliche Flächenwaffenanwendung durch lokalen Override.
- [ ] Gegner kampfunfähig/Tod/Karte verlassen, Save/Load mitten im Kampf, Bedrohung endet; nur eigene temporäre Jobs beenden, ursprüngliche Duties/Genfer Abreise fortsetzen. Neutrale andere Fraktionen und andere Gruppen nicht automatisch feindlich.
- [ ] Lange Gefechte, mehrere Angreifer, blockierte Schusslinie, keine erreichbare Position, Fremdmod-Waffen/Kampfmod; Player.log auf Fehler, tatsächliche Jobwahl und Verzögerung prüfen. Kein automatischer Ingame-Nachweis durch CI.

- [ ] Tödlicher erster Treffer: überlebende Angehörige desselben Lords reagieren anhand der vor dem Treffer erfassten Gruppenreferenz. Wiederholte Treffer verlängern den Zustand ohne erneute Sofortprüfung aller Jobs.

## AP14 – Gesamtprüfung und Abnahme
AP9–13 zusammen mit den bisherigen AP1–8-Regressionsprüfungen betrachtet. AP12/13-Schnittstelle: lokale Feindschaft vor dem aktuellen Projektil erfassen; kein falscher neuer diplomatischer Abzug für automatische Gegenwehr, aber ausdrückliche Angriffe weiterhin strafbar. Fehlende Angreiferreferenz nach Laden lässt die gezielte Jobbereinigung zu, tatsächliche Job-ID nach Installation erfassen, neutrale Wait_Combat-Wache nicht als aktiven Angriff werten. Keine weiteren Gameplay-, Grafik- oder Designänderungen. Konsolidierte Ingame-Testmatrix: AP14_ACCEPTANCE.md. Alle Laufzeittests bleiben bis zu dokumentierter Spielausführung offen; Paket aus genehmigten 27 Assets finalisieren.

## AP15 – Missionssymbol
Drei gelbe Comic-Ausrufezeichen mit dunkler Kontur und transparentem Hintergrund für temporäre UN-Einsatzorte. WorldObjectDef und SitePartDef verwenden dieselbe Grafik. Bei aktiven Orten native Aktion zum zugehörigen Questbuch-Eintrag, keine neue Annahmemöglichkeit. Bestehende fremde Siedlungen als Lieferziel behalten ihr Siedlungssymbol. Keine Veränderung der Missionsmechanik, sicheren Entfernung oder bestehenden Ressourcen; 28 genehmigte Assets. Ingame-Zoom, Auswahl und Abschluss offen. Siehe MISSION_MARKER_AP15.md. AP16–19 separat; AP18 berücksichtigt ausdrücklich Custom Base Framework.

## AP16 – Mod-Einstellungssymbol
Native Datei About/ModIcon.png, byteidentisch mit AP9-Emblem (128×128, weißer Globus/Olivenkranz, transparent). Referenz-DLL bestätigt Dialog_Options.DoModOptions → ModMetaData.Icon → About/ModIcon.png. Kein zusätzlicher Patch, keine Änderung an Einstellungen, About.xml, Preview oder Spielmechanik. 29 geschützte Dateipfade. Ingame nach vollständigem Neustart Mod-Einstellungsliste und native Auswahl prüfen. Siehe MOD_ICON_AP16.md. AP17–19 separat.

## AP17 – Gegnerobergrenze
Neu erzeugte UN-Einsatzorte: höchstens 150 Gegner aus der Missionsgenerierung einschließlich bereits vorhandener lebender Gegner und Festnahme-Anführer. Medizinische Rettung/Evakuierung: RescueGuardCount begrenzt auf 150 vor Integer-Konvertierung; vorhandene Gegner weiterhin nicht aufstocken. Militärische native Gruppe begrenzt vor Spawn anhand der freien Plätze; Fallback für mindestens sechs eigene Missionsgegner nur soweit freie Plätze vorhanden. Doppelte Pawn-Referenzen werden einmal gezählt. Bereits vom Karten-/Fremdmodgenerator erzeugte Gegner werden nicht gelöscht; wenn kein Platz frei ist, werden keine zusätzlichen Gegner erzeugt, Festnahmeziel kann nicht auf volle Karte gesetzt werden (technischer Abbruch). Alte bereits generierte Einsätze und spätere eigenständige Fremdmod-/Storytellerereignisse bleiben unverändert. Storyteller-Budget, Missionsregler, reguläre Kolonieüberfälle, Unterstützungstruppen, Belohnungen, Zeitlimits und Siegbedingungen unverändert. Keine neuen Save-Felder. Ingame-Test offen: sehr reiche Kolonie, 100/500 % Regler, medizinischer Einsatz, Evakuierung, Militärtypen, Festnahme inklusive Anführer, vorhandene Gegner und Save/Load. AP18 Urbaner Übergabepunkt mit Custom Base Framework separat.

## AP18 – Urbaner Übergabepunkt (CBF optional)
CBF ausschließlich über bedingte MayRequire-XML-Definitionen (CBF_Base_Faction, mitgelieferter Stadtplan CBF_Plan_City, eigene RuinDef occupation None); keine Pflichtabhängigkeit. UN-eigener Vanilla-Rückfall baut auf sicheren freien Flächen Platz, Straßen und Gebäude/Ruinen, sucht auf vorhandenen Karten einen erreichbaren Platz bei der Bebauung. Kein Abriss vorhandener Gebäude, keine Änderung alter Karten. Destruktiver Krankenhausbau durch sichere optionale 15×10-Station mit sechs/zwölf Betten ersetzt. Missionslogik, 150er-Cap und native Shuttle-Landeplatzsuche unverändert. Persönliche CBF-Vorlagen und direkter SiteMaker-Pfad mit CBF noch im Spiel zu prüfen; keine Garantie der individuellen Vorlagenwahl. Siehe URBAN_HANDOVER_AP18.md. AP19 Gesamtprüfung separat.

## AP19 – Gesamtprüfung
AP15–18 und bisherige Regressionen gemeinsam geprüft. Restplätze gelten auch für inzwischen feindlich gewordene Unterstützungsfraktionen; friedliche Unterstützung unverändert. Dichte Stadtkarte: vollständige Suche nach fehlendem Rastertreffer; Krankenhaus-Eingang muss vom Übergabepunkt erreichbar sein. Keine weiteren Regeln, Assets oder Save-Felder geändert. CBF bleibt optional; direkte SiteMaker-CBF-Integration und individuelle Vorlagen im Spiel zu prüfen. Konsolidierter Testplan AP19_ACCEPTANCE.md; Ingame-Abnahme offen.
