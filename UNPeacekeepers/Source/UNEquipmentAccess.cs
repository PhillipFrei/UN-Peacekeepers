using System.Collections.Generic;
using System.Linq;
using System.Text;
using HarmonyLib;
using RimWorld;
using Verse;

namespace UNPeacekeepers
{
    // Generation and trade gates only. Never sweep a save or destroy existing equipment.
    internal static class UNEquipmentAccess
    {
        internal static void Initialize()
        {
            // Def caches may have been populated before Harmony startup.
            ThingSetMakerUtility.allGeneratableItems.RemoveAll(Exclusive);
        }
        internal static bool Exclusive(ThingDef def) => UNEquipmentPolicy.Exclusive(def?.defName);
        internal static bool AllowedSoldier(Pawn pawn) => UNContact.IsUN(pawn?.Faction) ||
            (pawn?.Faction?.IsPlayer == true && UNEquipmentPolicy.ManualKind(pawn.kindDef?.defName));

        [HarmonyPatch(typeof(ThingSetMakerUtility), nameof(ThingSetMakerUtility.CanGenerate))]
        static class RandomPool
        {
            static void Postfix(ThingDef __0, ref bool __result)
            { if (Exclusive(__0)) __result = false; }
        }

        // Market-value rewards also enumerate filters directly, bypassing CanGenerate.
        [HarmonyPatch(typeof(ThingSetMakerUtility), nameof(ThingSetMakerUtility.GetAllowedThingDefs))]
        static class RandomRewards
        {
            static void Postfix(ref IEnumerable<ThingDef> __result)
            { __result = __result.Where(d => !Exclusive(d)); }
        }

        // Existing trader stock bypasses tradeability on the buying side. Hide both
        // sides at the trade-list boundary; keep every underlying saved item intact.
        [HarmonyPatch(typeof(TradeDeal), "AddToTradeables")]
        static class ExistingStock
        {
            static bool Prefix(Thing __0) => !Exclusive(__0?.GetInnerIfMinified()?.def);
        }

        // Required apparel and ideology requirements bypass generateAllowChance.
        [HarmonyPatch(typeof(PawnApparelGenerator), "CanUseStuff")]
        static class ForeignApparel
        {
            static void Postfix(Pawn __0, ThingStuffPair __1, ref bool __result)
            { if (Exclusive(__1.thing) && !AllowedSoldier(__0)) __result = false; }
        }

        [HarmonyPatch(typeof(MassUtility), nameof(MassUtility.Capacity))]
        static class ArmorCargo
        {
            static void Postfix(Pawn __0, StringBuilder __1, ref float __result)
            {
                bool worn = __0?.apparel?.WornApparel.Any(a => a.def.defName == "UN_PeacekeeperArmor") == true;
                float bonus = UNEquipmentPolicy.CargoBonus(worn, __0 != null && MassUtility.CanEverCarryAnything(__0));
                if (bonus == 0f) return;
                __result += bonus;
                if (__1 != null) __1.AppendLine().Append("  - ").Append("UN20_CargoBonus".Translate(bonus.ToStringMassOffset()));
            }
        }
    }
}
