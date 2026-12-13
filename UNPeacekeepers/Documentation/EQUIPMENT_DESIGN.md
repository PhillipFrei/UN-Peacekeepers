# Visuelle Ausrüstungsgestaltung

Maßgeblich sind die tatsächlich freigegebenen Installationsressourcen des letzten Pakets `UN_Peacekeepers_v0.3.6-alpha_Ausruestung-Kernbelohnungen.zip`, nicht ältere GitHub-PNGs oder unveröffentlichte Konzeptbilder. Die exakten Ressourcenpfade und SHA256-Hashes stehen in `APPROVED_ASSETS_SHA256.json`. Diese Datei ist eine dokumentarische Momentaufnahme und ersetzt nicht die CI-Manifeste.

## Bestehende Formensprache
- UN-Armor/UN-Helmet: schwarze/dunkle Platten, blaue Schultern, weiße UN-Abzeichen, cyanfarbene Leuchtelemente. Schwere, technologisch fortgeschrittene, einheitliche UN-Ausrüstung.
- UN-Peacekeeper (Ladungsgewehr): vorhandene freigegebene Waffentextur erhalten; bei neuen Ausrüstungsentwürfen konsistente UN-Farb- und Materialsprache verwenden. Keine neue Gewehrgestaltung aus älteren Konzeptgrafiken ableiten.
- UN-Absolute Liberation: blau-graues Gehäuse, UN-Emblem, neun Mündungsöffnungen. Die neun seitlichen leuchtenden Punkte wurden ausdrücklich entfernt. Freigestellter Spielsprite, vorhandene separate Raketentextur. Nicht mit dem früheren Showcase verwechseln.
- Schild: vorhandener Schildemitter und UN-Icon, native Spielbedienung beibehalten. Kein neues Schild- oder Waffenbild aus der UI-Palette erzwingen.

## Assetpfade (relativ zu UNPeacekeepers/)
| Ressource | Pfad / Zuordnung |
|---|---|
| Rüstungsansichten | `Textures/Things/Pawn/Humanlike/Apparel/UNArmor/UNArmor_{Male,Female,Thin,Hulk,Fat}_{east,north,south}.png` – 15 tatsächliche Dateien |
| Helm getragen | `Textures/UN/Helmet_{east,north,south}.png` – 3 Dateien |
| Inventargrafiken | `Textures/UN/Armor.png`, `Textures/UN/Helmet.png` |
| Gewehr | `Textures/UN/Rifle.png` |
| Raketenwerfer | `Textures/UN/AbsoluteLiberation.png` |
| Raketentextur | `Textures/UN/LiberationRocket.png` |
| Schildemitter | `Textures/UN/ShieldEmitter.png` |
| UN-Emblem | `Textures/UN/Icon.png` |
| Bestehender Waffensound | `Sounds/UN/Peacekeeper_Crack.wav` |

Die ursprünglichen 20 Rüstungs-/Helm-PNGs sind im finalen Paket bewusst andere Dateien als in der CI-Base. Alle übrigen sechs Ressourcen sind unverändert. Nur freigegebene Dateien nutzen, keine automatische Neugenerierung. Im Repository vorhandene ältere Grafikversion ist keine neue Designentscheidung. Siehe Übergabepaket 02 für Overlay und geprüften Finalizer, Paket 03 für die tatsächlichen Ressourcen und historischen Konzepte.

## Zuordnung zum Spiel
Defs und TexPaths in `Defs/ThingDefs/UN_Equipment.xml`, `UN_AbsoluteLiberation.xml`, `UN_StationaryShield.xml`, `Defs/AbilityDefs/UN_DeployShield.xml` und `Defs/SoundDefs/UN_Sounds.xml`. Freigabe und Einsatzlogik sind getrennt von der visuellen Gestaltung. Bestehende DefNames, Rezepte und Kampfwerte bei rein visuellen Änderungen nicht ändern. Kein neues Modell, keine neue Ressource oder Mechanik durch dieses Dokument angeordnet.

Bei ausdrücklich beauftragten neuen Grafiken: erst Konzept und freigegebenen Sprite unterscheiden; Transparenz, passende Skalierung, Silhouette, vorhandene TexPaths und bei Kleidung alle benötigten Körper-/Richtungsvarianten prüfen. Im Spiel prüfen (Tragen, Boden, Inventar, UI-Skalierung, Bodytype-Kompatibilität). Die letzte Grafik- und UI-Version ist noch nicht im laufenden Spiel abgenommen.

Die überarbeitete UI-Palette ändert keine Ausrüstungs- oder Waffentexturen. Die freigegebene Änderung der Liberation-Reichweite und Zeiten ist in DESIGN_DECISIONS.md dokumentiert.


## AP28 – Commander-Ausrüstung und Truppenorganisation

Genehmigt: 15 Standard-Rüstungstexturen nach Originalmasken v1.0 korrigieren; getrennte Commander-Rüstung (15 Ansichten), Helm (3 Ansichten) und Inventargrafiken aus Commander-work.zip. Geschlossene Rüstung gegen naked, naked_shirts und fur_shirts prüfen. Keine Originalspielgrafiken in GitHub/Mod. AP27-Grafikbasis bleibt maßgeblich; separate verifizierte Grafiküberlagerung für das finale Installationspaket. Commander-Körper und -Helm: Sharp 360 %, Blunt 150 %, Heat 180 %; sonstige Statwerte unverändert. Fertigungsmaterialien ×1,5, Kerne unverändert, 3 Komponenten auf 5 gerundet; bestehende Fertigungsgenehmigung, Exklusivität und +150 kg Cargo erhalten.
UN_DeployShield nur an getragener UN_CommanderArmor; Helm allein und Standardrüstung gewähren keinen Schild. Aktivierungsschutz auch bei Altspielständen; native temporäre Fähigkeit, bestehender Schild und Cooldown unverändert. Kontrollierte NPC-Nutzung nur in aktiver Kampfhandlung mit einem Ziel bis 24 Felder, kein erneuter Schild innerhalb des Feldradius, keine nichttödlichen Festnahmen.
Native pawnGroupMakers mit UN_Commander, UN_HeavySoldier und UN_Peacekeeper; gesonderter UN_Trader wird nicht als Soldat gezählt. Zentraler Postfix auf PawnGroupMakerUtility.GeneratePawns, exakte Quoten für neu erzeugte menschliche UN-Militärplätze: ceil(N/30) Commander (bei N>0), floor(N/10) Heavy, Rest Riflemen. Mechs, Tiere und zivile Händler nicht zählen. Keine Größen- oder Kampfwertsteigerung, keine zusätzliche zufällige Liberation-Verteilung, alle drei Kampfwert 70. Genfer Delegation 1/1/8; Sonderfall Festnahme: keine Heavy-Rolle, alle erhalten weiterhin Knüppel. Kein Nachspawnen, kein Umrüsten vorhandener Pawns, kein Verlegen des echten UN-Anführers. Native Schnittstellen anderer Mods profitieren; vollständig eigene Generatoren müssen separat geprüft werden. Keine Workshop-Veröffentlichung.
