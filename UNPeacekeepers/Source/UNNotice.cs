using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;
using RimWorld;
using RimWorld.Planet;
using Verse;

namespace UNPeacekeepers
{
    // A real observed location, saved with a pending batch. Prefer a still valid
    // person/thing, otherwise the recorded event cell, never the current map by guess.
    public sealed class UNNoticeTarget : IExposable
    {
        Thing thing;
        Map map;
        IntVec3 cell=IntVec3.Invalid;
        PlanetTile tile=PlanetTile.Invalid;
        bool representative;
        public static UNNoticeTarget ForThing(Thing t)=>t==null?null:new UNNoticeTarget
            {thing=t,map=t.MapHeld,cell=t.PositionHeld};
        public static UNNoticeTarget ForCell(Map m,IntVec3 c,bool representative=false)
            =>m==null?null:new UNNoticeTarget{map=m,cell=c,representative=representative};
        public static UNNoticeTarget ForTile(PlanetTile t)=>new UNNoticeTarget{tile=t};
        internal bool Same(UNNoticeTarget other)
        {
            if(other==null)return false;
            if(thing!=null||other.thing!=null)return thing!=null&&thing==other.thing;
            if(map!=null||other.map!=null)return map!=null&&map==other.map&&
                (representative&&other.representative||cell==other.cell);
            return tile==other.tile;
        }
        internal GlobalTargetInfo? Resolve()
        {
            try
            {
                if(thing!=null&&!thing.Destroyed&&(!(thing is Pawn p)||!p.Dead)&&CameraJumper.CanJump(thing))
                    return new GlobalTargetInfo(thing);
            }
            catch(Exception ex){Log.WarningOnce("[UN Peacekeepers] Incident person target unavailable: "+ex,83197031);}
            try
            {
                if(map!=null&&Find.Maps.Contains(map)&&cell.IsValid&&cell.InBounds(map))
                    return new GlobalTargetInfo(cell,map);
                if(tile!=PlanetTile.Invalid)return new GlobalTargetInfo(tile);
            }
            catch(Exception ex){Log.WarningOnce("[UN Peacekeepers] Incident location unavailable: "+ex,83197032);}
            return null;
        }
        public void ExposeData()
        {
            Scribe_References.Look(ref thing,"thing");Scribe_References.Look(ref map,"map");
            Scribe_Values.Look(ref cell,"cell",IntVec3.Invalid);Scribe_Values.Look(ref tile,"tile",PlanetTile.Invalid);
            Scribe_Values.Look(ref representative,"representative",false);
        }
    }

    // Persist numeric facts, not a preformatted line, for each new batch entry.
    // The old string list remains a read-compatible migration path.
    public sealed class UNNoticeCrimeEntry : IExposable
    {
        public string reason;
        public int raw,delta;
        public void ExposeData()
        {
            Scribe_Values.Look(ref reason,"reason");
            Scribe_Values.Look(ref raw,"raw",0);
            Scribe_Values.Look(ref delta,"delta",0);
        }
    }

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

        // Native incident letters are marked only after a scoped, successful UN dispatch.
        internal static void MarkMilitaryLetter(ChoiceLetter letter,bool critical,string context)
        {
            if(letter==null)return;
            ReceivingLetters.GetOrCreateValue(letter);
            Instance?.Remember(letter,critical);
            if(!string.IsNullOrEmpty(context))letter.Text=letter.Text.RawText+"\n\n"+context;
            ArchiveOnce(letter);
        }

        private void Remember(ChoiceLetter letter,bool critical)
        {
            string id=letter.GetUniqueLoadID();
            ownedLetterIds.Add(id);
            if(critical)criticalLetterIds.Add(id);
        }

