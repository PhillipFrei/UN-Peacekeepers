# Entscheidungsprotokoll – Design

Stand 29.11.2026. Die nachstehende Übersicht trennt beschlossene Richtung, tatsächliche Implementierung und verbleibende Prüfungen. Die Priorität für neue Entwicklung bestimmt der Nutzerauftrag, nicht die Reihenfolge dieser Liste.

| Entscheidung | Begründung / Ergebnis |
|---|---|
| Einheitliches UN-Kommandosystem | Zusammengehörige Oberfläche statt isolierter Skins; Nachrichten und Questfenster als gestalterische Basis |
| Große Musteroberfläche | UN-Zentrale statt erfundener neuer Navigation; bestehende vier Reiter und lokaler Zugriff erhalten |
| Helleres Blau-Grau und deutlichere Rahmen | Lesbarkeit vor militärischer Optik; weiße Hauptschrift, helle Nebenschrift, Cyan vor allem als Rahmen; semantische Statusfarben plus Text |
| Nativer Dialograhmen | Funk, Briefe, Questbuch und fremde Oberflächen nicht global umgestalten; Interaktion und Kompatibilität erhalten |
| Gemeinsame Komponenten | UNTheme/UNWidgets, native Buttons, gesicherte GUI-Zustände, gecachte UNActionIcons |
| Klare Nachrichten | Anlass, Ursache, tatsächliche Folgen, Frist, Handlung; dauerhafte Briefe bei wesentlichen Ereignissen, keine tägliche Spam-Meldung |
| Aufgabenübersicht | Laufende und angebotene Einsätze getrennt, lesbare Sperrgründe, responsive Aktionen |
| Zusatzaufträge | Getrennte Anforderungen, Belohnungen, Fristen und Bedingungen; native Entscheidungsaktionen und optionale Meldung |
| Bestehende Ausrüstung | Freigegebene Rüstungs-/Helm-/Gewehr-/Schildgrafiken erhalten; alte Konzepte nicht als neue Assets interpretieren |
| Liberation-Grafik | Neun seitliche Lichtpunkte entfernt; UN-Emblem, blau-graues Gehäuse und Mündungsöffnungen erhalten |
| Dauerhafte Designreferenz | Diese Dokumentation soll künftig im Repository UND im installierbaren Mod liegen; Integration erfolgt im Repository und in den Installationspaketen |

## Nachweisbare Entwicklungsschritte
- Benachrichtigungsupdate: Commits `19da9ae1bf6dce058bd611549dd4c4b0357e62b0`, `68056504c42eef7174039e964248a2cdca169648`, `72f408b19886195f16acee9586215f78a6a88aec`, `ed91be501df35f2f5580dc3ac807fedaa2474e96`, `c3f1a95ed070d7b4d70cb60421099be1df1ec050`, `4aee9397ce2c8defbec766a8b8025725ef746cac`.
- Liberation-Integration und Texturkorrektur: `c5c780677e38c4e990a3525bea612e83305895ca`, `9ac74425d80b62f2bb2b8c9288d50e525287f418`.
- UI 1/2: `957beb446a4b5c5519580525a02d09d5788eb2ff`, `1fa93a4004e5cb5a70555833843a51dd4ccaf55f`.
- UI 3/4: `50a4da016886102d2edca1f8c80318f0f4540826`, `285d10267b0e2060ae0eb18a3671badf2107d7ca`, Typkorrektur `90bc8da4a9a41d7f88a295275f2a5bcd6e38bdad`.
- UI 5/6: `883d018d4fed6ecce7603b9e5efe575932e9f3f3`, `152bddd7223edd12c853de253f3831a523c67f58`.
- Aktueller Stand nach Rezept-/Belohnungsänderungen: `e2e887d2a3f679a56c90b3dfa6bd784e3987f6c1`.
- Repository: https://github.com/PhillipFrei/UN-Peacekeepers – alle Commits dort nachschlagbar.
- Letzter bestätigter Build: https://github.com/PhillipFrei/UN-Peacekeepers/actions/runs/46216790694

