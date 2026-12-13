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
                bool exact=UNCommanders.Ensure(pawns,__0.faction,UNCommanders.HeavyAllowed,__0.groupKind?.defName!="Settlement");
                Log.Message("[UN Peacekeepers AP28 Fix] Native group "+__0.groupKind?.defName+": "+UNCommanders.Composition(pawns,__0.faction)+" exact="+exact);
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
                bool exact=UNCommanders.Ensure(pawns,__0.faction,UNCommanders.HeavyAllowed,__0.groupKind?.defName!="Settlement");
                Log.Message("[UN Peacekeepers AP28 Fix] Direct group "+__0.groupKind?.defName+": "+UNCommanders.Composition(pawns,__0.faction)+" exact="+exact);
                __result=pawns;
            }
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
