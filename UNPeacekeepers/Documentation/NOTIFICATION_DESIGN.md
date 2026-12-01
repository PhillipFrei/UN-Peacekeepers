# Nachrichten und Benachrichtigungen

## Gemeinsame Struktur
Neue, direkt vom Mod erzeugte Briefe verwenden `UNNotice` als gemeinsamen Darstellungseinstieg. Keine redundante generische Einsatzbericht-Überschrift; individuelle Abschnitte bleiben erhalten. Neue Briefe werden über native, gespeicherte Brief-IDs sprachunabhängig als UN-eigen gekennzeichnet. Alte DE/EN-Berichtsüberschriften werden nur beim Anzeigen erkannt und entfernt; gespeicherte Originaltexte bleiben unverändert. Titel und native LetterDef beibehalten. Nicht den gesamten Text einfärben; lesbare Abschnitte mit Leerraum. Die Farbe ergänzt die ausgeschriebene Priorität. `UNWidgets.ColorText` erzeugt Rich Text.

| Priorität | Stil | Beispiele |
|---|---|---|
| Kritisch | Critical, Rot | Ultimatum, Festnahme, Intervention, gesammelte Verbrechensmeldungen |
| Warnung | Warning, Gelb | Frist, Scheitern, Zustellblocker, Bewährungsreset |
| Erfolg | Success, Grün | Auftragsabschluss, Freigabe, Rehabilitation, Zustellung |
| Information | Info, Blau | Shuttle, Lagebericht |
| Entscheidung | Info, Blau | Freiwilliger Zusatzauftrag |

Der Inhaltsbereich des nativen Dialogs erhält einen dunkelblauen Hintergrund. Die Akzentfarbe folgt Anlass und bestehender LetterDef. Alte Briefe bleiben lesbar und behalten den gespeicherten Text. Vanilla- und Fremdmod-Briefe behalten ihre Darstellung.

## Inhalt und Handlungsführung
Einheitliche Reihenfolge, soweit anwendbar: Ereignis/Anlass → Ursache → betroffene Person/Ort/Auftrag → tatsächliche Folgen/Status → Frist → erforderliche Handlung. Nur vorhandene Daten verwenden, unbekannte Folgen ausdrücklich als nicht zuverlässig nachweisbar kennzeichnen. Sollwerte, tatsächlich verbuchte Gunst und Rohpunkte unterscheiden. Zeitformat aus `UNQuestDisplay.Time`: Tage, Stunden, Minuten; Restzeit in Briefen als Momentaufnahme kennzeichnen, aktuelle Daten im Questbuch/UN-Zentrale.

- Konventions-, Umwelt- und Ausrüstungsverstöße: innerhalb einer Spielstunde gesammelt; Gründe, Rohpunkte, tatsächliche Gunständerung, aktueller Stand. Wiederholungen zusammenfassen. Kein Spam pro Ereignis.
- Gefängnis: zusammengefasste Prüfung statt Einzelbrief pro Gefangenem. Mängel und reale Abzüge; Schonfristen beachten.
- Ultimatum: Auslöser, Zielperson, Restfrist, Vorgehen und Folgen; Festnahme und Shuttle mit betroffener Person und konkretem nächsten Schritt. Einladen ist nicht gleich bestätigte Abreise.
- Missionen: einmalige gespeicherte Fristwarnung bei höchstens einem Spieltag; Abschlussbrief mit Grund bzw. tatsächlicher Gunst, Silberbasis, Überschuss und Zustellstatus. Technische Beendigung gesondert, keine reguläre Strafe als Folge eines technischen Fehlers behaupten.
- Auszahlung: versandt ist nicht eingesammelt; blockierte oder unklare Lieferung klar unterscheiden, nicht wiederholt warnen. Kern-Zusatzbelohnung bei berechtigten Missionen getrennt von Grundbelohnung anzeigen, Auslosung von Zustellung unterscheiden.
- Herstellungsfreigabe: Beginn, Reset mit verlorenem Fortschritt, dauerhafte Erteilung als Briefe; Meilensteine 5/10 Tage statt täglich.
- Inaktivität, Rehabilitation, Beginn/Ende Intervention und neue diplomatische Möglichkeiten verständlich melden.
- Freiwilliger Zusatzauftrag: individueller Titel, Empfänger/Ort, Anforderungen, Belohnung, Fristen, Bedingungen. Ablehnen, später entscheiden und die ausgewählte Quest öffnen. Die Annahme erfolgt im nativen Funkdialog mit dem Kolonisten an der Funkanlage. Keine Strafe für Nichtannahme. Keine fiktiven Güter/Orte aus Entwurfsbeispielen.
- Drei Benachrichtigungs-/Angebotsschalter bleiben getrennt. Kritische Warnungen, Sanktionen und Abschlussbriefe nicht durch einen allgemeinen Komfortschalter unterdrücken.