## Keine bereits bestätigte Ingame-Abnahme
Historischer Stand vor dem Overhaul vom 1. Dezember 2026: Die früheren Entwürfe wurden in sechs UI-Phasen erprobt. Die laufende Abnahme folgt der unten genannten Spezifikation und der aktuellen Ingame-Testmatrix.

## Quellen
Original `UI_DESIGNSPEZIFIKATION.md`, `UI_THEME_VORSCHLAG.json`, `IMPLEMENTIERUNG_UND_TESTS.md` aus dem Design-Übergabepaket; aktuelles Quellarchiv insbesondere `docs/UN-UI-design.md`, `Source/UNTheme.cs`, `Source/UNNotice.cs`, `Source/UNActionIcons.cs`, `Source/UNMissionManager.cs`; vorheriges und aktuelles `UEBERGABE.md`; finale Assetmanifest-Datei aus Paket 02. Quellen gelten als Standbelege, nicht als Ersatz für den jeweils aktuellen Code.

## Neue freigegebene Entscheidungen
- Absolute Liberation: Zielreichweite 30–120 Felder, mindestens fünf Felder Abstand zwischen Waffenbenutzer und jeder geplanten Explosionsfläche beim Abschuss, auch für NPCs; Ziel- und Nachladezeit jeweils 4,5 Sekunden vor Modifikatoren. Neun Raketen, Einschlagraster und Sichtlinienregeln bleiben unverändert. Keine Immunität nach dem Abschuss.
- Lesbarkeit: helleres zentrales Theme, weißer Text auf aktiven Schaltflächen, hellgraue Zusatztexte, größere Standardbuttons und Kopfzeile, gut unterscheidbare Statusfarben. Native Eingabe bleibt erhalten. Ingame-Abnahme ausstehend.


## 2026-11-29: Einmalige Genfer-Konvention-Begegnung und Missionsgegner

- Zehn UN-Friedenssoldaten besuchen einmal pro Spielstand die erste verfügbare Heimatkarte. Der Besuch beginnt nach einer Spielstunde, sobald eine Kolonie mit Kolonisten und eine nicht feindliche UN existiert. Alte Spielstände ohne Begegnungsstatus erhalten denselben einmaligen Besuch; feindliche Beziehungen werden nicht zurückgesetzt.
- Ja: +20 UN-Gunst; Nein: −20, mit den bestehenden Grenzen −100/+100. Keine zusätzlichen Vertragsregeln, Fristen, Freigaben oder Strafen. Die normale UN-Überwachung bleibt unverändert.
- Die Delegation geht nach der Entscheidung. Zustand, ausstehende Entscheidung und Besucher werden gespeichert. Laden erzeugt weder neue Besucher noch eine zweite Gunstbuchung.
- Medizinische Missionen (inklusive Einzelpatient/Bionik) und Evakuierung/Eskorte erhalten Gegner beim ersten Erzeugen ihrer Einsatzkarte. Gefangenenbefreiung, Schutzmission, Intervention und Festnahme besitzen bereits Gegner und behalten ihre bisherigen Gruppen. Lieferung/Zusatzlieferung bleibt unverändert. Keine Vanilla- oder Fremdmod-Quests werden gepatcht.
- Budget für die ergänzten Gruppen: max(300, Storyteller-Punkte × 1,5) × bestehender Missionsregler; Zahl = Budget / 75, auf ganze Personen gerundet. Bei 0–250 Storyteller-Punkten und 100 % sind es vier bis fünf Gegner; 25 % ergibt am unteren Rand einen, 500 % zwanzig. Bewaffnung stammt aus den regulären menschlichen Kämpfern der gegnerischen Fraktion.
- Bedrohung wird bei Annahme gespeichert (wie die Auftragsbedingungen), der Regler genau einmal angewandt. Vorhandene feindliche Gruppen werden nicht aufgefüllt. Bereits erzeugte Karten bleiben auch nach Laden unverändert. Es werden keine diplomatischen Beziehungen erfunden; ohne geeignete feindliche Fraktion wird kein neuer entsprechender Auftrag angeboten.
- Neues Ja/Nein-Fenster verwendet UNTheme/UNWidgets, weiße Schaltflächentexte und scrollbaren DE/EN-Text. Keine neuen Grafiken.

