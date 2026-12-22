using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;
using Verse.Sound;

namespace UNPeacekeepers
{
    // Audio only. Optional private sound overlay: if a new SoundDef is absent,
    // keep the existing native behavior. Never change a shared Vanilla SoundDef.
    internal static class UNSoundEvents
    {
        internal const string Arrival="UNP_Sound_ArrivalFriendly";
        internal const string Attack="UNP_Sound_Attack";
        internal const string Radio="UNP_Sound_RadioOpen";
        internal const string MissionAccepted="UNP_Sound_MissionAccepted";
        internal const string MissionSuccess="UNP_Sound_MissionSuccess";
        internal const string Threat="UNP_Sound_Threat";
        internal const string RatingLose="UNP_Sound_RatingLose";

        internal static SoundDef Get(string name)
            =>string.IsNullOrEmpty(name)?null:DefDatabase<SoundDef>.GetNamedSilentFail(name);
        internal static bool Has(string name)=>Get(name)!=null;
        internal static void Play(string name)=>Play(Get(name));
        internal static void Play(SoundDef sound)
        {
            if(sound==null||Current.ProgramState!=ProgramState.Playing)return;
            try{SoundStarter.PlayOneShotOnCamera(sound,null);}
            catch(Exception ex){Log.WarningOnce("[UN Peacekeepers] Sound playback failed: "+ex,83380001);}
        }

        // Only while the original managed mission's Accept runs. The native
        // acceptance sound and the existing positive UI message remain defined.
        // Suppress their playback here when our replacement is available.
        [ThreadStatic] static AcceptScope accepting;
        internal sealed class AcceptScope:IDisposable
        {
            readonly AcceptScope previous;
            internal AcceptScope(){previous=accepting;accepting=this;}
            public void Dispose(){if(accepting==this)accepting=previous;}
        }
        internal static AcceptScope BeginAcceptance()=>Has(MissionAccepted)?new AcceptScope():null;
        [HarmonyPatch(typeof(SoundStarter),nameof(SoundStarter.PlayOneShotOnCamera))]
        static class NativeAcceptSound
        {
            static bool Prefix(SoundDef __0)
                =>accepting==null||__0==null||
                    (__0.defName!="Quest_Accepted"&&__0.defName!="Message_PositiveEvent");
        }

        // Scope the actual successful incident/guest spawn. During that synchronous
        // operation mute only the attributable UN arrival letter, never unrelated
        // incident sounds; no sound on mere generation or an unsuccessful dispatch.
        [ThreadStatic] static ArrivalScope arriving;
        internal sealed class ArrivalScope:IDisposable
        {
            readonly IncidentParms parms;
            readonly bool hostile;
            readonly SoundDef sound;
            readonly ArrivalScope previous;
            bool finished;
            internal ArrivalScope(IncidentParms p,bool h,SoundDef s)
            {parms=p;hostile=h;sound=s;previous=arriving;arriving=this;}
            internal bool Matches(Letter let)
            {
                if(!UNContact.IsUN(parms.faction)||!(let is StandardLetter letter))return false;
                if(hostile?letter.def!=LetterDefOf.ThreatBig:
                    letter.def!=LetterDefOf.PositiveEvent&&letter.def!=LetterDefOf.NeutralEvent)return false;
                var faction=parms.faction;
                return letter.relatedFaction==faction||
                    letter.lookTargets?.targets.Any(t=>t.Thing is Pawn p&&p.Faction==faction)==true;
            }
            internal void Complete(bool success)
            {
                if(finished)return;
                finished=true;
                if(success&&UNContact.IsUN(parms.faction))Play(sound);
            }
            public void Dispose(){if(arriving==this)arriving=previous;}
        }
        internal static ArrivalScope BeginArrival(IncidentParms parms,bool hostile)
        {
            if(parms==null||arriving!=null)return null;
            var sound=Get(hostile?Attack:Arrival);
            return sound==null?null:new ArrivalScope(parms,hostile,sound);
        }
        [HarmonyPatch(typeof(LetterStack),nameof(LetterStack.ReceiveLetter),
            new[]{typeof(Letter),typeof(string),typeof(int),typeof(bool)})]
        static class NativeArrivalLetter
        {
            static void Prefix(Letter __0,ref bool __3)
            {
                if(!__3||arriving==null)return;
                try{if(arriving.Matches(__0))__3=false;}
                catch(Exception ex){Log.WarningOnce("[UN Peacekeepers] Arrival sound attribution failed: "+ex,83380002);}
            }
        }

        [HarmonyPatch(typeof(IncidentWorker_VisitorGroup),"TryExecuteWorker",new[]{typeof(IncidentParms)})]
        static class NativeVisitors
        {
            static void Prefix(IncidentParms __0,out ArrivalScope __state)
                =>__state=BeginArrival(__0,false);
            static void Postfix(bool __result,ArrivalScope __state)=>__state?.Complete(__result);
            static void Finalizer(ArrivalScope __state)=>__state?.Dispose();
        }
        // Hospitality may defer the actual visitor spawn until a dialog is confirmed.
        // The existing optional hook validates the exact bool SpawnGroup signature.
        internal static void InstallHospitalitySpawn(Harmony harmony,MethodInfo spawn)
        {
            if(spawn==null||spawn.ReturnType!=typeof(bool))return;
            try
            {
                harmony.Patch(spawn,
                    prefix:new HarmonyMethod(AccessTools.Method(typeof(UNSoundEvents),nameof(HospitalityPrefix))),
                    postfix:new HarmonyMethod(AccessTools.Method(typeof(UNSoundEvents),nameof(HospitalityPostfix))),
                    finalizer:new HarmonyMethod(AccessTools.Method(typeof(UNSoundEvents),nameof(HospitalityFinalizer))));
            }
            catch(Exception ex){Log.WarningOnce("[UN Peacekeepers] Optional Hospitality sound hook unavailable: "+ex,83380003);}
        }
        static void HospitalityPrefix(IncidentParms __0,out ArrivalScope __state)
            =>__state=BeginArrival(__0,false);
        static void HospitalityPostfix(bool __result,ArrivalScope __state)=>__state?.Complete(__result);
        static void HospitalityFinalizer(ArrivalScope __state)=>__state?.Dispose();
    }
}
