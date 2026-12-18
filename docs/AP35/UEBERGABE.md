# Weiterentwicklung von UN Peacekeepers
Das verifizierte Installationspaket ist AP34. Basis auf GitHub ist PhillipFrei/UN-Peacekeepers, Commit da8bdf74e12b34d3c15d6432dbaf1e5f60f67442. AP35 liegt auf maintenance/ap35-handover. Vor Arbeit den aktuellen Branch-Stand mit dem beigefügten Snapshot vergleichen. Für die Spiellogik gilt der AP34-Quellcode. Das 1.7-Assembly stammt aus Build 50254892111. Keine Änderungen an produktiven C#-Dateien im Wartungspaket.

## Start
1. Prüfmanifest der Übergabe prüfen. Nur die ZIP aus 01_INSTALLATION installieren. Quellcode, Referenzen und Archiv separat halten.
2. Unter GitHub Actions den AP35-Lauf prüfen. Bei Abweichungen zwischen ZIP und Branch keine älteren AP31-Pakete substituieren. Einen frischen Checkout verwenden. Das Projekt ohne explizite Versionsangabe baut für 1.6.
3. Im Repository-Stamm mit .NET 8 und 10 ausführen.

    dotnet run --project tests/RulesTests.csproj -c Release
    python3 tools/check_combat.py
    dotnet build UNPeacekeepers/Source/UNPeacekeepers.csproj -c Release -p:RimWorldVersion=1.7
    dotnet build compat/SRAICompatibilityFix/Source/SRAICompatibilityFix.csproj -c Release -p:RimWorldVersion=1.7
    python3 tools/package.py AP35

4. Im erzeugten Archiv die DLLs mit den Build-Ausgaben vergleichen. Mit einer Kopie des Spielstands testen. Änderungen erst danach zur Übernahme in main vorschlagen. Keine automatische Workshop-Veröffentlichung.

## Nächster Arbeitsschritt
AP36 als Testphase vorschlagen. Zuerst TESTPLAN.md durchgehen und echte Laufzeitfehler von fehlenden Meldungen fremder Mods unterscheiden. Noch keine neuen Spielregeln genehmigt. Bei unerwarteten Strafen Verursacher, beabsichtigtes Ziel, tatsächliches Opfer, Mission, Gunst vorher/nachher und Historie protokollieren. Für den damaligen Psycast-Fall fehlen das konkrete Log, der Spielstand und die präzise Modversion.