## 2026-11-29 – Missionsgegner und Dokumentation

Auf Live-HEAD 85412a0: tatsächliche Spielerfeinde priorisieren, doppelte Feindlichkeit bevorzugen, aber nicht verlangen. Feindliche menschliche Kampf-FactionDefs vor geeigneten neutralen Vorlagen; bei Bedarf isolierte versteckte temporäre Fraktion mit nativer Speicherung und Quest-Reservierung. Keine Diplomatieänderung zwischen bestehenden Fraktionen. UN, Spieler und unterstützte Fraktion bleiben ausgeschlossen. Festnahme reserviert weiterhin einen echten verfügbaren feindlichen Anführer.

Kinds 3–6 erhalten bei der ersten Kartenerzeugung mindestens sechs tatsächlich gespawnte Gegner einschließlich Anführer. Nur fehlende Gegner ergänzen; Storyteller-/Reglerskalierung, Unterstützerbudget und alle übrigen Missionsregeln bleiben erhalten. Kein Auffüllen nach Verlusten, Laden oder Wiederbesuch. README und Ingame-Beschreibung dokumentieren auch die bereits genehmigte Anfangsmission, Liberation, Herstellung, Kernbelohnungen und lesbare UI. Paket-ID und 26 freigegebene Assets unverändert. API-/Save-Verkabelung geprüft; kein behaupteter Ingame-Spielstandtest.

## 2026-11-30: Friedliche UN-Besuche
- UN bleibt global versteckt. Nur normale VisitorGroup-Auswahl und optionale Hospitality-Besucherauswahl/-Warteschlange dürfen die aktive, nicht feindliche UN zusätzlich berücksichtigen. Keine eigenen künstlichen Besuchsintervalle, keine Änderung an Handelskarawanen, zufälligen Raids, Sanktionen oder Interventionen.
- Vanilla-Bedingungen bleiben erhalten. Bei Hospitality werden nur die vorhandenen Besuchsbewertungen und Rekrutierungsgunst über den bestehenden UN-Gunstpfad freigegeben; alle anderen externen Änderungen bleiben gesperrt. Kein neues Save-Feld, keine Pflichtabhängigkeit.
- Prüfen: Vanilla und Hospitality jeweils mit neutraler, verbündeter, feindlicher und deaktivierter UN; verzögerte Gästeerlaubnis; andere Fraktionen; Gästebett, Einkauf, Besuchsabschluss, Rekrutierung, Gunstjournal und Save/Load. Ingame-Abnahme ausstehend.

## Verbindlicher UI-Stand seit dem 1. Dezember 2026

[DESIGN_MASTER.md](DESIGN_MASTER.md) ist die verbindliche UI-Referenz. Native Briefe und das Questbuch bündeln die Einsatzinformationen. Die Zentrale verlinkt laufende Einsätze. Die Annahme regulärer und freiwilliger Verträge benötigt den tatsächlichen Funkkontakt. Nutzungs- und Darstellungsdetails stehen in [UI_DESIGN.md](UI_DESIGN.md).

## Correction: Geneva Convention first contact
- Use a native persistent ChoiceLetter with existing UN/Icon emblem in stack and dialog; no auto-opening overlay. Keep valid jump target and postpone, sign or decline. Archive the actual decision and observed goodwill delta; no repeat decision after loading. Retry missing letter, preserve unanswered old state and allow safe edge fallback if base sealed. Existing signed/declined states are never reset.

