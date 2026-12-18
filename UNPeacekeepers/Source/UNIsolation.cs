using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using RimWorld;
using RimWorld.Planet;
using Verse;

namespace UNPeacekeepers
{
    // Hidden excludes UN from vanilla visible/random diplomacy pools. Never temporary:
    // temporary factions lose goodwill and are eligible for automatic faction deletion.
    public static class UNIsolation
    {
        internal static bool Pair(Faction a,Faction b)=>UNContact.IsUN(a)||UNContact.IsUN(b);
        internal static bool PlayerPair(Faction a,Faction b)=>
            (UNContact.IsUN(a)&&b?.IsPlayer==true)||(a?.IsPlayer==true&&UNContact.IsUN(b));
        internal static bool Protected(WorldObject obj)=>Current.ProgramState==ProgramState.Playing &&
            obj is Settlement && UNContact.IsUN(obj.Faction) && !obj.Faction.defeated && obj.Spawned;

        [HarmonyPatch(typeof(Faction),nameof(Faction.HasGoodwill),MethodType.Getter)]
        static class KeepGoodwill
        { static void Postfix(Faction __instance,ref bool __result){if(UNContact.IsUN(__instance))__result=true;} }

        [HarmonyPatch(typeof(Faction),"ShouldHaveLeader",MethodType.Getter)]
        static class KeepLeader
        { static void Postfix(Faction __instance,ref bool __result){if(UNContact.IsUN(__instance))__result=true;} }

        [HarmonyPatch(typeof(Faction),nameof(Faction.CanChangeGoodwillFor))]
        static class GoodwillGate
        {
            static bool Prefix(Faction __instance,Faction __0,ref bool __result)
            {
                if(!Pair(__instance,__0))return true;
                __result=(UNContact.MutationAllowed || combatDepth>0) && PlayerPair(__instance,__0) && !__instance.defeated && !__0.defeated;
                return false;
            }
        }
        [HarmonyPatch(typeof(Faction),nameof(Faction.TryAffectGoodwillWith))]
        static class MutationGate
        {
            static bool Prefix(Faction __instance,Faction __0,ref int __1,HistoryEventDef __4,ref bool __result,out Faction __state)
            {
                __state=null;
                if(!Pair(__instance,__0)|| (UNContact.MutationAllowed && PlayerPair(__instance,__0)))return true;
                if(PlayerPair(__instance,__0) && __1<0 && __4!=null && Current.ProgramState==ProgramState.Playing &&
                    (__4==HistoryEventDefOf.AttackedMember || __4==HistoryEventDefOf.AttackedBuilding ||
                     __4==HistoryEventDefOf.AttackedSettlement || __4==HistoryEventDefOf.UsedHarmfulAbility))
                {
                    if(__4==HistoryEventDefOf.AttackedMember && weaponHit)
                        __1=(int)System.Math.Round(__1*1.25,System.MidpointRounding.AwayFromZero);
                    __state=UNContact.IsUN(__instance)?__instance:__0;
                    combatDepth++;
                    return true;
                }
                __result=false;return false;
            }
            static void Finalizer(Faction __state)
            {
                if(__state==null)return;
                combatDepth--;
                UNContact.SyncInterventionRelation(__state);
            }
            static void Postfix(Faction __state,bool __result,int __1,HistoryEventDef __4)
            {
                if(__state!=null && __result)
                    UNCrimeMonitor.ObserveExistingPenalty(-__1,__4.LabelCap.ToString());
            }
        }
        [System.ThreadStatic] static int combatDepth;
        [System.ThreadStatic] static bool weaponHit;
        // Leave crossfire and exceptions to the native faction notification.
        [HarmonyPatch(typeof(Faction),nameof(Faction.Notify_MemberTookDamage))]
        static class WeaponContext
        {
            static void Prefix(Faction __instance,Pawn __0,DamageInfo __1,out bool __state)
            {
                __state=weaponHit;
                weaponHit=UNContact.IsUN(__instance) && __0!=null && (UNEquipmentPolicy.MilitaryKind(__0.kindDef?.defName) || __0.RaceProps.IsMechanoid) &&
                    __1.Instigator?.Faction?.IsPlayer==true && !__1.Def.isExplosive &&
                    ((__1.Def.isRanged && __1.Weapon?.IsRangedWeapon==true) ||
                     (!__1.Def.isRanged && (__1.Weapon?.IsMeleeWeapon==true || __1.WeaponBodyPartGroup!=null || (__1.Instigator is Pawn fighter && fighter.CurJob?.def==JobDefOf.AttackMelee && fighter.CurJob.targetA.Thing==__0))));
            }
            static void Finalizer(bool __state){weaponHit=__state;}
        }
        // Vanilla amplifies changes away from natural goodwill by 25%; the agreed scores are exact.
        [HarmonyPatch(typeof(Faction),nameof(Faction.CalculateAdjustedGoodwillChange))]
        static class ExactScores
        {
            static bool Prefix(Faction __instance,Faction __0,int __1,ref int __result)
            {if(!Pair(__instance,__0)||combatDepth>0)return true;__result=__1;return false;}
        }
        [HarmonyPatch(typeof(Faction),"CheckReachNaturalGoodwill")]
        static class NoDrift
        { static bool Prefix(Faction __instance)=>!UNContact.IsUN(__instance); }

        [HarmonyPatch(typeof(Faction),nameof(Faction.GoodwillWith))]
        static class NoSituationalCaps
        {
            static bool Prefix(Faction __instance,Faction __0,ref int __result)
            {
                if(!PlayerPair(__instance,__0)||Authorization.Instance?.IsolationReady!=true)return true;
                __result=__instance.BaseGoodwillWith(__0);return false;
            }
        }
        [HarmonyPatch(typeof(Faction),nameof(Faction.SetRelationDirect))]
        static class NoExternalWar
        { static bool Prefix(Faction __instance,Faction __0)=>!Pair(__instance,__0); }

        [HarmonyPatch(typeof(Building_CommsConsole),nameof(Building_CommsConsole.GetCommTargets))]
        static class RestoreContact
        {
            static IEnumerable<ICommunicable> Postfix(IEnumerable<ICommunicable> __result)
            {
                var un=Authorization.GetUN();bool found=false;
                foreach(var target in __result){if(ReferenceEquals(target,un))found=true;yield return target;}
                if(!found&&un!=null&&!un.defeated&&!un.deactivated)yield return un;
            }
        }
        [HarmonyPatch(typeof(SettlementDefeatUtility),nameof(SettlementDefeatUtility.CheckDefeated))]
        static class NoConquest
        { static bool Prefix(Settlement __0)=>!Protected(__0); }
        [HarmonyPatch(typeof(WorldObject),nameof(WorldObject.SetFaction))]
        static class NoTransfer
        { static bool Prefix(WorldObject __instance,Faction __0)=>!Protected(__instance)||__instance.Faction==__0; }
        [HarmonyPatch(typeof(WorldObject),nameof(WorldObject.Destroy))]
        static class NoDestroy
        { static bool Prefix(WorldObject __instance)=>!Protected(__instance); }
        [HarmonyPatch(typeof(WorldObjectsHolder),nameof(WorldObjectsHolder.Remove))]
        static class NoRemoval
        { static bool Prefix(WorldObject __0)=>!Protected(__0); }
    }
}
