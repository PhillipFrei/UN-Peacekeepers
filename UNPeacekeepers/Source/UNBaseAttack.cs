using HarmonyLib;
using RimWorld;
using RimWorld.Planet;
using Verse;

namespace UNPeacekeepers
{
    internal static class UNBaseAttack
    {
        // AP39c: register local defence. Never change faction relations here.
        internal static void Observe(Thing attacker, Thing target)
        {
            if(Current.ProgramState!=ProgramState.Playing || target?.Spawned!=true ||
               !(target is Pawn || target is Building) || !UNContact.IsUN(target.Faction) ||
               !(target.Map.Parent is Settlement home) || home.Faction!=target.Faction ||
               attacker?.Spawned!=true || attacker.Map!=target.Map ||
               attacker.Faction==home.Faction || !(attacker is Pawn || attacker is Building_Turret))return;
            if(target is Pawn victim && (victim.Dead || victim.IsPrisoner))return;
            UNDefense.Instance?.AlarmBase(attacker,target);
            if(Prefs.DevMode)
                Log.Message("[UN Peacekeepers AP39c] Base attack "+attacker.ThingID+" -> "+target.ThingID);
        }

        [HarmonyPatch(typeof(Projectile),nameof(Projectile.Launch),new[]{typeof(Thing),
            typeof(UnityEngine.Vector3),typeof(LocalTargetInfo),typeof(LocalTargetInfo),
            typeof(ProjectileHitFlags),typeof(bool),typeof(Thing),typeof(ThingDef)})]
        static class Shot
        {
            static void Postfix(Projectile __instance,Thing __0,LocalTargetInfo __3)
            {
                if(__instance.def.projectile?.damageDef?.harmsHealth==true)
                    Observe(__0,__3.Thing);
            }
        }

        [HarmonyPatch(typeof(Verb_MeleeAttack),"TryCastShot")]
        static class Swing
        {
            static void Prefix(Verb_MeleeAttack __instance)
                =>Observe(__instance.Caster,__instance.CurrentTarget.Thing);
        }
    }
}