## Implementierungsorte (relativ zu UNPeacekeepers/)
`Source/UNNotice.cs`: Body, Send, EventLetter, QuestLetter, GoodwillLetter, Verbrechensbatch.
`Source/UNMissionManager.cs`: UNSupplementLetter.Brief/OpenLetter/Choices, Missionsabschluss und Belohnungs-/Zustellinformationen.
`Source/UNQuestDisplay.cs`: Zeit und Fehlergründe.
`Source/UNUltimatum.cs`, `Source/UNMissionSites.cs`, `Source/UNContact.cs`, `Source/UNSupplyOrders.cs`: jeweilige Ereignisbriefe und native Aktionen.
`Source/PrisonMonitor.cs`, `Source/Authorization.cs`, `Source/UNCrimeMonitor.cs`: zustandsbezogene Meldungen.
`Languages/{German,English}/Keyed/UN_Notifications.xml`, `UN_UI.xml`, `UN_CoreRewards.xml` und weitere bereits vorhandene Übersetzungsschlüssel.
`Defs/LetterDefs/UN_Supplement.xml`: vorhandener eigener Entscheidungstyp; keine Änderung an IDs oder nativen Briefverknüpfungen nötig.

Neue Briefgestaltung darf Zustandsübergänge, Reward-Ledger, Auslieferung, gespeicherte Flags, Fristen, Gunst und Questabschlüsse nicht beeinflussen. UI-/Textfehler getrennt von Mechanikproblemen behandeln. Laufzeitprüfung der Rich-Text-Anzeige und der nativen Aktionen steht aus.

## Lesbarkeit (aktualisiert)
Für neue UN-Briefe gelten die aufgehellten Info-/Erfolg-/Warn-/Gefahrfarben aus UNTheme. Akzentfarben für Abschnittstitel und relevante Werte verwenden. Bestehende gespeicherte Briefe bleiben unverändert; tatsächlichen Kontrast im nativen Briefrahmen im Spiel prüfen.

Missionsannahmen zeigen eine kurze native Meldung. Neue reguläre Angebote werden gesammelt kurz gemeldet, wenn Fortschrittsmeldungen aktiviert sind. Der native Delegationsentscheidungsbrief verwendet die drei Abschnitte aus DESIGN_MASTER.md; Entscheidung und beobachtete Gunständerung bleiben im nativen Archiv. Geschlossene Zusatzangebote behalten den ursprünglichen Brieftext und ihren tatsächlichen Status.

## AP 1 – zentrale Darstellung und Archivierung
Native LetterDefs, Prioritäten, Sounds, Briefsymbole, Aktionen und Fenster bleiben erhalten. Der dunkelblaue Inhaltsbereich wird ausschließlich an eindeutig UN-eigenen nativen Dialogen gezeichnet. Vorhandenes UN-Emblem und schmaler semantischer Akzent bei bedeutenden Briefen nur bei ausreichendem Platz nach dynamischer Textmessung; bei engem Fenster hat native Bedienbarkeit Vorrang. Native Text- und Button-Metriken bleiben maßgeblich; exakte Zeilen-/Abschnittsabstände und Kontrast sind im Spiel abzunehmen, Ereignis-Inhalte folgen AP 2–6. Keine zusätzliche Chronik neben Find.Archive; native Archivgrenzen bleiben erhalten. Neue Standardbriefe werden bei Empfang idempotent archiviert, wenn noch nicht vorhanden. Keine Gameplay-Änderung. 

