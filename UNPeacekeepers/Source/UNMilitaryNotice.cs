using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;

namespace UNPeacekeepers
{
    // Observe the native incident letter rather than emitting a duplicate.
    // The scope is synchronous, local to the two explicit UN dispatch calls.
    internal static class UNMilitaryNotice
    {
        sealed class Dispatch
        {
            public Faction faction;
            public bool hostile;
            public readonly List<ChoiceLetter> letters=new List<ChoiceLetter>();
        }
        [ThreadStatic] static Dispatch current;
        internal static bool Execute(IncidentDef def,IncidentParms parms,bool hostile,string context)
        {
            using var sound=UNSoundEvents.BeginArrival(parms,hostile);
            var previous=current;
            var dispatch=new Dispatch{faction=parms.faction,hostile=hostile};
            current=dispatch;
            bool success;
            try{success=def.Worker.TryExecute(parms);}
            finally{current=previous;}
            if(success)
            {
                try
                {
                    foreach(var letter in dispatch.letters.Distinct())
                        UNNotice.MarkMilitaryLetter(letter,hostile,context);
                    if(dispatch.letters.Count==0)
                        Log.WarningOnce("[UN Peacekeepers] No attributable native military incident letter observed; no duplicate created.",83197018);
                }
                catch(Exception ex){Log.WarningOnce("[UN Peacekeepers] Native military letter styling failed: "+ex,83197019);}
            }
            sound?.Complete(success);
            return success;
        }
        // All native UN group makers, including callers from other mods. Materialize
        // exactly once; native incident, lord, faction and point budget stay in charge.
        [HarmonyPatch(typeof(PawnGroupMakerUtility),nameof(PawnGroupMakerUtility.GeneratePawns))]
        static class AssignCommander
        {
            [HarmonyPriority(Priority.Last)]
            static void Postfix(PawnGroupMakerParms __0,ref IEnumerable<Pawn> __result)
            {
                if(!UNContact.IsUN(__0?.faction)||__result==null)return;
                var pawns=__result.ToList();
                bool exact=UNCommanders.Ensure(pawns,__0.faction,UNCommanders.HeavyAllowed,__0.groupKind?.defName!="Settlement",__0.groupKind==PawnGroupKindDefOf.Combat);
                Log.Message("[UN Peacekeepers AP30] Native group "+__0.groupKind?.defName+": "+UNCommanders.Composition(pawns,__0.faction)+" exact="+exact);
                __result=pawns;
            }
        }
        // Some callers use a concrete group maker instead of the utility.
        // Normalize its completed list before spawn; the outer utility is an
        // idempotent final check, including all normal raid/visitor paths.
        [HarmonyPatch(typeof(PawnGroupMaker),nameof(PawnGroupMaker.GeneratePawns),new[]{typeof(PawnGroupMakerParms),typeof(bool)})]
        static class AssignDirectGroup
        {
            [HarmonyPriority(Priority.Last)]
            static void Postfix(PawnGroupMakerParms __0,ref IEnumerable<Pawn> __result)
            {
                if(!UNContact.IsUN(__0?.faction)||__result==null)return;
                var pawns=__result.ToList();
                bool exact=UNCommanders.Ensure(pawns,__0.faction,UNCommanders.HeavyAllowed,__0.groupKind?.defName!="Settlement",__0.groupKind==PawnGroupKindDefOf.Combat);
                Log.Message("[UN Peacekeepers AP30] Direct group "+__0.groupKind?.defName+": "+UNCommanders.Composition(pawns,__0.faction)+" exact="+exact);
                __result=pawns;
            }
        }
        // The normal worker fills this native List directly. This also covers
        // callers that bypass both public iterator wrappers. Scope only Combat.
        [HarmonyPatch]
        static class AssignWorkerGroup
        {
            // 1.6 reference metadata differs from the verified local 1.7 body.
            // Treat the extra direct worker hook as optional; native group
            // wrappers and pre-arrival guard remain mandatory on both versions.
            static MethodInfo WorkerMethod()=>AccessTools.DeclaredMethod(typeof(PawnGroupKindWorker_Normal),"GeneratePawns",
                new[]{typeof(PawnGroupMakerParms),typeof(PawnGroupMaker),typeof(List<Pawn>),typeof(bool)});
            static bool Prepare()
            {
                var method=WorkerMethod();
                if(method!=null&&method.ReturnType==typeof(void))return true;
                Log.Message("[UN Peacekeepers AP30] Optional direct worker signature not present; using group wrappers and arrival guard.");
                return false;
            }
            static MethodBase TargetMethod()=>WorkerMethod();
            [HarmonyPriority(Priority.Last)]
            static void Postfix(PawnGroupMakerParms __0,List<Pawn> __2)
            {
                if(!UNContact.IsUN(__0?.faction)||__0.groupKind!=PawnGroupKindDefOf.Combat||
                    __2==null||__2.Count==0)return;
                bool exact=UNCommanders.Ensure(__2,__0.faction,UNCommanders.HeavyAllowed,true,true);
                Log.Message("[UN Peacekeepers AP30] Combat worker: "+UNCommanders.Composition(__2,__0.faction)+" exact="+exact);
            }
        }

