# AP20 – exklusive UN-Ausrüstung, manuelle Soldaten und +150 kg

Zielversion des Nutzers: RimWorld 1.7, lokal 1.7.5028 rev893. Zusätzlicher 1.6-Build.
Basis: `test/ap19-rimworld-1.7`, Commit `af722e0a3305aa63d0bdd0a5ec5a651b40abea50`.
Entwicklung: eigener Branch `feature/ap20-exclusive-equipment`. Kein Steam-Upload.

## Installation / Installation
Spiel vollständig schließen. Den bisherigen Ordner UNPeacekeepers durch den gleichnamigen Ordner dieser ZIP ersetzen, nicht darüberkopieren. Nur eine Modkopie aktivieren; Harmony und Vanilla Expanded Framework weiterhin erforderlich. Bestehende Spielstände vorher sichern. Keine Neukompilierung nötig. LoadFolders.xml lädt unter 1.7 ausschließlich die DLL in 1.7/Assemblies, unter 1.6 die DLL in 1.6/Assemblies. Keine alte DLL in einem gemeinsamen Assemblies-Ordner zurücklassen.

Close the game, replace the previous UNPeacekeepers folder with the same folder from this ZIP, and enable only one copy. Keep the existing Harmony and Vanilla Expanded Framework dependencies. Back up your save. Version-specific loading selects one UNPeacekeepers.dll; never retain an old root Assemblies DLL.

## Genehmigte Änderungen / Approved changes
- Nur UN_PeacekeeperArmor, UN_PeacekeeperHelmet, UN_ChargeRifle und UN_AbsoluteLiberation werden aus Handel und allgemeinen Zufallspools ausgeschlossen. Herstellung nach bisheriger Freigabe und explizite Gegenstandserzeugung der UN bleiben möglich. Gegenstände im Spielstand, am Boden, in Inventaren und an vorhandenen Pawns werden nicht gelöscht. Auch vorhandene Händlerware wird aus der Handelsauswahl ausgeschlossen. Keine Migration und kein Entfernen von Eigentum.
- Zwei zusätzliche manuelle PawnKinds: UN_ManualRifleman und UN_ManualHeavy, vollständige Rüstung, Helm, Gewehr bzw. Liberation. Schildfähigkeit stammt weiterhin vorübergehend von der getragenen Rüstung. Keine dauerhafte zusätzliche Fähigkeit. Die beiden Kinds sind keine Fraktionsgruppen-Einträge und sind aus zufälligen Kampfgruppen und Streuung ausgeschlossen. Ein fremder Fraktionsgenerator, der sie dennoch anfordert, erhält stattdessen den regulären Grundtyp seiner Fraktion.
- Debug Actions → UN Peacekeepers: Schütze, Schwerwaffensoldat, Trupp (drei Schützen und ein Schwerwaffensoldat), vorhandenen Pawn ausrüsten. Beim Erzeugen Spieler- oder aktive UN-Fraktion wählen, dann eine begehbare Stelle anklicken. Ohne aktive UN-Fraktion wird diese Option deaktiviert, keine neue Fraktion erzwungen. Ausrüsten eines vorhandenen Spieler-/UN-Pawns erhält dessen Fraktion, Eigenschaften und bisherige Gegenstände; ersetzte Ausrüstung landet im Inventar. Ungeeignete Pawns werden abgewiesen.
- Pawn Editor optional: Menschen → Hinzufügen → PawnKind → UN-Schütze (manuell) oder UN-Schwerwaffensoldat (manuell); zuvor Spieler- oder UN-Fraktion auswählen. Native Liste und GeneratePawn-Aufruf geprüft; keine DLL-Referenz und keine Pflichtabhängigkeit. Die installierte Pawn-Editor-Version fügt neue Figuren zunächst über ihre eigene Welt-Pawn-Verwaltung hinzu; deren Platzierungsfunktion verwenden oder direkt die UN-Debug-Aktionen für Kartenspawn nutzen. Ausrüstungs- und Startspielverhalten im Spiel noch abnehmen.
- Getragene UN-Rüstung: additiv genau +150 kg zu MassUtility.Capacity. Inventar und Karawanen nutzen diesen gemeinsamen Pfad; keine zweite Addition im Karawanenrechner. Inventarrüstung zählt nicht, Ablegen entfernt den Bonus sofort bei der nächsten Berechnung. Native grundsätzliche Tragfähigkeit bleibt Voraussetzung. Der bisherige +75-Stat für Tragen in den Händen bleibt unverändert: Er misst keine Frachtkilogramm.

