# UN-Absolute Liberation — initial integration
- RimWorld 1.6.4871; same package identity and existing notification update.
- One manual ground-target command launches nine native explosive rockets, fixed map-axis grid of centers at offsets -9, 0, +9 on X/Z. No forced miss; base radius 7.8 and bomb damage 50 per rocket, penetration 0.1. Native shielding/interception and explosion obstruction remain engine behavior.
- Doomsday baseline 4.5 s aim and cooldown (RimWorld Wiki / RimWorld 1.6.4871 item data); 2.25 s each before pawn multipliers. Vanilla Doomsday is single-use; UN version is reusable, no new ammunition mechanic. No secondary random incendiary blasts.
- Keep vanilla approximate 36-cell central targeting range and 8 kg mass. All nine centers must be inside map. Preview shows geometric union of blast cells; actual damage depends on terrain and engine.
- Proposed values pending player feedback: 160 plasteel, 60 uranium, 8 advanced components, crafting 10, 75000 work, market value 6500. Fabrication bench; Charged Shot and existing manufacturing permit. Unauthorized carrying follows existing rule. No NPC weapon distribution change.
- Launcher sprite extracted from approved design without side squares; transparent 128px weapon and 64px blue rocket. Native bomb visual/sound.
- In-game test: build/permit, manual aim, invalid border target, 9 exact cells, save/load while projectiles fly, damage/overlap, cooldown, friendly fire, native interceptors, all previous equipment.
