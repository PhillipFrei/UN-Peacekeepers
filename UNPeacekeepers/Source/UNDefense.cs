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
    // Local defensive orders, not faction diplomacy. The original lord and duty
    // are never replaced. Records expire and native AI resumes automatically.
    public sealed class UNDefenseOrder:IExposable
    {
        public Pawn defender;
        public Thing attacker;
        public int expires,jobId=-1;
        public void ExposeData()
        {
            Scribe_References.Look(ref defender,"defender");
            Scribe_References.Look(ref attacker,"attacker");
            Scribe_Values.Look(ref expires,"expires");
            Scribe_Values.Look(ref jobId,"jobId",-1);
        }
    }

    public sealed class UNDefense:GameComponent
    {
        List<UNDefenseOrder> orders=new List<UNDefenseOrder>();
        readonly Dictionary<Pawn,UNDefenseOrder> byPawn=new Dictionary<Pawn,UNDefenseOrder>();
        int nextCheck;
        public UNDefense(Game game){}
        public static UNDefense Instance=>Current.Game?.GetComponent<UNDefense>();

        public override void ExposeData()
        {
            Scribe_Collections.Look(ref orders,"unLocalDefenseOrders",LookMode.Deep);
            if(Scribe.mode==LoadSaveMode.PostLoadInit)
            {
                orders=orders??new List<UNDefenseOrder>();
                // A missing attacker still needs cleanup of its persisted owned job.
                orders.RemoveAll(o=>o?.defender==null);
                byPawn.Clear();
                foreach(var o in orders)byPawn[o.defender]=o;
            }
        }

        static bool Ready(Pawn p)=>p!=null&&p.Spawned&&!p.Dead&&!p.Downed&&!p.IsPrisoner&&
            !p.InMentalState&&UNContact.IsUN(p.Faction)&&p.jobs!=null;
        static bool Threat(Thing source)=>source!=null&&source.Spawned&&!source.Destroyed&&
            !UNContact.IsUN(source.Faction)&&
            (source is Pawn p?!p.Dead&&!p.Downed&&!p.IsPrisoner:source is Building_Turret);
        static bool Active(UNDefenseOrder order,int now)=>order!=null&&UNRules.DefenseActive(now,order.expires,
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
                prisoner||!Threat(attacker)||map==null||map!=attacker.Map)return;
            try{Instance?.Register(victim,attacker,position,lord);}
            catch(Exception ex){Log.WarningOnce("[UN Peacekeepers] Defensive engagement unavailable: "+ex,83197061);}
        }

        void Register(Pawn victim,Thing attacker,IntVec3 position,Lord lord)
        {
            int now=Find.TickManager.TicksGame;
            var members=lord?.ownedPawns?.ToList()??new List<Pawn>();
            bool newEngagement=false;
            if(!members.Contains(victim))members.Add(victim);
            foreach(var p in members)
            {
                if(!Ready(p)||p.Map!=attacker.Map||!p.Position.InHorDistOf(position,65f))continue;
                // Do not interrupt a native abduction already carrying its target.
                if(p.carryTracker?.CarriedThing is Pawn||p.CurJob?.def==JobDefOf.Kidnap)continue;
                if(!byPawn.TryGetValue(p,out var order))
                {
                    order=new UNDefenseOrder{defender=p};
                    orders.Add(order);byPawn[p]=order;
                }
                // Do not thrash jobs if several opponents shoot in the same interval.
                // Keep a valid current threat for a group member, except the directly attacked pawn.
                if(order.attacker!=attacker&&Active(order,now)&&p!=victim)continue;
                if(order.attacker!=attacker||!Active(order,now))newEngagement=true;
                order.attacker=attacker;
                order.expires=now+UNRules.DefenseEngagementTicks;
            }
            // On the next game tick, not inside damage or projectile code.
            if(newEngagement)nextCheck=0;
        }

        internal bool LocalHostility(Pawn defender,Thing attacker)
            =>defender!=null&&byPawn.TryGetValue(defender,out var order)&&order.attacker==attacker&&
                Active(order,Find.TickManager.TicksGame);

        // Exact directed pair, no faction-wide relation edits. Existing vanilla
        // hostility is never suppressed. Other factions and neutral bystanders
        // are not added as targets by this patch.
        [HarmonyPatch(typeof(GenHostility),nameof(GenHostility.HostileTo),new[]{typeof(Thing),typeof(Thing)})]
        static class DefensiveHostility
        {
            static void Postfix(Thing a,Thing b,ref bool __result)
            {
                if(!__result&&a is Pawn p&&UNContact.IsUN(p.Faction)&&Current.ProgramState==ProgramState.Playing)
                    __result=Instance?.LocalHostility(p,b)==true;
            }
        }

        public override void GameComponentTick()
        {
            if(Current.ProgramState!=ProgramState.Playing||orders.Count==0)return;
            int now=Find.TickManager.TicksGame;
            if(now<nextCheck)return;
            nextCheck=now+UNRules.DefenseCheckTicks;
            for(int i=orders.Count-1;i>=0;i--)
            {
                var order=orders[i];
                try
                {
                    if(!Active(order,now)||order.defender.carryTracker?.CarriedThing is Pawn||
                        order.defender.CurJob?.def==JobDefOf.Kidnap)
                    {
                        RemoveAt(i,order);
                        continue;
                    }
                    Respond(order);
                }
                catch(Exception ex)
                {
                    Log.WarningOnce("[UN Peacekeepers] Defensive job could not be issued: "+ex,83197062);
                    // An incompatible job driver must not suppress all other native AI.
                    try{RemoveAt(i,order);}catch(Exception cleanup)
                    {Log.WarningOnce("[UN Peacekeepers] Defensive job cleanup failed: "+cleanup,83197063);}
                }
            }
        }

        void RemoveAt(int i,UNDefenseOrder order)
        {
            orders.RemoveAt(i);
            var p=order?.defender;
            if(p==null)return;
            byPawn.Remove(p);
            // Never interrupt an unrelated native job (e.g. medical aid, departure, capture).
            if(p.Spawned&&!p.Dead&&p.jobs!=null&&order.jobId>=0&&p.CurJob?.loadID==order.jobId)
                p.jobs.EndCurrentJob(JobCondition.InterruptForced);
        }

        static bool NativeCombat(Job job)=>job!=null&&(job.def==JobDefOf.AttackMelee||job.def==JobDefOf.AttackStatic||
            job.def==JobDefOf.Wait_Combat);

        void Respond(UNDefenseOrder order)
        {
            var p=order.defender;var target=order.attacker;
            var current=p.CurJob;
            if(current!=null&&current.loadID==order.jobId)
            {
                // A previous defensive target may have changed on a fresh direct attack.
                if(current.def==JobDefOf.Goto||current.targetA.Thing==target)return;
            }
            else if(NativeCombat(current))
            {
                // Regular intervention and reinforcement AI already fighting a valid
                // enemy remains authoritative; never replace a working combat order.
                var enemy=current.targetA.Thing??p.mindState?.enemyTarget;
                if(enemy!=null&&!enemy.Destroyed&&enemy.Spawned&&enemy.Map==p.Map&&
                    (!(enemy is Pawn ep)||!ep.Dead&&!ep.Downed&&!ep.IsPrisoner)&&
                    (enemy.Faction!=null&&p.Faction.HostileTo(enemy.Faction)||
                     enemy==target&&current.def!=JobDefOf.Wait_Combat))return;
                // Wait_Combat may be a passive native guard duty while faction-neutral.
                // Do not mistake its enemyTarget for an actual firing or melee order.
            }
            var verb=p.TryGetAttackVerb(target,false);
            if(verb==null)return;
            Job job=null;
            // Do not use the area launcher for the new local defence override. The
            // existing native intervention launcher rules and weapon data stay intact.
            if(!verb.verbProps.IsMeleeAttack&&!(verb is Verb_UNLiberation))
            {
                if(verb.CanHitTarget(target))
                {
                    job=JobMaker.MakeJob(JobDefOf.AttackStatic,target);
                    job.endIfCantShootTargetFromCurPos=true;
                    job.maxNumStaticAttacks=3;
                }
                else
                {
                    var request=new CastPositionRequest{caster=p,target=target,verb=verb,
                        maxRangeFromTarget=verb.verbProps.range,maxRangeFromCaster=45f,wantCoverFromTarget=true};
                    if(CastPositionFinder.TryFindCastPosition(request,out IntVec3 dest)&&dest!=p.Position)
                        job=JobMaker.MakeJob(JobDefOf.Goto,dest);
                }
            }
            else if(p.CanReach(target,PathEndMode.Touch,Danger.Deadly))
            {
                job=JobMaker.MakeJob(JobDefOf.AttackMelee,target);
                job.maxNumMeleeAttacks=2;
                job.canBashDoors=false;job.canBashFences=false;
            }
            if(job==null)return;
            job.expiryInterval=360;
            job.checkOverrideOnExpire=false;
            order.jobId=-1;
            p.jobs.StartJob(job,JobCondition.InterruptForced);
            // Capture the ID of the actual installed job, including allocators that
            // assign it during StartJob. Never claim a different replacement job.
            if(ReferenceEquals(p.CurJob,job))order.jobId=p.CurJob.loadID;
        }
    }
}
