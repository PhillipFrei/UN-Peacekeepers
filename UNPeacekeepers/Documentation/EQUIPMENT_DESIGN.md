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
