# Kompatibilitätsgrenzen
Ziel ist RimWorld 1.7 auf Mac M3. Die csproj-Dateien verwenden Krafs.Rimworld.Ref 1.7.5026-unstable und Lib.Harmony 2.3.6. Referenzversion und tatsächlich gespielter Build müssen beim Test getrennt protokolliert werden. 1.6 bleibt eingefroren. Harmony und Vanilla Expanded Framework sind Pflicht. Royalty und Biotech schalten einzelne Funktionen frei.

SRAICompatibilityFix ist bereits im Installationspaket enthalten. Das Zusatzprojekt unter compat nicht doppelt installieren. Smarter Raider AI separat testen. Hospitality und Pawn Editor getrennt prüfen. Genexperiment-Integration mit More Archotech Garbage (Continued), Gene Ripper (Defi) und Gene Remover Continued nur nach realem Gerätetest freigeben.

Armor Integrity kann die Reihenfolge der Schadensmeldung ändern. Beim Psycaster-Mod ist die native Meldung UsedHarmfulAbility entscheidend. Ein hostile-Flag allein reicht nicht. Keine Abhängigkeit von einem bestimmten Psycaster-Fork einbauen. Der ältere Goodwill-Testbuild ist kein Ersatz für die jüngere lokale Psycaster-Version.
