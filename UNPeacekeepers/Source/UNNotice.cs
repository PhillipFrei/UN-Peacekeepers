using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace UNPeacekeepers
{
    // Notifications only: never alter goodwill, crime points, or mission state.
    public sealed class UNNotice : GameComponent
    {
        const int BatchTicks=2500; // One in-game hour; prevents pollution/combat letter spam.
        List<string> pending=new List<string>();
        int due=-1,rawTotal,deltaTotal;
        public UNNotice(Game game){}
        public static UNNotice Instance=>Current.Game?.GetComponent<UNNotice>();
        public void QueueCrime(string reason,int raw,int delta)
        {
            if(pending.Count==0)due=Find.TickManager.TicksGame+BatchTicks;
            pending.Add("UNN_CrimeLine".Translate(reason,raw,delta.ToString("+0;-0;0")).ToString());
            rawTotal+=raw;deltaTotal+=delta;
        }
        public override void ExposeData()
        {
            Scribe_Collections.Look(ref pending,"unNoticePending",LookMode.Value);
            Scribe_Values.Look(ref due,"unNoticeDue",-1);
            Scribe_Values.Look(ref rawTotal,"unNoticeRawTotal",0);
            Scribe_Values.Look(ref deltaTotal,"unNoticeDeltaTotal",0);
            if(Scribe.mode==LoadSaveMode.PostLoadInit)pending=pending??new List<string>();
        }
        public override void GameComponentTick()
        {
            if(Current.ProgramState!=ProgramState.Playing||pending.Count==0||Find.TickManager.TicksGame<due)return;
            var un=Authorization.GetUN();
            if(un==null)return;
            string detail=string.Join("\n",pending.GroupBy(x=>x).Select(g=>g.Count()==1?g.Key:"UNN_Repeated".Translate(g.Key,g.Count()).ToString()));
            string body="UNN_CrimeBody".Translate(detail,deltaTotal.ToString("+0;-0;0"),rawTotal,un.PlayerGoodwill,UNCrimeMonitor.Instance?.UnconsumedPoints??0).ToString();
            Find.LetterStack.ReceiveLetter("UNN_CrimeTitle".Translate(),body,LetterDefOf.NegativeEvent);
            pending.Clear();due=-1;rawTotal=0;deltaTotal=0;
        }
        // The native letter retains the quest reference; notification errors must not affect quest outcomes.
        public static void QuestLetter(Quest quest,string title,string body,LetterDef def)
        {
            try
            {
                var letter=LetterMaker.MakeLetter(title.Translate(),body,def,quest:quest);
                Find.LetterStack.ReceiveLetter(letter);
            }
            catch(Exception ex){Log.Error("[UN Peacekeepers] Quest notification failed for "+quest?.id+": "+ex);}
        }
        public static string ObservedChange(int? before,int? after)
            =>before.HasValue&&after.HasValue?(after.Value-before.Value).ToString("+0;-0;0"):"UNN_ChangeUnknown".Translate().ToString();
        public static void EventLetter(string title,string body,LetterDef def)
        {
            try{Find.LetterStack.ReceiveLetter(title.Translate(),body,def);}
            catch(Exception ex){Log.Error("[UN Peacekeepers] Notification failed for "+title+": "+ex);}
        }
        public static void GoodwillLetter(string title,string body,int before,int after,LetterDef def)
        {
            if(before==after)return;
            EventLetter(title,body.Translate((after-before).ToString("+0;-0;0"),before,after).ToString(),def);
        }
    }
}