## AP 1 – Zentrales Nachrichtensystem
- Native Brief-IDs und kritische Priorität im Spielstand persistieren; alte Berichtsüberschriften nur beim Anzeigen erkennen. Keine generische Einsatzbericht-Zeile mehr; keine globale UI-Anpassung. Native Priorität und Symbole unverändert.
- Vorhandenes UN-Emblem im nativen Inhaltsbereich wichtiger Briefe nur bei sicherem Platz; native Bedienung und Scrollen gehen vor exakten Abständen. Standardbriefe und geschlossene Entscheidungen einmalig im nativen Archiv sichern, Zusatzangebotsinhalt nicht beim erneuten Öffnen überschreiben.
- AP 2–6 waren zu diesem historischen Zeitpunkt noch offen (siehe folgende Abschnitte); keine Gameplay-Änderung. Ingame-Abnahme ausstehend.

## AP 2 – Sprungziele und Aktionen
Native LookTargets und Questverknüpfungen durchgängig aus vorhandenen Ereignisreferenzen; gespeicherte Sammelziele, tatsächliche Umweltorte, Gefängnisziele, Ultimatum/Festnahme/Shuttle und Belohnungs-Questlink. Keine künstlichen Karten-/Personenziele, keine Replay-Aktionen oder Änderung der Spielregeln. Native Navigation und Archiv bleiben maßgeblich; UI-Laufzeittest ausstehend.

## AP 3 – Diplomatische und humanitäre Berichte
Strukturierte zweisprachige native Briefe, numerisch gespeicherte Verstoßmeldungen mit migrationsfähigen alten Textzeilen und unveränderter einstündiger Sammelzeit. Tatsächliche statt nominaler Gunständerungen hervorheben. Gefängnisbericht und Rehabilitation präzisieren; ursprünglichen Genfer Brief bei der Ergebnisarchivierung erhalten. Keine Änderung an Punkten, Zeitlimits, Freischaltungen, Besuchern, Hospitality oder militärischen Abläufen. Ingame-Abnahme ausstehend.

## AP 4 – Militärische Nachrichten
Native, strukturierte Ultimatum-, Auslieferungs-, Festnahme- und Interventionsmitteilungen; tatsächlich beobachtete Gunst statt bloßer Nominalwerte, bestätigter Abtransport statt Vermutungen. Native Incident-Briefe nur im eindeutigen UN-Dispatch-Scope markieren, keine redundante Erfolgsmeldung. Neue persistente Beobachtungsflags dienen ausschließlich Berichten; alle Einsatzregeln und Balancing bleiben gleich. Ingame-Abnahme offen.

## AP 5 – Questbuch und Missionsfortschritt
Native Questdetails mit getrennten dynamisch gemessenen Abschnitten, echten Fortschrittsbalken und rein beobachtenden Gegnerzahlen bei Rettung/Festnahme. Fortschrittssnapshot vor Cleanup; unbekannte alte Abschlussstände nicht rekonstruieren. Bestehende Missionsbedingungen, Funkpflicht, Ziele und Abrechnung unverändert. Ingame-Abnahme ausstehend.

## AP 6 – Missionsabschluss und Belohnungen
Dauerhafte beobachtete Gunststände pro Fraktion, getrennte Silberabrechnung und Versand, Kernstatus, individuelle native Abschlussberichte auf Basis des vor Cleanup gespeicherten Fortschritts. Keine nachträgliche Schätzung oder erneute Buchung alter Ergebnisse. Bestehende Belohnungsregeln, Idempotenzschutz und Ressourcen unverändert. Ingame-Abnahme offen.

## AP 7 – UI-Vereinheitlichung
Vier bestehende Reiter, Gunst und Berechtigungen im Vordergrund, kompakte aktive Questlinks, responsive schmale Tabellen. Native Funkoptionen und Sperrgründe, getrennte Erläuterungen der drei vorhandenen Benachrichtigungseinstellungen, native Tooltips und vorhandene Symbole. Keine Änderung von Einstellungen, Regeln, Gunstschwellen oder Ressourcen. Native Bedienbarkeit geht vor dekorativem Innenabstand. Ingame-Abnahme offen.

