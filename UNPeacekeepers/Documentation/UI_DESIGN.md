# UI-Design und technische Zuordnung

## Gemeinsames System
`Source/UNTheme.cs`: `UNTheme` (Farben, Abstände, Emblem, GUI-State-Scope) und `UNWidgets` (Fill, Frame, Panel, Label, Height, Button, Header, Slider, Checkbox, Progress, ColorText). Wiederverwenden und erweitern, nicht kopieren. Native Interaktion und Sounds bleiben zuständig. `Scope` stellt GUI.color, backgroundColor, contentColor, Font, Anker und WordWrap wieder her; auch bei Ausnahmen. Schriftgrößen Medium für Titel, Small für Inhalt, Tiny nur für unwichtige Metadaten; reguläre Werte mindestens Small. Text messen statt fester Zeilenanzahl. Keine pro Frame neu erzeugten Texturen. Das tatsächliche Theme ist in `UI_THEME.json` gespiegelt; JSON dient Menschen und Entwicklungswerkzeugen, nicht der Laufzeit.

## Oberflächen und zuständige Dateien
| Bereich | Ziel und belegter Stand | Pfad relativ zu UNPeacekeepers/ |
|---|---|---|
| UN-Zentrale | Hellere blau-graue Kopfzeile mit Emblem, Statuskarte, echte Gunst- und Missionsdaten, 4/2-Spaltennavigation, scrollbarer Inhalt; nominal 900 × 800 | `Source/UNCentralWindow.cs` |
| Lokaler Funkanlagenzugriff | Ein eigenes Gizmo; lokal ohne Strom oder Bedienpawn erreichbar | `Source/UNConsole.cs` |
| Tatsächlicher Funkkontakt | Nativer Fraktionsdialog mit UN-Kopf, Gesprächsführer und Gunst; ursprüngliche Optionen und Sperren | `Source/UNContact.cs` |
| Mod-Einstellungen | Gemeinsames scrollbares Settings-Layout in beiden Zugängen; Schwierigkeit/Einsatzstärke und Benachrichtigungen/Zusatzaufträge getrennt | `Source/UNSettings.cs`, `Source/UNConsole.cs` |
| Missionsübersicht | Laufende und angebotene Einsätze getrennt; Status, Beschreibung, Details, Sperrgrund und Aktionen; responsive Schaltflächen | `Source/UNMissionManager.cs`, Klasse `Dialog_UNMissions` |
| Native Questanzeige | Native Oberfläche unangetastet; konsistente UN-Texte und Zeitdarstellung | `Source/UNQuestDisplay.cs`, QuestParts in Missionsdateien |
| Briefe | Native Briefleiste und Fensterrahmen; neue UN-Briefe mit Übertragungskennung und Priorität | `Source/UNNotice.cs`, `Source/UNMissionManager.cs` (`UNSupplementLetter`) |
| Aktionsicons | Funk, Lieferung, Personenübernahme, Einsatzort schließen; gecachte 64×64-Symbole, Fallback auf TexButton.Info | `Source/UNActionIcons.cs`, `Source/UNConsole.cs`, `Source/UNMissionSites.cs` |
| Missionsaktionen | Kontext-Tooltip plus vorhandene Auftragsbeschreibung, echte Sperrbedingungen; keine Veränderung der sicheren Kartenentfernung | `Source/UNMissionSites.cs` |
| Waffen-/Schildbedienung | Native Aktionsicons, Tooltips und Cooldowns behalten; vorhandene UN-Grafiken nutzen | `Source/UNLiberation.cs`, `Defs/AbilityDefs/UN_DeployShield.xml`, `Defs/ThingDefs/UN_AbsoluteLiberation.xml`, `Defs/ThingDefs/UN_Equipment.xml` |
| Lokalisierung | DE/EN, keine festen Bedienlabels im C#-Code | `Languages/German/Keyed/UN_UI.xml`, `Languages/English/Keyed/UN_UI.xml` und vorhandene weitere Keyed-Dateien |

## Navigation und Hierarchie
Die vier vorhandenen Reiter Übersicht, Gefängnis, Verlauf, Regelwerk beibehalten; keine neuen Haupttabs. Übersicht: zentrale Gunst, Berechtigungen, Intervention, Bewährung, Ultimatum, Inaktivität, aktive Aufträge und Verbrechenspunkte. Gefängnis: tatsächlicher Gefangenenstatus und Prüfungen, Umwelt; Verlauf: Journal und Zahlungsinformationen gemäß Code; Regelwerk: vorhandene Regeln. Maßgeblich sind aktuelle Daten aus den existierenden Komponenten, keine Beispieldaten als echte Werte. Hauptfenster nicht modal, verschiebbar. Lokaler Zugriff und tatsächlicher Funkkontakt bleiben getrennt.

Missionskarten: Titel → Status/Rang → Beschreibung → konkrete Fortschritts- und Zielinformationen → Sperrgrund → tatsächlich verfügbare Aktion. Bestätigung bei Missionsabbruch; Annahmebedingungen weiterhin beim Ausführen prüfen. Aktive und angebotene Aufträge nicht vermischen. Keine Ersatzdarstellung für das native Questbuch erzwingen.

## Widget- und Symbolregeln
Matte hellere Blau-Grau-Panels mit deutlich erkennbaren Rahmen; Primäraktion UN-Blau mit weißem Text, ausgewählt Cyan-Rand und Unterstrich mit weißem Text. Sekundärtexte hellgrau; Statusfarben aufgehellt. Hover dezent, gesperrt mit erklärendem Text. Textgröße und Buttonhöhe aus Inhalt/Theme ableiten; auf engen Flächen Aktionen umbrechen oder untereinander setzen. Keine echten Signalstärken oder Fortschritte erfinden. Genaue Werte und Zustände sichtbar, nicht nur Farbe.

Symbolsprache: Antenne = Funk, Paket = Lieferung, Personen = Übernahme, Ausgang = Einsatzort schließen. Umschlag für Nachrichten, Liste für Missionen, Zahnrad für Einstellungen, Schild für Schutz und Schloss für Sperre sind Referenzmetaphern für künftige berechtigte Erweiterungen, keine zusätzlich implementierten Gizmos. Gleiche Silhouette/Raster, lesbar in kleinen Größen. Vorhandene native Schild- und Waffenaktionen werden nicht ersetzt.

## Grenzen und Abnahme
Native Brief- und Fraktionsfenster, Auswahlmenüs, Questbuch, Schild-/Waffen-Gizmos wurden bewusst nicht vollständig neu gestaltet. Kein globaler Skin. Die früheren Schemazeichnungen sind keine Screenshots des Spiels. Die sechs Implementierungsphasen sind kompiliert; Laufzeitdarstellung, kleine Fenster, Skalierung, Kontrast, Scrollen, Eingaben, Mehrfachauswahl und Modkompatibilität sind noch im Spiel zu prüfen.

Die verbindlichen Farbwerte stehen in UI_THEME.json. Kontrastziel: 4,5:1 für normale Texte. Hover darf den Textkontrast nicht unter das Ziel drücken. Die tatsächliche Darstellung (auch native Briefe, Fraktionsdialoge und UI-Skalierung) im Spiel abnehmen.
