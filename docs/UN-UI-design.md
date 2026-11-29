# UN UI design migration

Baseline: release/0.3.6-alpha at 9ac74425d80b62f2bb2b8c9288d50e525287f418.
Reference: UN_UI_Designanpassung_Uebergabe(1).zip (UEBERGABE, UI_DESIGNSPEZIFIKATION, UI_THEME_VORSCHLAG, IMPLEMENTIERUNG_UND_TESTS, STARTPROMPT).
Existing choice letters use native RimWorld dialogs and UN_SupplementOfferLetter blue (0.35,0.65,0.95); quest text uses UNQuestDisplay. Preserve native font and this informational color; extend with approved navy/cyan palette and semantic colors.
Phase 1: UNTheme and UNWidgets only, cached existing UN/Icon, scoped GUI state, native button interaction. No new package IDs, definitions, saves, rules, or gameplay changes.
Phase 2: UNCentralWindow (largest current custom window, nominal 900 x 800). Preserve its four tabs, all conditions and actions, no global UI patch.
Pending: communications dialog, settings, mission window, letters, gizmos and other owned surfaces; runtime tests, including small resolutions, German/English, existing mod list and Mac M3.

Phase 3: native UN faction radio dialog retains its original greeting and choices, with localized UN heading and live negotiator/goodwill. Both settings entry points share themed, scrollable content with unchanged keys, bounds, quantization and defaults. Native controls and native dialogue chrome remain deliberately for compatibility.
Phase 4: responsive mission list with distinct active/offer sections, individually measured title/status/description/part details and readable disabled reasons. Existing accept/cancel/decline and quest state gates unchanged. The native quest log remains untouched. Pending: native/custom letter presentation, own gizmos and other actions, runtime QA.

Phase 5: all explicit mod-owned letter issuance sites route through shared UNNotice presentation or the existing supplemental choice letter. Color-coded localized transmission heading, unchanged original title/text, native LetterDef, sound, targets and quest reference. Optional brief adds highlighted requirements, rewards, deadlines and conditions; live terms refresh and all native choices retained. Existing saved letters and vanilla/other-mod-generated letters are intentionally not migrated or restyled. Native letter window chrome remains native for compatibility; no global patches. Runtime rich-text display and UI scaling require player testing.

Phase 6: cached local navy/cyan action icons for radio dashboard, delivery (caravan and site), custody (site and marker) and safe cleanup; standard info icon fallback. Existing native actions, enabled conditions, groupability and cleanup guard unchanged. Contextual hints retain the mission description and distinguish allowed cleanup from blocked cleanup. Cancellation uses a warning-colored heading, native confirmation stays intact. Existing UN shield ability and weapon icons already use UN graphics and are deliberately untouched; no modifications to original Defs or other mods' gizmos. No new texture assets to install.

## Approved readability revision
The previous navy/cyan palette is superseded by the brighter blue-grey theme in UNTheme.cs and Documentation/UI_THEME.json. White normal and active button text; light grey secondary text; cyan mainly for borders; brighter status colours. Standard buttons and header grow to 36/72. Test contrast >=4.5:1 on intended surfaces, native letters, all tabs, missions, settings and UI scale. No changes to equipment textures or native input.
