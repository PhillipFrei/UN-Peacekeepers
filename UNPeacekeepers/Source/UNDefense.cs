using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using RimWorld;
using Verse;
using Verse.AI;
using Verse.AI.Group;

namespace UNPeacekeepers
{
    // Temporary, directed self-defence facts, not tactical orders or faction diplomacy.
    // The original lord, duty and native job selection remain authoritative.
    public sealed class UNDefenseOrder:IExposable
    {
        public Pawn defender;
        public Thing attacker;
        public bool baseAlarm;
        public int expires,jobId=-1;
        public void ExposeData()
        {
            Scribe_References.Look(ref defender,"defender");
            Scribe_References.Look(ref attacker,"attacker");
            Scribe_Values.Look(ref baseAlarm,"unBaseAlarm",false);
            Scribe_Values.Look(ref expires,"expires");
            Scribe_Values.Look(ref jobId,"jobId",-1);
        }
    }

    public sealed class UNDefense:GameComponent
    {
        List<UNDefenseOrder> orders=new List<UNDefenseOrder>();
        readonly Dictionary<Pawn,UNDefenseOrder> byPawn=new Dictionary<Pawn,UNDefenseOrder>();
        int nextCheck;
        bool validateLoadedOrders;
        readonly HashSet<Pawn> pendingNativeChecks=new HashSet<Pawn>();
        public UNDefense(Game game){}
        public static UNDefense Instance=>Current.Game?.GetComponent<UNDefense>();

        public override void ExposeData()
        {
            Scribe_Collections.Look(ref orders,"unLocalDefenseOrders",LookMode.Deep);
            if(Scribe.mode==LoadSaveMode.PostLoadInit)
            {
                orders=orders??new List<UNDefenseOrder>();
                // Retain AP13 save keys. Old owned jobs expire natively, at most
                // their existing expiryInterval; never claim or cancel a new job.
                validateLoadedOrders=true;
                nextCheck=0;
                orders.RemoveAll(o=>o?.defender==null || o.attacker==null || (!o.baseAlarm && o.attacker?.Faction?.IsPlayer==true));
                byPawn.Clear();
                pendingNativeChecks.Clear();
                foreach(var o in orders)
                {
                    byPawn[o.defender]=o;
                    o.jobId=-1;
                    pendingNativeChecks.Add(o.defender);
                }
            }
        }

        static bool Ready(Pawn p)=>p!=null&&p.Spawned&&!p.Dead&&!p.Downed&&!p.IsPrisoner&&
            !p.InMentalState&&UNContact.IsUN(p.Faction)&&p.jobs!=null;
        static bool Threat(Thing source)=>source!=null&&source.Spawned&&!source.Destroyed&&
            !UNContact.IsUN(source.Faction)&&
            (source is Pawn p?!p.Dead&&!p.Downed&&!p.IsPrisoner:source is Building_Turret);
        static bool Active(UNDefenseOrder order,int now)=>order!=null&&(!order.baseAlarm || (order.defender?.Map?.Parent is RimWorld.Planet.Settlement home && home.Faction==order.defender.Faction))&&UNRules.DefenseActive(now,order.expires,
            Ready(order.defender),Threat(order.attacker),order.defender?.Map!=null&&order.defender.Map==order.attacker?.Map);

        internal bool Engaged(Pawn p)
            =>p!=null&&byPawn.TryGetValue(p,out var o)&&Active(o,Find.TickManager.TicksGame);

        // Only a positively identified incoming aimed projectile or actual damage
        // calls this. Enrol the attacked pawn's own lord group, never all UN on a map.
        internal static void Observe(Pawn victim,Thing attacker)
        {
            if(Current.ProgramState!=ProgramState.Playing||victim==null||!UNContact.IsUN(victim.Faction)||
                victim.IsPrisoner||!Threat(attacker)||victim.Map==null||victim.Map!=attacker.Map)return;
            ObserveDamage(victim,attacker,victim.Faction,victim.Map,victim.Position,victim.GetLord(),victim.IsPrisoner);
        }

        // Lethal hits can despawn the victim and remove its lord membership before
        // the damage postfix. Use the actual pre-hit location and group.
        internal static void ObserveDamage(Pawn victim,Thing attacker,Faction faction,Map map,IntVec3 position,Lord lord,bool prisoner)
        {
            if(Current.ProgramState!=ProgramState.Playing||victim==null||!UNContact.IsUN(faction)||
                prisoner||attacker?.Faction?.IsPlayer==true||!Threat(attacker)||map==null||map!=attacker.Map)return;
            try{Instance?.Register(victim,attacker,position,lord);}
            catch(Exception ex){Log.WarningOnce("[UN Peacekeepers] Defensive engagement unavailable: "+ex,83197061);}
        }

