# UN Peacekeepers – Oberflächen

Gestaltung gemäß [DESIGN_MASTER.md](DESIGN_MASTER.md) vom 1. Dezember 2026.

| Oberfläche | Darstellung und Bedienung | Quellpfad unter Source |
|---|---|---|
| UN-Zentrale | Übersicht, Gefängnis, Verlauf und Regelwerk. Gunst, Berechtigungen und aktive Aufträge. Laufende Aufträge öffnen direkt die ausgewählte Quest. Funkhinweis erklärt den Zugang zu neuen Aufträgen. | `UNConsole.cs`, `UNCentralWindow.cs` |
| Funkanlage | Native Fraktionsverhandlung mit Hilfsaktion und verknüpften Angebotsknoten. Annahme aus diesem Dialog prüft erneut Pawn, Interaktionszelle, Betriebszustand der Anlage und die vorhandenen Vertragsregeln. Vanilla beendet den Funkauftrag nach Öffnen des Dialogs. | `UNContact.cs`, `UNRadio.cs`, `UNMissionManager.cs` |
| Questbuch | Dunkelblauer Inhaltsbereich für UN-Aufträge mit Auftrag, Status, Frist, echtem Fortschritt, Belohnung und nächstem Schritt. Ziele über die native Navigation. Laufende reguläre und freiwillige Missionen können nach nativer Bestätigung abgebrochen werden. Offene Verträge zeigen den Funkhinweis. | `UNQuestDisplay.cs`, `UNMissionSites.cs`, `UNMissionManager.cs`, `UNSupplyOrders.cs`, `UNUltimatum.cs` |
| Briefe | Nativer Briefstapel und native Auswahlfenster mit dunklem Inhaltsbereich und akzentuierten Abschnitten. Neue Vertragsannahmen erzeugen eine Kurzmeldung. Optionale Angebote behalten Ablehnen, Postpone und Verweis ins Questbuch. | `UNNotice.cs`, `UNNativeDialog.cs`, `UNMissionManager.cs` |
| Diplomatische Delegation | Nativer Entscheidungsbrief in der Briefleiste mit vorhandenem UN-Emblem. Unterzeichnen, Ablehnen, später entscheiden und gültiger Sprung zur Delegation. Entscheidung und beobachtete Gunständerung bleiben im nativen Archiv; der gespeicherte Zustand verhindert Wiederholung. | `UNConvention.cs` |
| Mod-Einstellungen | Scrollbare Blöcke für Friedenssicherung, militärische Interventionen und Kommunikation. Native Regler und Checkboxen, Prozentwerte, Beschreibungen und Reset. | `UNSettings.cs`, `UNConsole.cs` |
| Gizmos, Tooltip und Zielmodus | UN-Zentrale, Lieferung, Übernahme, Einsatzort-Bereinigung, existierende Ausrüstungs- und Schildaktionen. Aktuelle Anforderungen ergänzen die native Anzeige. Waffen-Zielvorschau und vorhandene Symbole bleiben erhalten. | `UNActionIcons.cs`, `UNMissionSites.cs`, `UNLiberation.cs` |
| Legacy-Lieferungen und Ultimatum | Laufende Aufträge erscheinen im Questbuch. Bereits verfügbare Lieferaktionen bleiben im Funkdialog, Anführerauswahl in der Zentrale. | `UNSupplyOrders.cs`, `UNUltimatum.cs`, `UNQuestDisplay.cs` |

`UNTheme` und `UNWidgets` führen Palette, Typografie, Maße und dynamische Texthöhen zusammen. Die nativen Brief- und Funkfenster behalten ihre native Ein- und Ausgabemechanik. Bei besonders knappen Fenstermaßen hat der native Inhaltsraum Vorrang vor zusätzlichem Innenabstand. Gespeicherte Briefe behalten ihren ursprünglichen Text.

Die Ingame-Testmatrix umfasst enge Auflösungen, UI-Skalierung und lange DE-/EN-Texte, native Sprungziele, Modkombinationen und Spielstände.

## AP 7 – Einheitliche Oberflächen
Übersicht priorisiert Gunst, Einsatzanzahl, Berechtigungen und Links aktiver Quests vor Handlungsbedarf und Detailstatus. Bei schmalen Tabellen werden Werte untereinander dargestellt. Die Funkverhandlung bleibt nativ; Dienste, Bedingungen und Sperrgründe sind gegliedert, ursprünglicher Gruß bleibt erhalten. Bei Funkknoten wird der native verfügbare Inhaltsraum nicht verkleinert. Die drei bestehenden Einstellungsoptionen haben direkt sichtbare Erläuterungen; keine neuen Einstellungen. Native Tooltips für bestehende Aktionen zeigen konkrete Anforderungen, aktuelle Gunst und gegebenenfalls Sperrgrund. Keine neuen Icons oder Änderungen an der Waffen-Zielvorschau. Die konsolidierte Dokumentation steht in RELEASE_ACCEPTANCE.md; Ingame-Abnahme weiterhin offen.

AP8: Fehlerhafte Sprungzielauflösung wird abgefangen, ohne den nativen Dialog durch ein Ersatzfenster zu ersetzen. Der Abschlussstand enthält weiterhin alle vier Reiter und die bestehenden Aktionssymbole. Die Abnahme erfordert echte Ingame-Tests.

## AP10 – tatsächliche Darstellung
Ersetzt die bisherige bedingte Briefkopf-/Hintergrundbehandlung. Positiv identifizierte UN-NodeTree-Fenster verwenden den nativen Rahmen und die originale DiaOption-Aktivierung; eigener gemessener UN-Inhalt mit Titel und Emblem, klaren Absätzen, Medium-Überschriften, weißen Labels, semantisch farbigen Werten und zentrierten Tasten. Native Links und Sonderoptionen bleiben nativ. Kleine Fenster bzw. fehlende API-Referenzen fallen vor Zeichnung und Eingabe auf Vanilla zurück. Bei langen Inhalten getrennte native Text-/Aktionsscrollbereiche; bei kurzen keine erzwungene große Lücke. Zentralen-Reiter und Aktionen zentriert; Gunstgröße 1.55× Medium, kompakte Wertezeilen, Quest-/Settings-Abschnitte Medium. Keine globalen Text-Stilmutationen: eigene Kopie von Text.CurFontStyle. Laufzeit-/Kompatibilitätsprüfung offen, insbesondere andere Mods, die UN-Dialoginhalte ebenfalls patchen. AP11 Performance folgt separat.
