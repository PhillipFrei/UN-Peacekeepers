# AP22 – automatische UN-Weltpräsenz

Basis: AP21.1, Commit edd9215c7fe216b5038a5a0d6640ebff68902a95.

- Start/Laden: nach 60 Spielticks erste Prüfung; wenn nicht möglich, frühestens alle 2500 Ticks erneut. Nach erfolgreicher Prüfung bleibt sie bis zum nächsten Start/Laden inaktiv. Die native Fraktionserstellung nutzt hidden:true und bestehende UN-Initialisierung; keine Änderung des FactionDef. Eine bereits vorhandene lebende UN-Siedlung (auch von Fremdmods erzeugt) zählt und wird weder umbenannt noch ersetzt.
- Fehlt die Siedlung, native TileFinder-Auswahl auf der Weltoberfläche; zusätzlich freies Weltfeld und keine reservierte UN-Missionskoordinate, erneute Prüfung vor WorldObjects.Add. Native Settlement-Klasse, Standard-MapGenerator, vorhandene UN-Weltkartengrafik; keine sofortige Mapgenerierung. Neue Siedlung heißt UN-Basis / UN Base (je Sprache bei Erstellung).
- Vorhandene Diplomatie, Spielstände, Missionen, Weltobjekte, Spielwerte, AP21.1 und 29 geschützte Grafiken unverändert. Kein Eingriff in native/Mod-Fraktionsgeneratoren. Bei zerstörter letzter Basis erneute Generierung beim nächsten Laden; falls UN als besiegt markiert ist, nach erfolgreicher Siedlungserstellung nur deren defeated-Status wieder freigeben. Von Fremdmods deactivated gesetzte UN bewusst nicht reaktivieren. Keine Löschung eventuell bereits bestehender Duplikate oder Reparatur korrupter Faction-Referenzen.
- Bedrohungsskalierung und 150er Gegner-Cap unverändert; separate gewünschte Anpassung nur in Planung.

## Offene Laufzeitabnahme
- Neuer Spielstand: UN-Fraktion und eine Siedlung. Alter Spielstand ohne UN: genau eine Ergänzung, keine fremden Fraktionen/Siedlungen verändert.
- Wiederholtes Laden und Laden mit bereits vorhandener UN-Siedlung: keine Duplikate. Letzte Siedlung zerstören, speichern, laden: neue Siedlung auf freiem Weltfeld, keine Wiederbesiedlung zerstörter Weltobjekte.
- Kein geeignetes Weltfeld / vorreservierte Missionskoordinaten / laufende Karawanen: keine erzwungene Platzierung, begrenzte Wiederholungen, keine Exceptions.
- Sichtbarkeit und Besuchbarkeit trotz hidden-Faction; Karten erst beim tatsächlichen Betreten generieren. Vanilla Expanded Framework, Realistic Planets 2, Auto Faction Roads, Visit Settlements und optional CBF prüfen; kein garantierter Mod-Kompatibilitätsnachweis aus Builds. Native Siedlungsinteraktionen (Handel, Besuch, Angriffe) sind nur im Spiel vollständig prüfbar.
- Player.log: [UN Peacekeepers] Missing UN faction generated. / Missing UN settlement created at tile …; keine Wiederholung bei vorhandener Basis; Warnungen bei fehlenden sicheren Weltfeldern und deaktivierter Fraktion.
- Beide Spielversionen, vorhandene Saves, Genfer Konvention, Gunst, AP20/21-Funktionen und alte Missionsregeln erneut prüfen.
