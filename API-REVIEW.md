# AP35 API audit
Target net10.0, RimWorld 1.7.5026-unstable. Check both csproj files before upgrading. Keep 1.6 binaries unchanged. The previous API review is archived.

- UNIsolation.WeaponContext patches Faction.Notify_MemberTookDamage. Its thread-local weapon flag is restored by a Harmony finalizer.
- MutationGate filters TryAffectGoodwillWith for AttackedMember, AttackedBuilding, AttackedSettlement and UsedHarmfulAbility. GoodwillGate admits scoped calls. ExactScores lets native adjustment run for combat. UNContact.SyncInterventionRelation maintains the −50 boundary.
- Native faction logic checks crossfire using the intended target. Missing intent, area effects, mission-specific hostility and other Harmony patches require runtime testing.
- UNDefense ignores player attackers in ObserveDamage. NPC response still uses the local target override and native JobGiver_AIFightEnemies. See docs/AP35/TESTPLAN.md.