## AP8 – Gesamtprüfung
AP1–7 kumulativ geprüft, defensive Fehlerisolation für ungültige Briefziele und Genfer Gunstbeobachtung ergänzt, verbindliche Abnahme dokumentiert. Keine Änderung von Regeln, Balancing oder Ressourcen. Repository-Assets und freigegebene Overlay-Dateien bleiben bis ausdrücklicher Genehmigung getrennt. Ingame-Abnahme ausstehend; siehe RELEASE_ACCEPTANCE.md.

## AP9 – UN-Fraktionszeichen
Das bisherige Schild bleibt als Originalasset erhalten. Ein eigenständiges weißes Weltkugel-/Olivenkranz-Zeichen ersetzt es nur in allgemeinen Identitätsreferenzen. Fraktionsdefinition, beide UN-Entscheidungsbrief-Defs und UNTheme verwenden den neuen Pfad; bestehende Aktionsicons, Waffen, Schild, Rüstung und Preview bleiben unverändert. Keine Änderung der verborgenen Fraktion, Diplomatie oder Siedlungsgenerierung. AP10–14 bleiben offen.

## AP10 – visuelle Korrektur
AP8-Ingame-Design nicht bestanden. Native UN-Inhalte in DoWindowContents statt nur bedingter DrawNode-Dekoration, Kopfzeile und Emblem, eigener Rich-Text-GUIStyle, Medium-Abschnitte, zentrierte native Inputflächen. Originale DiaOption.Activate-/OptOnGUI-Pfade beibehalten, keine neue Spielfunktion. Zentralen-Übersicht kompakter und kontrastreicher; Quest und Einstellungen konsistent. Kleine Fenster/API-Fehler nutzen native Darstellung. Keine globale Stiländerung, AP11–14 separat. Neue Screenshots zur Abnahme nötig.

## AP11 – Dashboard-Performance
Die Übersicht führte die teure Gefängnisprognose pro GUI-Durchlauf aus, der Verlauf maß bis zu 300 Texte wiederholt. Lokale tababhängige Echtzeit-Snapshots, wiederverwendete Inspektionen, begrenzter Höhen-Cache und nur sichtbare Zeichenoperationen lösen Datenbeschaffung und Layout vom Scrollen. Keine Änderungen an Spielregeln oder AP10-Design. Ingame-Leistungsmessung offen.

## AP12 – Angriffe auf UN-Personal
Direkt zugeordnete Spielerangriffe auf UN-Pawns: mindestens 50 Gunstabzug und 50 Verbrechenspunkte pro eigenständigem Angriffsbefehl; bestehende höhere Stufe (Bündnis oder friedliche Siedlung) 75 bleibt. Gunstgrenze −100, Interventionsschwelle −50 und bestehende Ultimatumregeln unverändert. Gezielte Projektile anhand tatsächlichen intendedTarget beim Abschuss (auch Fehlschüsse), bestätigte befohlene Nahkampftreffer; persistente Deduplikation nach Angreifer/Ziel/Auftrags-ID; keine Tages-Sperre für UN-Angriffe. Direkt anvisierte joblose Schüsse gegen nichtfeindliche UN: 180 Ticks Ruhezeit für eine neue Serie; automatische Abwehr gegen bereits feindliche UN, nicht direkt zuordenbare Kollateraltreffer und Fremdfraktionen nicht über diese Sonderregel bestrafen. Andere unabhängig nachgewiesene Konventionsverstöße gelten weiterhin. Sofortiger nativer kritischer Brief mit tatsächlicher Gunst, Regelwert und gültigen Zielen; keine zweite verzögerte Meldung für dieselbe Angriffsbuchung. Keine erneute Buchung nach unklarem Fehler. Nicht standardisierte Mod-Waffen ohne nachweisbare Absicht können nicht zuverlässig erkannt werden. Kampf-KI und unmittelbare Selbstverteidigung sind AP13; AP12 ändert diese nicht. Ingame-Abnahme offen.

