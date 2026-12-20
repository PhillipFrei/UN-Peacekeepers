# AP37 – Entwickleraktionen (RimWorld 1.7)

Pfad: Einstellungen → Entwicklermodus aktivieren → auf einer geladenen Karte das Debug-Actions-Menü öffnen → UN Peacekeepers. Alle neun Aktionen sind ausschließlich im Entwicklermodus vorgesehen. Bei noch fehlender UN-Initialisierung die Simulation kurz laufen lassen. Die normale Herstellung, Missionsannahme, Strafwertung und KI laufen wie bisher.

| Aktion | Wirkung |
| --- | --- |
| Spawn soldier / Soldat erzeugen | Schütze, Schwerwaffensoldat oder Kommandant wählen; dann Spieler-/UN-Fraktion und Kartenzelle wählen. |
| Spawn squad / Trupp | Vier Soldaten (ein Kommandant, drei Schützen). |
| Equip existing pawn / Pawn ausrüsten | Vorhandenen Spieler-/UN-Pawn gemäß ausgewählter Rolle ausrüsten; alte Gegenstände behalten. |
| UN goodwill +10 | Gunst bis maximal +100 erhöhen. |
| UN goodwill -10 | Gunst bis minimal −100 senken. |
| Create UN mission | Gewünschten Missionstyp auswählen. Erzeugt ein zusätzliches, mit [Dev] gekennzeichnetes Angebot; keine normalen Slots ersetzen. |
| Trigger UN intervention | Sofortigen nativen UN-Angriff mit normaler Stärke und normaler Gruppenzusammensetzung bei Gunst ≤ −50 auslösen; regulären Folgetermin setzen. |
| Trigger UN ultimatum | Fehlende Test-Strafpunkte bis zur Schwelle 100 hinzufügen, ohne Gunstabzug, und normales Ultimatum gegen den zuständigen Kolonieanführer auslösen. Keine parallele Festnahme oder doppeltes Ultimatum. |
| Grant UN manufacturing | Dauerhafte Herstellungsfreigabe ohne die normale Wartezeit erteilen. |

Gunständerung über UNContact.ApplyPrisonGoodwill einschließlich Gunstjournal und normaler Schwellen. Keine Straferfassung allein durch diesen Debug-Befehl. Die Intervention benötigt eine geeignete Koloniekarte, feindliche UN und keine aktive Festnahme. Sie verändert Gunst nicht automatisch. Die Ultimatum-Aktion ergänzt echte gespeicherte Test-Strafpunkte und blockiert die Rehabilitation entsprechend den üblichen Regeln; das Ultimatum und die späteren Konsequenzen sind echt. Die Freigabe ist dauerhaft. Für Tests bitte Spielstandkopie benutzen.

Testangebote benutzen die gleiche Erzeugung und Annahme über die Funkanlage, normaler Missionsschwierigkeitsregler, Zielauswahl, Belohnung, Maximalzahl aktiver Hauptaufträge und Gunstgrenzen. Gewöhnlich (0) für Versorgung, Medizin und Evakuierung; fortgeschritten (+50) für Gefangenenrettung, Schutz und Intervention; Elite (+80) für Festnahme. Royalty für Missionen außer Versorgung. Keine künstlichen Anführer oder ungültigen Zielorte. Ein offenes Debug-Angebot pro Typ; native Questreferenz bleibt beim Laden erhalten. Bereits vorhandene reguläre Angebote bleiben unverändert.

## Abnahme auf einer Spielstandkopie

- Entwicklermodus ein/aus: neun Aktionen sichtbar nur im Dev Mode; alle drei Rollen, Fraktionen, Trupp und Ausrüsten prüfen.
- Gunst +10 und −10, Randwerte −100/+100, ab −50 Feindschaft und darüber Abklingen; Journal und Strafpunkte vergleichen.
- Sieben Missionstypen, mit/ohne Royalty, ohne geeigneten Anführer, ohne Zielort, bei zu geringer Gunst, mit fünf aktiven Aufträgen. Testangebot speichern/laden und annehmen. Reguläre Slots, Missionen und Belohnungen bleiben erhalten.
- Intervention bei −49 ablehnen; bei −50 und −100 native Ankunft, Storyteller-Stärke, neue Folgetermine und 80/20-Regel prüfen. Keine doppelte Festnahme.
- Ultimatum bei 0/50/100 Punkten, fehlendem Kolonisten oder laufender Operation. Gunst vor/nach unverändert, echte 3-Tage-Frist, Ergebnispfade und Save/Load prüfen.
- Herstellungsfreigabe bei niedriger Gunst, erneutes Ausführen, Forschung, Rezepte und Save/Load prüfen; normale 15-Tage-Freigabe unverändert.
- AP36 Gefangenenrekrutierung und alle AP34 Kampf-KI-Regeln regressionsprüfen.

Die 1.6-DLLs bleiben wie bei AP35/AP36 unverändert; die neuen Aktionen sind nur im 1.7-Build.