        const int BatchTicks=2500; // One in-game hour; prevents pollution/combat letter spam.
        List<string> pending=new List<string>(); // legacy pre-AP3 batches
        List<UNNoticeCrimeEntry> crimeEntries=new List<UNNoticeCrimeEntry>();
        bool HasPending=>pending.Count>0||crimeEntries.Count>0;
        List<UNNoticeTarget> pendingTargets=new List<UNNoticeTarget>();
        int due=-1,rawTotal,deltaTotal;
        public UNNotice(Game game){}
        public static UNNotice Instance=>Current.Game?.GetComponent<UNNotice>();
        public void QueueCrime(string reason,int raw,int delta,UNNoticeTarget target=null)
        {
            if(!HasPending)due=Find.TickManager.TicksGame+BatchTicks;
            crimeEntries.Add(new UNNoticeCrimeEntry{reason=reason,raw=raw,delta=delta});
            rawTotal+=raw;deltaTotal+=delta;
            if(target!=null&&!pendingTargets.Any(t=>t.Same(target)))pendingTargets.Add(target);
        }
        internal void AddPendingTargets(IEnumerable<UNNoticeTarget> targets)
        {
            if(!HasPending)return;
            foreach(var target in targets)
                if(target!=null&&!pendingTargets.Any(t=>t.Same(target)))pendingTargets.Add(target);
        }
        public override void ExposeData()
        {
            Scribe_Collections.Look(ref ownedLetterIds,"unOwnedLetterIds",LookMode.Value);
            Scribe_Collections.Look(ref criticalLetterIds,"unCriticalLetterIds",LookMode.Value);
            Scribe_Collections.Look(ref pending,"unNoticePending",LookMode.Value);
            Scribe_Collections.Look(ref crimeEntries,"unNoticeCrimeEntries",LookMode.Deep);
            Scribe_Collections.Look(ref pendingTargets,"unNoticeTargets",LookMode.Deep);
            Scribe_Values.Look(ref due,"unNoticeDue",-1);
            Scribe_Values.Look(ref rawTotal,"unNoticeRawTotal",0);
            Scribe_Values.Look(ref deltaTotal,"unNoticeDeltaTotal",0);
            if(Scribe.mode==LoadSaveMode.PostLoadInit)
            {
                pending=pending??new List<string>();
                crimeEntries=(crimeEntries??new List<UNNoticeCrimeEntry>()).Where(e=>e!=null).ToList();
                pendingTargets=(pendingTargets??new List<UNNoticeTarget>()).Where(t=>t!=null).ToList();
                ownedLetterIds=ownedLetterIds??new HashSet<string>();
                criticalLetterIds=criticalLetterIds??new HashSet<string>();
            }
        }
        public override void GameComponentTick()
        {
            if(Current.ProgramState!=ProgramState.Playing||!HasPending||Find.TickManager.TicksGame<due)return;
            var un=Authorization.GetUN();
            if(un==null)return;
            var rows=crimeEntries.GroupBy(e=>e.reason??"UNN_ChangeUnknown".Translate().ToString())
                .Select(g=>"UNN_CrimeGroup".Translate(g.Key,g.Count(),g.Sum(e=>e.raw),SignedChange(g.Sum(e=>e.delta))).ToString()).ToList();
            // Old lines cannot be reconstructed numerically by reason. Preserve them as recorded.
            if(pending.Count>0)rows.AddRange(pending.GroupBy(x=>x).Select(g=>g.Count()==1?g.Key:"UNN_Repeated".Translate(g.Key,g.Count()).ToString()));
            string detail=string.Join("\n\n",rows);
            string body="UNN_CrimeBody".Translate(detail,SignedChange(deltaTotal),rawTotal,un.PlayerGoodwill,
                UNCrimeMonitor.Instance?.UnconsumedPoints??0,crimeEntries.Count+pending.Count).ToString();
            SendReport("UNN_CrimeTitle".Translate(),body,LetterDefOf.NegativeEvent,
                Targets(pendingTargets.Select(t=>t.Resolve()).Where(t=>t.HasValue).Select(t=>t.Value)),true,sound:UNSoundEvents.Get(UNSoundEvents.RatingLose));
            pendingTargets.Clear();pending.Clear();crimeEntries.Clear();due=-1;rawTotal=0;deltaTotal=0;
        }
        // Individual reports already contain meaningful section headings. No generic banner.
        // Keep native line wrapping and paragraph breaks; the native dialog measures them.
        internal static string Body(string body,LetterDef def,bool critical=false)
            =>body??"";
        internal static void Send(string title,string body,LetterDef def,bool critical=false)
            =>SendReport(title,body,def,LookTargets.Invalid,critical);

