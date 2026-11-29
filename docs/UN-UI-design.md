# UN UI design migration

Baseline: release/0.3.6-alpha at 9ac74425d80b62f2bb2b8c9288d50e525287f418.
Reference: UN_UI_Designanpassung_Uebergabe(1).zip (UEBERGABE, UI_DESIGNSPEZIFIKATION, UI_THEME_VORSCHLAG, IMPLEMENTIERUNG_UND_TESTS, STARTPROMPT).
Existing choice letters use native RimWorld dialogs and UN_SupplementOfferLetter blue (0.35,0.65,0.95); quest text uses UNQuestDisplay. Preserve native font and this informational color; extend with approved navy/cyan palette and semantic colors.
Phase 1: UNTheme and UNWidgets only, cached existing UN/Icon, scoped GUI state, native button interaction. No new package IDs, definitions, saves, rules, or gameplay changes.
Phase 2: UNCentralWindow (largest current custom window, nominal 900 x 800). Preserve its four tabs, all conditions and actions, no global UI patch.
Pending: communications dialog, settings, mission window, letters, gizmos and other owned surfaces; runtime tests, including small resolutions, German/English, existing mod list and Mac M3.
