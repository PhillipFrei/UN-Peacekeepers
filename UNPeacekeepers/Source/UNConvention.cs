using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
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
            UNNotice.EventLetter("UNGC_Title",(accept?"UNGC_Signed":"UNGC_Declined").Translate()+"\n"+"UNGC_Result".Translate(un.PlayerGoodwill),accept?LetterDefOf.PositiveEvent:LetterDefOf.NegativeEvent);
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
    public sealed class Dialog_UNConvention : Window
    {
        Vector2 scroll;
        public override Vector2 InitialSize=>new Vector2(640,460);
        public Dialog_UNConvention(){forcePause=true;absorbInputAroundWindow=true;closeOnCancel=false;closeOnAccept=false;}
        public override void DoWindowContents(Rect rect)
        {
            var un=Authorization.GetUN();
            if(UNConvention.Instance?.Pending!=true||un==null||un.defeated||un.deactivated){Close();return;}
            using(new UNTheme.Scope())
            {
                UNWidgets.Fill(rect,UNTheme.Window);
                UNWidgets.Header(new Rect(0,0,rect.width,72),"UNGC_Title".Translate(),"UNGC_Subtitle".Translate());
                string body="UNGC_Body".Translate();
                float width=rect.width-36;
                var view=new Rect(0,0,width,Math.Max(rect.height-152,UNWidgets.Height(body,width)+12));
                Widgets.BeginScrollView(new Rect(12,84,rect.width-24,rect.height-152),ref scroll,view);
                UNWidgets.Label(view,body);
                Widgets.EndScrollView();
                float half=(rect.width-12)/2;
                bool enabled=Authorization.GetUN()!=null&&UNConvention.Instance?.Pending==true;
                if(UNWidgets.Button(new Rect(0,rect.height-48,half,44),"UNGC_Yes".Translate(),primary:true,enabled:enabled))
                {UNConvention.Instance.Resolve(true);Close();}
                if(UNWidgets.Button(new Rect(half+12,rect.height-48,half,44),"UNGC_No".Translate(),enabled:enabled))
                {UNConvention.Instance.Resolve(false);Close();}
            }
        }
    }
}
