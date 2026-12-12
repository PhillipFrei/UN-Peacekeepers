using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.AI.Group;

namespace UNPeacekeepers
{
    // Physical order, not a psycast: available to ordinary player colonists.
    internal static class UNPeacefulArrest
    {
        internal const string JobName="UN_PeacefulArrest";
        internal static bool ActorReady(Pawn p)
            => p!=null&&p.Spawned&&!p.Dead&&!p.Downed&&!p.InMentalState&&
                p.IsColonistPlayerControlled&&p.RaceProps.Humanlike&&
                p.health.capacities.CapableOf(PawnCapacityDefOf.Manipulation);
        internal static bool Escaping(Pawn p)
            => p!=null&&p.Spawned&&!p.Dead&&!p.Downed&&p.IsPrisonerOfColony&&
                p.RaceProps.Humanlike&&PrisonBreakUtility.IsPrisonBreaking(p)&&
                p.GetLord()?.LordJob is LordJob_PrisonBreak;
        internal static bool IsPrisoner(Pawn p)
            =>p!=null&&p.Spawned&&!p.Dead&&p.IsPrisonerOfColony;
        internal static bool OnArrestJob(Pawn p)
            =>p?.CurJob?.def?.defName==JobName;
        internal static bool BedReady(Pawn actor,Building_Bed bed)
            =>actor!=null&&actor.Spawned&&bed!=null&&bed.Spawned&&!bed.Destroyed&&
              bed.Map==actor.Map&&bed.ForPrisoners&&bed.GetRoom()?.PsychologicallyOutdoors==false;
        internal static Building_Bed FindBed(Pawn actor,Pawn target)
            =>RestUtility.FindBedFor(target,actor,true,false,GuestStatus.Prisoner);
        static void Reject(string key)=>Messages.Message(key.Translate(),MessageTypeDefOf.RejectInput,false);

        static void Order(Pawn actor,Pawn target)
        {
            if(!ActorReady(actor)||!Escaping(target)||actor.Map!=target.Map)
            {Reject("UNA_InvalidTarget");return;}
            if(!actor.CanReserveAndReach(target,PathEndMode.Touch,Danger.Deadly))
            {Reject("UNA_Unreachable");return;}
            var bed=FindBed(actor,target);
            if(!BedReady(actor,bed)||!actor.CanReach(bed,PathEndMode.Touch,Danger.Deadly))
            {Reject("UNA_NoBed");return;}
            var def=DefDatabase<JobDef>.GetNamedSilentFail(JobName);
            if(def==null){Reject("UNA_Unreachable");return;}
            actor.jobs.TryTakeOrderedJob(JobMaker.MakeJob(def,target,bed));
        }
        [HarmonyPatch(typeof(Pawn),nameof(Pawn.GetGizmos))]
        static class GizmoPatch
        {
            static IEnumerable<Gizmo> Postfix(IEnumerable<Gizmo> __result,Pawn __instance)
            {
                foreach(var g in __result)yield return g;
                if(!__instance.Spawned||!__instance.IsColonistPlayerControlled||!__instance.RaceProps.Humanlike)yield break;
                var actor=__instance;
                var command=new Command_Action{
                    defaultLabel="UNA_Label".Translate(),defaultDesc="UNA_Description".Translate(),
                    icon=ContentFinder<Texture2D>.Get("UN/Emblem",false),
                    action=()=>{
                        if(!ActorReady(actor)){Reject("UNA_ActorUnavailable");return;}
                        var parameters=new TargetingParameters{
                            canTargetPawns=true,canTargetHumans=true,canTargetAnimals=false,
                            canTargetMechs=false,canTargetSelf=false,canTargetLocations=false,
                            canTargetBuildings=false,canTargetItems=false,
                            validator=t=>Escaping(t.Thing as Pawn)&&t.Thing.Map==actor.Map
                        };
                        Find.Targeter.BeginTargeting(parameters,t=>Order(actor,t.Thing as Pawn),actor);
                    }
                };
                if(!ActorReady(actor))command.Disable("UNA_ActorUnavailable".Translate());
                else if(!actor.Map.mapPawns.AllPawnsSpawned.Any(Escaping))
                    command.Disable("UNA_NoEscape".Translate());
                yield return command;
            }
        }

        // Restrict only the active holder's outgoing attacks. The prisoner, other
        // colonists, turrets and all crime/damage accounting remain untouched.
        [HarmonyPatch(typeof(Pawn),nameof(Pawn.TryStartAttack))]
        static class HolderAttackPatch
        {
            static bool Prefix(Pawn __instance,ref bool __result)
            {
                if(!OnArrestJob(__instance))return true;
                __result=false;return false;
            }
        }
        [HarmonyPatch(typeof(Pawn_MeleeVerbs),nameof(Pawn_MeleeVerbs.TryMeleeAttack))]
        static class HolderMeleePatch
        {
            static bool Prefix(Pawn ___pawn,ref bool __result)
            {
                if(!OnArrestJob(___pawn))return true;
                __result=false;return false;
            }
        }
        // Block translation, not stance/verb/job ticks. A prisoner can continue
        // native melee attacks while held. No global hediff or persistent stun.
        [HarmonyPatch(typeof(Pawn_PathFollower),"TryEnterNextPathCell")]
        static class HeldMovementPatch
        {
            static bool Prefix(Pawn ___pawn)
            {
                if(!Escaping(___pawn))return true;
                foreach(var actor in ___pawn.Map.mapPawns.FreeColonistsSpawned)
                    if(actor.jobs?.curDriver is JobDriver_UNPeacefulArrest driver&&driver.Holds(___pawn))
                        return false;
                return true;
            }
        }
    }