English: the four UN equipment defs are unavailable for ordinary trade/random distribution. Saved items are retained, including hidden old trader stock. The two manual kinds and four debug actions supply full gear without changing mission generation. A manual squad is three riflemen and one heavy soldier. Replaced gear is kept in inventory. Worn UN armor adds 150 kg once to the shared inventory/caravan mass-capacity calculation; armor in inventory grants no bonus. Pawn Editor is optional and uses its normal kind list and placement behavior.

## Nachgewiesene APIs
Tatsächliche Implementierungen aus zugänglichen Spiel-DLLs gelesen, nicht nur vermutete XML-Felder übernommen:
- 1.6 Assembly-CSharp.dll aus vorhandenem Referenzpaket: SHA256 `6d06b881d59cb54d05b674e8631fa2e8b1629dc8b8dd294a5bcc928f1e5d2148`.
- Installierte 1.7.5028 Assembly-CSharp.dll: SHA256 `4957abfe8a95520371d3559cda67308e31442277b2a5bbe659410ea8250fdbeb`.
- ThingDef.tradeability, generateAllowChance und thingSetMakerTags vorhanden; `canBeSpawningInventory` fehlt in beiden Versionen und wird nicht verwendet. `generateCommonality` bleibt unverändert, damit die ausdrücklich erforderliche UN-Kleidung normal erzeugt werden kann.
- PawnApparelGenerator.CanUseStuff sichert auch erforderliche Kleidung fremder Fraktionen ab. Die bestehende UN-Waffenauswahl mit 10 % Liberation bleibt bytegleich; ihre direkte Erzeugung funktioniert unabhängig von generateAllowChance.
- ThingSetMakerUtility.CanGenerate plus GetAllowedThingDefs sperren allgemeine Gegenstands-/Belohnungs-/Beutepools. Ein bereits aufgebauter Def-Cache wird beim Start um genau diese vier Definitionen bereinigt, nicht um Gegenstandsinstanzen. ThingMaker.MakeThing, Rezepte und bestehende direkte UN-Belohnungserzeugung bleiben unverändert. Kein Anspruch auf Kontrolle beliebiger Fremdmods, die Gegenstände ausdrücklich direkt erzeugen.
- TradeUtility.EverPlayerSellable wertet tradeability aus. TradeDeal.AddAllTradeables übernimmt vorhandene Händlerware dagegen ohne diese Kaufprüfung: gezielter Filter an AddToTradeables für beide Handelsseiten, auch eingepackte Gegenstände. Alte Ware bleibt gespeichert, wird aber nicht kauf-/verkaufbar. Kein pauschales Löschen von Händler-/Karawaneninventaren; vorhandene legitime UN-Ausrüstung bleibt auch auf Leichen erhalten.
- MassUtility.Capacity: grundsätzlich tragfähiger Pawn, BodySize × 35 kg. Persönliches Inventar/Überladung und CollectionsMassCalculator nutzen Capacity. CarryingCapacity ist davon getrennt. 150 kg einmaliger Postfix auf Grundlage der tatsächlich getragenen Rüstung.
- Native Apparel-/Ability-Tracker verwalten die Schildfähigkeit beim An-/Ablegen. DebugActionAttribute und DebugTool-Signaturen in beiden Versionen geprüft.

## Automatische Prüfungen
`tools/verify_content.py`, `tools/verify_regression.py`, `tools/verify_ap20.py`, bestehende plus AP20-Grenzwerttests und `tests/ApiContracts` sind Teil des GitHub-Workflows AP20. API-Prüfung prüft auch private Harmony-Ziele und Parametertypen. Echte DLLs erlauben zusätzliche Implementierungsprüfungen, NuGet-Referenzen allein nicht.

