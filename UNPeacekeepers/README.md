# UN Peacekeepers 0.3.6 alpha — complete alpha release

Updated from live release/0.3.6-alpha HEAD `85412a0` with centralized quest completion, simplified automatic site clearance, individual guest stays and saved-quest repair. This is an experimental playable build for testing, not a claim that every scenario in the development document is finished. Target: RimWorld 1.6.4871, Harmony and VEF; Royalty for shuttle missions, Biotech for pollution. Managed DLL suitable for RimWorld on Mac M3.

## Package 1 — live quest displays

Uniform remaining time (game days, hours, minutes, rounded up), offer deadline or no fixed deadline, next-step text, persisted failure reasons, direct links from UN Central to active quests, including old supply contracts and the ultimatum. Existing saved failure reasons are unknown unless recorded; no retrospective assumptions. Mission deadlines, guest rules, reward amounts and map cleanup are retained. Enemy selection and military minimum strength are updated below. All six development packages are integrated. The CI-base requires finalization with the exact approved assets.

## Package 2 — guest stay and evacuation

Live group countdown is the latest valid individual guest-stay timer, not a predicted shuttle arrival. It is unavailable until all required remaining guest timers are valid. Individual status includes bleeding, anesthesia, guest status, natural exit, shuttle request, landed, boarded and departed. The existing 24-hour stay is unchanged. Mobile guests have up to six game hours after their stay to exit before fallback; downed guests or guests with no exit route are eligible immediately after the stay. Blocked requests retry once per game hour. An interrupted stay resets; an invalid pickup is unloaded before reuse. Existing dispatched legacy shuttles retain their flow. Actual confirmed departure before the mission deadline remains required. These are compile/rule-tested changes; in-game shuttle and guest AI need testing.

## Package 3 — medical treatment

All original patients must be accounted for. A living, fully recovered patient still at the field hospital counts at completion, unless observed at home or already on the saved guest route. Home patients require full recovery, the unchanged 24-hour guest stay and confirmed departure. Mixed groups complete automatically when both sets satisfy their conditions. Field recovery is rechecked rather than irrevocably credited. Saved home-route IDs and existing guest records are preserved; historic home visits without saved evidence cannot be inferred. Individual medical displays use the actual recovery predicates, show bleeding, acute injuries, treatable illnesses, required limb/implant and anesthesia. No estimated healing time is invented. If a bionic scenario cannot safely provide the implant, it uses the existing normal-injury fallback and updates the description. No medical balance or reward change.

## Package 4 — military objectives and handover

Defense duration is shown before acceptance and counts down from first map generation, with protected civilian/structure and remaining enemy counts. Guards and attackers count as neutralized when dead, downed, player prisoners, or observed leaving the map into the world; confirmed flight is revoked on return. A weaponless but combat-capable pawn is not neutralized. Exact enemy IDs and confirmed deaths/exits are saved; missing references without proof are not automatic success. Elite arrest and ultimatum display target/pickup phases and require verified boarding and actual timely departure. Failed pickup requests are throttled to one game hour. Original deadlines, combat budget, rewards and cleanup remain unchanged. Actual AI and shuttle behavior still require game testing.

## Package 5 — supplies, optional offers and payouts

Required, delivered and missing quantities are shown separately in the native quest log. Real delivery consumes only missing goods; exact validated completion is required. Optional offers have explicit acceptance expiry checks, no penalty for decline/expiry, a separate active count and acceptance through an active UN radio contact. The native offer letter can open the exact quest, decline the offer or postpone. Updated difficulty terms are shown before acceptance. New silver parcels use the exact quest ID, persist totals and dispatch status, and are retried hourly if safely blocked. A persisted pre-spawn uncertainty guard prevents ambiguous native/mod spawn outcomes from automatically paying twice; such payments are listed for review. Dispatch is not proof of landing or collection. Old unlinked parcels are retained without guessing their quest identity; old settled rewards are never automatically replayed. Reward amounts and mission durations unchanged.

## Package 6 — regression and release