## AP13 – militärische Selbstverteidigung
Angriff auf UN-Personal löst unabhängig von Gunst eine lokale Gefechtsreaktion aus: gezielt anvisiertes UN-Personal bei Projektilabschuss (auch Fehlschuss) sowie tatsächlich zuordenbarer Schaden durch Pawn oder Geschützturm. Tatsächlich verursachter Schaden kann auch ohne AP12-Gunstbuchung eine lokale Abwehr auslösen; Kollateralschaden bleibt nach AP12 ohne zusätzliche diplomatische Angriffsstrafe. Betroffener Pawn und erreichbare kampffähige Angehörige seines eigenen Lords in der Nähe, niemals alle UN-Pawns auf der Karte. Defensive Zielreferenz und Job-ID gespeichert; Reaktion ab dem nächsten Spieltick, Kontrolle alle 30 Ticks, Ablauf nach 1500 Ticks ohne neue Bedrohung, sofortige Ungültigkeit bei Tod/Kampfunfähigkeit/Gefangenschaft/Kartenwechsel. Nur gerichtete Pawn→Angreifer-Feindschaft; keine Veränderung der Fraktionsbeziehungen, keine neuen Gunstbuchungen. Native Kampfjobs (gezielter Beschuss, Positionssuche, Nahkampf) bei Bedarf; laufende wirksame native Kampfaufträge und aktiver Gefangenentransport bleiben maßgeblich. Keine neue lokale Flächenwaffenanwendung; bestehende Interventions-/Launcher-Regeln unangetastet. Ursprünglicher Lord/Duty bleibt bestehen, Genfer Abreise wird während lokaler Verteidigung verschoben und danach weitergeführt. Keine Änderung von Einsatzstärken, Festnahmebedingungen, Ausrüstung oder AP12-Grenzen. Normale native Intervention/Verstärkung bleibt unverändert außerhalb des beobachteten Abwehrfalls. Ingame-Kampfverhalten, fremde Kampfmods und tatsächliches Wiederaufnehmen der Duties sind offen.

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

## AP20 – ausdrücklich genehmigte Erweiterung
Vier UN-Ausrüstungs-Defs exklusiv außerhalb allgemeinen Handels-/Zufallspools; vorhandene Gegenstände bewahren. Zwei manuelle, vollständig ausgerüstete Soldatenarten und vier native Debug-Aktionen mit Spieler-/UN-Auswahl. Pawn Editor optional. Getragene UN-Rüstung addiert einmalig 150 kg zur gemeinsamen Inventar-/Karawanenkapazität; bisheriger Hand-Tragstat unverändert. Keine weiteren Kampf-, Grafik-, Rezept-, Missions- oder Save-Änderungen. 1.7 ist primäre Nutzerzielversion, 1.6 zusätzlicher Build. Separate DLL-Ladeordner bei gleichem DLL-Namen und unveränderter Modidentität. API-Belege, Bedienung und offene Laufzeitabnahme: AP20_ACCEPTANCE.md.

## AP21 – ausdrücklich genehmigte Absolute-Liberation-Anpassung
Neun zufällige Einschlagpunkte innerhalb von 22 Spielfeldern um das gewählte Ziel, Mindestabstand acht Spielfelder zwischen Einschlagzentren. Jeder neue Abschuss zieht ein neues Muster. Alle Einschlagzentren müssen auf der Karte liegen; die bisherige Sicherheitszone von fünf Feldern ab Explosionsrand zum Schützen gilt weiterhin. Vorschau zeigt die mögliche Wirkungsfläche, nicht ein vorab festgelegtes Muster; bei Kartenrand oder Schützennähe entsprechend begrenzt. Begrenzte Auswahlversuche; keine Teilsalve. Bewegungsgeschwindigkeit mit ausgerüsteter Liberation ×0,25 über nativen MoveSpeed-StatPart, nicht im Inventar. Keine Änderung von Schaden, Explosionsradius, Reichweite, Zielzeit, Abklingzeit, Herstellungsbedingungen, Waffenverteilung, Assets, Modidentität oder AP20-Funktionen. Ingame-Abnahme offen; siehe AP21_ACCEPTANCE.md.