        internal static void Send(string title,string body,LetterDef def,LookTargets targets,Quest quest=null)
            =>SendReport(title,body,def,targets,false,quest);

        internal static LookTargets Targets(IEnumerable<GlobalTargetInfo> candidates)
        {
            var valid=new List<GlobalTargetInfo>();
            if(candidates!=null)
            {
                try
                {
                    foreach(var t in candidates)
                        try{if(CameraJumper.CanJump(t)&&!valid.Contains(t))valid.Add(t);}
                        catch(Exception ex){Log.WarningOnce("[UN Peacekeepers] Skipped invalid letter target: "+ex,83197033);}
                }
                catch(Exception ex){Log.WarningOnce("[UN Peacekeepers] Letter target enumeration incomplete: "+ex,83197034);}
            }
            return valid.Count>0?new LookTargets(valid):LookTargets.Invalid;
        }
        internal static LookTargets People(IEnumerable<Pawn> people,Thing additional=null)
        {
            var candidates=(people??Enumerable.Empty<Pawn>()).Where(p=>p!=null&&!p.Dead&&!p.Destroyed)
                .Select(p=>new GlobalTargetInfo(p)).ToList();
            if(additional!=null&&!additional.Destroyed)candidates.Add(new GlobalTargetInfo(additional));
            return Targets(candidates);
        }
        internal static LookTargets QuestTargets(Quest quest,LookTargets original=null)
        {
            var targets=original?.targets??Enumerable.Empty<GlobalTargetInfo>();
            IEnumerable<GlobalTargetInfo> questTargets=null;
            try{questTargets=quest?.QuestLookTargets;}
            catch(Exception ex){Log.WarningOnce("[UN Peacekeepers] Quest targets unavailable: "+ex,83197035);}
            return Targets(targets.Concat(questTargets??Enumerable.Empty<GlobalTargetInfo>()));
        }

        private static void SendReport(string title,string body,LetterDef def,LookTargets targets,bool critical,Quest quest=null,SoundDef sound=null,bool suppressNative=false)
        {
            var letter=LetterMaker.MakeLetter(title,Body(body,def,critical),def,lookTargets:QuestTargets(quest,targets),quest:quest);
            ReceivingLetters.GetOrCreateValue(letter);
            Find.LetterStack.ReceiveLetter(letter,playSound:sound==null&&!suppressNative);
            UNSoundEvents.Play(sound);
            Instance?.Remember(letter,critical);
            if(letter is StandardLetter)ArchiveOnce(letter);
        }
        // The native letter retains the quest reference; notification errors must not affect quest outcomes.
        public static void QuestLetter(Quest quest,string title,string body,LetterDef def)
        {
            try
            {
                SoundDef sound=title=="UNN_MissionSuccessTitle"&&quest?.State==QuestState.EndedSuccess?
                    UNSoundEvents.Get(UNSoundEvents.MissionSuccess):null;
                SendReport(title.Translate(),body,def,QuestTargets(quest),false,quest,sound);
            }
            catch(Exception ex){Log.Error("[UN Peacekeepers] Quest notification failed for "+quest?.id+": "+ex);}
        }
        internal static string SignedChange(int delta)=>UNWidgets.ColorText(delta.ToString("+0;-0;0"),
            delta<0?UNTheme.Critical:delta>0?UNTheme.Success:UNTheme.Foreground);
        public static string ObservedChange(int? before,int? after)
            =>before.HasValue&&after.HasValue?(after.Value-before.Value).ToString("+0;-0;0"):"UNN_ChangeUnknown".Translate().ToString();
        public static void EventLetter(string title,string body,LetterDef def,LookTargets targets=null,Quest quest=null,string sound=null,bool suppressNative=false)
        {
            try{SendReport(title.Translate(),body,def,targets??LookTargets.Invalid,false,quest,UNSoundEvents.Get(sound),suppressNative);}
            catch(Exception ex){Log.Error("[UN Peacekeepers] Notification failed for "+title+": "+ex);}
        }
        public static void GoodwillLetter(string title,string body,int before,int after,LetterDef def)
        {
            if(before==after)return;
            EventLetter(title,body.Translate(SignedChange(after-before),before,after).ToString(),def);
        }
    }
}

