using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using RimWorld.Planet;
using RimWorld.QuestGen;
using Verse;
using Verse.AI;
using Verse.AI.Group;

namespace UNPeacekeepers
{
    public sealed class UNUltimatum:GameComponent
    {
        Pawn selectedLeader,captureTarget;
        Quest captureQuest;
        bool capturePending;
        bool captureReportPending;
        int nextCheck,nextCaptureAttempt;
        bool automaticInitialized;
        double leaderScore;
        Dictionary<string,int> banishedDebt=new Dictionary<string,int>();
        public UNUltimatum(Game game){}
        public static UNUltimatum Instance=>Current.Game?.GetComponent<UNUltimatum>();
        public Pawn SelectedLeader=>selectedLeader;
        public string AutomaticLeaderText=>"UN27_LeaderAutomatic".Translate(selectedLeader?.LabelShortCap.ToString()??"UNCrime_NoLeader".Translate().ToString(),leaderScore.ToString("0.0"));
        public QuestPart_UNUltimatum Active=>Find.QuestManager.QuestsListForReading.Where(q=>q.State==QuestState.Ongoing).SelectMany(q=>q.PartsListForReading).OfType<QuestPart_UNUltimatum>().FirstOrDefault();
        public bool CaptureOperationActive=>capturePending||Find.Maps.Any(m=>m.lordManager.lords.Any(l=>l.LordJob is LordJob_UNCapture && l.ownedPawns.Count>0));
        public bool HasActive=>Active!=null||CaptureOperationActive;
        public string StatusText
        {
            get
            {
                var part=Active;
                if(part!=null)return part.DescriptionPart;
                if(capturePending)return "UNCrime_ArrestPending".Translate(captureTarget?.LabelShortCap.ToString()??"UNCrime_NoLeader".Translate().ToString());
                return "UNCrime_LeaderStatus".Translate(selectedLeader?.LabelShortCap.ToString()??"UNCrime_NoLeader".Translate().ToString(),UNCrimeMonitor.Instance?.UnconsumedPoints??0);
            }
        }
        void RefreshLeader()
        {
            var monitor=UNCrimeMonitor.Instance;
            if(!automaticInitialized)
            {
                // Preserve an already issued AP26 target, not a manually chosen future target.
                selectedLeader=Active?.target??(CaptureOperationActive?captureTarget:null);
                automaticInitialized=true;
            }
            if(selectedLeader!=null&&(HasActive||(monitor?.UnconsumedPoints??0)>0))return;
            selectedLeader=UNLeadership.Choose(out leaderScore);
        }
        internal void ObserveViolation()
        {
            if(!automaticInitialized)RefreshLeader();
            if(selectedLeader?.Dead==true)ResolveLeaderDeparture(selectedLeader,false);
            RestoreRejoined();
            RefreshLeader();
        }
        void RestoreRejoined()
        {
            if(banishedDebt.Count==0)return;
            foreach(var p in UNLeadership.Members())RestoreRejoinedPawn(p);
        }
        internal void RestoreRejoinedPawn(Pawn p)
        {
            if(!UNLeadership.Eligible(p)||!banishedDebt.TryGetValue(p.ThingID,out int points))return;
            banishedDebt.Remove(p.ThingID);
            if(points<=0)return;
            if((UNCrimeMonitor.Instance?.UnconsumedPoints??0)==0&&!HasActive)
                selectedLeader=p;
            UNCrimeMonitor.Instance?.RestoreBanishedPoints(points);
            Messages.Message("UN27_Restored".Translate(p.LabelShortCap,points),MessageTypeDefOf.NegativeEvent,false);
        }
        internal void ResolveLeaderDeparture(Pawn pawn,bool banished)
        {
            if(pawn==null)return;
            var part=Active;
            bool responsible=pawn==selectedLeader||pawn==part?.target||
                (CaptureOperationActive&&pawn==captureTarget);
            if(!responsible)return;
            var monitor=UNCrimeMonitor.Instance;
            int removed=monitor?.ReduceForLeaderDeparture(banished)??0;
            if(banished&&removed>0)
                banishedDebt[pawn.ThingID]=(banishedDebt.TryGetValue(pawn.ThingID,out int prior)?prior:0)+removed;
            if(part?.target==pawn&&!part.resolved)
            {
                part.resolved=true;part.RecordResultName();part.RecordGoodwill(Authorization.GetUN()?.PlayerGoodwill,Authorization.GetUN()?.PlayerGoodwill);
                part.departureResolution=banished?1:2;
                part.failureReason=(int)UNMissionFailure.TargetLost;
                part.quest.End(banished?QuestEndOutcome.Success:QuestEndOutcome.Fail);
            }
            if(captureTarget==pawn)
            {
                capturePending=false;captureReportPending=false;captureTarget=null;
                foreach(var lord in Find.Maps.SelectMany(m=>m.lordManager.lords))
                    if(lord.LordJob is LordJob_UNCapture job&&job.target==pawn)job.target=null;
            }
            selectedLeader=null;
            // Do not wait for the next violation to choose a successor for residual debt.
            selectedLeader=UNLeadership.Choose(out leaderScore);
            Messages.Message((banished?"UN27_Banished":"UN27_Died").Translate(pawn.LabelShortCap,removed,monitor?.UnconsumedPoints??0),MessageTypeDefOf.NeutralEvent,false);
        }
        public override void ExposeData()
        {
            Scribe_References.Look(ref captureQuest,"unCaptureQuest");
            Scribe_References.Look(ref selectedLeader,"unSelectedLeader");Scribe_References.Look(ref captureTarget,"unCaptureTarget");
            Scribe_Values.Look(ref captureReportPending,"unCaptureReportPending",false);
            Scribe_Values.Look(ref automaticInitialized,"unAutomaticLeaderInitialized",false);
            Scribe_Values.Look(ref leaderScore,"unAutomaticLeaderScore",0d);
            Scribe_Collections.Look(ref banishedDebt,"unBanishedLeaderDebt",LookMode.Value,LookMode.Value);
            if(Scribe.mode==LoadSaveMode.PostLoadInit)banishedDebt=banishedDebt??new Dictionary<string,int>();
            Scribe_Values.Look(ref capturePending,"unCapturePending",false);Scribe_Values.Look(ref nextCaptureAttempt,"unCaptureNextAttempt",0);
        }
        public override void GameComponentTick()
        {
            int now=Find.TickManager.TicksGame;if(now<nextCheck)return;nextCheck=now+250;
            var un=Authorization.GetUN();if(un==null||un.defeated||un.deactivated)return;
            RefreshLeader();
            if(selectedLeader?.Dead==true)ResolveLeaderDeparture(selectedLeader,false);
            RestoreRejoined();
            ObserveCaptureReport(un);
            if(capturePending)
            {
                if(captureTarget==null)captureTarget=selectedLeader;
                if(captureTarget?.Dead==true)
                {
                    var lost=captureTarget;
                    ResolveLeaderDeparture(lost,false);
                    UNNotice.EventLetter("UNN_ArrestClosedTitle","UNN_ArrestCancelledBody".Translate(lost.LabelShortCap).ToString(),
                        LetterDefOf.NeutralEvent,quest:captureQuest);
                    return;
                }
                if(captureTarget!=null && captureTarget.Spawned && captureTarget.Map.IsPlayerHome && now>=nextCaptureAttempt)
                {
                    nextCaptureAttempt=now+60000;
                    if(DeployCapture(un,captureTarget))capturePending=false;
                }
                return;
            }
            TryIssueUltimatum(un,now);
        }
        bool TryIssueUltimatum(Faction un,int now)
        {
            if(HasActive||UNCrimeMonitor.Instance==null||UNCrimeMonitor.Instance.UnconsumedPoints<100||selectedLeader==null||selectedLeader.Dead)return false;
            var quest=Quest.MakeRaw();quest.root=DefDatabase<QuestScriptDef>.GetNamed("UN_AccountabilityUltimatum");
            quest.name="UNCrime_UltimatumTitle".Translate();quest.description="UNCrime_UltimatumTerms".Translate();
            var part=new QuestPart_UNUltimatum{inSignalEnable=quest.InitiateSignal,deadline=now+180000,target=selectedLeader};
            quest.AddPart(part);Find.QuestManager.Add(quest);quest.Accept(null);
            int triggeringPoints=UNCrimeMonitor.Instance.UnconsumedPoints;
            UNCrimeMonitor.Instance.LockPoints();
            UNContact.ApplyPrisonGoodwill(un,0,"UNCrime_UltimatumTitle".Translate());
            string ultimatumBody="UNN_UltimatumBody".Translate(triggeringPoints,
                part.target?.LabelShortCap.ToString()??"UNCrime_NoLeader".Translate().ToString(),
                UNQuestDisplay.Time(UNMissionPolicy.TicksUntil(part.deadline,Find.TickManager.TicksGame))).ToString();
            UNNotice.Send(quest.name,ultimatumBody,LetterDefOf.ThreatBig,
                part.target!=null&&CameraJumper.CanJump(part.target)?new LookTargets(part.target):LookTargets.Invalid,quest);
            return true;
        }
        internal bool DebugUltimatum(Faction un,out string reason)
        {
            reason="UN_C_Unavailable".Translate();
            if(!UNDebugActions.Ready||un!=Authorization.GetUN()||UNCrimeMonitor.Instance==null)return false;
            if(HasActive){reason="UNDBG_UltimatumActive".Translate();return false;}
            RefreshLeader();
            if(selectedLeader==null||selectedLeader.Dead){reason="UNCrime_NoLeader".Translate();return false;}
            // Add only the raw test points required to trigger the real accountability quest.
            // No diplomatic penalty is added by the debug action itself.
            int points=UNDebugPolicy.UltimatumTestPoints(UNCrimeMonitor.Instance.UnconsumedPoints);
            if(points>0)UNCrimeMonitor.ObserveExistingPenalty(points,"UNDBG_UltimatumLog".Translate(points));
            UNContact.Instance?.LogEvent("UNDBG_UltimatumLog".Translate(points));
            return TryIssueUltimatum(un,Find.TickManager.TicksGame);
        }
        internal void Fail(QuestPart_UNUltimatum part,UNMissionFailure reason)
        {
            if(part.resolved)return;part.resolved=true;part.failureReason=(int)reason;
            int? before=Authorization.GetUN()?.PlayerGoodwill;
            UNCrimeMonitor.RecordCrime(20,"UNCrime_UltimatumRefused".Translate(),"ultimatum:"+part.quest.id,UNNoticeTarget.ForThing(part.target));
            captureTarget=part.target;captureQuest=part.quest;capturePending=true;nextCaptureAttempt=Find.TickManager.TicksGame;
            part.RecordResultName();
            part.RecordGoodwill(before,Authorization.GetUN()?.PlayerGoodwill);
            part.quest.End(QuestEndOutcome.Fail);
            string failureBody="UNN_UltimatumFailedBody".Translate(
                UNQuestDisplay.Failure(reason),
                part.target?.LabelShortCap.ToString()??"UNCrime_NoLeader".Translate().ToString(),
                UNNotice.ObservedChange(before,Authorization.GetUN()?.PlayerGoodwill)).ToString();
            UNNotice.EventLetter("UNN_UltimatumFailedTitle",failureBody,LetterDefOf.ThreatBig,UNNotice.People(new[]{part.target}),part.quest);
        }
        internal void Surrender(QuestPart_UNUltimatum part)
        {
            if(part.resolved||part.target==null||part.target.Dead)return;
            part.resolved=true;
            int? before=Authorization.GetUN()?.PlayerGoodwill;
            UNContact.ApplyPrisonGoodwill(Authorization.GetUN(),20,"UNCrime_UltimatumDelivered".Translate(part.target.LabelShortCap));
            int? after=Authorization.GetUN()?.PlayerGoodwill;
            part.RecordResultName();
            part.RecordGoodwill(before,after);
            part.quest.End(QuestEndOutcome.Success);
            UNCrimeMonitor.Instance?.ConsumePoints();
            if(selectedLeader==part.target)selectedLeader=null;
            // Only the verified departure path calls Surrender; boarding alone is not success.
            if(part.quest.State==QuestState.EndedSuccess)
                UNNotice.EventLetter("UNN_UltimatumSuccessTitle","UNN_UltimatumSuccessBody".Translate(
                    part.target.LabelShortCap,UNNotice.ObservedChange(before,after),after?.ToString()??"UNN_ChangeUnknown".Translate().ToString()).ToString(),
                    LetterDefOf.PositiveEvent,quest:part.quest);
        }
        bool DeployCapture(Faction un,Pawn target)
        {
            Map map=target.Map;
            if(!CellFinder.TryFindRandomEdgeCellWith(c=>c.Standable(map)&&map.reachability.CanReach(c,target,PathEndMode.Touch,TraverseParms.For(TraverseMode.PassDoors)),map,CellFinder.EdgeRoadChance_Neutral,out IntVec3 entry))return false;
            var parms=new PawnGroupMakerParms{groupKind=PawnGroupKindDefOf.Combat,faction=un,tile=map.Tile,points=Math.Max(300f,StorytellerUtility.DefaultThreatPointsNow(map)*UNMod.Strength)};
            var pawns=UNCommanders.GenerateCapture(parms);
            if(pawns.Count==0)return false;
            UNCommanders.Ensure(pawns,un,false);
            foreach(var p in pawns)
            {
                // Capture detail carries clubs, not ranged demolition weapons. Equipment defs are untouched.
                p.equipment?.DestroyAllEquipment();
                if(p.equipment!=null)p.equipment.AddEquipment((ThingWithComps)ThingMaker.MakeThing(DefDatabase<ThingDef>.GetNamed("MeleeWeapon_Club"),ThingDefOf.WoodLog));
                GenSpawn.Spawn(p,CellFinder.RandomClosewalkCellNear(entry,map,8),map);
            }
            LordMaker.MakeNewLord(un,new LordJob_UNCapture(target),map,pawns);
            UNContact.ApplyPrisonGoodwill(un,0,"UNCrime_ArrestDeployed".Translate(target.LabelShortCap));
            captureReportPending=true;
            UNNotice.EventLetter("UNCrime_ArrestTitle","UNN_ArrestBody".Translate(target.LabelShortCap,pawns.Count,map.Parent.LabelCap).ToString(),
                LetterDefOf.ThreatBig,UNNotice.People(new[]{target}.Concat(pawns)),captureQuest,sound:UNSoundEvents.Attack);
            return true;
        }
        void ObserveCaptureReport(Faction un)
        {
            if(!captureReportPending)return;
            var target=captureTarget;
            bool confirmed=target!=null&&un.kidnapped.KidnappedPawnsListForReading.Contains(target);
            bool active=Find.Maps.Any(m=>m.lordManager.lords.Any(l=>l.LordJob is LordJob_UNCapture job&&
                job.target==target&&l.ownedPawns.Count>0));
            if(!confirmed&&target?.Dead!=true&&active)return;
            // This flag is notification-only; do not terminate or otherwise alter the operation.
            captureReportPending=false;
            if(confirmed){UNCrimeMonitor.Instance?.ConsumePoints();if(selectedLeader==target)selectedLeader=null;}
            string result=confirmed?"UNN_ArrestConfirmed":target?.Dead==true?"UNN_ArrestTargetDead":"UNN_ArrestUnverified";
            string name=target?.LabelShortCap.ToString()??"UNCrime_NoLeader".Translate().ToString();
            UNNotice.EventLetter("UNN_ArrestClosedTitle",result.Translate(name).ToString(),LetterDefOf.NeutralEvent,
                UNNotice.People(new[]{target}),captureQuest);
        }
    }
    public sealed class QuestPart_UNUltimatum:QuestPartActivable
    {
        public Pawn target;public int deadline,failureReason,departureResolution;public bool resolved,deadlineNoticeSent;
        string resultName;
        int recordedBefore=UNSettlementReport.Unknown,recordedAfter=UNSettlementReport.Unknown;
        internal void RecordGoodwill(int? before,int? after)
        {recordedBefore=before??UNSettlementReport.Unknown;recordedAfter=after??UNSettlementReport.Unknown;}
        internal void RecordResultName()=>resultName=target?.LabelShortCap.ToString();
        TransportShip shuttle;int nextShuttle;bool satisfied;
        bool launchBoarded,launchBeforeDeadline;
        string PickupStatus()
        {
            if(target==null)return "UNQ_NextLeader".Translate();
            if(target.Dead)return "UNMIL_TargetMissing".Translate();
            if(shuttle!=null)
            {
                if(shuttle.TransporterComp?.innerContainer.Contains(target)==true)return "UNMIL_UltimatumBoarded".Translate();
                return (shuttle.ShipExistsAndIsSpawned?"UNMIL_UltimatumLanded":"UNMIL_UltimatumIncoming").Translate();
            }
            if(target.MapHeld?.IsPlayerHome!=true)return "UNQ_NextUltimatumHome".Translate();
            if(!target.Spawned)return "UNMIL_EliteReleaseTransport".Translate(target.LabelShortCap);
            int now=Find.TickManager.TicksGame;
            return now<nextShuttle?"UNMIL_PickupRetry".Translate(UNQuestDisplay.Time(UNMissionPolicy.TicksUntil(nextShuttle,now))).ToString():
                "UNMIL_UltimatumRequest".Translate().ToString();
        }
        string Tag=>"UNUltimatum"+quest.id;
        public override string DescriptionPart=>quest==null?null:UNQuestDisplay.BlocksText(ProgressBlocks());
        internal List<UNQuestDisplay.Block> ProgressBlocks()
        {
            var blocks=new List<UNQuestDisplay.Block>();
            if(quest==null)return blocks;
            blocks.Add(new UNQuestDisplay.Block("UNUI_Progress",UNQuestDisplay.Header(quest,UNMissionPolicy.TicksUntil(deadline,Find.TickManager.TicksGame))));
            if(quest.State==QuestState.EndedFailed&&departureResolution==0)blocks.Add(new UNQuestDisplay.Block("UNUI_Result",UNQuestDisplay.Failed((UNMissionFailure)failureReason)));
            string name=resultName??target?.LabelShortCap.ToString()??"UNCrime_NoLeader".Translate().ToString();
            blocks.Add(new UNQuestDisplay.Block("UNQ_TargetStatus","UNQ_UltimatumTarget".Translate(name)));
            if(quest.State==QuestState.Ongoing)blocks.Add(new UNQuestDisplay.Block("UNUI_NextStep",PickupStatus()));
            else if(departureResolution!=0)
                blocks.Add(new UNQuestDisplay.Block("UNUI_Result",(departureResolution==1?"UN27_BanishOutcome":"UN27_DeathOutcome").Translate()));
            else if(quest.State==QuestState.EndedSuccess)
                blocks.Add(new UNQuestDisplay.Block("UNUI_Result","UNQ_UltimatumCompleted".Translate()));
            if(quest.State==QuestState.EndedSuccess||quest.State==QuestState.EndedFailed)
                blocks.Add(new UNQuestDisplay.Block("UNN_ReportDiplomacy",
                    "UNN_RecordedUN".Translate(UNSettlementReport.Change(recordedBefore,recordedAfter))));
            return blocks;
        }
        public override IEnumerable<GlobalTargetInfo> QuestLookTargets
        {
            get
            {
                if(target!=null&&!target.Dead&&CameraJumper.CanJump(target))yield return new GlobalTargetInfo(target);
                if(shuttle?.shipThing!=null&&!shuttle.shipThing.Destroyed&&CameraJumper.CanJump(shuttle.shipThing))
                    yield return new GlobalTargetInfo(shuttle.shipThing);
            }
        }
        public override void ExposeData(){base.ExposeData();Scribe_References.Look(ref target,"target");Scribe_Values.Look(ref deadline,"deadline");Scribe_Values.Look(ref resolved,"resolved");Scribe_Values.Look(ref failureReason,"unFailureReason",0);Scribe_Values.Look(ref departureResolution,"unLeaderDepartureResolution",0);Scribe_References.Look(ref shuttle,"shuttle");Scribe_Values.Look(ref nextShuttle,"nextShuttle");Scribe_Values.Look(ref satisfied,"satisfied",false);Scribe_Values.Look(ref deadlineNoticeSent,"unDeadlineNoticeSent",false);Scribe_Values.Look(ref resultName,"unUltimatumResultName");Scribe_Values.Look(ref recordedBefore,"unRecordedUltimatumBefore",UNSettlementReport.Unknown);Scribe_Values.Look(ref recordedAfter,"unRecordedUltimatumAfter",UNSettlementReport.Unknown);}
        public override void QuestPartTick()
        {
            base.QuestPartTick();if(resolved)return;int now=Find.TickManager.TicksGame;
            if(target?.Dead==true){UNUltimatum.Instance?.ResolveLeaderDeparture(target,false);return;}
            if(target==null){target=UNUltimatum.Instance?.SelectedLeader;}
            if(now>=deadline){UNUltimatum.Instance?.Fail(this,UNMissionFailure.Deadline);return;}
            if(!deadlineNoticeSent&&UNMissionPolicy.TicksUntil(deadline,now)<=60000)
            {
                deadlineNoticeSent=true;
                UNNotice.QuestLetter(quest,"UNN_DeadlineTitle","UNN_DeadlineBody".Translate(quest.name,DescriptionPart).ToString(),LetterDefOf.NegativeEvent);
            }
            if(shuttle!=null&&shuttle.shipThing.Destroyed)
            {
                // Lost pickup without the leader: request a replacement if the leader is safe.
                shuttle=null;satisfied=false;nextShuttle=now+UNMissionPolicy.GuestPickupRetryTicks;
            }
            if(shuttle==null&&target?.Spawned==true&&target.Map.IsPlayerHome&&now>=nextShuttle)
            {
                nextShuttle=now+UNMissionPolicy.GuestPickupRetryTicks;satisfied=false;
                if(UNMissionSites.TryPickup(target.Map,new List<Pawn>{target},Tag,out shuttle))
                    UNNotice.Send("UNN_UltimatumPickupTitle".Translate(),
                        "UNN_UltimatumPickupBody".Translate(quest.name,target.LabelShortCap,
                            UNQuestDisplay.Time(UNMissionPolicy.TicksUntil(deadline,now))),LetterDefOf.NeutralEvent,UNNotice.People(new[]{target},shuttle?.shipThing),quest);
            }
        }
        public override void Notify_QuestSignalReceived(Signal signal)
        {
            base.Notify_QuestSignalReceived(signal);
            if(signal.tag==Tag+".SentSatisfied"&&!resolved)
                satisfied=Find.TickManager.TicksGame<deadline&&target!=null&&!target.Dead&&shuttle?.TransporterComp?.innerContainer.Contains(target)==true;
        }
        public void PrepareLaunch(TransportShip departing)
        {
            if(resolved||departing!=shuttle)return;
            launchBeforeDeadline=Find.TickManager.TicksGame<deadline;
            launchBoarded=target!=null&&!target.Dead&&shuttle?.TransporterComp?.innerContainer.Contains(target)==true;
            if(!launchBeforeDeadline||!launchBoarded)satisfied=false;
        }
        public void NotifyDeparted(TransportShip departed)
        {
            if(resolved||departed!=shuttle)return;
            if(UNMissionPolicy.DirectPickupComplete(launchBeforeDeadline&&Find.TickManager.TicksGame<deadline,
                target!=null&&!target.Dead,launchBoarded,true,satisfied))
                UNUltimatum.Instance?.Surrender(this);
            else if(Find.TickManager.TicksGame>=deadline)UNUltimatum.Instance?.Fail(this,UNMissionFailure.Deadline);
            else if(launchBoarded)UNUltimatum.Instance?.Fail(this,UNMissionFailure.PickupUnverified);
            else {shuttle=null;satisfied=false;}
        }
        public override void Cleanup()
        {
            // Never destroy a shuttle that may hold a colonist; permit safe manual unloading on failure.
            if(shuttle?.ShuttleComp!=null)shuttle.ShuttleComp.requiredPawns.Clear();
            base.Cleanup();
        }
    }
    public sealed class QuestNode_UNUltimatum:QuestNode
    {
        protected override bool TestRunInt(Slate slate)=>false;
        protected override void RunInt(){}
    }
    public sealed class LordJob_UNCapture:LordJob
    {
        public Pawn target;public int started;
        public LordJob_UNCapture(){}
        public LordJob_UNCapture(Pawn target){this.target=target;started=Find.TickManager.TicksGame;}
        public override bool CanAutoAddPawns=>false;
        public override StateGraph CreateGraph(){var graph=new StateGraph();graph.AddToil(new LordToil_UNCapture());return graph;}
        public override void ExposeData(){Scribe_References.Look(ref target,"target");Scribe_Values.Look(ref started,"started");}
    }
    public sealed class LordToil_UNCapture:LordToil
    {
        public override void UpdateAllDuties()
        {
            var job=(LordJob_UNCapture)lord.LordJob;
            foreach(var p in lord.ownedPawns)p.mindState.duty=new PawnDuty(DefDatabase<DutyDef>.GetNamed("UN_TargetedCapture"),job.target);
        }
        public override void LordToilTick(){if(Find.TickManager.TicksGame%250==0)UpdateAllDuties();}
    }
    public sealed class JobGiver_UNCapture:ThinkNode_JobGiver
    {
        protected override Job TryGiveJob(Pawn pawn)
        {
            var lord=pawn.GetLord()?.LordJob as LordJob_UNCapture;var target=lord?.target;if(lord==null)return null;
            if(target==null||target.Dead||!target.Spawned||target.Map!=pawn.Map||Find.TickManager.TicksGame-lord.started>60000)
            {
                if(RCellFinder.TryFindBestExitSpot(pawn,out IntVec3 exit)){var leave=JobMaker.MakeJob(JobDefOf.Goto,exit);leave.exitMapOnArrival=true;return leave;}return null;
            }
            if(target.Downed)
            {
                if(pawn.CanReserve(target)&&RCellFinder.TryFindBestExitSpot(pawn,out IntVec3 exit))
                {var take=JobMaker.MakeJob(JobDefOf.Kidnap,target,exit);take.count=1;return take;}
                return JobMaker.MakeJob(JobDefOf.Wait,120);
            }
            var attack=JobMaker.MakeJob(JobDefOf.AttackMelee,target);attack.maxNumMeleeAttacks=1;attack.expiryInterval=300;attack.canBashDoors=false;attack.canBashFences=false;return attack;
        }
    }
}

