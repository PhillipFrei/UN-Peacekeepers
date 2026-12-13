# AP26 – Genexperimente an Gefangenen

Basis: AP25 Test, Git c3bdbfcf8abbcab0764f243e2d9ceae62b3ed646; endgültiges AP25-ZIP SHA256 3c020d676ada6fc69fdc2ed201868d7ed36f230d65ab8a6db707b6257d8fe3a9.

## Referenzen und verifizierte Schnittstellen
- Workshop 3241944893 More Archotech Garbage (Continued), zal.morearchotechgarbage, Version 1.3.8, 1.6-Biotech-DLL und konsolidierte 1.7-DLL: ThingDefs MAG_ArchoGeneExtractor / MAG_ArchotechGeneRipper, Klassen MoreArchotechGarbage.ArchotechGeneExtractor / MoreArchotechGarbage.ArchotechGeneRipper, jeweilige FinishOverride() und tatsächlicher Aufruf von GeneUtility.ExtractXenogerm(Pawn,int). Ripper kann tödlich sein. 1.7 kann vor dem eigentlichen Eingriff wegen fehlender Gene oder fehlgeschlagener Genpackplatzierung abbrechen.
- Workshop 3524806362 Gene Ripper (Defi), Defi.GeneRipper: ThingDef GeneRipper, GeneRipper.Building_GeneRipper.Finish(), Cancel(), KillOccupant(Pawn). 1.6-Assembly enthält direkte tödliche Behandlung; Cancel kann abhängig vom Fortschritt ebenfalls KillOccupant aufrufen.
- Workshop 3280784251 Gene Remover Continued, nalzurin.generemovercontinued: ThingDef GeneRemover, GeneRemoverCont.Building_GeneRemover.Finish() ruft Pawn_GeneTracker.RemoveGene auf. Regulär nichttödlich. Beide zuletzt genannten Archive deklarieren bis 1.6, nicht 1.7.
- Verifiziert aus den tatsächlich hochgeladenen ZIPs mittels XML und CLI-Metadaten/IL-Aufrufreferenzen, nicht allein aus Modnamen. Kein vollständiger Spieltest.
- Vanilla-Biotech-Regel GeneExtraction / GeneExtractor in UN_PrisonCrimeRules.xml: 20 Verstoßpunkte. Die optionale Integration verwendet dieselbe Regelinstanz, sodass deren Punktwert nicht kopiert und abweichend gepflegt wird.

## Verhalten
Spielereigenes Gerät, lebender menschlicher Koloniegefangener vor Beginn, aktives Spiel. MAG: tatsächlicher nativer Extraktionsaufruf oder Tod. Defi-Ripper: abgeschlossene Extraktion oder Tod, einschließlich tödlicher Stornierung; nichttödlicher Abbruch wird nicht gewertet (wie bisheriger Vanilla-Abbruch). Remover: tatsächlich entfernte Gene oder Tod. Ein Vorgang, eine Experimentwertung, auch bei mehreren entfernten Genen oder Tod; verschachtelte Abschluss-/Abbruchaufrufe und vorhandener Experiment-Ereignisschlüssel deduplizieren. Keine zusätzliche Hinrichtungsstrafe durch diese Integration. Bestehende eigenständige Gewalt-/Hinrichtungsregeln bleiben unverändert. Kein Eingriff in Gene, Geräte, Gesundheitszustände, Kollateralschäden, anderen Mods oder bereits gespeicherte Verstöße.

## Ingame-Abnahme offen
1. Jedes der vier Geräte mit einem lebenden Koloniegefangenen abschließen: jeweils genau 20 rohe UN-Verstoßpunkte und ein Experimentereignis, auch wenn der Gefangene stirbt.
2. MAG mit ungültiger Extraktion/kein Genpack: kein falsches Experiment. Bereits tote Leiche im Archotech-Ripper: keine neue Wertung.
3. Defi: nichttödlichen und tödlichen Abbruch getrennt prüfen; verschachteltes Finish/Cancel nie doppelt werten. Remover: Abbruch ohne entfernte Gene: keine Wertung.
4. Freiwillige Kolonisten, Nichtgefangene, nicht spielereigene Geräte: keine neue Wertung. Normale Biotech-Extraktion bleibt unverändert.
5. Mit jedem Mod einzeln, mit allen drei und ohne sie starten. Player.log auf registrierte Geräte/Methoden und AP26 gene experiment prüfen; keine fehlenden Pflichtabhängigkeiten. Die älteren Mod-DLLs unter 1.7 nur soweit tatsächlich geladen und funktionsfähig. Native Compile-Referenztests sind kein Ingame-Test.
6. AP25-Festnahme, AP23-Missionsbalance und freigegebene AP24-Grafiken bleiben unverändert. Kein Steam-Upload.