        internal void AlarmBase(Thing attacker,Thing target)
        {
            if(!Threat(attacker))return;
            var victim=target as Pawn;
            var lord=victim?.GetLord();
            var guards=new List<Pawn>();
            foreach(var p in target.Map.mapPawns.AllPawnsSpawned)
            {
                if(p.Faction!=target.Faction || !Ready(p) || MilitaryOperation(p))continue;
                var group=p.GetLord();
                if(group?.LordJob is LordJob_DefendBase || p==victim ||
                   (lord!=null && group==lord) ||
                   ((group==null || group.LordJob is LordJob_DefendPoint) &&
                    p.Position.InHorDistOf(target.Position,65f)))guards.Add(p);
            }
            Register(victim,attacker,target.Position,lord,guards);
        }

        void Register(Pawn victim,Thing attacker,IntVec3 position,Lord lord,List<Pawn> guards=null)
        {
            int now=Find.TickManager.TicksGame;
            var members=guards??lord?.ownedPawns?.ToList()??new List<Pawn>();
            bool newEngagement=false;
            if(guards==null&&!members.Contains(victim))members.Add(victim);
            foreach(var p in members)
            {
                if(!Ready(p)||p.Map!=attacker.Map||(guards==null&&!p.Position.InHorDistOf(position,65f)))continue;
                // Do not interrupt a native abduction already carrying its target.
                if(p.carryTracker?.CarriedThing is Pawn||p.CurJob?.def==JobDefOf.Kidnap)continue;
                if(!byPawn.TryGetValue(p,out var order))
                {
                    order=new UNDefenseOrder{defender=p};
                    orders.Add(order);byPawn[p]=order;
                }
                // Do not thrash jobs if several opponents shoot in the same interval.
                // Keep a valid current threat for a group member, except the directly attacked pawn.
                if(order.attacker!=attacker&&Active(order,now)&&
                   (guards==null && order.baseAlarm || p!=victim && (guards==null || order.baseAlarm)))continue;
                bool alarm=guards!=null || (order.baseAlarm && order.attacker==attacker && Active(order,now));
                if(order.attacker!=attacker||!Active(order,now))
                {
                    newEngagement=true;
                    pendingNativeChecks.Add(p);
                }
                order.baseAlarm=alarm;
                order.attacker=attacker;
                order.expires=now+UNRules.DefenseEngagementTicks;
            }
            // Request one native reevaluation on a new threat, never issue a combat job.
            if(newEngagement)nextCheck=0;
        }

        internal bool LocalHostility(Pawn defender,Thing attacker)
            =>defender!=null&&byPawn.TryGetValue(defender,out var order)&&order.attacker==attacker&&
                Active(order,Find.TickManager.TicksGame);

        // Only a neutral local encounter needs this adapter. Native raid/aid
        // lords and targeted capture retain exclusive control of their duties.
        static bool MilitaryOperation(Pawn p)
        {
            var lord=p.GetLord()?.LordJob;
            return lord is LordJob_UNCapture||lord is LordJob_AssaultColony||
                lord is LordJob_AssistColony||lord is LordJob_AssaultThings||
                lord is LordJob_Siege||lord is LordJob_StageThenAttack;
        }

        internal Thing NativeDefenseTarget(Pawn p)
        {
            if(!Ready(p)||MilitaryOperation(p)||
                p.carryTracker?.CarriedThing is Pawn||p.CurJob?.def==JobDefOf.Kidnap||
                !byPawn.TryGetValue(p,out var order)||!Active(order,Find.TickManager.TicksGame)||
                !(p.RaceProps.Humanlike || (order.baseAlarm && p.RaceProps.IsMechanoid)))
                return null;
            var target=order.attacker;
            return !order.baseAlarm&&target.Faction!=null&&p.Faction.HostileTo(target.Faction)?null:target;
        }

        // Expose the specific neutral attacker to native hostility tests; retain
        // the independent LocalHostility accounting for AP12/AP14 exactly.
        [HarmonyPatch(typeof(GenHostility),nameof(GenHostility.HostileTo),new[]{typeof(Thing),typeof(Thing)})]
        static class DefensiveHostility
        {
            static void Postfix(Thing a,Thing b,ref bool __result)
            {
                if(!__result&&b!=null&&a is Pawn p&&UNContact.IsUN(p.Faction)&&Current.ProgramState==ProgramState.Playing)
                    __result=Instance?.NativeDefenseTarget(p)==b;
            }
        }