CI checks the v0.3.5 cleanup implementation byte-for-byte, stable definitions and saved field names, all mission deadline boundaries, new reward-ledger guards, translations, DLL and archive. Follow-up base quantities use their original 30/90, stale pickup satisfaction is invalidated when the actual launch snapshot is invalid, and inconsistent/duplicate keyed parcels are held instead of replayed. Captured colony prisoners are not forced hostile by the local mission override. The approved asset overlay is applied separately and verified against the handover manifest. These checks do not run RimWorld: actual save/load, quest UI, guest/shuttle AI, pod landing, mod compatibility and native map removal require the in-game test checklist.

## Install

Install only the finalized installable ZIP, not the CI-base archive. The repository still has the older 20 armor/helmet PNGs. For the current 26-asset build, `tools/finalize_approved.py` combines the CI-base with the hash-verified approved source ZIP. The delivered `UN_Peacekeepers_v0.3.6-alpha_Design-Overhaul.zip` is already finalized; users do not compile or overlay assets. The approved assets and the packaged design documents must be included in the final ZIP. No game DLLs are shipped.

**Stable identity:** The archive always contains `UNPeacekeepers/`; keep `About/About.xml` packageId `local.geneva.unpeacekeepers` unchanged. Close RimWorld and replace the old local folder with the new one; keep backups outside Mods. If `About/PublishedFileId.txt` already exists, preserve it when replacing the folder. Do not install two copies simultaneously. Use a copy of your save for alpha testing.

**Steam Workshop:** No Workshop ID is assigned in this source snapshot. After first publication, Steam creates `About/PublishedFileId.txt`; retain the real ID, record it in the repository and include the same file in future release packages. Update that same Workshop item from the owning Steam account; do not create a new item for each version. The package ID remains unchanged for local and Workshop releases. Steam may distinguish local and Workshop copies in the active mod list; use only one and check load order when switching. GitHub downloads do not upload to Steam automatically.

Existing v0.2.9 supply orders retain their original handover and rewards; new orders use the new pool.

## Core implementation

- One local UN Central console button, no power/pawn required. Four live, movable tabs: overview, prison, history, rules. The window does not force pause or camera lock. Settings only in the game's mod settings. Normal pawn-operated comms provides aid and mission acceptance.
- Persistent ten-slot offer pool: 10 ordinary at 0..49; 5 ordinary/5 advanced at 50..79; 5 ordinary/4 advanced/1 elite at 80+. Slots may remain empty if no valid faction/site/leader exists or their individual three-day refill is pending. Maximum five accepted main missions (legacy supply orders count); optional follow-ups do not count. Offers do not reroll when the window opens.
- Ten days without accepting an order costs 10 UN goodwill, stopping at +50. Migration starts a fresh clock. Existing goodwill, prison assessment, raids/aid, equipment authorization, packageId and original DefNames are preserved.
- Ordinary/advanced/elite rewards: 1,500/5,000/10,000 base silver and +10/+20/+30 goodwill. The supported valid non-UN faction receives the same requested goodwill subject to its own hard diplomacy rules. Excess earned UN goodwill above +100 becomes 100 silver per point. Silver rewards and UN goodwill overflow arrive in native drop pods at a safe home-map landing spot near the orbital trade area. The dispatch letter links to the landing spot. Pending amounts are saved and retried until dispatch, with no replay of dispatched payments.
- Separate 25–500% mission difficulty. Existing offers update shown terms before acceptance when the setting changes; accepted contracts retain their values. No reroll of goods or targets. UN raid strength remains separate. +30 elite goodwill is a planning default.

## Seven core mission flows

Accept through the native UN radio dialog with the negotiating colonist at the working communications console. The quest log shows current terms and progress and leads to the relevant destinations. Offers show recipient, requirements, destination tile, risk and reward. Temporary sites are created only on acceptance.

