# AP14 – Gesamtprüfung AP1–13 und Ingame-Abnahme
Stand: RimWorld 1.6 / UN Peacekeepers 0.3.6 Alpha. Basis der Quellcodeprüfung AP13: 01c1e04a1150730afeec3a662b85568b65c2be36. Keine Steam-Veröffentlichung.

## Technische Feststellungen
- AP1–8: bisherige Quellcode-/Regressionsprüfungen bleiben verpflichtend. Native Briefe, Archiv, Questbuch, Abrechnung und Funkannahme werden weiterhin geprüft; tatsächliche Laufzeit nicht durch CI nachgewiesen.
- AP9: neues Globe-/Olivenkranz-Zeichen, ursprüngliche 26 Grafikressourcen und neue Grafik (27 insgesamt). Fraktion bleibt hidden. Native Standardbriefe behalten Prioritätssymbole.
- AP10: UN-NodeTree-Renderer, eigenes Rich Text, Titel und native DiaOption-Aktivierung sind vorhanden. Kleine Fenster/fehlende Referenzen nutzen native Darstellung. Keine Aussage über die tatsächliche Optik ohne neue Screenshots.
- AP11: ForecastFromSnapshot entspricht der bisherigen Prognoseformel (identische Fälligkeit, Einzel- und Mischunterbringungsabzüge, Rehabilitationsbedingung und Gunstbegrenzung). Snapshot- und Textcache sowie sichtbare Zeilen sind vorhanden; keine gemessenen FPS.
- AP12/13: zusätzliche lokale Abwehr und diplomatische Sanktion getrennt. AP14 speichert den Zustand VOR der aktuellen Projektilreaktion, damit ein erster neutraler Angriff nicht irrtümlich befreit wird. Automatische Gegenwehr gegen den bereits lokal kämpfenden UN-Zielpawn ist von der zusätzlichen AP12-Strafe ausgenommen; ausdrücklicher neuer Angriffsbefehl bleibt strafbar. Keine Änderung der Werte −50/−75 oder der Interventionsschwelle.
- AP13/14: verlorene Angreiferreferenz beim Laden lässt den Abwehreintrag zur Bereinigung des tatsächlich eigenen Jobs bestehen. Job-ID erst vom installierten Job übernehmen; neutrale Wait_Combat-Wache nicht mit aktivem Beschuss verwechseln. Ursprüngliche Lord-/Duty- und Gefangenentransport-Regeln bleiben. Keine globalen Feindschaftsänderungen. Lokaler Override schießt keine Absolute Liberation.

## Laufzeitabnahme auf Mac M3 – alle Fälle offen
1. Kopie des alten Spielstands anlegen und nur eine UN-Modversion aktivieren. Vorhandene Modliste und Harmony beibehalten, Spiel starten und auf rote Fehler prüfen.
2. Neuer Spielstand: Genfer Delegation abwarten, Briefleiste/Emblem, Titel, Farben, Abstände und Optionen fotografieren. Sprung, später entscheiden, speichern/laden, Unterzeichnen oder Ablehnen und Archiv prüfen. Zweiten Versuch mit anderer Entscheidung in separatem Spielstand.
3. UN-Zentrale: vier Reiter bei Pause und 3×, besonders Gefängnis und Verlauf mit vielen Einträgen; Trackpad und Scrollbalken. Gunst, Status, Fristen, Gefängnisprognose und Questlink prüfen. Keine FPS-Versprechen.
4. Delegationsangriff in separatem Teststand: gezielter Schuss bei neutraler Gunst, Fehlschuss, Nahkampf, neuer Angriffsbefehl, mehrere Geschosse, −100-Grenze. Bei Bündnis −75. Beobachten, ob Gruppenmitglieder unmittelbar reagieren, auch nach tödlichem Ersttreffer. Automatisches Gegenfeuer nicht mit erneutem ausdrücklichem Angriffsbefehl verwechseln.
5. Gefecht speichern/laden; Angreifer kampfunfähig, entfernt oder tot. Prüfen, ob UN danach ursprüngliche Aufgaben und gegebenenfalls Genfer Abreise fortsetzt. Besucher, Hospitality, Unterstützung, Intervention und Festnahme separat prüfen. Unbeteiligte nicht zusätzlich markieren.
6. Alle sieben Missionsarten, Zusatzaufträge, Ultimatum; Auftrag nur über Kolonisten an der Funkanlage annehmen. Questfortschritt, Gegneranzeige, Abbruch, Abschluss, tatsächliche Gunst, Silber, Versand, Sonderbelohnungen, Archiv, Sprungziele.
7. Deutsche/englische Sprache und zwei UI-Skalierungen; native fremde Briefe, Einstellungen und Aktionssymbole. Vollständige Nutzer-Modliste erst nach kontrolliertem Basistest.
8. Fehler mit Screenshot, Spielstandkopie und Player.log dokumentieren. Native Archiv-Aufbewahrungsgrenzen, Mod-Waffen ohne nachweisbare Absicht, fremde Kampf-/UI-Patches bleiben Einschränkungen.

CI kompiliert gegen Referenzbibliotheken und testet Regeln sowie statische Invarianten, startet aber kein RimWorld. Keine visuelle oder KI-Laufzeitabnahme behaupten. CI-Basisarchiv enthält weiterhin 20 alte Texturen; nur finalisierte ZIP mit den genehmigten Hashes installieren. Der endgültige Run und SHA werden im Auslieferungsbericht belegt.
