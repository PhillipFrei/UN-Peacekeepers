using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using RimWorld.QuestGen;
using Verse;
using Verse.AI;

namespace UNPeacekeepers
{
    public static class UNSupplyOrders
    {
        public static QuestPart_UNSupply Active => Find.QuestManager.QuestsListForReading
            .Where(q=>q.State==QuestState.Ongoing).SelectMany(q=>q.PartsListForReading).OfType<QuestPart_UNSupply>().FirstOrDefault();
        public static string Block(Pawn pawn,Faction un,bool advanced)
        {
            if(un==null || un.defeated || un.deactivated || !UNContact.IsUN(un))return "UN_C_Unavailable".Translate();
            if(pawn?.Map==null || !pawn.Map.IsPlayerHome)return "UN_C_NoMap".Translate();
            if(un.PlayerGoodwill<UNRules.AssignmentThreshold(advanced))return "UN_AssignmentLow".Translate(UNRules.AssignmentThreshold(advanced));
            if(Active!=null)return "UN029_Active".Translate();
            int now=Find.TickManager.TicksGame;
            if(Find.QuestManager.QuestsListForReading.Any(q=>q.EverAccepted && q.PartsListForReading.OfType<QuestPart_UNSupply>().Any() && now-q.acceptanceTick<180000))return "UN029_Cooldown".Translate();
            return null;
        }
        public static DiaOption Option(Pawn pawn,Faction un,bool advanced)
        {
            var option=new DiaOption((advanced?"UN_AdvancedAssignments":"UN_OrdinaryAssignments").Translate());
            var active=Active;
            if(active!=null && active.advanced==advanced)
            {
                option.link=new DiaNode(active.DescriptionPart);
                option.link.options.Add(new DiaOption("UN029_Deliver".Translate()){resolveTree=true,action=()=>active.Deliver(pawn)});
                option.link.options.Add(new DiaOption("UN029_Cancel".Translate()){resolveTree=true,action=()=>{if(active.quest.State==QuestState.Ongoing)active.EndFailed(UNMissionFailure.Cancelled);}});
                option.link.options.Add(new DiaOption("GoBack".Translate()){linkLateBind=()=>FactionDialogMaker.FactionDialogFor(pawn,un)});
                return option;
            }
            string block=Block(pawn,un,advanced);
            if(block!=null){option.Disable(block);return option;}
            option.link=new DiaNode(QuestPart_UNSupply.Terms(advanced));
            option.link.options.Add(new DiaOption("UN_C_Accept".Translate()){resolveTree=true,action=()=>Start(pawn,un,advanced)});
            option.link.options.Add(new DiaOption("GoBack".Translate()){linkLateBind=()=>FactionDialogMaker.FactionDialogFor(pawn,un)});
            return option;
        }
        static void Start(Pawn pawn,Faction un,bool advanced)
        {
            var block=Block(pawn,un,advanced);
            if(block!=null){Messages.Message(block,MessageTypeDefOf.RejectInput,false);return;}
            var quest=Quest.MakeRaw();
            quest.root=DefDatabase<QuestScriptDef>.GetNamed(advanced?"UN_Advanced_Supplies":"UN_Supplies");
            Populate(quest,advanced);
            Find.QuestManager.Add(quest);
            using(UNSoundEvents.BeginAcceptance())
            {
                quest.Accept(pawn);
                if(quest.State==QuestState.Ongoing)
                {
                    Messages.Message("UNM_Accepted".Translate(quest.name),MessageTypeDefOf.PositiveEvent,false);
                    UNSoundEvents.Play(UNSoundEvents.MissionAccepted);
                }
            }
        }
        internal static void Populate(Quest quest,bool advanced)
        {
            quest.name=(advanced?"UN029_MedicalTitle":"UN029_FoodTitle").Translate();
            quest.description=QuestPart_UNSupply.Terms(advanced);
            quest.AddPart(new QuestPart_UNSupply{advanced=advanced,inSignalEnable=quest.InitiateSignal});
        }
    }
    // The def has a real root for developer generation too; normal access is gated at comms.
    public sealed class QuestNode_UNSupply : QuestNode
    {
        public bool advanced;
        protected override bool TestRunInt(Slate slate)=>Authorization.GetUN()?.PlayerGoodwill>=UNRules.AssignmentThreshold(advanced);
        protected override void RunInt()=>UNSupplyOrders.Populate(QuestGen.quest,advanced);
    }
    public sealed class QuestPart_UNSupply : QuestPartActivable
    {
        public bool advanced;
        private readonly UNSupplyProgress progress=new UNSupplyProgress();
        private int failureReason;
        private bool deadlineNoticeSent;
        int recordedBefore=UNSettlementReport.Unknown,recordedAfter=UNSettlementReport.Unknown;
        public void EndFailed(UNMissionFailure reason)
        {
            failureReason=(int)reason;quest.End(QuestEndOutcome.Fail);
            if(quest.State==QuestState.EndedFailed)
                UNNotice.QuestLetter(quest,"UNN_MissionFailedTitle",
                    "UNN_LegacySupplyFailed".Translate(quest.name,UNQuestDisplay.Failure(reason),progress.Delivered,Required,Supply.LabelCap).ToString(),LetterDefOf.NegativeEvent);
        }
        public int Required=>advanced?30:40;
        public int Reward=>advanced?20:10;
        public ThingDef Supply=>DefDatabase<ThingDef>.GetNamed(advanced?"MedicineIndustrial":"MealSurvivalPack");
        public static string Terms(bool advanced)=>"UN029_Terms".Translate(advanced?30:40,
            DefDatabase<ThingDef>.GetNamed(advanced?"MedicineIndustrial":"MealSurvivalPack").label,advanced?20:10).ToString();
        public override string DescriptionPart=>quest==null?null:UNQuestDisplay.BlocksText(ProgressBlocks());
        internal List<UNQuestDisplay.Block> ProgressBlocks()
        {
            var blocks=new List<UNQuestDisplay.Block>();
            if(quest==null)return blocks;
            blocks.Add(new UNQuestDisplay.Block("UNUI_Progress",UNQuestDisplay.Header(quest,UNMissionPolicy.RemainingTicks(600000,quest.TicksSinceAccepted))));
            if(quest.State==QuestState.EndedFailed)blocks.Add(new UNQuestDisplay.Block("UNUI_Result",UNQuestDisplay.Failed((UNMissionFailure)failureReason)));
            if(quest.EverAccepted)
                blocks.Add(new UNQuestDisplay.Block("UNQ_SupplyProgress","UNPAY_SupplyLine".Translate(Supply.LabelCap,progress.Delivered,Required,
                    UNMissionPolicy.SupplyRemaining(Required,progress.Delivered)),(float)progress.Delivered/Required));
            if(quest.State==QuestState.Ongoing)blocks.Add(new UNQuestDisplay.Block("UNUI_NextStep","UNQ_NextLegacySupply".Translate()));
            if(quest.State==QuestState.EndedSuccess)blocks.Add(new UNQuestDisplay.Block("UNN_ReportDiplomacy",
                "UNN_RecordedUN".Translate(UNSettlementReport.Change(recordedBefore,recordedAfter))));
            if(quest.State==QuestState.EndedFailed)blocks.Add(new UNQuestDisplay.Block("UNN_ReportPayment","UNPAY_NoReward".Translate()));
            return blocks;
        }
        public override IEnumerable<Faction> InvolvedFactions { get {var un=Authorization.GetUN();if(un!=null)yield return un;} }
        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref advanced,"unSupplyAdvanced",false);
            Scribe_Values.Look(ref progress.Delivered,"unSupplyDelivered",0);
            Scribe_Values.Look(ref progress.Rewarded,"unSupplyRewarded",false);
            Scribe_Values.Look(ref failureReason,"unFailureReason",0);
            Scribe_Values.Look(ref deadlineNoticeSent,"unDeadlineNoticeSent",false);
            Scribe_Values.Look(ref recordedBefore,"unRecordedSupplyBefore",UNSettlementReport.Unknown);
            Scribe_Values.Look(ref recordedAfter,"unRecordedSupplyAfter",UNSettlementReport.Unknown);
        }
        public override void QuestPartTick()
        {
            base.QuestPartTick();
            // Completion and expiry are handled by the manager outside quest iteration.
        }
        public void RepairCompletion()
        {
            if(quest.State!=QuestState.Ongoing)return;
            if(progress.Delivered<Required)
            {
                if(UNSupplyProgress.Expired(quest.TicksSinceAccepted))EndFailed(UNMissionFailure.Deadline);
                else if(!deadlineNoticeSent&&UNMissionPolicy.RemainingTicks(600000,quest.TicksSinceAccepted)<=60000)
                {
                    deadlineNoticeSent=true;
                    UNNotice.QuestLetter(quest,"UNN_DeadlineTitle","UNN_DeadlineBody".Translate(quest.name,DescriptionPart).ToString(),LetterDefOf.NegativeEvent);
                }
                return;
            }
            if(!progress.Rewarded)
            {
                var un=Authorization.GetUN();
                if(un==null||un.defeated||un.deactivated)return;
                if(progress.TryClaim(Required))
                {
                    recordedBefore=un.PlayerGoodwill;
                    try{UNContact.ApplyPrisonGoodwill(un,Reward,quest.name);recordedAfter=un.PlayerGoodwill;}
                    catch(Exception ex){Log.Error("[UN Peacekeepers] Supply goodwill uncertain for "+quest.id+": "+ex);}
                }
            }
            // An old Rewarded flag is not permission to pay again.
            quest.End(QuestEndOutcome.Success,playSound:!UNSoundEvents.Has(UNSoundEvents.MissionSuccess));
            if(quest.State==QuestState.EndedSuccess)
                UNNotice.QuestLetter(quest,"UNN_MissionSuccessTitle","UNN_LegacySupplySuccess".Translate(quest.name,progress.Delivered,Required,Supply.LabelCap,UNSettlementReport.Change(recordedBefore,recordedAfter)).ToString(),LetterDefOf.PositiveEvent);
        }
        public void Deliver(Pawn pawn)
        {
            var un=Authorization.GetUN();
            if(progress.Rewarded || quest.State!=QuestState.Ongoing)return;
            if(UNSupplyProgress.Expired(quest.TicksSinceAccepted)){EndFailed(UNMissionFailure.Deadline);return;}
            if(un==null || un.defeated || un.deactivated || un.PlayerGoodwill<0 || pawn?.Map==null || !pawn.Map.IsPlayerHome)
            {Messages.Message("UN_C_Unavailable".Translate(),MessageTypeDefOf.RejectInput,false);return;}
            // Only real, spawned, reachable and non-forbidden goods on the negotiator's home map.
            var stacks=pawn.Map.listerThings.ThingsOfDef(Supply).Where(t=>t.Spawned && !t.IsForbidden(pawn) && pawn.CanReach(t,PathEndMode.Touch,Danger.Some)).ToList();
            foreach(var stack in stacks)
            {
                int count=progress.TakeCount(Required,stack.stackCount);
                if(count<=0)break;
                var taken=stack.SplitOff(count);
                taken.Destroy(DestroyMode.Vanish);
                progress.Delivered+=count;
            }
            if(progress.Delivered<Required)
            {Messages.Message(DescriptionPart,MessageTypeDefOf.NeutralEvent,false);return;}
            // The manager completes this accepted delivery on its next poll.
        }
    }
}