## AP 2 – native Navigation
- UN-Standardbriefe verwenden echte native LookTargets und Quest-Referenzen. Beim Öffnen werden noch gültige aktuelle Questziele mit den ursprünglichen Zielen kombiniert; ungültige Ziele und nicht mehr erreichbare Quests werden nur für den Dialog ausgefiltert. Gespeicherte Referenzen bleiben unverändert.
- Sammelberichte speichern echte Personen-/Objekt- und Ereignisortreferenzen getrennt vom Meldungstext, mit Rückfall auf die tatsächlich erfasste Zelle. Bei großflächiger Umweltverschmutzung eine repräsentative tatsächlich betroffene Zelle je Karte; bei Abwurf auf der Weltkarte tatsächliches Feld. Alte Sammelberichte ohne Zielinformation erhalten keine erfundenen Links.
- Gefängnisberichte verknüpfen betroffene Gefangene. Ultimatum, Festnahme und Shuttle-Briefe verknüpfen tatsächliche Personen, verfügbare Shuttle-/Einsatzobjekte und zugehörige Quests. Gescheiterte Ultimaten speichern den Bezug zur folgenden Festnahme. Lieferwarnungen und Versandbriefe verknüpfen die Quest anhand der gespeicherten Abrechnungs-ID; Landeposition bleibt erhalten. Zusatzauftragsbriefe behalten den Questlink auch nach Abschluss, sofern die Quest noch verfügbar ist.
- Kein Ziel bei rein globalen diplomatischen Statusmeldungen oder noch nicht existierenden Einsatzorten; keine erfundenen Ziele. Native Angriffs-/Hilfeereignisse bleiben unverändert. Gameplay, Anzahl der Verbrechen, Gunst und Fristen bleiben unverändert. Ingame-Abnahme ausstehend.

## AP 3 – Diplomatische und humanitäre Mitteilungen
- Genfer Konventionen: institutionelle DE/EN-Texte, korrekte Bezeichnung humanitäres Völkerrecht, erwartete Gunständerungen einschließlich Grenzen. Der archivierte Brief behält den Originalangebotstext und ergänzt die tatsächlich gebuchte Änderung (positiv, negativ oder null). Keine Änderung am einmaligen Begegnungs-/Entscheidungsablauf.
- Sammelberichte: neue Einträge speichern Grund, Rohpunkte und tatsächlich gebuchte Gunst getrennt; je identischem Grund Anzahl und summierte Werte. Eine Spielstunde und alle bestehenden Punkteregeln bleiben unverändert. Alte noch nicht versandte Textzeilen werden unverändert mit ihren vorhandenen Summen aufgenommen, nicht rückwirkend neu berechnet. AP-2-Zielreferenzen bleiben erhalten.
- Gefängnisbericht: Umfang, einzelne betroffene Personen/Mängel mit Regelwert und tatsächlichem Abzug, separat einmalige gemischte Unterbringung, Gesamtauswirkung und nächste Bewertung. Keine doppelte Gunstberechnung. Rehabilitation beschreibt erfüllte Voraussetzungen statt einer unbelegten Behauptung, dass keinerlei Verstöße stattfanden.
- Diplomatische Schwellen, Inaktivität und Herstellungsfreigabe: strukturierte DE/EN-Abschnitte mit beobachteter Gunständerung, Anforderungen und nächstem Handlungsschritt. Gunstschwellen sind keine pauschale Zusage, dass alle weiteren Voraussetzungen erfüllt sind. Bestehende Meilenstein-Kurznachrichten, Benachrichtigungseinstellungen, native Briefarten, Archivierung und Spielmechaniken bleiben erhalten.
- Native Besucher-/Hospitality-Meldungen bleiben unverändert, ebenso militärische Ereignisberichte (AP 4). Ingame-Abnahme einschließlich alten offenen Sammelberichten steht aus.

