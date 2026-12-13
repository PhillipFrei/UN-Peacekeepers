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
            if((pawn?.kindDef?.defName!="UN_Peacekeeper"&&!UNCommanders.IsCommander(pawn))||!UNContact.IsUN(pawn.Faction)||pawn.equipment==null||
                !pawn.RaceProps.ToolUser||!pawn.health.capacities.CapableOf(PawnCapacityDefOf.Manipulation)||
                pawn.WorkTagIsDisabled(WorkTags.Violent)||pawn.WorkTagIsDisabled(WorkTags.Shooting))return;
            try
            {
                bool launcher=Rand.ChanceSeeded(UNMissionPolicy.LauncherChance,pawn.thingIDNumber^0x314E554C);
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
}