## AP21.1 – ausdrücklich genehmigte Zeitkorrektur
Absolute Liberation erhält Zielzeit (warmupTime) und Fernkampf-Abklingzeit (RangedWeapon_Cooldown) von je 5,4 Sekunden vor Pawn-Modifikatoren. Das entspricht 120 % der dokumentierten Vanilla-Doomsday-Basiswerte von je 4,5 s. Alle übrigen AP21-Funktionen, Nahkampf-Abklingzeit, Modidentität, Assets und AP20-Funktionen unverändert. Siehe AP21_ACCEPTANCE.md; Ingame-Abnahme offen.

## AP22 – genehmigte UN-Weltpräsenz
Bei Spielstart/Laden nach Initialisierung einmal prüfen, ob UN-Fraktion und mindestens eine UN-Siedlung existieren. Fehlende Fraktion nativ als weiterhin versteckte Fraktion erzeugen; fehlende Siedlung auf freiem, nativ gültigem Oberflächenfeld ohne bestehendes Weltobjekt oder reservierten UN-Missionsort hinzufügen. Vorhandene Siedlungen, Fraktionen, Karten und Diplomatie unverändert; nach Verlust der letzten Basis Wiederaufbau beim nächsten Laden, falls nötig nur UN-Defeat-Status nach erfolgreicher Neuerstellung zurücksetzen. Bewusst von Fremdmods deaktivierte UN nicht reaktivieren. Keine laufende Wiederaufbauprüfung nach erfolgreicher Startprüfung. Bei fehlendem geeigneten Feld in begrenzten Abständen erneut prüfen; keine erzwungene Platzierung. Keine Änderungen an Bedrohungsberechnung oder Gegner-Cap; diese werden gesondert geplant. Keine neuen Grafiken oder Spielstandfelder. Siehe AP22_ACCEPTANCE.md.

## AP23 – genehmigte Missionsbalance und Gegnerplatzierung
Erstgenerierungs-Cap nach gespeicherter Missionsschwierigkeit: 25 % → 50, 50 % → 100, 75 % → 150, ab 100 % → 200; darunter weiterhin normale Bedrohungspunktberechnung, keine Mindestzahl 50. Keine zweite Multiplikation der Erzählerbedrohung. Überschüssige Punkte bei medizinischen/Evakuierungswachen nicht in stärkere Gegner umwandeln. Alle eigenen feindlichen Spawnpfade zählen vorhandene Gegner und Anführer mit; freundliche Unterstützung unverändert. Bestehende fremde Gruppen nicht löschen, verschieben oder künstlich ergänzen. Medizinische Einsätze und Evakuierungen: erst bei tatsächlichem Eintreffen einer eigenen Nicht-Missionsfigur geeignete Randzellen bis 12 Felder Tiefe, keine Nähe zu Patienten oder Eintrittsgruppe, mindestens dieselbe geometrische Mindestentfernung zum Patientengebiet wie die eintreffende Gruppe; gegenüberliegende Bereiche bevorzugt, mehrere Randsektoren. Bei Platzmangel weniger Gegner, kein Rückfall ins Zentrum. Weglängen können durch Gelände abweichen; Fremdmod- und gestaffelte Transportankünfte separat prüfen. Persistiertes einmaliges Pending-Flag nur für neue Missionskarten, alte bereits generierte Karten unverändert. Alle anderen Missionsarten behalten ihre Platzierung. Siehe AP23_ACCEPTANCE.md.