1. Supply delivery: one ordinary or two/three advanced goods types. Carry real goods to the destination. At an existing friendly settlement, use the caravan handover command on its tile. At a temporary site, use the marked handover point, bringing colonists and goods within eight cells; a caravan can also hand over on the site's tile. Partial deliveries persist; only full delivery pays.
2. Medical assistance: all patients must recover from acute injuries and immunizable illness and be free of vanilla anesthesia. No room/bed/temperature condition or manual completion button. Optional basic ward remains. Field and home treatment may be combined. Field patients must be alive and fully recovered at completion; patients transported to the requesting home map each stay as guests for 24 game hours after full recovery, then depart normally or by pickup shuttle. 15% of medical offers are single-patient cases requiring a specific vanilla bionic arm/leg at the missing limb, with a matching item and medicine at the site. Ordinary/advanced and rescue patients have mixed small and heavier wounds. No custom anesthesia or surgery.
3. Evacuation: contact the exact civilians at the handover point, transport them to the requesting home map, stop bleeding and wait out anesthesia, then each stays one game day as a guest and must depart safely. No 80% completion.
4. Prisoner rescue: recover the exact people from a guarded camp and bring them home, stabilize them, then each stays one game day as a guest before departure. Destroying the base is not an objective. The tracked guards must be neutralized before taking custody; all rescued people must complete their guest stay and depart.
5. Protection: preserve all named people and the handover installation for the agreed duration and defeat/incapacitate the mission attackers. Initial implementation uses a single budgeted wave.
6. Intervention: a temporary conflict map prioritizes real enemies, with an isolated fallback when needed, supported defenders and UN allies. Enemy budget is storyteller ×1.5 × mission difficulty; supported defenders use 25%, UN support uses 10%. No global faction relation rewrites.
7. Elite arrest: reserves an available real hostile faction leader, never a clone. Capture that exact person alive, stabilize bleeding, return home as prisoner and load the UN shuttle. Budget ×3; UN support 10%. Offers can be unavailable when no suitable unreserved leader exists.

Shuttle rewards require successful execution of the physical launch, not merely the earlier loading signal. Dead/missing required people or expiry cause failure (−5). Cancellation after acceptance also costs −5; this is the explicit alpha default, with confirmation. Already handed-over goods are not refunded. Temporary civilian custody restores original factions on cleanup. Finished temporary sites and their world markers are removed automatically once player units, prisoners and other active quest targets have left and native safety permits. Abandoned cargo, ordinary NPCs and loot do not prevent closure; anything left behind can be lost. Native checks still protect incoming transports, pocket maps and blocking buildings. Existing settlements are not removed. Saved mission completion evidence is reconciled on load; ambiguous legacy payments are not repeated. The guest timer resets on relapse, and existing dispatched shuttles keep their old flow.

After a medical/protection success, one optional medicine delivery may be offered at a separate reserved tile. Its own temporary camp is created only on acceptance. Existing unaccepted follow-ups sharing an old camp migrate to a separate tile when available; accepted legacy follow-ups retain their original target and progress. It expires unaccepted after three days without penalty. If accepted it has its own full tier reward/deadline/failure result, no main slot, and cannot recurse. The main result is independent. A native choice letter shows the actual quantities, silver, goodwill, acceptance deadline and mission duration. It can open the exact quest, decline the offer or postpone. The optional contract uses the same active radio contact as a regular assignment.

## Conventions and pollution

Existing prison penalties/recovery stay unchanged. New reliable event hooks cover deliberately ordered unprovoked pawn attacks, deliberate killing of already downed opponents or noncombatant unarmed civilians, execution, abuse, harvest/removal intent, prisoner recruitment, enslavement, unauthorized UN gear, vanilla toxic-gas release and toxic-gas projectiles. Highest applicable aggression penalty is counted once per encounter window, not per bullet. Pre-damage status prevents counting a killing blow that merely downs an active fighter as an execution. Defence and mission combat authorization are local to registered attackers.

Own pollution is tracked only through proven source contexts: owned machine emission, traceable waste decay and player-instigated explosion cell processing. Previously polluted cells and unassigned/mod-bypassed effects are not attributed retroactively. Cleaning removes ownership. One weighted periodic penalty covers loaded home maps every three days. Explicit caravan waste abandonment accumulates in groups of five, preserving the remainder. Safe storage/normal disposal is not charged.

