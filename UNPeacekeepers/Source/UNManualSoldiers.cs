using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using LudeonTK;
using RimWorld;
using Verse;

namespace UNPeacekeepers
{
    internal static class UNManualSoldiers
    {
        // Applies only to the two new opt-in kinds, never the existing mission kind.
        [HarmonyPatch(typeof(PawnGenerator), nameof(PawnGenerator.GeneratePawn), new[] { typeof(PawnGenerationRequest) })]
        static class GenerateManual
        {
            static void Prefix(ref PawnGenerationRequest __0)
            {
                if (!UNEquipmentPolicy.ManualKind(__0.KindDef?.defName)) return;
                if (__0.Faction != null && !__0.Faction.IsPlayer && !UNContact.IsUN(__0.Faction))
                {
                    // A foreign faction's random/fallback generator must not acquire a UN kind.
                    __0.KindDef = __0.Faction.def.basicMemberKind ?? PawnKindDefOf.Colonist;
                    return;
                }
                __0.MustBeCapableOfViolence = true;
                __0.ForceGenerateNewPawn = true;
                __0.ForceNoGear = false;
                __0.AllowedDevelopmentalStages = DevelopmentalStage.Adult;
                var previous = __0.ValidatorPreGear;
                __0.ValidatorPreGear = p => (previous == null || previous(p)) &&
                    !p.WorkTagIsDisabled(WorkTags.Shooting) && p.health.capacities.CapableOf(PawnCapacityDefOf.Manipulation);
            }
            [HarmonyPriority(Priority.Last)]
            static void Postfix(Pawn __result)
            {
                if (UNEquipmentPolicy.ManualKind(__result?.kindDef?.defName) &&
                    (__result.Faction == null || __result.Faction.IsPlayer || UNContact.IsUN(__result.Faction)))
                    if(!Equip(__result, __result.kindDef.defName == "UN_ManualHeavy", __result.kindDef.defName == "UN_ManualCommander"))
                        Log.Warning("[UN Peacekeepers AP28 Fix] Manual pawn equipment failed: "+__result.kindDef.defName);
            }
        }

        internal static bool Equip(Pawn pawn, bool heavy, bool commander=false)
        {
            if (pawn?.apparel == null || pawn.equipment == null || pawn.inventory == null ||
                !pawn.RaceProps.Humanlike || pawn.Dead || pawn.WorkTagIsDisabled(WorkTags.Violent) ||
                pawn.WorkTagIsDisabled(WorkTags.Shooting) || !pawn.health.capacities.CapableOf(PawnCapacityDefOf.Manipulation))
                return false;
            var armor = DefDatabase<ThingDef>.GetNamed(commander ? UNEquipmentPolicy.CommanderArmor : "UN_PeacekeeperArmor");
            var helmet = DefDatabase<ThingDef>.GetNamed(commander ? UNEquipmentPolicy.CommanderHelmet : "UN_PeacekeeperHelmet");
            if (!ApparelUtility.HasPartsToWear(pawn, armor) || !ApparelUtility.HasPartsToWear(pawn, helmet)) return false;
            foreach (var def in new[] { armor, helmet })
            {
                if (pawn.apparel.WornApparel.Any(a => a.def == def)) continue;
                foreach (var old in pawn.apparel.WornApparel.Where(a => !ApparelUtility.CanWearTogether(def, a.def, pawn.RaceProps.body)).ToList())
                {
                    pawn.apparel.Remove(old);
                    if (!pawn.inventory.innerContainer.TryAdd(old, false))
                    { pawn.apparel.Wear(old, false); return false; }
                }
                var apparel = (Apparel)ThingMaker.MakeThing(def);
                PawnGenerator.PostProcessGeneratedGear(apparel, pawn);
                pawn.apparel.Wear(apparel, false);
                if (apparel.Wearer != pawn)
                { pawn.inventory.innerContainer.TryAdd(apparel, false); return false; }
            }
            var weaponDef = DefDatabase<ThingDef>.GetNamed(heavy && !commander ? "UN_AbsoluteLiberation" : "UN_ChargeRifle");
            if (pawn.equipment.Primary?.def != weaponDef)
            {
                var old = pawn.equipment.Primary;
                if (old != null)
                {
                    pawn.equipment.Remove(old);
                    if (!pawn.inventory.innerContainer.TryAdd(old, false))
                    { pawn.equipment.AddEquipment(old); return false; }
                }
                var weapon = (ThingWithComps)ThingMaker.MakeThing(weaponDef);
                PawnGenerator.PostProcessGeneratedGear(weapon, pawn);
                pawn.equipment.AddEquipment(weapon);
            }
            // Apparel abilities are temporary native abilities, refreshed by Wear.
            // Do not permanently GainAbility: taking the armor off must remove it.
            return true;
        }