        // Vanilla's potential-target cache is faction-based. Append only the
        // concrete local attacker to a COPY of the searcher's result. Do not
        // edit global caches, faction relations, target scores or paths.
        [HarmonyPatch(typeof(AttackTargetsCache),nameof(AttackTargetsCache.GetPotentialTargetsFor),
            new[]{typeof(IAttackTargetSearcher)})]
        static class LocalAttackTarget
        {
            [HarmonyPriority(Priority.Last)]
            static void Postfix(IAttackTargetSearcher __0,ref List<IAttackTarget> __result)
            {
                if(Current.ProgramState!=ProgramState.Playing||!(__0?.Thing is Pawn p)||
                    !UNContact.IsUN(p.Faction)||!(Instance?.NativeDefenseTarget(p) is IAttackTarget target))return;
                if(__result?.Contains(target)==true)return;
                __result=__result==null?new List<IAttackTarget>():new List<IAttackTarget>(__result);
                __result.Add(target);
            }
        }

        // AP13 deliberately prohibited the area launcher for neutral defence.
        // Preserve that constraint, but delegate melee verb selection to vanilla.
        [HarmonyPatch(typeof(Pawn),nameof(Pawn.TryGetAttackVerb),
            new[]{typeof(Thing),typeof(bool),typeof(bool)})]
        static class LocalDefenseVerb
        {
            [HarmonyPriority(Priority.Last)]
            static void Postfix(Pawn __instance,Thing __0,ref Verb __result)
            {
                if(!(__result is Verb_UNLiberation)||!UNContact.IsUN(__instance.Faction)||
                    Current.ProgramState!=ProgramState.Playing)return;
                var target=Instance?.NativeDefenseTarget(__instance);
                if(target!=null&&(__0==null||__0==target))
                    __result=__instance.meleeVerbs?.TryGetMeleeVerb(target);
            }
        }

        public override void GameComponentTick()
        {
            if(Current.ProgramState!=ProgramState.Playing)return;
            // Wait for map and pawn initialization before checking restored references.
            if(validateLoadedOrders)
            {
                int tick=Find.TickManager.TicksGame;
                orders=orders.Where(o=>Active(o,tick))
                    .GroupBy(o=>o.defender)
                    .Select(g=>g.OrderByDescending(o=>o.baseAlarm).ThenByDescending(o=>o.expires).First())
                    .ToList();
                byPawn.Clear();
                pendingNativeChecks.Clear();
                foreach(var o in orders)
                {
                    byPawn[o.defender]=o;
                    pendingNativeChecks.Add(o.defender);
                }
                validateLoadedOrders=false;
            }
            if(orders.Count==0)return;
            int now=Find.TickManager.TicksGame;
            if(now<nextCheck)return;
            nextCheck=now+UNRules.DefenseCheckTicks;
            // Maintenance only: remove expired facts, no job construction,
            // no repeated StartJob/EndCurrentJob and no direct enemyTarget writes.
            for(int i=orders.Count-1;i>=0;i--)
            {
                var order=orders[i];
                var p=order?.defender;
                if(Active(order,now)&&!(p.carryTracker?.CarriedThing is Pawn)&&p.CurJob?.def!=JobDefOf.Kidnap)continue;
                orders.RemoveAt(i);
                if(p!=null)
                {
                    byPawn.Remove(p);
                    pendingNativeChecks.Remove(p);
                }
            }
            if(pendingNativeChecks.Count==0)return;
            var pending=pendingNativeChecks.ToList();
            pendingNativeChecks.Clear();
            foreach(var p in pending)
            {
                if(NativeDefenseTarget(p)==null)continue;
                try
                {
                    // Ask the normal think tree once. The job giver and all
                    // installed AI patches decide if and how to respond.
                    p.jobs.CheckForJobOverride(0f,false);
                }
                catch(Exception ex)
                {
                    Log.WarningOnce("[UN Peacekeepers AP31] Native defence reevaluation unavailable: "+ex,83197062);
                }
            }
        }
    }

    // Use the documented native Humanlike_PostMentalState insertion hook.
    // This node supplies a boolean only; the XML child is vanilla combat AI.
    public sealed class ThinkNode_ConditionalUNLocalDefense : ThinkNode_Conditional
    {
        protected override bool Satisfied(Pawn pawn)
            =>UNContact.IsUN(pawn?.Faction)&&UNDefense.Instance?.NativeDefenseTarget(pawn)!=null;
    }
}