Prisoner experiments and proven fatal starvation are added in 0.3.1. Completed player-owned gene extraction, completed softscan, destructive ripscan (including fatal cancellation), and configured prisoner surgeries such as InstallMindscrew cost 20 points. Only a confirmed actual death from the explicitly lethal Malnutrition culprit, without a damage event, costs 30. Ordinary diseases, blood loss, regeneration coma and deathrest never automatically count as negligent deaths. The optional XML rule list allows exact RecipeDef or direct-target AbilityDef names and scanner ThingDefs to be added; unconfigured actions are not treated as experiments. A configured surgery that actually enters its worker is counted even if surgery fails; the overlapping generic surgery or harvest penalty is suppressed for that recipe. Unknown or ambiguous causes are not charged. Existing penalties, journal, recovery and ultimatum logic are reused. The new hooks are compile-tested but not exercised in-game. Unknown mod events are conservatively ignored. The event hooks are not a guarantee of coverage for every modded weapon, surgery, recruitment mechanism or attack source.

## Ultimatum

100 unconsumed raw crime points within ten days create a separate mandatory three-day quest, independent of current goodwill/clamping and the five slots. Select a leader in UN Central. The deadline runs even without selection; a locked target cannot be swapped. Successful living shuttle surrender grants +20; refusal/expiry costs −20 and schedules a targeted capture detail. If no leader has been selected, the arrest remains pending and the UI permits selection. Triggering points are consumed once. Capture troops pursue the selected person with clubs and kidnap if downed, rather than receiving a colony-destruction job; combat can still be lethal. A new regular UN raid waits while the capture operation is active, without resetting its timer.

## Validation and unfinished scope

CI compiles the managed DLL and runs pure rule tests plus localization, definition, XML and repository-asset checks. The finalized installation archive independently checks all approved asset hashes, including 20 exact PNG replacements. Static tests are NOT engine integration tests. No real save load or full in-game mission has been run here. Test the three-way bridge between quest log, caravan/map objectives and shuttle carefully on a copied save.

Still outside this first alpha: full scenario weights and complications, all four fully furnished UN base variants, the complete optional-combination matrix, multi-wave protection, existing-base/Custom Base Framework combat placement, additional medical variants and dedicated vehicle-framework arrival support. Vanilla caravans and site visit paths are used; modded vehicles/transport need separate verification. Medical and evacuation missions have guards from the first visit; supply deliveries are unchanged. NPC conflicts use existing hostility, mission-local hostility and isolated fallback factions rather than a diplomacy-mod war API. Forecasts are current-state previews, not guarantees.

Compatibility with direct field writes, mods replacing native combat/transport behavior, and the entire supplied mod list is not guaranteed. Do not downgrade/remove this version after saving its new quest/component classes. The previously approved crafting, Liberation and equipment changes are retained. The final archive uses the 20 approved armor PNGs from the previous installed ZIP plus the other six approved assets, without regenerating or modifying graphics. The repository asset synchronization is still open; do not install the CI-base archive.

## Convention opening mission and initial enemies

Once per game, ten UN soldiers visit an eligible player home after UN initialization (first attempt after 2,500 ticks, about one game hour). Sign the Geneva Convention for exactly +20 UN goodwill or decline for −20. The decision and delegation persist; loading a pending decision reopens it without repeating the visitors or reward. Existing saves receive the encounter once if still eligible. The delegation leaves after the answer or its one-day visit; a still-unanswered decision remains available.

Medical assistance and evacuation (kinds 1–2) have initial human guards: `max(300, storyteller threat × 1.5) × mission slider`, with approximately four guards at early-game default settings (typically 3–5); 25–500% difficulty continues to scale their count. An existing enemy group suppresses a second rescue group.