        [DebugAction("UN Peacekeepers", "Spawn rifleman / Schütze", allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void Rifleman() => ChooseFaction(false, false);
        [DebugAction("UN Peacekeepers", "Spawn heavy soldier / Schwerwaffensoldat", allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void Heavy() => ChooseFaction(true, false);
        [DebugAction("UN Peacekeepers", "Spawn commander / Kommandant", allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void Commander() => ChooseFaction(false, false, true);
        [DebugAction("UN Peacekeepers", "Spawn squad / Trupp", allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void Squad() => ChooseFaction(false, true);
        [DebugAction("UN Peacekeepers", "Equip existing pawn / Pawn ausrüsten", allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void EquipExisting()
        {
            Find.WindowStack.Add(new FloatMenu(new List<FloatMenuOption> {
                new FloatMenuOption("UN20_Rifleman".Translate(), () => EquipTool(false)),
                new FloatMenuOption("UN20_Heavy".Translate(), () => EquipTool(true)),
                new FloatMenuOption("UN28_Commander".Translate(), () => EquipTool(false, true)) }));
        }
        static void EquipTool(bool heavy, bool commander=false)
        {
            DebugTools.curTool = new DebugTool("UN20_Equip".Translate(), () => {
                var pawn = UI.MouseCell().GetFirstPawn(Find.CurrentMap);
                if (pawn == null || !(pawn.Faction?.IsPlayer == true || UNContact.IsUN(pawn.Faction)) || !Equip(pawn, heavy, commander))
                    Messages.Message("UN20_CannotEquip".Translate(), MessageTypeDefOf.RejectInput, false);
            });
        }
        static void ChooseFaction(bool heavy, bool squad, bool commander=false)
        {
            var options = new List<FloatMenuOption> {
                new FloatMenuOption("UN20_PlayerFaction".Translate(), () => SpawnTool(Faction.OfPlayer, heavy, squad, commander)) };
            var un = Find.FactionManager.AllFactionsListForReading.FirstOrDefault(f => UNContact.IsUN(f) && !f.defeated && !f.deactivated);
            if (un != null) options.Add(new FloatMenuOption("UN20_UNFaction".Translate(), () => SpawnTool(un, heavy, squad, commander)));
            else options.Add(new FloatMenuOption("UN20_NoUNFaction".Translate(), null));
            Find.WindowStack.Add(new FloatMenu(options));
        }
        static void SpawnTool(Faction faction, bool heavy, bool squad, bool commander)
        {
            DebugTools.curTool = new DebugTool("UN20_Spawn".Translate(), () => {
                var map = Find.CurrentMap;
                var cell = UI.MouseCell();
                if (!cell.InBounds(map) || !cell.Standable(map)) return;
                for (int i = 0; i < (squad ? 4 : 1); i++)
                {
                    string role=squad ? UNEquipmentPolicy.KindForSlot(i,4) : commander ? UNEquipmentPolicy.Commander : heavy ? UNEquipmentPolicy.Heavy : UNEquipmentPolicy.Rifleman;
                    var kind = DefDatabase<PawnKindDef>.GetNamed(role==UNEquipmentPolicy.Commander ? "UN_ManualCommander" :
                        role==UNEquipmentPolicy.Heavy ? "UN_ManualHeavy" : "UN_ManualRifleman");
                    var pawn = PawnGenerator.GeneratePawn(new PawnGenerationRequest(kind, faction, forceGenerateNewPawn: true,
                        mustBeCapableOfViolence: true));
                    GenSpawn.Spawn(pawn, CellFinder.RandomClosewalkCellNear(cell, map, 3), map);
                }
            });
        }
    }
}
