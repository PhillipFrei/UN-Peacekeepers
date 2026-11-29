# UN Peacekeepers – Gestaltungsgrundsätze
Stand: 29.11.2026 · v0.3.6 Alpha · UI-Phase 6 und Ausrüstung/Kernbelohnungen
Quellbasis: `release/0.3.6-alpha` / `e2e887d2a3f679a56c90b3dfa6bd784e3987f6c1`.

Diese Dokumentation ist die dauerhaft mitzuliefernde Designreferenz für die Weiterentwicklung des Mods. Sie beschreibt vereinbarte Gestaltungsregeln und den zuletzt belegten Implementierungsstand; sie erteilt keinen neuen Entwicklungsauftrag. Bei einem Konflikt mit neuerer, ausdrücklich genehmigter Nutzerentscheidung gilt diese. Aktuellen Code vor jeder Änderung prüfen. Nicht eigenmächtig Abweichungen zwischen Soll und Ist durch Gameplay-Änderungen beheben.

## Leitbild
Ein zusammenhängendes militärisch-technisches UN-Kommando- und Kommunikationssystem, keine Sammlung verschiedener Skins. Nachrichten, Missionsübersicht und UN-Zentrale sind die maßgeblichen UI-Referenzen. Waffen-Konzeptgrafiken sind keine primäre UI-Referenz. Helle, matte Blau-Grau-Flächen, deutliche technische Konturen und weiße Schrift; Lesbarkeit hat Vorrang vor militärischer Optik. Die UN-Zentrale ist die große Musteroberfläche. Keine erfundenen Daten, Navigationspunkte oder Funktionen aus schematischen Entwürfen übernehmen.

## Gestaltungsregeln
- Gemeinsame Farben, Schrift, Abstände und Statuszustände aus `UNTheme` und `UNWidgets` verwenden; keine parallelen Themes pro Fenster.
- UN-Emblem aus `Textures/UN/Icon.png`, im Fensterkopf; nicht auf jedem kleinen Steuerelement wiederholen.
- Native RimWorld-Schrift bevorzugen. Überschriften militärisch-technisch, Fließtext natürlich; keine durchgängigen Versalien.
- Cyan markiert Auswahl vor allem über Rahmen und Unterstriche; reguläre Beschriftungen bleiben weiß. Blau steht für Information/Primäraktion, helle Grün-, Gelb- und Rottöne für Status, Hellgrau für Zusatzinformationen und fehlende Verfügbarkeit. Farbe nie als einziges Merkmal.
- Klare Handlungslabels, tatsächliche Zustände, verständliche Sperrgründe. Texte in Deutsch und Englisch zentral lokalisieren. Lange Übersetzungen, UI-Skalierung und Scrollen berücksichtigen.
- Bestehende Bedienwege, Hotkeys, native Bestätigungen, Sounds, Sprungziele, Questverweise und Eingabeverhalten erhalten.
- Nur UN-eigene Oberflächen gestalten. Keine globale Umfärbung von Vanilla oder anderen Mods; keine neuen Funktionen oder Balancing-Änderungen als Nebenwirkung von Designarbeit.
- Bestehende freigegebene Ausrüstungsgrafiken unverändert weiterverwenden, sofern nicht ausdrücklich anders beauftragt.

## Dokumente in diesem Ordner
`UI_DESIGN.md` – Fenster, Widget-System, Bedienung und Implementierungsorte.
`UI_THEME.json` – tatsächliche zentrale Design-Tokens aus dem gesicherten Quellstand.
`NOTIFICATION_DESIGN.md` – Nachrichtentypen, Inhalt, Priorität und native Verknüpfungen.
`EQUIPMENT_DESIGN.md` – visuelle Ausrüstungsvorgaben und Referenzpfade.
`DESIGN_DECISIONS.md` – Entscheidungen, Begründungen und Abgrenzung von offenen Prüfungen.
`DEVELOPMENT_RULES.md` – Regeln für Änderungen, Build und Abnahme.
`APPROVED_ASSETS_SHA256.json` – exakte Referenz der 26 im letzten Installationspaket verwendeten Ressourcen; nicht der aktuelle CI-Base-Manifest.

Diese Dateien gehören nach `UNPeacekeepers/Documentation/` im Repository und in jeden installierbaren Mod. Sie sind reine Dokumentation und kein Laufzeitformat.

## Verbindliche Lesbarkeit
- Regulärer Text und aktive Schaltflächen weiß; Nebentext hellgrau. Keine dunkelblauen Textfarben. Mindestens 4,5:1 Kontrast als Ziel für normalen Text, einschließlich Hover und Statusfarben auf den vorgesehenen Flächen.
- Wichtiges mit Medium und großzügiger Höhe darstellen; Tiny ausschließlich für nicht notwendige Metadaten. Kleine Fenster und Übersetzungen prüfen; native UI und fremde Mods nicht global ändern.
- Quelle der tatsächlichen Palette: UNTheme.cs und UI_THEME.json. Frühere dunkle Entwürfe sind ab diesem Update überholt.