## AP25 – Gewaltfreie Festnahme (Test)
Alle steuerbaren menschlichen Kolonisten können einen aktuell am nativen Gefängnisausbruch beteiligten eigenen Gefangenen über ein Gizmo auswählen. Keine UN-Ausrüstung, Psykraft oder Abklingzeit erforderlich. Annäherung per nativer Pfadsuche, dann 300 Spielticks in unmittelbarer Nähe. Festnehmender greift während des Jobs nicht an; nur die Bewegung des festgehaltenen Gefangenen ist blockiert, seine nativen Nahkampfangriffe und Schadenswirkungen bleiben möglich. Bei Abbruch, Verlust der Nähe oder Kampfunfähigkeit kein erfolgreiches Beenden des Ausbruchs. Bei Erfolg nur den Zielpawn aus seinem PrisonBreak-Lord lösen und nativen Job EscortPrisonerToBed starten; keine neue Gefangennahme, keine Gesundheitsänderung oder Manipulation der Misshandlungswertung. Ein erreichbares Gefängnisbett ist erforderlich. Andere Gefangene, Diplomatie, AP23-Missionsbalance und freigegebene AP24-Texturen bleiben unverändert. Laufzeitabnahme und Kompatibilität mit Fremdmods ausstehend; siehe AP25_ACCEPTANCE.md.

## AP26 – optionale Genexperimente
Explizite Kompatibilität mit More Archotech Garbage (Continued), Gene Ripper (Defi) und Gene Remover Continued. Die vier Geräte MAG_ArchoGeneExtractor, MAG_ArchotechGeneRipper, GeneRipper und GeneRemover erben die bestehende Biotech-GeneExtractor-Verstoßwertung (aktuell 20 Punkte). Nur lebende menschliche Koloniegefangene bei Beginn eines Eingriffs in einem spielereigenen Gerät. Die tatsächliche genetische Behandlung bzw. ein tödlicher Vorgang wird erfasst, kein bloßes Einlegen. Tödlicher Abbruch des Defi-Rippers zählt; nichttödlicher Abbruch wie bei bisheriger Biotech-Regel nicht. Die Identität desselben Vorfalls wird über den bestehenden Experiment-Schlüssel und verschachtelte Aufrufe dedupliziert. Keine Fremdmod-Abhängigkeit, keine Änderung der Geräte, vanilla-Strafen, sonstigen Mechaniken oder AP24-Grafiken. Die beiden älteren Fremdmods deklarieren nur 1.6, ihre tatsächliche Laufzeit unter 1.7 bleibt zu testen.

## AP27 – automatische Führung und Verantwortung
Die drei dienstältesten erwachsenen, freien menschlichen Kolonisten einschließlich Karawanen/Transportern bilden anhand des nativen gespeicherten Koloniemitgliedschaftsrecords die Kandidaten. Bewertung 50% Dienstzeit relativ zum ältesten Kandidaten, 25% Sozial (0–20), 15% Marktwert relativ zum höchsten Kandidaten, 10% Intellekt (0–20). Gleichstand: längere Dienstzeit, danach stabile Pawn-ID. Bei offenen Verstößen bleibt der verantwortliche Pawn fest; manuelle Auswahl entfällt. Das bestehende 10-Tage-Fenster gilt bis zur Auslösung; bei 100 Punkten werden die offenen Punkte gesperrt statt vorzeitig verbraucht. Echte native Verbannung tilgt alles, Tod lässt abgerundete Hälfte offen; nach bestätigter Auslieferung/Festnahme Tilgung. Keine Rückzahlung bereits abgezogener Gunst (bestätigte freiwillige Auslieferung behält bestehende +20). Wiederaufnahme eines Verbannten stellt die durch Verbannung erlassenen Punkte wieder her. Laufende AP26-Ziele bleiben; historisch bereits verbrauchte Punkte können nicht eindeutig rekonstruiert werden. Native feindliche Fraktionsanführer werden vor Annahme und Erstspawn nochmals validiert. UN_Commander mit identischem Kampfwert und vorhandener Ausrüstung/Grafik, als künftiger nativer UN-Anführer und ein Einsatzkommandant je explizitem UN-Angriff/gezielter Festnahme. Bestehende Anführer bleiben unverändert. Kein Eingriff in AP25/AP26 oder Texturen.
