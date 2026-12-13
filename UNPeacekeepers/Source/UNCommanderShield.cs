using System.Linq;
using HarmonyLib;
using RimWorld;
using Verse;
using Verse.AI;
using Verse.AI.Group;

namespace UNPeacekeepers
{
    internal static class UNShieldAccess
    {
        internal static bool WearsCommanderArmor(Pawn p)=>p?.apparel?.WornApparel.Any(a=>a.def.defName==UNEquipmentPolicy.CommanderArmor)==true;
        static bool Blocked(Ability a)=>a?.def?.defName=="UN_DeployShield"&&!WearsCommanderArmor(a.pawn);
        [HarmonyPatch(typeof(Ability),nameof(Ability.Activate),new[]{typeof(LocalTargetInfo),typeof(LocalTargetInfo)})]
        static class Activation
        {
            [HarmonyPriority(Priority.First)]
            static bool Prefix(Ability __instance,ref bool __result)
            {
                if(!Blocked(__instance))return true;
                __result=false;return false;
            }
        }
        [HarmonyPatch(typeof(Ability),nameof(Ability.GizmoDisabled))]
        static class Gizmo
        {
            static void Postfix(Ability __instance,ref string __0,ref bool __result)
            {
                if(!Blocked(__instance))return;
                __0="UN28_CommanderArmorRequired".Translate().ToString();__result=true;
            }
        }
    }

    // Only actively fighting UN NPCs with a real worn commander armor may cast.
    // Use the native ability job/cooldown and leave lord, duty and diplomacy intact.
    public sealed class UNCommanderShield:MapComponent
    {
        public UNCommanderShield(Map map):base(map){}
        public override void MapComponentTick()
        {
            if(Find.TickManager.TicksGame%120!=0)return;
            var shield=DefDatabase<ThingDef>.GetNamedSilentFail("UN_StationaryShield");
            var cast=DefDatabase<AbilityDef>.GetNamedSilentFail("UN_DeployShield");
            if(shield==null||cast==null)return;
            foreach(var p in map.mapPawns.AllPawnsSpawned)
            {
                if(p==null||p.Dead||p.Downed||p.IsPrisoner||p.InMentalState||
                    !UNContact.IsUN(p.Faction)||!UNShieldAccess.WearsCommanderArmor(p)||p.jobs==null||
                    p.GetLord()?.LordJob is LordJob_UNCapture)continue;
                var jobDef=p.CurJob?.def;
                if(jobDef!=JobDefOf.AttackStatic&&jobDef!=JobDefOf.AttackMelee&&jobDef!=JobDefOf.Wait_Combat)continue;
                var enemy=p.mindState?.enemyTarget??p.CurJob.targetA.Thing;
                if(enemy==null||!enemy.Spawned||enemy.Map!=map||enemy.Destroyed||
                    enemy is Pawn ep&&(ep.Dead||ep.Downed||ep.IsPrisoner)||
                    p.Position.DistanceTo(enemy.Position)>24f||
                    !(enemy.Faction!=null&&p.Faction.HostileTo(enemy.Faction)||UNDefense.Instance?.Engaged(p)==true))continue;
                if(map.listerThings.ThingsOfDef(shield).Any(t=>t.Spawned&&t.Position.DistanceTo(p.Position)<=4.8f))continue;
                var ability=p.abilities?.GetAbility(cast,true);
                if(ability==null||!ability.CanCast||ability.Casting)continue;
                var target=new LocalTargetInfo(p);
                var job=ability.GetJob(target,target);
                if(job!=null)p.jobs.StartJob(job,JobCondition.InterruptForced);
            }
        }
    }
}
