# AP29 – Kontextabhängige gewaltfreie Festnahme

## AP29 – Kontextabhängige gewaltfreie Festnahme

Genehmigt: Das AP25-Gizmo und der separate Zielmodus entfallen vollständig. Ein nativer FloatMenuOptionProvider bietet „Gewaltfreie Festnahme (Name)“ / „Nonviolent arrest (name)“ ausschließlich beim Rechtsklick auf einen lebenden, stehenden eigenen Gefangenen im nativen PrisonBreak-Lord an, mit genau einem geeigneten steuerbaren menschlichen Kolonisten (eingezogen oder nicht). Bei fehlendem Weg, bereits reserviertem Ziel oder fehlendem erreichbarem Gefängnisbett ist der Eintrag deaktiviert und begründet. Andere Gefangene, Angreifer und kampfunfähige Ziele erhalten keinen Eintrag. Bestehende native Menüpunkte bleiben erhalten. Klick prüft die Voraussetzungen erneut und verwendet den unveränderten AP25-Job. Keine Änderung an Festhaltedauer, Widerstand, Reservierungen, Gefangenenstatus, Schaden, UN-Gunst, Spielstanddaten, Ausrüstung oder Grafiken. AP28 Fix ist die verbindliche Installationsbasis; keine Workshop-Veröffentlichung.

## Ingame-Abnahme (offen)
1. Einzelnen Kolonisten eingezogen bzw. nicht eingezogen auswählen: kein dauerhaftes UNA-Gizmo. Rechtsklick auf stehenden ausbrechenden eigenen Gefangenen: Eintrag vorhanden; native Angriffsoptionen bleiben.
2. Rechtsklick auf normalen, kampfunfähigen oder toten Gefangenen und feindlichen Angreifer: kein UNA-Eintrag. Mehrfachauswahl: kein UNA-Eintrag.
3. Ohne erreichbares Bett, blockierter Weg, bereits reserviertes Ziel: deaktivierter Eintrag mit zutreffender Begründung; kein Auftrag. Ziel ändert sich nach Öffnung: Auftrag wird wie zuvor erneut validiert.
4. Erfolgreicher Auftrag: 300 Ticks Festhalten, natürlicher Widerstand, keine eigenen Angriffe, nur ausgewähltes Ziel verlässt PrisonBreak-Lord, nativer EscortPrisonerToBed. Abbruch und Save/Load wie AP25.
5. Native 1.6 und 1.7; Modkombination mit Rechtsklick-/Kampfmodifikationen separat im Spiel prüfen. Keine Ingame-Freigabe durch Build oder statische Prüfung.
