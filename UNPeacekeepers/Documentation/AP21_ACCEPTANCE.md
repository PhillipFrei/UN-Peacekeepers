# AP21 / AP21.1 – Absolute Liberation: Streuung, Bewegungsmalus und Zeiten

Basis: AP20, Commit `c959a2c72bf94693ab8a5ad3705fdc5af6cc11b9`. RimWorld 1.7 primär, separate DLL für 1.6. Modordner, Package-ID, Workshop-ID und Ladepfade unverändert. Kein Steam-Upload.

## Genehmigte Änderungen / approved changes
- Neun zufällig verteilte Einschlagzentren innerhalb 22 Zellen um das Ziel; mindestens 8 Zellen voneinander entfernt. Maximaler nomineller Durchmesser 59,6 Zellen einschließlich unverändertem Explosionsradius 7,8.
- Keine Einschlagzentren außerhalb der Karte oder näher als Explosionsradius + 5 Zellen zum Schützen bei Abgabe. Rand- und Sicherheitszonen beschneiden die mögliche Fläche. Sichtlinie zum zentralen Ziel sowie bisherige Zielreichweite und Zielarten bleiben erhalten. Wie bisher ist Schaden an Verbündeten möglich; keine Immunität nach dem Abschuss.
- Begrenzte zufällige Auswahlversuche für eine komplette Salve; bei keinem gefundenen sicheren Muster kein Abschuss. Vorschau und Validierung verwenden deterministischen privaten Zufall und verändern den Spiel-RNG nicht. Beim Abschuss neue Zufallswahl; die zuvor validierte vollständige Salve dient nur als Rückfall, falls die neue Auswahl fehlschlägt. Kein unendlicher Suchlauf oder Teilsalve aufgrund fehlender zulässiger Zellen.
- Native MoveSpeed-StatPart: nur ein Pawn mit ausgerüsteter Liberation erhält Faktor 0,25 (−75 %); im Inventar/abgelegt kein Malus. Der Faktor wird mit den sonstigen nativen Stat-Berechnungen verrechnet. Native Grenzwerte und andere Mods bleiben maßgeblich.
- Unverändert: 9 Raketen, Schaden 50, Radius 7,8, Reichweite 30–120, bisherige Rezeptkosten, UN-Zufallsverteilung, AP20-Sperren, Rüstung +150 kg und manuelle Soldaten.
- AP21.1: Zielzeit und Fernkampf-Abklingzeit jeweils 5,4 s (324 Ticks vor Modifikatoren; 120 % der dokumentierten Vanilla-Doomsday-Basiswerte von jeweils 4,5 s). Nahkampfwerte und alle übrigen AP21-Funktionen unverändert. Quelle: https://rimworldwiki.com/wiki/Doomsday_rocket_launcher und https://rimworldhub.com/es/wiki/thing/Gun_DoomsdayRocket?type=ThingDef (1.6-Datensatz; lokale 1.7-Core-XML nicht verfügbar). Im Spiel unter 1.7 abnehmen.
- English: randomized, spaced nine-rocket pattern with a 22-cell target radius, clipped to legal map cells and shooter clearance. Preview is the envelope of possible impacts. The equipped launcher applies a ×0.25 MoveSpeed factor through a native stat part; unequipped cargo has no effect. All other AP20 mechanics and approved graphics retained.

## Prüfung und Installation
GitHub-CI prüft die bisherigen AP20-Regressionsregeln, AP21-Scope, reine Pattern- und Bewegungs-Tests sowie beide DLL-Builds. CI-Basis mit den 20 freigegebenen Rüstungs-/Helm-PNGs aus der finalen AP20-ZIP finalisieren; sämtliche 29 freigegebenen Assets und Preview prüfen. Ausschließlich das fertige Paket installieren, nicht die CI-Basis. Spiel vollständig schließen, vorhandenen Modordner UNPeacekeepers ersetzen (nicht darüberkopieren), nur eine Kopie aktivieren, Save vorher sichern.

## Ingame-Abnahme – offen
1. Auf freier Karte dieselbe Zelle mehrfach anvisieren und feuern: neun Einschläge je Salve, wechselnde Muster, keine Rasterzwänge, angezeigte mögliche Wirkungsfläche stimmt.
2. An Kartenrändern und bei 30-/120-Zellen-Zielgrenzen testen. Sicherheitsabstand beim Abschuss, Sichtlinie und keine ungültigen/partiellen Salven prüfen. Gegebenenfalls Zielwahl konservativ abgelehnt, wenn die begrenzte Mustersuche nicht erfolgreich ist.
3. UN-NPC mit Liberation prüfen, bisheriges Verhalten erhalten; nach Abschuss in eine Explosion laufen ergibt weiterhin normalen Schaden.
4. Pawn-Stat vor Ausrüstung, ausgerüstet (25 %), nur im Inventar, abgelegt und erneut ausgerüstet prüfen. Zusätzliche Stat-Modifikatoren und Bewegung bei laufendem Spiel prüfen. Native Mindestwerte und Mod-Interaktionen separat bewerten.
5. Beide Basiszeiten von 5,4 s, Pawn-Modifikatoren und wiederholte Salven prüfen; Nahkampf-Abklingzeit unverändert.
6. Alte AP20-Saves, AP20-Handelssperren, Debug-Soldaten, +150 kg, beide Spielversionen sowie Player.log prüfen. Kein vollständiger Laufzeittest aus dem Build ableitbar.