Selection first prefers actual player enemies also hostile to the supported faction, then other actual player enemies. If unavailable, suitable human combat FactionDefs marked permanent/natural enemy are preferred, then suitable existing faction templates, then any suitable human combat FactionDef. Player, UN and the rescued/supported faction are excluded. A neutral template is never converted into a global enemy: a hidden temporary faction is generated and registered, with relations only involving that new faction. Mission-local hostility connects the tracked enemies to player units, free rescue targets and supporting troops. No existing pair of factions has its diplomacy rewritten. Worlds without any suitable human combat definitions remain unsupported and report a missing enemy.

Prisoner rescue, protection, intervention and elite arrest (kinds 3–6) generate **at least six actual enemies at every difficulty**, including the reserved leader in arrest missions. The normal storyteller/slider group is generated once; only its deficit is filled. More than six generated enemies are retained. Native support budgets (UN 10%, intervention defenders 25%) are unchanged. Arrest still requires an available real hostile leader and never invents or clones one.

The enemy faction reference, generated flag and pawn roster retain their save keys. Quest reservation protects temporary enemies during offered/active quests; native faction cleanup handles them afterward when no protected pawns remain. Already generated sites are not repopulated after casualties, save/load or revisits, including old saves below the new floor. Unvisited accepted sites use the new floor when first generated.

## Retained equipment, rewards and interface

Absolute Liberation is a plasma cluster launcher; about 10% of newly generated UN soldiers receive it. Eligible advanced/elite rewards independently roll 5% for an AI persona core and 10% for a techprof subpersona core. Existing pawn equipment is not rerolled. Approved crafting costs and requirements remain: armor (450 plasteel, 150 uranium, 18 advanced components, one techprof core; crafting 15), helmet (150 plasteel, 150 uranium, three advanced components, one AI core; crafting 15), charge rifle (160 plasteel, eight advanced and 24 industrial components; crafting 16), Liberation (320 plasteel, 120 uranium, 16 advanced and 48 industrial components; crafting 20).

Liberation targets 30–120 cells away, requires every planned blast to be at least five cells from the shooter when released, and has 4.5-second aim and cooldown before modifiers. No immunity after firing. UN content uses dark blue surfaces and light blue section headings. Upon acceptance a short native message confirms the assignment. The native quest log shows progress, time limits, rewards, the next step and eligible actions.

## Mac M3 installation

Download the finalized ZIP, extract its `UNPeacekeepers` folder into RimWorld's Mods folder, replacing the previous copy rather than keeping two versions. Enable Harmony, Vanilla Expanded Framework and this mod in the existing order. The package ID remains `local.geneva.unpeacekeepers`. All 26 approved assets are hash-verified. No Windows-only native binary or local compilation is required.

## UI design and Mac installation

