# Abnahme auf einer Spielstandkopie
Alle Laufzeittests sind offen. Zuerst nur Pflichtmods, dann jeweils eine Integration, zuletzt volle Modliste. Gleichen Ausgangsspielstand vor jedem Fall laden. Je Test Spielversion, Hash, Mods, Gunst vor/nach, Journal, Zielwahl und Log sichern.

| Fall | Zu prüfen |
|---|---|
| Delegation und neutraler Besuch | Fehlschuss ohne Treffer erzeugt keine AP12-Sofortstrafe. Sonderfälle wie Giftgas separat behandeln. |
| Gezieltes Gewehr, Nahkampf, Faust | Basisfaktor 1,25 bei regulären UN-Soldaten, kein alter Pauschalabzug. Schwelle −49/−50 prüfen. |
| Gemeinsame Intervention | Fehlschuss auf gemeinsamen Gegner mit UN-Treffer, auch bei nur missionslokaler Feindschaft. Zielreferenz prüfen. |
| Schilde und Rüstung | Persönlicher Gürtel, stationärer Schild, Armor Integrity und normaler Rüstungstreffer getrennt gegen Vanilla vergleichen. |
| Psycasts | Vanilla-Betäubung, Gedankenkontrolle, Fertigkeitsentzug, Meteor, Heilung. Meldungen und eventuelle doppelte Strafen erfassen. |
| Gebäude | Mauer, Siedlungsangriff, Explosion und Kreuzfeuer getrennt. Kein Waffenbonus auf Gebäudemeldung. |
| NPC gegen UN | Lokale Verteidigung, Zielverlust, Ablauf nach 1500 Ticks, Laden während Gefecht. |
| Missionsregression | Sieben Missionstypen, Questabschluss, Folgeauftrag, Shuttle, Ultimatum und Belohnung nach Save/Load. |
| Darstellung | Rüstung und Helm beider Rollen aus drei Richtungen, Schild, Ausrüstung, UN-Zentrale DE/EN. |

Offene Risiken: manuelle Soldatenarten fallen nicht automatisch unter MilitaryKind. Die Prüfung umfasst alle UN-Mechanoiden. Explosionen sind vom Zuschlag ausgenommen. Ein verirrtes Projektil ohne IntendedTarget hat keine garantierte Kreuzfeuerausnahme. Journal, Rohpunkte und sichtbare Gunst können abweichen. Keine dieser Beobachtungen ohne Freigabe umbalancieren.

AP36-Zusatztest: Gefangenen erfolgreich normal rekrutieren. UN-Gunst, Strafpunkte und Journal müssen durch die Rekrutierung selbst unverändert bleiben. Zusätzlich Versklavung (15 Punkte), Misshandlung und Rekrutierungsschutz eines UN-Missionsgastes separat prüfen. Alte Strafpunkte unverändert.

AP37-Zusatztests: siehe UNPeacekeepers/Documentation/AP37_DEBUG_ACTIONS.md.
