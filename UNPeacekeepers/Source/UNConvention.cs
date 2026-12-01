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
            if(state>=2||(leaveAt>=0&&now>=leaveAt))SendHome();
            if(Pending)
            {
                var faction=Authorization.GetUN();
                if(faction==null||faction.defeated||faction.deactivated){state=4;SendHome();return;}
                // Windows aren't saved. Reconstruct only the unanswered decision,
                // never the visitors or goodwill, when loading a pending encounter.
                if(!Find.WindowStack.IsOpen<Dialog_UNConvention>())Find.WindowStack.Add(new Dialog_UNConvention());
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
            if(!CellFinder.TryFindRandomEdgeCellWith(c=>c.Standable(map)&&map.reachability.CanReach(c,meeting,PathEndMode.Touch,TraverseParms.For(TraverseMode.PassDoors)),map,CellFinder.EdgeRoadChance_Neutral,out IntVec3 entry))return;
            var kind=DefDatabase<PawnKindDef>.GetNamedSilentFail("UN_Peacekeeper");
            if(kind==null)return;
            try
            {
                // Stage the whole delegation first. An incomplete spawn is rolled back.
                for(int i=0;i<10;i++)visitors.Add(PawnGenerator.GeneratePawn(kind,un));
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
            Find.WindowStack.Add(new Dialog_UNConvention());
        }
        public void Resolve(bool accept)
        {
            var un=Authorization.GetUN();
            if(un==null||un.defeated||un.deactivated)return;
            if(!UNMissionPolicy.ResolveConvention(ref state,accept))return;
            // Same sanctioned mutation path and exact-score patches as mission rewards.
            UNContact.ApplyPrisonGoodwill(un,accept?20:-20,(accept?"UNGC_Signed":"UNGC_Declined").Translate());
            SendHome();
            Messages.Message((accept?"UNGC_Signed":"UNGC_Declined").Translate()+" · "+
                "UNGC_Result".Translate(un.PlayerGoodwill),accept?MessageTypeDefOf.PositiveEvent:MessageTypeDefOf.NeutralEvent,false);
        }
        void SendHome()
        {
            visitors.RemoveAll(p=>p==null||p.Dead||!p.Spawned);
            foreach(var pawn in visitors.Where(p=>p!=null&&!p.Dead&&p.Spawned&&!p.Downed&&!p.IsPrisoner&&UNContact.IsUN(p.Faction)).ToList())
            {
                if(pawn.GetLord()?.LordJob is LordJob_ExitMapBest)continue;
                pawn.GetLord()?.Notify_PawnLost(pawn,PawnLostCondition.LeftVoluntarily);
                LordMaker.MakeNewLord(pawn.Faction,new LordJob_ExitMapBest(),pawn.Map,new[]{pawn});
            }
        }
    }
    // Window contents, pause, scrolling, focus and choice input use the native node tree.
    internal sealed class Dialog_UNConvention : Dialog_NodeTree
    {
        public Dialog_UNConvention():base(Decision(),title:"UNGC_Title".Translate()){}

        private static DiaNode Decision()
        {
            var node=new DiaNode(UNQuestDisplay.Section("UNGC_Subtitle","UNGC_Body".Translate())+"\n\n"+
                UNQuestDisplay.Section("UNGC_PrinciplesTitle","UNGC_Principles".Translate())+"\n\n"+
                UNQuestDisplay.Section("UNGC_EffectsTitle","UNGC_Effects".Translate()));
            node.options.Add(new DiaOption("UNGC_Yes".Translate())
                {resolveTree=true,action=()=>UNConvention.Instance?.Resolve(true)});
            node.options.Add(new DiaOption("UNGC_No".Translate())
                {resolveTree=true,action=()=>UNConvention.Instance?.Resolve(false)});
            if(UNConvention.Instance?.DelegationTarget!=null)
                node.options.Add(new DiaOption("UNGC_Jump".Translate())
                {
                    action=()=>
                    {
                        var target=UNConvention.Instance?.DelegationTarget;
                        if(target!=null)CameraJumper.TryJumpAndSelect(target);
                    },
                    linkLateBind=Decision
                });
            return UNNativeDialog.Style(node);
        }
    }
}
