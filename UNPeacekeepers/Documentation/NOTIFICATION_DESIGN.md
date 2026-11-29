# Nachrichten und Benachrichtigungen

## Gemeinsame Struktur
Neue, direkt vom Mod erzeugte Briefe verwenden `UNNotice` als gemeinsamen Darstellungseinstieg. Kopf: `UN // EINGEHENDE ÜBERTRAGUNG`, dann lokalisierte Prioritätszeile, Leerzeile und eigentlicher Inhalt. Titel und native LetterDef beibehalten. Nicht den gesamten Text einfärben; lesbare Abschnitte mit Leerraum. Die Farbe ergänzt die ausgeschriebene Priorität. `UNWidgets.ColorText` erzeugt Rich Text.

| Priorität | Stil | Beispiele |
|---|---|---|
| Kritisch | Critical, Rot | Ultimatum, Festnahme, Intervention, gesammelte Verbrechensmeldungen |
| Warnung | Warning, Gelb | Frist, Scheitern, Zustellblocker, Bewährungsreset |
| Erfolg | Success, Grün | Auftragsabschluss, Freigabe, Rehabilitation, Zustellung |
| Information | Info, Blau | Shuttle, Lagebericht |
| Entscheidung | Info, Blau | Freiwilliger Zusatzauftrag |

Ist-Zuordnung: `UNNotice.Body` prüft `critical` bzw. `LetterDefOf.ThreatBig`, danach NegativeEvent und PositiveEvent; andere Defs sind Information. `DecisionBody` ist separat. Ein gesammelter Verbrechensbrief erhält `critical:true` trotz negativer nativer LetterDef. Alte gespeicherte Briefe werden nicht migriert. Native Briefe von RimWorld und anderen Mods bleiben unverändert.

## Inhalt und Handlungsführung
Einheitliche Reihenfolge, soweit anwendbar: Ereignis/Anlass → Ursache → betroffene Person/Ort/Auftrag → tatsächliche Folgen/Status → Frist → erforderliche Handlung. Nur vorhandene Daten verwenden, unbekannte Folgen ausdrücklich als nicht zuverlässig nachweisbar kennzeichnen. Sollwerte, tatsächlich verbuchte Gunst und Rohpunkte unterscheiden. Zeitformat aus `UNQuestDisplay.Time`: Tage, Stunden, Minuten; Restzeit in Briefen als Momentaufnahme kennzeichnen, aktuelle Daten im Questbuch/UN-Zentrale.

- Konventions-, Umwelt- und Ausrüstungsverstöße: innerhalb einer Spielstunde gesammelt; Gründe, Rohpunkte, tatsächliche Gunständerung, aktueller Stand. Wiederholungen zusammenfassen. Kein Spam pro Ereignis.
- Gefängnis: zusammengefasste Prüfung statt Einzelbrief pro Gefangenem. Mängel und reale Abzüge; Schonfristen beachten.
- Ultimatum: Auslöser, Zielperson, Restfrist, Vorgehen und Folgen; Festnahme und Shuttle mit betroffener Person und konkretem nächsten Schritt. Einladen ist nicht gleich bestätigte Abreise.
- Missionen: einmalige gespeicherte Fristwarnung bei höchstens einem Spieltag; Abschlussbrief mit Grund bzw. tatsächlicher Gunst, Silberbasis, Überschuss und Zustellstatus. Technische Beendigung gesondert, keine reguläre Strafe als Folge eines technischen Fehlers behaupten.
- Auszahlung: versandt ist nicht eingesammelt; blockierte oder unklare Lieferung klar unterscheiden, nicht wiederholt warnen. Kern-Zusatzbelohnung bei berechtigten Missionen getrennt von Grundbelohnung anzeigen, Auslosung von Zustellung unterscheiden.
- Herstellungsfreigabe: Beginn, Reset mit verlorenem Fortschritt, dauerhafte Erteilung als Briefe; Meilensteine 5/10 Tage statt täglich.
- Inaktivität, Rehabilitation, Beginn/Ende Intervention und neue diplomatische Möglichkeiten verständlich melden.
- Freiwilliger Zusatzauftrag: individueller Titel, Empfänger/Ort, Anforderungen, Belohnung, Fristen, Bedingungen. Annehmen, Ablehnen, später entscheiden und Questbuch öffnen; tatsächliche Bedingungen und aktuelle Konditionen beim Öffnen/Annehmen prüfen. Keine Strafe für Nichtannahme. Keine fiktiven Güter/Orte aus Entwurfsbeispielen.
- Drei Benachrichtigungs-/Angebotsschalter bleiben getrennt. Kritische Warnungen, Sanktionen und Abschlussbriefe nicht durch einen allgemeinen Komfortschalter unterdrücken.

## Implementierungsorte (relativ zu UNPeacekeepers/)
`Source/UNNotice.cs`: Body, DecisionBody, Send, EventLetter, QuestLetter, GoodwillLetter, Verbrechensbatch.
`Source/UNMissionManager.cs`: UNSupplementLetter.Brief/OpenLetter/Choices, Missionsabschluss und Belohnungs-/Zustellinformationen.
`Source/UNQuestDisplay.cs`: Zeit und Fehlergründe.
`Source/UNUltimatum.cs`, `Source/UNMissionSites.cs`, `Source/UNContact.cs`, `Source/UNSupplyOrders.cs`: jeweilige Ereignisbriefe und native Aktionen.
`Source/PrisonMonitor.cs`, `Source/Authorization.cs`, `Source/UNCrimeMonitor.cs`: zustandsbezogene Meldungen.
`Languages/{German,English}/Keyed/UN_Notifications.xml`, `UN_UI.xml`, `UN_CoreRewards.xml` und weitere bereits vorhandene Übersetzungsschlüssel.
`Defs/LetterDefs/UN_Supplement.xml`: vorhandener eigener Entscheidungstyp; keine Änderung an IDs oder nativen Briefverknüpfungen nötig.

Neue Briefgestaltung darf Zustandsübergänge, Reward-Ledger, Auslieferung, gespeicherte Flags, Fristen, Gunst und Questabschlüsse nicht beeinflussen. UI-/Textfehler getrennt von Mechanikproblemen behandeln. Laufzeitprüfung der Rich-Text-Anzeige und der nativen Aktionen steht aus.

## Lesbarkeit (aktualisiert)
Für neue UN-Briefe gelten die aufgehellten Info-/Erfolg-/Warn-/Gefahrfarben aus UNTheme. Nur Header und Prioritätszeile akzentuieren; nativen Fließtext nicht blau färben. Bestehende gespeicherte Briefe bleiben unverändert; tatsächlichen Kontrast im nativen Briefrahmen im Spiel prüfen.
