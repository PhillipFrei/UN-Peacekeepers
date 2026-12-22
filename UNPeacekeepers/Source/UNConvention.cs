using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;
using Verse.AI;
using Verse.AI.Group;

namespace UNPeacekeepers
{
    // One durable encounter per game, not per map. Existing saves opt in once.
    public sealed class UNConvention : GameComponent
    {
        int state, due=-1, leaveAt=-1, nextCheck;
        List<Pawn> visitors=new List<Pawn>();
        public UNConvention(Game game){}
        public static UNConvention Instance=>Current.Game?.GetComponent<UNConvention>();
        public bool Pending=>state==1;
        public Pawn DelegationTarget=>visitors.FirstOrDefault(p=>p!=null&&p.Spawned&&!p.Dead&&CameraJumper.CanJump(p));
        public override void ExposeData()
        {
            Scribe_Values.Look(ref state,"unConventionState",0);
            Scribe_Values.Look(ref due,"unConventionDue",-1);
            Scribe_Values.Look(ref leaveAt,"unConventionLeaveAt",-1);
            Scribe_Collections.Look(ref visitors,"unConventionVisitors",LookMode.Reference);
            if(Scribe.mode==LoadSaveMode.PostLoadInit&&visitors==null)visitors=new List<Pawn>();
        }
        public override void GameComponentTick()
        {
            if(Current.ProgramState!=ProgramState.Playing)return;
            int now=Find.TickManager.TicksGame;
            if(now<nextCheck)return;
            nextCheck=now+250;
            // Legacy state 4 discarded an unanswered decision when UN was temporarily absent.
            if(state==4&&Authorization.GetUN() is Faction restored&&!restored.defeated&&!restored.deactivated)state=1;
            if(state>=2||(leaveAt>=0&&now>=leaveAt))TrySendHome();
            if(Pending)
            {
                var faction=Authorization.GetUN();
                if(faction==null||faction.defeated||faction.deactivated)return;
                EnsureLetter();
                return;
            }
            if(state!=0)return;
            var un=Authorization.GetUN();
            if(Authorization.Instance?.IsolationReady!=true||un==null||un.defeated||un.deactivated||un.HostileTo(Faction.OfPlayer))return;
            var map=Find.Maps.FirstOrDefault(m=>m.IsPlayerHome&&m.mapPawns.FreeColonistsSpawned.Count>0);
            if(map==null)return;
            if(due<0){due=now+2500;return;}
            if(now<due)return;
            due=now+2500;
            var meeting=map.mapPawns.FreeColonistsSpawned[0].Position;
            if(!CellFinder.TryFindRandomEdgeCellWith(c=>c.Standable(map)&&map.reachability.CanReach(c,meeting,PathEndMode.Touch,TraverseParms.For(TraverseMode.PassDoors)),map,CellFinder.EdgeRoadChance_Neutral,out IntVec3 entry))
            {
                // A sealed base must not suppress the diplomatic contact. A safe edge
                // position is sufficient; the native letter does not require walking to a pawn.
                if(!CellFinder.TryFindRandomEdgeCellWith(c=>c.Standable(map),map,CellFinder.EdgeRoadChance_Neutral,out entry))
                {Log.WarningOnce("[UN Peacekeepers] No safe entry for Geneva delegation; will retry.",83217091);return;}
                meeting=entry;
            }
            var kind=DefDatabase<PawnKindDef>.GetNamedSilentFail("UN_Peacekeeper");
            if(kind==null){Log.WarningOnce("[UN Peacekeepers] Missing UN_Peacekeeper def; Geneva delegation will retry.",83217092);return;}
            try
            {
                // Stage the whole delegation first. An incomplete spawn is rolled back.
                for(int i=0;i<10;i++)visitors.Add(UNCommanders.GenerateFieldPawn(UNEquipmentPolicy.KindForSlot(i,10),un));
                if(visitors.Count!=10||!UNCommanders.Ensure(visitors,un))
                    throw new InvalidOperationException("Geneva delegation incomplete: "+UNCommanders.Composition(visitors,un));
                Log.Message("[UN Peacekeepers AP28 Fix] Geneva delegation: "+UNCommanders.Composition(visitors,un));
                foreach(var pawn in visitors)GenSpawn.Spawn(pawn,CellFinder.RandomClosewalkCellNear(entry,map,8),map);
                LordMaker.MakeNewLord(un,new LordJob_DefendPoint(meeting,8f,20f),map,visitors);
                state=1;leaveAt=now+60000;
            }
            catch(Exception ex)
            {
                foreach(var pawn in visitors.Where(p=>p!=null))
                {if(pawn.Spawned)pawn.DeSpawn();if(!pawn.Destroyed)pawn.Destroy();}
                visitors.Clear();
                Log.Error("[UN Peacekeepers] Convention delegation could not arrive: "+ex);
                return;
            }
            UNSoundEvents.Play(UNSoundEvents.Arrival);
            EnsureLetter();
        }
        void EnsureLetter()
        {
            if(!Pending||Find.LetterStack==null)return;
            if(Find.LetterStack.LettersListForReading.OfType<UNConventionLetter>().Any())return;
            var def=DefDatabase<LetterDef>.GetNamedSilentFail("UN_ConventionLetter");
            if(def==null){Log.WarningOnce("[UN Peacekeepers] Missing Geneva decision LetterDef.",83217093);return;}
            try
            {
                var letter=Find.Archive.ArchivablesListForReading.OfType<UNConventionLetter>().FirstOrDefault();
                var target=DelegationTarget;
                if(letter==null)letter=(UNConventionLetter)LetterMaker.MakeLetter("UNGC_Title".Translate(),UNConventionLetter.Brief(),def,
                    lookTargets:target==null?LookTargets.Invalid:new LookTargets(target));
                Find.LetterStack.ReceiveLetter(letter,playSound:!UNSoundEvents.Has(UNSoundEvents.Arrival));
            }
            catch(Exception ex){Log.WarningOnce("[UN Peacekeepers] Geneva decision letter will retry: "+ex,83217094);}
        }
        internal bool Resolve(bool accept,UNConventionLetter letter)
        {
            var un=Authorization.GetUN();
            if(un==null||un.defeated||un.deactivated)return false;
            int before=un.PlayerGoodwill;
            if(!UNMissionPolicy.ResolveConvention(ref state,accept))return false;
            // Same sanctioned mutation path and exact-score patches as mission rewards.
            int? after=null;
            try
            {
                UNContact.ApplyPrisonGoodwill(un,accept?20:-20,(accept?"UNGC_Signed":"UNGC_Declined").Translate());
                after=un.PlayerGoodwill;
            }
            catch(Exception ex)
            {
                // A hook can throw after mutation. Decision is already final; never replay it.
                Log.Warning("[UN Peacekeepers] Geneva goodwill observation incomplete: "+ex);
            }
            // Keep the offer as delivered; do not reconstruct historic conditions on a language change.
            string original=letter.Text.RawText;
            if(string.IsNullOrEmpty(original))original=UNConventionLetter.Brief();
            string change=after.HasValue?
                "UNGC_ObservedChange".Translate(UNNotice.SignedChange(after.Value-before),before,after.Value).ToString():
                "UNGC_OutcomeUnknown".Translate().ToString();
            letter.Text=original+"\n\n"+UNQuestDisplay.Section("UNGC_OutcomeTitle",
                (accept?"UNGC_Signed":"UNGC_Declined").Translate()+"\n"+change);
            try{Find.LetterStack.RemoveLetter(letter);}
            finally{UNNotice.ArchiveOnce(letter);TrySendHome();}
            return true;
        }
        void TrySendHome()
        {
            try{SendHome();}catch(Exception ex){Log.WarningOnce("[UN Peacekeepers] Geneva delegation departure will retry: "+ex,83217095);}
        }
        void SendHome()
        {
            visitors.RemoveAll(p=>p==null||p.Dead||!p.Spawned);
            foreach(var pawn in visitors.Where(p=>p!=null&&!p.Dead&&p.Spawned&&!p.Downed&&!p.IsPrisoner&&UNContact.IsUN(p.Faction)).ToList())
            {
                // Do not pull a defending soldier out of its group during combat.
                // The original decision and leave deadline still apply after the threat.
                if(UNDefense.Instance?.Engaged(pawn)==true||pawn.GetLord()?.LordJob is LordJob_ExitMapBest)continue;
                pawn.GetLord()?.Notify_PawnLost(pawn,PawnLostCondition.LeftVoluntarily);
                LordMaker.MakeNewLord(pawn.Faction,new LordJob_ExitMapBest(),pawn.Map,new[]{pawn});
            }
        }
    }
    public sealed class UNConventionLetter : ChoiceLetter
    {
        public override bool CanShowInLetterStack=>base.CanShowInLetterStack&&UNConvention.Instance?.Pending==true;
        public override bool CanDismissWithRightClick=>false;
        internal static string Brief()=>UNQuestDisplay.Section("UNGC_Subtitle","UNGC_Body".Translate())+"\n\n"+
                UNQuestDisplay.Section("UNGC_PrinciplesTitle","UNGC_Principles".Translate())+"\n\n"+
                UNQuestDisplay.Section("UNGC_EffectsTitle","UNGC_Effects".Translate());
        public override IEnumerable<DiaOption> Choices
        {
            get
            {
                if(UNConvention.Instance?.Pending!=true){yield return Option_Close;yield break;}
                var un=Authorization.GetUN();
                if(un!=null&&!un.defeated&&!un.deactivated)
                {
                    yield return new DiaOption("UNGC_Yes".Translate())
                        {resolveTree=true,action=()=>UNConvention.Instance?.Resolve(true,this)};
                    yield return new DiaOption("UNGC_No".Translate())
                        {resolveTree=true,action=()=>UNConvention.Instance?.Resolve(false,this)};
                }
                if(UNConvention.Instance?.DelegationTarget!=null)
                    yield return new DiaOption("UNGC_Jump".Translate())
                    {
                        resolveTree=true,
                        action=()=>
                        {
                            var target=UNConvention.Instance?.DelegationTarget;
                            if(target!=null)CameraJumper.TryJumpAndSelect(target);
                        }
                    };
                yield return Option_Postpone;
            }
        }
    }
}

