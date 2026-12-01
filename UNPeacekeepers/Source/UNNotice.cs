using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;
using RimWorld;
using Verse;

namespace UNPeacekeepers
{
    // Notifications only: never alter goodwill, crime points, or mission state.
    public sealed class UNNotice : GameComponent
    {
        // Native letter load IDs are unique within a game, including archived letters.
        // Persist ownership and critical priority separately from localized presentation.
        private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<ChoiceLetter,object> ReceivingLetters=
            new System.Runtime.CompilerServices.ConditionalWeakTable<ChoiceLetter,object>();
        private HashSet<string> ownedLetterIds=new HashSet<string>();
        private HashSet<string> criticalLetterIds=new HashSet<string>();
        private static readonly Regex LegacyHeading=new Regex(
            @"\A<color=#[0-9A-Fa-f]{6,8}>UN · (?:Einsatzbericht|Operational report)</color>\r?\n\r?\n",
            RegexOptions.CultureInvariant);

        internal static bool Owns(ChoiceLetter letter)
        {
            if(letter==null)return false;
            return letter is UNSupplementLetter||letter is UNConventionLetter||
                ReceivingLetters.TryGetValue(letter,out _)||
                Instance?.ownedLetterIds.Contains(letter.GetUniqueLoadID())==true||
                LegacyHeading.IsMatch(letter.Text.RawText??"");
        }

        internal static Color Accent(ChoiceLetter letter)
        {
            if(letter==null)return UNTheme.Info;
            if(Instance?.criticalLetterIds.Contains(letter.GetUniqueLoadID())==true||
                letter.def==LetterDefOf.ThreatBig)return UNTheme.Critical;
            if(letter.def==LetterDefOf.NegativeEvent)return UNTheme.Warning;
            if(letter.def==LetterDefOf.PositiveEvent)return UNTheme.Success;
            return UNTheme.Info;
        }

        internal static bool Important(ChoiceLetter letter)
            =>letter is UNConventionLetter||letter is UNSupplementLetter||
              letter.def==LetterDefOf.ThreatBig||letter.def==LetterDefOf.NegativeEvent||
              letter.def==LetterDefOf.PositiveEvent;

        // Presentation only. Do not edit the serialized original body of historic letters.
        internal static string DisplayBody(string text)
            =>LegacyHeading.Replace(text??"", "",1);

        internal static void ArchiveOnce(ChoiceLetter letter)
        {
            if(letter==null)return;
            try
            {
                if(Find.Archive!=null&&!Find.Archive.Contains(letter))Find.Archive.Add(letter);
            }
            catch(Exception ex){Log.WarningOnce("[UN Peacekeepers] Native archive could not retain a letter: "+ex,83197011);}
        }

        private void Remember(ChoiceLetter letter,bool critical)
        {
            string id=letter.GetUniqueLoadID();
            ownedLetterIds.Add(id);
            if(critical)criticalLetterIds.Add(id);
        }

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
            Scribe_Collections.Look(ref ownedLetterIds,"unOwnedLetterIds",LookMode.Value);
            Scribe_Collections.Look(ref criticalLetterIds,"unCriticalLetterIds",LookMode.Value);
            Scribe_Collections.Look(ref pending,"unNoticePending",LookMode.Value);
            Scribe_Values.Look(ref due,"unNoticeDue",-1);
            Scribe_Values.Look(ref rawTotal,"unNoticeRawTotal",0);
            Scribe_Values.Look(ref deltaTotal,"unNoticeDeltaTotal",0);
            if(Scribe.mode==LoadSaveMode.PostLoadInit)
            {
                pending=pending??new List<string>();
                ownedLetterIds=ownedLetterIds??new HashSet<string>();
                criticalLetterIds=criticalLetterIds??new HashSet<string>();
            }
        }
        public override void GameComponentTick()
        {
            if(Current.ProgramState!=ProgramState.Playing||pending.Count==0||Find.TickManager.TicksGame<due)return;
            var un=Authorization.GetUN();
            if(un==null)return;
            string detail=string.Join("\n",pending.GroupBy(x=>x).Select(g=>g.Count()==1?g.Key:"UNN_Repeated".Translate(g.Key,g.Count()).ToString()));
            string body="UNN_CrimeBody".Translate(detail,deltaTotal.ToString("+0;-0;0"),rawTotal,un.PlayerGoodwill,UNCrimeMonitor.Instance?.UnconsumedPoints??0).ToString();
            Send("UNN_CrimeTitle".Translate(),body,LetterDefOf.NegativeEvent,critical:true);
            pending.Clear();due=-1;rawTotal=0;deltaTotal=0;
        }
        // Individual reports already contain meaningful section headings. No generic banner.
        // Keep native line wrapping and paragraph breaks; the native dialog measures them.
        internal static string Body(string body,LetterDef def,bool critical=false)
            =>body??"";
        internal static void Send(string title,string body,LetterDef def,bool critical=false)
            =>SendReport(title,body,def,LookTargets.Invalid,critical);

        internal static void Send(string title,string body,LetterDef def,LookTargets targets,Quest quest=null)
            =>SendReport(title,body,def,targets,false,quest);

        private static void SendReport(string title,string body,LetterDef def,LookTargets targets,bool critical,Quest quest=null)
        {
            var letter=LetterMaker.MakeLetter(title,Body(body,def,critical),def,lookTargets:targets,quest:quest);
            ReceivingLetters.GetOrCreateValue(letter);
            Find.LetterStack.ReceiveLetter(letter);
            Instance?.Remember(letter,critical);
            if(letter is StandardLetter)ArchiveOnce(letter);
        }
        // The native letter retains the quest reference; notification errors must not affect quest outcomes.
        public static void QuestLetter(Quest quest,string title,string body,LetterDef def)
        {
            try
            {
                var targets=quest?.QuestLookTargets.Where(t=>CameraJumper.CanJump(t)).ToList();
                Send(title.Translate(),body,def,targets?.Count>0?new LookTargets(targets):LookTargets.Invalid,quest);
            }
            catch(Exception ex){Log.Error("[UN Peacekeepers] Quest notification failed for "+quest?.id+": "+ex);}
        }
        public static string ObservedChange(int? before,int? after)
            =>before.HasValue&&after.HasValue?(after.Value-before.Value).ToString("+0;-0;0"):"UNN_ChangeUnknown".Translate().ToString();
        public static void EventLetter(string title,string body,LetterDef def)
        {
            try{Send(title.Translate(),body,def);}
            catch(Exception ex){Log.Error("[UN Peacekeepers] Notification failed for "+title+": "+ex);}
        }
        public static void GoodwillLetter(string title,string body,int before,int after,LetterDef def)
        {
            if(before==after)return;
            EventLetter(title,body.Translate((after-before).ToString("+0;-0;0"),before,after).ToString(),def);
        }
    }
}
