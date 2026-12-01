# UN Peacekeepers UI

The binding [design specification](../UNPeacekeepers/Documentation/DESIGN_MASTER.md) was approved on 1 December 2026. The [surface inventory](../UNPeacekeepers/Documentation/UI_DESIGN.md) lists the active entry points. The [notification design](../UNPeacekeepers/Documentation/NOTIFICATION_DESIGN.md) records the letter and message behavior.

The implementation starts from release commit `8346d764fb0b25c6e9eb2fa33830fdc6579c4e39`. The RimWorld 1.6 APIs for native communication, dialogue, letters, navigation and quest display were checked against the supplied Assembly-CSharp reference. The in-game viewing, old-save and mod-combination checks are tracked in the [test matrix](v0.3.6-ingame-checklist.md).

AP1–8 refine this implementation. The packaged [release acceptance](../UNPeacekeepers/Documentation/RELEASE_ACCEPTANCE.md) records each work package, known limitations and the full runtime checklist. The Geneva encounter uses a native choice letter and the native archive. UI presentation and mod combinations still require game execution.
