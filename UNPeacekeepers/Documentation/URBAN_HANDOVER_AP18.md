# AP18 – Städtischer Übergabepunkt (CBF optional)

## Ziel und Grenzen
Alle neu generierten temporären UN-Einsatzkarten verwenden eine erreichbare städtische Übergabezone, soweit das Terrain und vorhandene Bebauung dies erlauben. Die bestehenden sieben Missionsarten, AP15-Symbol, AP17-Gegnergrenze, Ziele, Fristen, Belohnungen, Funkannahme und sichere Kartenentfernung bleiben erhalten. Bereits generierte Karten, Heimatkarten und bereits bestehende fremde Siedlungen (gelegentliche Lieferung direkt an Siedlung) werden nicht umgebaut. Kein zusätzlicher Save-Schlüssel. Kein neues Asset.

## Mit Custom Base Framework
Optionale XML-Integration unter MayRequire="EvilEyeGuy.CustomBaseFramework": CBF_Base_Faction, CBFSiteExtension und festes mitgeliefertes CBF_Plan_City (moderne Stadt). Eine eigene optionale RuinDef mit occupation None, geringem Gebäudeschaden, ohne zusätzliche absichtliche CBF-Garnison oder Feuer; Missionsgegner werden weiterhin durch UN-Missionslogik erzeugt. Wenn CBF oder ein anderer Kartengenerator eine bebaut wirkende Karte liefert, sucht die UN-Logik eine freie erreichbare Fläche nahe der Bebauung. Keine vorhandenen Gebäude, Items oder Pawns werden zum Zweck des UN-Aufbaus gelöscht. Kein globaler Patch am CBF-Generator, keine feste DLL-Referenz und keine Pflichtabhängigkeit.

Die öffentlichen CBF-Dokumente beschreiben den CBF-Kartengenerator, Site-Erweiterung, feste Planwahl und RuinDef. CBF-Beispielquests verwenden zusätzlich QuestNode_CBFSite; unsere bestehenden UN-Quests werden dynamisch per SiteMaker erstellt. Ob CBF diese SiteExtension bei diesem direkten Erzeugungsweg in jeder Version automatisch auswertet, ist noch nicht durch einen Ingame-Test nachgewiesen. Falls CBF keine Stadt liefert, übernimmt die eigene Rückfalllogik. AP18 bindet die mitgelieferte Stadtvorlage ein; eine garantierte automatische Auswahl beliebiger persönlicher CBF-Vorlagen ist nicht implementiert. Die persönlich installierten Vorlagen wurden nicht zur Verfügung gestellt.

## Ohne CBF oder ohne gelungene externe Kartengenerierung
Der eigene C#-Code nutzt ausschließlich RimWorld 1.6 APIs. Alle optionalen CBF-Definitionen/Verweise sind bedingt. Auf einer freien Karte baut er eine gepflasterte Übergabezone, bis zu acht Gebäude-/Ruinenblöcke (zwei offene Eckruinen), Straßen und Deckung aus Standardmaterialien. Grundstücke werden auf freien, tragfähigen, erreichbaren Zellen geplant. Die vorhandene Geografie wird respektiert. Bei dicht bebauten Karten können kleinere geeignete freie Straßenbereiche gewählt werden; bei extrem wenig Platz wird nur so viel gebaut wie sicher möglich. Wenn überhaupt kein erreichbarer freier Übergabepunkt gefunden wird, technischer Missionsabbruch statt zerstörerischem Umbau.
Kein eigenes neues Shuttle-Regelwerk: offene Flächen werden bevorzugt, native sichere Landeplatzsuche bleibt maßgeblich; die tatsächliche Abholroute (insbesondere Heimkolonie) bleibt wie zuvor.

Medizin: früherer destruktiver Krankenhausbau entfernt. Eine 15×10 große optionale Station mit sechs bzw. zwölf Betten auf freien Grundstücken, zwei Reihen, gültigen Bettpositionen und erreichbarem Eingang. Bereits vorhandene medizinische Betten können einen zusätzlichen Bau überflüssig machen; keine Übernahme fremder Betten. Ist kein sicherer Platz vorhanden, wird keine Station erzwungen. Keine medizinischen Ziele geändert.

## Quellen
- CBF-Originalrepository: https://github.com/EvilEyeGuy/CustomBaseFramework-Mod
- Questintegration: https://github.com/EvilEyeGuy/CustomBaseFramework-Mod/blob/HEAD/Wiki/pages/Modding-Quests.html
- 1.6-Generator: https://github.com/EvilEyeGuy/CustomBaseFramework-Mod/blob/HEAD/1.6/Defs/CustomBaseFramework/Misc/CBF_MapGeneration.xml
- Stadtplan: https://github.com/EvilEyeGuy/CustomBaseFramework-Mod/blob/HEAD/1.6/Defs/CustomBaseFramework/PlanDefs/CBF_Plan_City.xml
- RuinDef: https://github.com/EvilEyeGuy/CustomBaseFramework-Mod/blob/HEAD/Wiki/pages/RuinDef.html

## Abnahme (offen)
1. Ohne CBF, mit unverändert erforderlichen Harmony/VEF: RimWorld neu starten, keine XML-/Type-Load-Fehler, neuen medizinischen Einsatz öffnen: Stadt/Platz, Straßen, Gebäudeflächen, Betten, Wege und Karte fotografieren.
2. Mit CBF (gleiche RimWorld-Version): neuen Einsatz auf normalem Gelände und schwieriger Karte öffnen. CBF-Stadt vorhanden? Platz innerhalb der Bebauung, keine abgerissenen Gebäude. CBF-Log und Player.log prüfen. Falls CBF nichts erzeugt, Rückfallstadt testen.
3. Eigene CBF-Vorlagen/weitere Kartenmods separat testen; bei vorhandener Stadt bleibt ihre Bebauung maßgeblich. Keine Änderung fremder Siedlung beim normalen Handel oder Liefern.
4. Save/Load, Wiederbesuch, alle Missionsarten, AP17 bei reichster Kolonie, keine doppelten Gebäude oder Gegner, sichere Entfernung.
5. Native Landeplatzsuche bei tatsächlichen Shuttle-Einsätzen testen. Keine behauptete Landegarantie in engen Städten.
6. Mac M3: Generierungszeit und Log mit/ohne CBF; CI prüft Regeln, XML und Kompilierung, startet aber kein Spiel.