        // TryGenerateRaidInfo may delegate to RaidStrategyWorker.SpawnThreats
        // rather than the group utility, and it already spawns before returning.
        // Native arrival workers are the final safe boundary BEFORE spawning.
        // Patch only declared concrete native Arrive implementations, not all
        // Pawn.SpawnSetup calls. A foreign mod's fully custom spawn is not claimed.
        [HarmonyPatch]
        static class BeforeRaidArrival
        {
            static IEnumerable<MethodBase> TargetMethods()
            {
                return typeof(PawnsArrivalModeWorker).Assembly.GetTypes()
                    .Where(t=>typeof(PawnsArrivalModeWorker).IsAssignableFrom(t))
                    .SelectMany(t=>AccessTools.GetDeclaredMethods(t))
                    .Where(m=>m.Name=="Arrive"&&!m.IsAbstract&&!m.IsStatic&&m.ReturnType==typeof(void)&&
                        m.GetParameters().Select(p=>p.ParameterType).SequenceEqual(new[]{typeof(List<Pawn>),typeof(IncidentParms)}));
            }
            [HarmonyPriority(Priority.Last)]
            static void Prefix(List<Pawn> __0,IncidentParms __1)
            {
                if(!UNContact.IsUN(__1?.faction)||__1.raidStrategy==null||__0==null||__0.Count==0||
                    __0.Any(p=>p==null||p.Spawned))return;
                bool exact=UNCommanders.Ensure(__0,__1.faction,UNCommanders.HeavyAllowed,true,true);
                Log.Message("[UN Peacekeepers AP30] Before raid arrival: "+UNCommanders.Composition(__0,__1.faction)+" exact="+exact);
            }
        }
        internal static void ReportAP30()
        {
            try
            {
                var methods=Harmony.GetAllPatchedMethods().Where(m=>
                    Harmony.GetPatchInfo(m)?.Owners.Contains("local.geneva.unpeacekeepers.authorization")==true).ToList();
                int arrival=methods.Count(m=>m.Name=="Arrive"&&typeof(PawnsArrivalModeWorker).IsAssignableFrom(m.DeclaringType));
                int groups=methods.Count(m=>m.Name=="GeneratePawns"&&
                    (m.DeclaringType==typeof(PawnGroupMakerUtility)||m.DeclaringType==typeof(PawnGroupMaker)||
                     m.DeclaringType==typeof(PawnGroupKindWorker_Normal)));
                Log.Message("[UN Peacekeepers AP30] Registered group hooks="+groups+" native arrival hooks="+arrival);
            }
            catch(Exception ex){Log.Warning("[UN Peacekeepers AP30] Could not inspect registered patches: "+ex.Message);}
        }
        [HarmonyPatch]
        static class ReceiveNativeLetter
        {
            static IEnumerable<MethodBase> TargetMethods()=>AccessTools.GetDeclaredMethods(typeof(LetterStack))
                .Where(m=>m.Name==nameof(LetterStack.ReceiveLetter)&&m.GetParameters().Length>0&&
                    typeof(Letter).IsAssignableFrom(m.GetParameters()[0].ParameterType));
            static void Postfix(Letter __0)
            {
                var scope=current;
                if(scope==null||!UNContact.IsUN(scope.faction)||!(__0 is StandardLetter letter))return;
                try
                {
                    if(scope.hostile?letter.def!=LetterDefOf.ThreatBig:
                        letter.def!=LetterDefOf.PositiveEvent&&letter.def!=LetterDefOf.NeutralEvent)return;
                    bool belongs=letter.relatedFaction==scope.faction||
                        letter.lookTargets?.targets.Any(t=>t.Thing is Pawn p&&p.Faction==scope.faction)==true;
                    if(belongs&&!scope.letters.Contains(letter))scope.letters.Add(letter);
                }
                catch(Exception ex){Log.WarningOnce("[UN Peacekeepers] Native military letter attribution failed: "+ex,83197020);}
            }
        }
    }
}