Builds: 1.6 gegen Krafs.Rimworld.Ref 1.6.4871 / net472; 1.7 gegen 1.7.5026-unstable / net10.0. Zusätzlich lokaler Compile gegen die installierten echten 1.7.5028-Dateien. Der tatsächliche erfolgreiche Run/Commit und Paket-SHA256 werden mit der Lieferung angegeben; keine Ingame-Kompatibilitätsbehauptung aus einem Compile ableiten.

Der alte Regressionstest sperrte am unveränderten AP19-Testbranch die genehmigte supportedVersions-Erweiterung auf 1.7. AP20 prüft nun ausdrücklich exakt [1.6, 1.7]; alle anderen Identitäts-/Abhängigkeitsprüfungen bleiben erhalten.

## Grafiken und Paketgrundlage
Die beiden AP19-ZIPs wurden tatsächlich geöffnet. Separate historische AP19-Übergabepakete waren im zugänglichen Downloadbestand nicht vorhanden; maßgebliche Entwicklungs-/Designdokumente liegen im Repository und in den Finalpaketen vor.
Finale Grafikquelle: UN_Peacekeepers_v0.3.6-alpha_AP19_RW1.7_Test.zip, SHA256 `7c77436132cde59e71814825bcd70e76f5d54e3245f15860143a0749e8d6fa01`.
29 freigegebene Ressourcen laut APPROVED_ASSETS_SHA256.json werden geprüft; die 20 älteren CI-PNGs werden ausschließlich im Lieferpaket durch die freigegebenen Bytes ersetzt. Preview und übrige Assets unverändert. Keine Spiel-DLLs, Harmony-DLLs oder Build-Abhängigkeiten mitliefern.

## Verbleibende Ingame-Abnahme – offen
Kein laufender Spielstand wurde verändert, geladen oder als getestet ausgegeben. Statische Prüfungen und Builds ersetzen diese Abnahme nicht. Vorrangig 1.7.5028, anschließend 1.6:
1. Gesicherter alter Spielstand, kompletter Neustart, keine doppelten Modkopien. Player.log ohne neue XML-/Harmony-Fehler; speichern/laden, vorhandene Ausrüstung bleibt vollständig erhalten.
2. Neuer/alter Orbitalhändler, Karawane und Siedlung: keine UN-Ausrüstung kaufen, verkaufen oder verschenken. Alte Bestände werden nicht gelöscht. Neue zufällige Quest-/Ruinen-/Beutepools und fremde generierte Pawns ohne UN-Ausrüstung.
3. Beide manuellen Kinds im Dev Mode und optional Pawn Editor, jeweils Spieler/UN und vor/nach Spielstart: volle Ausrüstung, nutzbarer Schild. Vier Debug-Aktionen; vorhandenen Pawn wiederholt ausrüsten, alte Waffe/Kleidung bleibt im Inventar, keine Duplikate bei identischer Ausrüstung. Schild ablegen/anlegen, Speichern/Laden; keine dauerhaft hinzugefügte Schildfähigkeit.
4. Frachtkapazität vor Anlegen, getragen (+150 kg), Rüstung nur im Inventar (kein Bonus), nach Ablegen (Ausgangswert). Persönliches Inventar, Überladung und Karawanenansicht; andere Körpergröße und sonstige Kapazitätsboni additiv, kein +300-kg-Effekt.
5. Normale UN-Delegation, Mission und Festnahme: bisherige Ausstattung/Waffenverteilung und Club-Ersetzung unverändert. Autorisierte Herstellung und UN-Belohnungen weiterhin verfügbar. Bestehende AP19-Abnahme einschließlich optional CBF bleibt offen.
6. Weitere Mods, insbesondere Combat Extended/Inventar- oder Handelsersatzsysteme, sind ohne Laufzeittest nicht als kompatibel bestätigt. Keine Garantie für beliebige direkte Fremdmod-Generatoren.