    public sealed class JobDriver_UNPeacefulArrest : JobDriver
    {
        private bool holding,completed;
        private Pawn Prisoner=>TargetA.Thing as Pawn;
        private Building_Bed Bed=>TargetB.Thing as Building_Bed;
        bool PairReady()=>UNPeacefulArrest.ActorReady(pawn)&&UNPeacefulArrest.Escaping(Prisoner)&&
            pawn.Map==Prisoner.Map&&UNPeacefulArrest.BedReady(pawn,Bed);
        bool Adjacent()=>Prisoner!=null&&UNPeacefulArrestPolicy.Adjacent(
            pawn.Position.x,pawn.Position.z,Prisoner.Position.x,Prisoner.Position.z);
        bool HoldValid()=>UNPeacefulArrestPolicy.CanHold(
            UNPeacefulArrest.ActorReady(pawn),UNPeacefulArrest.Escaping(Prisoner),
            pawn.Spawned&&Prisoner?.Map==pawn.Map,Adjacent(),UNPeacefulArrest.BedReady(pawn,Bed));
        internal bool Holds(Pawn target)=>holding&&!completed&&target==Prisoner&&
            UNPeacefulArrest.OnArrestJob(pawn)&&HoldValid();

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref holding,"unPeacefulArrestHolding",false);
            Scribe_Values.Look(ref completed,"unPeacefulArrestCompleted",false);
        }
        public override bool TryMakePreToilReservations(bool errorOnFailed)
            =>PairReady()&&pawn.Reserve(TargetA,job,1,-1,null,errorOnFailed)&&
                pawn.Reserve(TargetB,job,Bed.SleepingSlotsCount,-1,null,errorOnFailed);

        protected override IEnumerable<Toil> MakeNewToils()
        {
            AddFailCondition(()=>!completed&&!PairReady());
            SetFinalizerJob(condition=>
                UNPeacefulArrestPolicy.ShouldReturn(condition==JobCondition.Succeeded,completed,
                    UNPeacefulArrest.IsPrisoner(Prisoner),UNPeacefulArrest.BedReady(pawn,Bed))
                    ?JobMaker.MakeJob(JobDefOf.EscortPrisonerToBed,Prisoner,Bed):null);

            yield return Toils_Goto.GotoThing(TargetIndex.A,PathEndMode.Touch);
            var hold=Toils_General.Wait(UNPeacefulArrestPolicy.HoldTicks,TargetIndex.A)
                .WithProgressBarToilDelay(TargetIndex.A);
            hold.AddFailCondition(()=>!HoldValid());
            hold.AddPreInitAction(()=>{
                if(!HoldValid()){EndJobWith(JobCondition.Incompletable);return;}
                holding=true;
                Prisoner.pather.StopDead();
                // Use normal melee combat and cooldowns. Do not invent damage or
                // clear the prison-break state before the full timer succeeds.
                if(!(Prisoner.CurJob?.def==JobDefOf.AttackMelee&&Prisoner.CurJob.targetA.Thing==pawn)&&
                    Prisoner.meleeVerbs?.TryGetMeleeVerb(pawn)!=null)
                {
                    var resist=JobMaker.MakeJob(JobDefOf.AttackMelee,pawn,
                        UNPeacefulArrestPolicy.HoldTicks,true);
                    resist.maxNumMeleeAttacks=int.MaxValue;
                    Prisoner.jobs.StartJob(resist,JobCondition.InterruptForced,cancelBusyStances:false);
                }
            });
            hold.AddFinishAction(()=>holding=false);
            yield return hold;

            var finish=ToilMaker.MakeToil("UN_CompletePeacefulArrest");
            finish.initAction=()=>{
                if(!HoldValid()||!pawn.CanReach(Bed,PathEndMode.Touch,Danger.Deadly))
                {EndJobWith(JobCondition.Incompletable);return;}
                var target=Prisoner;
                var lord=target.GetLord();
                if(!(lord?.LordJob is LordJob_PrisonBreak))
                {EndJobWith(JobCondition.Incompletable);return;}
                // Native prison breaks are a Lord membership, not a mental state.
                // Notify for just this participant; do not capture/recruit anew.
                lord.Notify_PawnLost(target,PawnLostCondition.LeftVoluntarily);
                if(PrisonBreakUtility.IsPrisonBreaking(target))
                {EndJobWith(JobCondition.Incompletable);return;}
                target.pather.StopDead();
                if(target.CurJob!=null)target.jobs.EndCurrentJob(JobCondition.InterruptForced,false);
                target.stances.CancelBusyStanceHard();
                completed=true;
                Log.Message("[UN Peacekeepers] AP25 nonviolent arrest completed: "+target.ThingID+"; native prisoner escort requested.");
            };
            finish.defaultCompleteMode=ToilCompleteMode.Instant;
            yield return finish;
        }
    }
}
