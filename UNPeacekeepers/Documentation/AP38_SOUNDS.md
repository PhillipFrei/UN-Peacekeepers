# AP38 – UN-Sounds (RimWorld 1.7)

Basis: AP37, Commit d1491872fd407efca41cc8fb4ebafcd16d6ff00c, vorheriger erfolgreicher GitHub-Actions-Run 50689187553. Der Mod-Ordner UNPeacekeepers, die Paket-ID, 1.6-Assemblies und vorhandene Spielregeln bleiben erhalten. Keine neuen Spielstandfelder. Öffentliches Einchecken der vom Nutzer bereitgestellten Audiodateien am 22.12.2026 ausdrücklich genehmigt. Originale Dateinamen dokumentieren die Herkunft; die konkreten Nutzungslizenzen der Quellen wurden nicht verifiziert.

| Ereignis | Neue SoundDef | Quelldatei | Dauer |
|---|---|---|---:|
| UN-Peacekeeper-Gewehr (einzelner Schuss) | UNP_Sound_WeaponShot | universfield-game-blaster-shot-635112.mp3 | 0,98 s |
| Neutrale Delegation/UN-Besucher oder erfolgreich eingetroffene Unterstützung | UNP_Sound_ArrivalFriendly | freesound_community-medieval-fanfare-6826.mp3 | 5,86 s |
| Funkanlage: UN-Funkfenster oder lokale UN-Zentrale | UNP_Sound_RadioOpen | freesound_community-3beeps-108353.mp3 | 0,62 s |
| Erfolgreich eingetroffene UN-Intervention bzw. Festnahmeeinsatz | UNP_Sound_Attack | freesound_community-trumpethit07-108334.mp3 | 4,52 s |
| Angenommene UN-Mission | UNP_Sound_MissionAccepted | universfield-level-up-191997.mp3 | 1,22 s |
| Erfolgreich abgeschlossene UN-Mission (auch historische Versorgung) | UNP_Sound_MissionSuccess | nomagician-successfinish-ui-sound-effect-467873.mp3 | 1,88 s |
| Gunst fällt von > -50 auf <= -50 (bestehende inklusive Interventionsgrenze) | UNP_Sound_Threat | UN-Peacekeepers threat.mp3 | 3,25 s |
| Abrechnung der gesammelten Verstöße (einmal pro vorhandenem Abrechnungsbrief) | UNP_Sound_RatingLose | UN-Peacekeepers - Rating lose.mp3 | 3,11 s |

## Tondateien und ältere Sounds

