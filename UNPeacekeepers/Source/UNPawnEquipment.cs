using System;
using HarmonyLib;
using RimWorld;
using Verse;

namespace UNPeacekeepers
{
    // Only newly generated human UN soldiers. Capture operations still replace weapons with clubs.
    [HarmonyPatch(typeof(PawnWeaponGenerator),nameof(PawnWeaponGenerator.TryGenerateWeaponFor))]
    internal static class UNPawnEquipment
    {
        static void Postfix(Pawn __0)
        {
            var pawn=__0;
            if((!UNEquipmentPolicy.MilitaryKind(pawn?.kindDef?.defName)&&pawn?.kindDef?.defName!="UN_Trader")||!UNContact.IsUN(pawn.Faction)||pawn.equipment==null||
                !pawn.RaceProps.ToolUser||!pawn.health.capacities.CapableOf(PawnCapacityDefOf.Manipulation)||
                pawn.WorkTagIsDisabled(WorkTags.Violent)||pawn.WorkTagIsDisabled(WorkTags.Shooting))return;
            try
            {
                bool launcher=pawn.kindDef.defName==UNEquipmentPolicy.Heavy;
                var def=DefDatabase<ThingDef>.GetNamed(launcher?"UN_AbsoluteLiberation":"UN_ChargeRifle");
                if(pawn.equipment.Primary?.def==def)return;
                // The old random weapon budget is lower than the new market prices.
                // Make the selected weapon directly, and preserve native gear postprocessing.
                var weapon=(ThingWithComps)ThingMaker.MakeThing(def);
                PawnGenerator.PostProcessGeneratedGear(weapon,pawn);
                pawn.equipment.DestroyAllEquipment();
                pawn.equipment.AddEquipment(weapon);
            }
            catch(Exception ex){Log.Error("[UN Peacekeepers] UN weapon generation failed: "+ex);}
        }
    }

    [HarmonyPatch(typeof(PawnGenerator),nameof(PawnGenerator.GeneratePawn),new[]{typeof(PawnGenerationRequest)})]
    internal static class UNMilitaryGeneration
    {
        // A regular UN_Commander selected in Pawn Editor is not a manual kind.
        // Generate the selected military kind as a fresh adult, even with no
        // faction/player faction and a caller requesting no native equipment.
        // Do not touch foreign factions or loaded/already spawned pawns.
        static bool Allowed(Faction f)=>f==null||f.IsPlayer||UNContact.IsUN(f);
        [HarmonyPriority(Priority.Last)]
        static void Prefix(ref PawnGenerationRequest __0,out bool __state)
        {
            __state=Allowed(__0.Faction)&&UNEquipmentPolicy.MilitaryKind(__0.KindDef?.defName);
            if(!__state)return;
            __0.MustBeCapableOfViolence=true;
            __0.ForceGenerateNewPawn=true;
            __0.ForceNoGear=false;
            __0.AllowedDevelopmentalStages=DevelopmentalStage.Adult;
            var previous=__0.ValidatorPreGear;
            __0.ValidatorPreGear=p=>(previous==null||previous(p))&&
                !p.WorkTagIsDisabled(WorkTags.Shooting)&&p.health.capacities.CapableOf(PawnCapacityDefOf.Manipulation);
        }
        [HarmonyPriority(Priority.Last)]
        static void Postfix(Pawn __result,bool __state)
        {
            if(!__state||__result==null||__result.Spawned||__result.ParentHolder!=null||
                !Allowed(__result.Faction)||!UNEquipmentPolicy.MilitaryKind(__result.kindDef?.defName))return;
            try
            {
                if(!UNCommanders.GearMatches(__result)&&
                    !UNManualSoldiers.Equip(__result,__result.kindDef.defName==UNEquipmentPolicy.Heavy,
                        __result.kindDef.defName==UNEquipmentPolicy.Commander))
                    Log.Warning("[UN Peacekeepers AP28 Fix] Explicit military equipment failed for "+__result.kindDef.defName);
                if(!UNCommanders.GearMatches(__result))
                    Log.Warning("[UN Peacekeepers AP28 Fix] Incomplete gear after generation for "+__result.kindDef.defName);
            }
            catch(Exception ex){Log.Error("[UN Peacekeepers AP28 Fix] Military gear generation failed: "+ex);}
        }
    }
}
