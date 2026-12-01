using System.Linq;
using RimWorld;
using Verse;

namespace UNPeacekeepers
{
    // Vanilla completes the UseCommsConsole toil after opening the paused dialog.
    // Capture the console during that job, then recheck its live interaction cell.
    internal sealed class UNRadio
    {
        private readonly Pawn pawn;
        private readonly Faction faction;
        private readonly Building_CommsConsole console;
        private readonly DiaNode root;
        private static UNRadio acceptingContact;
        private static Quest acceptingQuest;

        private UNRadio(Pawn pawn,Faction faction,Building_CommsConsole console,DiaNode root)
        {
            this.pawn=pawn;
            this.faction=faction;
            this.console=console;
            this.root=root;
        }

        private bool Connected => pawn!=null&&pawn.Spawned&&!pawn.Dead&&!pawn.Downed&&
            pawn.Faction==Faction.OfPlayer&&pawn.Map.IsPlayerHome&&
            pawn.health.capacities.CapableOf(PawnCapacityDefOf.Talking)&&
            console!=null&&console.Spawned&&pawn.Map==console.Map&&
            pawn.Position==console.InteractionCell&&console.CanUseCommsNow&&
            UNContact.IsUN(faction)&&!faction.defeated&&!faction.deactivated;

        internal static DiaOption OfferOption(Pawn pawn,Faction faction,DiaNode root)
        {
            var job=pawn?.CurJob;
            var console=job?.def==JobDefOf.UseCommsConsole&&job.commTarget==faction?
                job.targetA.Thing as Building_CommsConsole:null;
            var contact=new UNRadio(pawn,faction,console,root);
            return new DiaOption("UNM_Offers".Translate()){linkLateBind=contact.Offers};
        }

        private DiaNode Offers()
        {
            var manager=UNMissionManager.Instance;
            var offers=Connected&&manager!=null?manager.Offers.ToList():null;
            var node=UNNativeDialog.Style(new DiaNode(offers==null?"UNM_NeedPawn".Translate():
                UNQuestDisplay.Section("UNUI_RadioOffersTitle",
                    (offers.Count==0?"UNM_Empty".Translate().ToString():"UNUI_MissionsOffers".Translate(offers.Count).ToString()))+
                "\n\n"+"UNUI_RadioOfferHint".Translate()));
            if(offers!=null)
                foreach(var quest in offers)
                    node.options.Add(new DiaOption(quest.name){linkLateBind=()=>Details(quest)});
            node.options.Add(new DiaOption("GoBack".Translate()){link=root});
            node.options.Add(new DiaOption("Disconnect".Translate()){resolveTree=true});
            return node;
        }

        private DiaNode Details(Quest quest)
        {
            var manager=UNMissionManager.Instance;
            if(!Connected||manager==null||!UNMissionManager.OfferOpen(quest))return Offers();
            manager.RefreshTerms(quest);
            var reward=quest.GetFirstPartOfType<UNMissionReward>();
            var objective=quest.GetFirstPartOfType<UNMissionObjective>();
            if(reward==null||objective==null)return Offers();
            var node=UNNativeDialog.Style(new DiaNode(UNQuestDisplay.MissionText(objective,reward)));
            float displayedDifficulty=reward.difficulty;
            var accept=new DiaOption("UN_C_Accept".Translate())
            {
                action=()=>Accept(quest,displayedDifficulty),
                linkLateBind=()=>quest.State==QuestState.NotYetAccepted?Details(quest):Offers()
            };
            var block=manager.AcceptBlock(quest,pawn,false);
            if(block!=null)accept.Disable(UNWidgets.ColorText(block,UNTheme.Critical)+"\n\n"+
                "UNUI_OfferGoodwill".Translate(UNMissionPolicy.Threshold(reward.tier),faction.PlayerGoodwill));
            node.options.Add(accept);
            if(reward.optional)
                node.options.Add(new DiaOption("UNM_SupplementDecline".Translate())
                {
                    action=()=>manager.CloseSupplement(quest,false),
                    linkLateBind=Offers
                });
            node.options.Add(new DiaOption("GoBack".Translate()){linkLateBind=Offers});
            node.options.Add(new DiaOption("Disconnect".Translate()){resolveTree=true});
            return node;
        }

        private void Accept(Quest quest,float displayedDifficulty)
        {
            if(!Connected)
            {
                Messages.Message("UNM_NeedPawn".Translate(),MessageTypeDefOf.RejectInput,false);
                return;
            }
            if(System.Math.Abs(displayedDifficulty-UNMod.MissionDifficulty)>0.001f)
            {
                UNMissionManager.Instance?.RefreshTerms(quest);
                Messages.Message("UNM_TermsChanged".Translate(),MessageTypeDefOf.RejectInput,false);
                return;
            }
            var previousContact=acceptingContact;
            var previousQuest=acceptingQuest;
            acceptingContact=this;
            acceptingQuest=quest;
            try{quest.Accept(pawn);}
            finally{acceptingContact=previousContact;acceptingQuest=previousQuest;}
        }

        internal static bool Authorizes(Quest quest,Pawn accepter)
            => acceptingQuest==quest&&acceptingContact!=null&&
               acceptingContact.pawn==accepter&&acceptingContact.Connected;
    }
}