- 8 OGG-Vorbis-Dateien, 44,1 kHz. Waffe mono für räumliche Wiedergabe; übrige Sounds stereo, kamerabezogen. Nur unnötige leise Leerstellen wurden entfernt, keine musikalische Phrase erzwungen gekürzt. Kurze Grenzfades, angepasster RMS-Grundpegel anhand der bereitgestellten Original-UI-, Quest- und Waffen-Sounds. Keine Dynamikkompression, kein Tempo- oder Tonhöhenwechsel in der Bearbeitung.
- Native Lautstärke der Waffe im Spiel (65–75), Pitch-Variation (0,94–1,06) und Distanz (8–40) bleiben unverändert. UI-SoundDefs orientieren sich an nativen Brief-, Quest- und Klick-Lautstärken.
- Alte Datei `Sounds/UN/Peacekeeper_Crack.wav` und alte Definition `UN_Peacekeeper_Fire` bleiben byteidentisch vorhanden. Nur der 1.7-Patch tauscht am tatsächlichen UN-Gewehr `soundCast` aus. Die native 1.6-Verwendung bleibt identisch. Den 1.7-Patch deaktivieren, um den früheren Waffensound zu reaktivieren. Andere Vanilla-Sounds werden weder gelöscht noch global geändert.
- Neue Sounds nur im geladenen Ordner 1.7. Wenn eine neue Ereignis-SoundDef fehlt, behalten die Ereignisaufrufe ihr natives Audioverhalten. Der Waffenpatch setzt voraus, dass die zugehörige neue Def geladen wird.
- `UNSoundEvents` spielt nur an bestätigten Auslösern. Die native Brief-Wiedergabe wird bei einer eindeutig zugeordneten Ankunft oder beim eigenen Ereignisbrief unterdrückt. Bestehende Benachrichtigungen, Texte, Sprungziele, Pause, Zielgruppen und Questregeln bleiben gleich. Die native UN-Funkdialog-Wiedergabe nutzt die vorhandene `Window.soundAppear`; zurück zur Zentrale aus dem bereits geöffneten Funkdialog gibt keinen zweiten Funksound. Keine neue Sound-Unterdrückung für fremde Fraktionen.
- Gunstwarnung direkt beim tatsächlichen Grenzübertritt, nicht wiederholt während des Aufenthalts unterhalb der Grenze; der folgende bekannte Interventionsbrief spielt den Altton nicht zusätzlich ab. Baseline beim Laden ist keine neue Gunständerung. Bei erfolgreicher Erholung und erneutem Grenzübertritt erneut abspielen. Die Festnahme wird als konkreter feindseliger UN-Einsatz gewertet.
- Native Besucher, Genfer Delegation und explizite Hilfseinsätze sind erfasst; optionale Hospitality-Besucher nur am bestätigten Spawn-Hook der bekannten Signatur. Vorgeplatzierte Einheiten auf Missionskarten und manuelle Entwicklerspawn-Aktionen sind keine echten Ankunftsereignisse. Debug-Intervention verwendet hingegen den normalen Raidweg.
- Die Audiodatei für einen erfolgreichen Missionsabschluss gilt den regulären freiwilligen Missionsarten (einschließlich historischer Versorgung). Der separate Ultimatum-Erfolg behält seinen bisherigen Ton.

## Abnahme

CI: vorhandene Regeltests und Combat-Checks; 8 neue OGG-Dateien, 8 SoundDefs und ihre Clip-Pfade, 1.7-spezifischer Waffenpatch, Datei-Hashes, Erhalt aller historischen Asset-Hashes, neue 1.7-Assembly und unveränderte historische 1.6-Assembly werden überprüft. Keine Behauptung einer erfolgten Ingame-Abnahme.

Ingame auf Kopie eines Spielstands:
- UN-Waffe im einzelnen Schuss, Dreiersalve und bei mehreren Schützen; alter Crack nicht gleichzeitig, Lautstärke und Reichweite prüfen.
- Genfer Delegation, neutrale Besucher (mit/ohne Hospitality) und angeforderte militärische Hilfe: je ein Fanfaren-Sound bei tatsächlicher Ankunft; keine Wiedergabe bei Fehlschlag, Laden oder bloßer Pawn-Generierung.
- UN-Menu über Funkkontakt sowie Konsolen-Gizmo öffnen, navigieren, schließen und erneut öffnen; nicht doppelt beim Wechsel Funk/Zentrale.
- Debug-Gunst von -40 auf -50: Threat einmal; von -50 auf -60: kein neuer Threat; von -60 über -50 und wieder auf -50: erneut einmal. Ladetest mit Gunst unter -50. Separat tatsächliche Debug-Intervention: Trumpethit, nicht Threat als Ersatz für den Angriff.
- Missionsannahme bestätigen bzw. scheitern lassen; einmal bei erfolgreich angenommener Mission. Erfolg und Fehlschlag getrennt; Erfolg einmal, kein zusätzlicher Standard-Erfolgston. Historische Versorgung ebenfalls testen.
- Mehrere Verstöße bis zur bestehenden Sammelabrechnung: genau ein Rating-Lose-Sound beim Sammelbrief. Standardbenachrichtigungen anderer Fraktionen und übrige UN-Sounds unverändert.
- Abspielen unter pausiertem Spiel, Spielgeschwindigkeit, Soundeffektregler, Kameraabstand und mit typischen Kompatibilitätsmods prüfen.