## AP 4 – Militärische Mitteilungen
- Ultimatum: strukturierte DE/EN-Briefe mit Anlass, Zielperson, Restfrist, Bedingungen und Folgen. Erfüllung nur nach bestätigtem lebendem Abflug; eigener nativer Abschlussbrief mit tatsächlich beobachteter Gunst. Scheitern nennt Regelwert und beobachtete Änderung separat, verlinkt weiterhin Quest und gültige Ziele.
- Festnahme: Einsatzbeginn nennt tatsächlich erzeugte Truppgröße und Karte. Ein ausschließlich für Benachrichtigungen gespeichertes Flag beobachtet native UN-Gefangennahme, Tod oder nicht nachweisbaren Abschluss; keine erfolgreiche Festnahme allein aus dem Verschwinden einer Person ableiten. Vor Entsendung verstorbene Zielperson erhält Abbruchinformation. Keine neue Festnahmeregel, keine Änderung der bisherigen Lord-/Job-Logik.
- Intervention: Ankündigung und Einstellung regulärer Angriffe deutlich unterscheiden; vorhandene Truppen werden nicht als abgezogen gemeldet. Native Angriffs- und Verstärkungsbriefe werden nur während der beiden expliziten UN-Incident-Aufrufe und mit tatsächlich zugehöriger Fraktion/Zielreferenz erkannt, nach erfolgreichem TryExecute als UN-Brief markiert und um Statuskontext ergänzt. Keine zweite Erfolgsmeldung. Falls kein eindeutig zugehöriger nativer Brief beobachtet wird, bleibt Vanilla unverändert; kein erfundener oder doppelter Brief. Andere Fraktionen, Vorfälle und Mods außerhalb dieses Scopes bleiben unangetastet.
- Bestehende Fristen, Gunstwerte, Einsatzstärken, Cooldowns, Quest- und Capture-Regeln bleiben unverändert. Ingame-Abnahme insbesondere native Incident-Briefzuordnung, Save/Load, bestätigte Festnahme und Auslieferung steht aus.

## AP 5 – Questbuch und Missionsfortschritt
Native Questliste, Titel, Scrollen, Navigation und Annahmesperre bleiben erhalten. Nur UN-Questinhalte verwenden getrennt gemessene Abschnitte mit 24 Einheiten Abschnittsabstand, 6 Einheiten Zeilenabstand und dynamischer Höhe; Fortschrittsbalken nur bei nachweisbarem Nenner. Alle sieben Typen, Zusatzaufträge, alte Versorgung und Ultimatum zeigen Status, Frist, relevante Aufgabenstände und nächste Schritte. Medizin, Evakuierung und Festnahme zeigen beobachtete feindliche Personen auf der geladenen Einsatzkarte rein informativ, nicht als zusätzliche Abschlussbedingung; bei ungeladener Karte keine Zahl. Medizinischer Balken zählt nur vor Ort bestätigte Genesung und bestätigte Gästeabreise. Schutz-/Interventionsbalken für nachgewiesene Gegnerliste und Schutzzeit. Bei Abschluss wird der Fortschrittsstand vor Cleanup gespeichert. Alte abgeschlossene Aufträge ohne Snapshot bleiben ausdrücklich unbekannt, gespeicherte Liefermengen bleiben sichtbar. AP6 ergänzt tatsächliche Abrechnung und individuelle Abschlussbriefe. Keine Änderung an Spielregeln, Belohnungen, Funkpflicht oder Assets. Ingame-Abnahme ausstehend.

