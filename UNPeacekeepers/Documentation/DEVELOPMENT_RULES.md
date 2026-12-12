# Weiterentwicklung – Designregeln und Abnahme

## Verbindlicher Arbeitsrahmen
Deutsch, direkt, nachvollziehbar und ohne erfundene Daten. Nur den nächsten ausdrücklich erteilten Auftrag ausführen. Maßgeblichen Branch `release/0.3.6-alpha` und HEAD vor Änderungen prüfen, nicht auf historischem Archivzweig weiterentwickeln. Neue genehmigte Entscheidungen in dieser Dokumentation und gegebenenfalls den zentralen Theme-Tokens mitführen. Nicht jede neue Idee als bereits beschlossen dokumentieren. Keine ungefragten Mechanik-, Balance-, Grafik- oder ID-Änderungen.

Bei UI-Arbeit [DESIGN_MASTER.md](DESIGN_MASTER.md) anwenden und vorhandene Klassen wiederverwenden, GUI-Zustand zuverlässig wiederherstellen, Texturen cachen, Lokalisierung beider Sprachen und lange Texte berücksichtigen. Keine pauschalen Harmony-Patches für Vanilla/Fremdmods. Designänderungen verändern nicht Missionserfolg, Belohnungen, Fristen, Gefängnisregeln, Freigaben oder Kartenbereinigung. Native Funktionen, Hotkeys, Speicherschlüssel, Questverweise und Paket-ID erhalten. Keine unbestätigten Daten oder Screenshots vortäuschen.

## Prüfplan für Designänderungen
- [ ] Neue/überarbeitete UI verwendet UNTheme/UNWidgets bzw. native Funktionen mit UN-Textgestaltung.
- [ ] Gleiche Farbsemantik, lesbare Schrift, erkennbare Symbole und erklärter Sperrgrund; keine übermäßigen Leuchteffekte.
- [ ] Übersicht, Gefängnis, Verlauf, Regelwerk; Funkkontakt vs. lokaler Zugriff; Mod-Einstellungen über beide Wege.
- [ ] Missionsangebote, aktive Aufträge, Annahmesperren, Abbruchbestätigung, Zusatzquest-Briefe, Sprungziele und Questbuch.
- [ ] Erfolgs-, Warn-, Gefahr-, Informations- und Entscheidungsbriefe; Status, Fristen, tatsächliche Belohnungen, alte gespeicherte Briefe unverändert.
- [ ] Kleine/größere Fenster, verschiedene UI-Skalierungen, DE/EN, lange Texte, Scrollen, Hover/Disabled, leere Listen, viele Gizmos, Eingabe- und Mehrfachauswahl.
- [ ] Waffen/Schild: vorhandene native Aktionen und Icons, Cooldown und freigegebene Texturen; keine Änderung der Spielwerte.
- [ ] Relevante installierte Mods prüfen (historisch u. a. Scrollable Gizmos, RimHUD, Better Message Placement, Dubs Mint Menus und Quest-Erweiterungen, sofern vorhanden). Keine Konflikte ohne Test behaupten.
- [ ] RimWorld 1.6, Mac M3, keine unnötigen nativen Abhängigkeiten; Save-Kopie für Ingame-Tests.

## Auslieferung
GitHub-CI verwenden, nicht den Nutzer kompilieren lassen. Dokumentationsordner muss in jeder installierbaren ZIP enthalten sein. Vorhandenes `tools/package.py` nimmt alle Dateien unter `UNPeacekeepers/` außer `Source/` und `.pdb` bereits mit; die explizite Vollständigkeitsprüfung in tools/package.py umfasst die Designdokumente und RELEASE_ACCEPTANCE.md. Keine Dokumentationsdateien in Defs/ oder Languages/ legen. Dokumentation in Markdown/JSON benötigt keine DLL-Integration und keine neuen Defs.

Die CI-Base enthält ältere Rüstungs-/Helm-PNGs. Bis zur ausdrücklich genehmigten Synchronisierung im Repository exakt das freigegebene Overlay/den geprüften Finalizer aus Übergabepaket 02 verwenden. Deren Korrektur der 20 PNGs darf die Dokumentation oder die neue DLL nicht verändern. Nicht das veraltete 24-Asset-Skript für den ursprünglichen 26-Asset-Stand nutzen. Bei später genehmigten Änderungen Referenzmanifest und Prüfungen aktualisieren, nicht alte Hashes stillschweigend ignorieren.

Build und statische Prüfung sind kein Ingame-Test. Installierbare ZIP, Buildlink, tatsächliche Prüfergebnisse, bekannte Einschränkungen und eigenständig getroffene Entscheidungen angeben. Bei langem Chat aktualisierte vollständige Übergabe nach Zustimmung erstellen.

## Verbindliche Lesbarkeitsprüfung
Bei jeder Änderung Kontrast regulärer Texte auf ihren tatsächlichen Hintergründen einschließlich Hover prüfen (Ziel 4,5:1); Statusfarben nicht als einziges Signal. Aktive Schaltflächen behalten weiße Beschriftung. Normale Textgrößen statt Tiny für notwendige Daten. Native Fenster und Fremdmods nicht global umgestalten. Der explizit freigegebene Liberation-Reichweiten-/Zeitwechsel ist von der Regel gegen ungefragte Mechanikänderungen ausgenommen.

Funkannahme mit einem bestehenden Spielstand prüfen, einschließlich Entfernung, Stromverlust und Wechsel der Konsole. Ein zweiter Test prüft die Delegation vor der Entscheidung, nach dem Sprung und nach erneutem Laden. Die vollständige Laufzeitmatrix steht in `docs/v0.3.6-ingame-checklist.md`.

## AP8-Abschluss
Die ausgelieferte [RELEASE_ACCEPTANCE.md](RELEASE_ACCEPTANCE.md) enthält den vollständigen Abnahmeplan. Statische Prüfergebnisse und die endgültige ZIP-Prüfsumme müssen aus dem tatsächlich erfolgreichen GitHub-Run bzw. dem finalisierten Paket belegt werden. Eine Ingame-Freigabe bleibt bis zur dokumentierten Laufzeitprüfung offen. Keine Synchronisierung der 20 genehmigten PNGs ins Repository ohne ausdrückliche Genehmigung.

AP9 genehmigt genau ein zusätzliches Asset (Emblem, 27 insgesamt); die ursprünglichen 26 Hashes und das 20-PNG-Overlay gelten unverändert. Der Finalizer akzeptiert AP8 als Overlay-Quelle und verifiziert das neue Emblem aus der CI-Basis. Keine anderen Grafiken ändern.

AP15 genehmigt genau ein neues Weltkartenasset (28 insgesamt). Die vorherigen 27 Hashes, Preview und 20-PNG-Overlay bleiben exakt erhalten; Finalizer akzeptiert AP14 als Referenz. Kein neuer Weltgegenstand auf fremden Siedlungstiles.

AP16 genehmigt genau einen zusätzlichen Dateipfad (About/ModIcon.png, byteidentisch mit AP9-Emblem; 29 insgesamt). Bisherige 28 Hashes, Preview und 20-PNG-Overlay unverändert. AP15 ist eine gültige Overlay-Quelle.

AP18: CBF ist optionale Integration, kein verpflichtender modDependency- oder C#-Assembly-Verweis. Alle externen Definitionen müssen MayRequire-geschützt sein. Neue Kartengenerierung nur auf noch unbesuchten temporären UN-Einsatzkarten, vorhandene Gebäude bewahren, 29 geschützte Dateipfade und Preview unverändert. Ingame-Abnahme jeweils mit und ohne CBF.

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