The binding UI specification is [DESIGN_MASTER.md](Documentation/DESIGN_MASTER.md). See the [UI inventory](Documentation/UI_DESIGN.md) and [in-game test matrix](https://github.com/PhillipFrei/UN-Peacekeepers/blob/release/0.3.6-alpha/docs/v0.3.6-ingame-checklist.md).

On Steam for Mac, open RimWorld → Properties → Installed Files → Browse. Replace the existing local mod folder with `UNPeacekeepers` from the final ZIP in `Mods`. If Steam opens a folder containing only the application bundle, use Finder → Show Package Contents and locate the existing RimWorld `Mods` directory. Enable Harmony, Vanilla Expanded Framework and UN Peacekeepers in the game. Check the SHA256 alongside the ZIP with `shasum -a 256 -c UN_Peacekeepers_v0.3.6-alpha_AP8_Final.zip.sha256`.

### Geneva Convention decision letter correction
The ten-person initial delegation now uses a persistent native ChoiceLetter with the approved UN emblem, a live jump action and postpone/sign/decline options. Actual goodwill delta and final decision remain in the native archive. Unanswered legacy encounters are recovered (including prior aborted state 4 when UN becomes available); answered encounters are never repeated. A sealed base no longer prevents a safe map-edge delegation. Gameplay values remain +20/-20 within existing goodwill bounds. Engine testing remains required.

### AP 1 – Central native notification system
New UN standard letters retain language-independent saved ownership/critical-priority metadata without a redundant report banner. Legacy report prefixes are recognized only for display. Native letter types, actions and archive remain authoritative; important UN dialogs use the existing emblem and accent when sufficient space permits. Closed supplemental offers keep their original content plus the recorded decision. No gameplay changes. In-game rendering, save/reload and mixed vanilla/mod letter verification remain open; event-specific navigation and reports follow later work packages.

### AP 2 – Native navigation
Event references are preserved for batched violations, actual affected prisoners, pollution sites, ultimatum/capture/shuttle letters and reward delivery quest links. Only valid targets and accessible quests are offered when opening native UN letters. Old notifications without recorded targets remain readable without invented links. No gameplay changes; in-game verification remains required.

### AP 3 – Diplomatic and humanitarian communications
German/English reports separate observed goodwill, nominal points, grouped violations, assessment scope, prerequisites and next steps. Pending pre-AP3 violation lines remain readable; new entries preserve their numeric facts and native targets. The original Geneva offer is retained when the actual decision is archived. No changes to penalties, timings, rules, visitor/Hospitality logic or equipment. In-game verification remains required.

### AP 4 – Military communications
Structured DE/EN ultimatum and military reports, confirmed surrender completion letter, observed goodwill change, evidence-based arrest status. Native UN intervention and reinforcement letters are identified in the two explicit dispatch scopes and retain their original types, targets and actions. No duplicate success popup or gameplay changes. In-game incident attribution and save/reload verification remain open.

### AP 5 – Native quest progress
Measured UN-only quest sections, evidence-based progress bars, individual medical/guest status, observational hostile count and persistent progress snapshot before mission cleanup. Legacy supplies and ultimatum retain available result information. No new completion requirements or reward changes. AP6 adds financial settlement results. In-game rendering and save migration remain unverified.

### AP 6 – Mission outcomes and rewards
Native completion reports include individual final progress and persisted goodwill observations, silver settlement and dispatch status, and bonus core roll results. The quest log remains authoritative for live payment status. Missing historical values remain unknown; no repeat reward, no changed reward or mission rules. In-game verification remains open.

### AP 7 – Unified UI
Dashboard prioritizes goodwill, permissions and active quest links; narrow tables stack values. Native radio dialogue groups services and shows requirements and actual blocked reasons. Existing settings have individual explanations; no new settings. Native tooltips and existing icons remain. In-game layout and interaction checks remain open.

### AP 8 – Final technical acceptance
See Documentation/RELEASE_ACCEPTANCE.md for the consolidated AP1–8 audit, open engine tests and limitations. Invalid letter targets and ambiguous Geneva goodwill observation are isolated without changing game rules or retrying the decision. The CI base requires the approved asset finalization step. The final package is an alpha test build, not a runtime-certified or published Workshop release.

### AP9 – Faction emblem
New original globe-and-olive-branch insignia for faction identity, native UN choice letters and UNTheme. The original 26 assets, equipment, action icons and preview remain unchanged. The faction remains hidden. Existing native standard letter priority icons remain intact. 27 assets in the final manifest; use AP8 or later approved-assets package for finalization. See Documentation/EMBLEM_AP9.md. In-game verification pending; AP10–14 not part of this package.

### AP10 – Visual in-game correction
AP8 screenshots revealed insufficient hierarchy and spacing. UN native NodeTree content now has a measured title/emblem, independent rich-text GUIStyle, larger headings, centered native input buttons and bounded scroll regions. Original DiaOption activation and special hyperlinks remain native. Dashboard, quest and settings typography share the same styles; no gameplay or asset changes. Actual screenshots/runtime verification pending. AP11–14 separate.

### AP11 – Dashboard performance
Tab-local read-only snapshots, real-time refresh while paused, reuse of prison inspections for the display forecast, bounded measurement cache and visible-only row painting. Native scroll view gets its actual content extent before drawing. No gameplay or AP10 style changes. Mac M3 in-game performance and responsiveness still require testing.
