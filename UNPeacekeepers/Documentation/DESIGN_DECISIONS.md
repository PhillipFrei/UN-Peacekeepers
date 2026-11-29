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
Die ursprüngliche UI-Spezifikation und Chat-Vorschauen waren Entwürfe. Der Code implementiert sechs UI-Phasen, nicht jede denkbare eigene Oberfläche vollständig. Insbesondere native Rahmen, Auswahlmenüs und Schild-/Waffenaktionen bleiben bewusst nativ. Kleine Fenster, Textdarstellung, UI-Skalierung und Interaktion mit anderen Mods sind im laufenden Spiel noch zu prüfen. Dokumentationsintegration ist keine Beauftragung, diese offenen UI-Punkte jetzt umzusetzen.

## Quellen
Original `UI_DESIGNSPEZIFIKATION.md`, `UI_THEME_VORSCHLAG.json`, `IMPLEMENTIERUNG_UND_TESTS.md` aus dem Design-Übergabepaket; aktuelles Quellarchiv insbesondere `docs/UN-UI-design.md`, `Source/UNTheme.cs`, `Source/UNNotice.cs`, `Source/UNActionIcons.cs`, `Source/UNMissionManager.cs`; vorheriges und aktuelles `UEBERGABE.md`; finale Assetmanifest-Datei aus Paket 02. Quellen gelten als Standbelege, nicht als Ersatz für den jeweils aktuellen Code.

## Neue freigegebene Entscheidungen
- Absolute Liberation: Zielreichweite 30–120 Felder, mindestens fünf Felder Abstand zwischen Waffenbenutzer und jeder geplanten Explosionsfläche beim Abschuss, auch für NPCs; Ziel- und Nachladezeit jeweils 4,5 Sekunden vor Modifikatoren. Neun Raketen, Einschlagraster und Sichtlinienregeln bleiben unverändert. Keine Immunität nach dem Abschuss.
- Lesbarkeit: helleres zentrales Theme, weißer Text auf aktiven Schaltflächen, hellgraue Zusatztexte, größere Standardbuttons und Kopfzeile, gut unterscheidbare Statusfarben. Native Eingabe bleibt erhalten. Ingame-Abnahme ausstehend.
