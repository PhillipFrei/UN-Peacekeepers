# AP28 – Commander-Ausrüstung und Truppenorganisation

Genehmigt: Standard- und Commander-Rüstung nach Rüstungsstandard v1.0; 15 Ansichten je Rüstung, Commanderhelm drei Ansichten, separate Inventargrafiken. Originalspielgrafiken bleiben privat. AP27 finale ZIP bleibt Grafikgrundlage, AP28 CI-Basis erfordert separate Grafiküberlagerung.
Commander-Körper und -Helm: Sharp 360 %, Blunt 150 %, Heat 180 %; übrige Werte unverändert. Fertigungsmaterialien ×1,5, Kerne unverändert, drei Komponenten auf fünf gerundet. Bestehende Fertigungsgenehmigung, Exklusivität, 150 kg Cargo.
UN_DeployShield nur bei getragener UN_CommanderArmor, native temporäre Fähigkeit; Schutz auch gegen stale Fähigkeiten aus Altspielständen. Native Schildwerte und Cooldown unverändert. NPC nur im Kampf mit Ziel bis 24 Felder, keine erneute Überlagerung innerhalb 4,8 Feldern, keine nichttödlichen Festnahmen.
Native pawnGroupMakers plus zentrale Normalisierung neu erzeugter UN-Militärplätze: ceil(N/30) Commander (bei N>0), floor(N/10) Heavy, Rest Riflemen. Händler, Tiere, Mechs zählen nicht. Alle Kampfwert 70; keine Erhöhung der Gesamtstärke, kein Nachspawnen, kein Umrüsten vorhandener Pawns. Genfer Delegation 1/1/8; Festnahmeeinsatz Commander, keine Heavy-Rolle, Knüppel unverändert. Echten UN-Anführer nicht verlegen. Andere Mods über native Gruppengenerierung; direkte Drittgeneratoren separat prüfen. Keine Workshop-Veröffentlichung.

## Ingame-Abnahme offen
- Alle fünf BodyTypes × vier Richtungen, Körper/Hemden/Fell, Bewegung, Zoom, Portrait; Standard-/Commanderhelm. Slender/Huge und weitere Render-Patches erst mit tatsächlichen Mods.
- Herstellen, An-/Ablegen, Inventar/Boden, Schild nur mit Commander-Körperrüstung, Standardrüstung/Helm/Altspielstand kann nicht aktivieren. Vorhandene Schilde laufen normal ab. NPC-Kampf/Cooldown/Überlagerung.
- Gruppen 1,2,3,9,10,20,30,31,60,100,200; feste Waffen, 70 Kampfwert, native Lords, keine zusätzliche Stärke; Raid, Verstärkung, Besuch, Settlement, Genfer Delegation, Hospitality, Festnahme; Mechs/Tiere/Handel. Save/Load, kein Auffüllen nach Verlust.
- Fertigungsgenehmigung und Exklusivität, Cargo 150 kg, manuelle Debug-Optionen. Frühere APs regressionsprüfen. Keine Ingame-Freigabe durch CI oder Maskenprüfung.
