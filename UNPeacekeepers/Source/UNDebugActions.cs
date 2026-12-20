using System.Collections.Generic;
using LudeonTK;
using RimWorld;
using Verse;

namespace UNPeacekeepers
{
    internal static class UNDebugActions
    {
        internal static bool Ready
        {
            get
            {
                if(!Prefs.DevMode||Current.ProgramState!=ProgramState.Playing||Find.FactionManager==null||
                    Faction.OfPlayerSilentFail==null||Authorization.Instance?.IsolationReady!=true)return false;
                var un=Authorization.GetUN();
                return un!=null&&!un.defeated&&!un.deactivated;
            }
        }
        static void Reject(string reason)=>Messages.Message(reason,MessageTypeDefOf.RejectInput,false);
        static void Info(string text)=>Messages.Message(text,MessageTypeDefOf.NeutralEvent,false);

        [DebugAction("UN Peacekeepers","UN goodwill +10 / UN-Gunst +10",allowedGameStates=AllowedGameStates.PlayingOnMap)]
        static void GoodwillUp()=>ChangeGoodwill(10);
        [DebugAction("UN Peacekeepers","UN goodwill -10 / UN-Gunst -10",allowedGameStates=AllowedGameStates.PlayingOnMap)]
        static void GoodwillDown()=>ChangeGoodwill(-10);
        static void ChangeGoodwill(int requested)
        {
            if(!Ready){Reject("UNDBG_Unavailable".Translate());return;}
            var un=Authorization.GetUN();int before=un.PlayerGoodwill;
            int change=UNDebugPolicy.GoodwillDelta(before,requested);
            if(change!=0)UNContact.ApplyPrisonGoodwill(un,change,"UNDBG_GoodwillLog".Translate());
            Info("UNDBG_GoodwillResult".Translate(before,un.PlayerGoodwill));
        }

        [DebugAction("UN Peacekeepers","Create UN mission / UN-Mission erzeugen",allowedGameStates=AllowedGameStates.PlayingOnMap)]
        static void Mission()
        {
            if(!Ready||UNMissionManager.Instance==null){Reject("UNDBG_Unavailable".Translate());return;}
            var options=new List<FloatMenuOption>();
            for(int i=0;i<7;i++)
            {
                int kind=i,tier=UNDebugPolicy.TierForKind(kind);
                string label="UNDBG_MissionOption".Translate(("UNM_Kind"+kind).Translate(),UNMissionPolicy.Threshold(tier));
                if(!UNMissionSites.Supports(kind))
                    options.Add(new FloatMenuOption(label+" ("+"UNDBG_RequiresRoyalty".Translate()+")",null));
                else
                    options.Add(new FloatMenuOption(label,()=>CreateMission(kind)));
            }
            Find.WindowStack.Add(new FloatMenu(options));
        }
        static void CreateMission(int kind)
        {
            if(!Ready||UNMissionManager.Instance==null){Reject("UNDBG_Unavailable".Translate());return;}
            var q=UNMissionManager.Instance.DebugCreateOffer(kind,out string reason);
            if(q==null){Reject(reason??"UNDBG_Unavailable".Translate().ToString());return;}
            UNContact.Instance?.LogEvent("UNDBG_MissionCreated".Translate(q.name));
            Info("UNDBG_MissionCreated".Translate(q.name));
        }

        [DebugAction("UN Peacekeepers","Trigger UN intervention / UN-Intervention auslösen",allowedGameStates=AllowedGameStates.PlayingOnMap)]
        static void Intervention()
        {
            if(!Ready||UNContact.Instance==null){Reject("UNDBG_Unavailable".Translate());return;}
            if(!UNContact.Instance.DebugIntervention(Authorization.GetUN(),out string reason))Reject(reason);
        }

        [DebugAction("UN Peacekeepers","Trigger UN ultimatum / UN-Ultimatum auslösen",allowedGameStates=AllowedGameStates.PlayingOnMap)]
        static void Ultimatum()
        {
            if(!Ready||UNUltimatum.Instance==null){Reject("UNDBG_Unavailable".Translate());return;}
            if(!UNUltimatum.Instance.DebugUltimatum(Authorization.GetUN(),out string reason))Reject(reason);
        }

        [DebugAction("UN Peacekeepers","Grant UN manufacturing / UN-Herstellungsfreigabe erteilen",allowedGameStates=AllowedGameStates.PlayingOnMap)]
        static void Permit()
        {
            if(!Ready||Authorization.Instance==null){Reject("UNDBG_Unavailable".Translate());return;}
            if(Authorization.Granted){Info("UNDBG_PermitAlready".Translate());return;}
            if(!Authorization.Instance.DebugGrantManufacturing())Reject("UNDBG_Unavailable".Translate());
        }
    }
}
