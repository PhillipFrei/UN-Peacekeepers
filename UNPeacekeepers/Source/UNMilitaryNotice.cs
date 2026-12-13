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
            public bool hostile,commanderAssigned;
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
        // Only the explicit hostile UN incident scope, never ordinary native or friendly groups.
        [HarmonyPatch(typeof(PawnGroupMakerUtility),nameof(PawnGroupMakerUtility.GeneratePawns))]
        static class AssignCommander
        {
            static void Postfix(PawnGroupMakerParms __0,ref IEnumerable<Pawn> __result)
            {
                var scope=current;
                if(scope==null||!scope.hostile||scope.commanderAssigned||__0?.faction!=scope.faction||
                    !UNContact.IsUN(scope.faction)||__0.groupKind!=PawnGroupKindDefOf.Combat)return;
                var pawns=__result.ToList();
                scope.commanderAssigned=UNCommanders.Ensure(pawns,scope.faction);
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