## AP 6 – Abschlussberichte und Abrechnung
Reguläre und freiwillige Mandate erhalten einen nativen Abschlussbrief mit dem gespeicherten individuellen Einsatzfortschritt und tatsächlicher Abrechnung; aktuelle Zahlungsinformationen bleiben im Questbuch. Gunststände vor und nach jedem einzelnen bereits abgesicherten Buchungsversuch werden getrennt gespeichert. Fehlende oder wegen einer Ausnahme nicht vollständig beobachtete Werte sind unbekannt, nie automatisch null; historische Versuche werden nicht wiederholt. Silberbasis/Überlauf/Gesamtbetrag aus bestehendem gespeicherten Ledger; Kernauslosung und Versandstatus der gemeinsamen Kapsel getrennt. Versandbestätigung ist keine Empfangsbestätigung. Alte Lieferaufträge und Ultimaten speichern beobachtete Gunst ebenfalls. Alte abgeschlossene Aufträge ohne numerische Beobachtung bleiben ausdrücklich unbekannt, vorhandene Liefer- und Zahlungsdaten bleiben sichtbar. Kein zusätzliches Gameplay, keine Anpassung von Chancen oder Belohnungen, kein erneuter Versand. Native Archivierung und Questlinks bleiben erhalten. Ingame-Abnahme ausstehend.

## AP8 – Abschlussstand
Die AP1–7-Abschnitte sind kumulativ, keine offenen Implementierungsaufträge. Laufzeitprüfungen bleiben gemäß RELEASE_ACCEPTANCE.md offen. Fehlerhafte Zielreferenzen werden isoliert; gültige Ziele und der Briefinhalt bleiben nach Möglichkeit erhalten. Bei einem Fehler in der Genfer Gunstmutation bleibt die Entscheidung endgültig und der Ergebnisbrief kennzeichnet die Gunst als nicht zuverlässig ermittelt; kein erneuter Buchungsversuch. Native Archivgrenzen gelten weiterhin.

## AP10 – visuelle Korrektur
Die in AP8 sichtbare unzureichende Darstellung ist Anlass der Neuanordnung der tatsächlichen UN-Inhalte. Der bisherige Header-Platztest entfällt: bei normalen Fenstern immer Titel/Emblem, eigene Rich-Text-GUIStyle-Kopie mit weißen Grundtexten und Medium-Abschnitten; echte native Entscheidungsausführung über DiaOption.Activate. Lange Texte und Optionen separat scrollbar, kurze Texte ohne unnötige Lücke vor Tasten. Native Prioritätssymbole, Archivierung, Fristen, gespeicherte Daten und Mechanik unverändert. Kein zweites Overlay. Ingame-Abnahme offen.

## AP12 – Angriffe auf UN-Personal
Direkt zugeordnete Spielerangriffe auf UN-Pawns: mindestens 50 Gunstabzug und 50 Verbrechenspunkte pro eigenständigem Angriffsbefehl; bestehende höhere Stufe (Bündnis oder friedliche Siedlung) 75 bleibt. Gunstgrenze −100, Interventionsschwelle −50 und bestehende Ultimatumregeln unverändert. Gezielte Projektile anhand tatsächlichen intendedTarget beim Abschuss (auch Fehlschüsse), bestätigte befohlene Nahkampftreffer; persistente Deduplikation nach Angreifer/Ziel/Auftrags-ID; keine Tages-Sperre für UN-Angriffe. Direkt anvisierte joblose Schüsse gegen nichtfeindliche UN: 180 Ticks Ruhezeit für eine neue Serie; automatische Abwehr gegen bereits feindliche UN, nicht direkt zuordenbare Kollateraltreffer und Fremdfraktionen nicht über diese Sonderregel bestrafen. Andere unabhängig nachgewiesene Konventionsverstöße gelten weiterhin. Sofortiger nativer kritischer Brief mit tatsächlicher Gunst, Regelwert und gültigen Zielen; keine zweite verzögerte Meldung für dieselbe Angriffsbuchung. Keine erneute Buchung nach unklarem Fehler. Nicht standardisierte Mod-Waffen ohne nachweisbare Absicht können nicht zuverlässig erkannt werden. Kampf-KI und unmittelbare Selbstverteidigung sind AP13; AP12 ändert diese nicht. Ingame-Abnahme offen.
