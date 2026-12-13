using System;
using System.Collections.Generic;
using System.Linq;
using HarmonyLib;
using RimWorld;
using RimWorld.Planet;
using Verse;

namespace UNPeacekeepers
{
    internal static class UNLeadership
    {
        internal static bool Eligible(Pawn p)=>p!=null&&!p.Dead&&p.Faction==Faction.OfPlayer&&
            p.RaceProps.Humanlike&&p.IsFreeNonSlaveColonist&&p.ageTracker?.Adult==true&&
            !QuestUtility.IsQuestLodger(p);
        internal static List<Pawn> Members()=>PawnsFinder.AllMapsCaravansAndTravellingTransporters_Alive_FreeColonists_NoLodgers
            .Where(Eligible).Distinct().ToList();
        internal static float Tenure(Pawn p)=>Math.Max(0,p.records?.GetValue(RecordDefOf.TimeAsColonistOrColonyAnimal)??0);
        static int Skill(Pawn p,SkillDef def)=>p.skills?.GetSkill(def)?.Level??0;
        internal static Pawn Choose(out double score)
        {
            var top=Members().OrderByDescending(Tenure).ThenBy(p=>p.thingIDNumber)
                .Take(UNLeadershipPolicy.SeniorCandidates).ToList();
            score=0;if(top.Count==0)return null;
            double longest=top.Max(Tenure),maxValue=top.Max(p=>p.MarketValue);
            var ranked=top.Select(p=>new{pawn=p,score=UNLeadershipPolicy.Score(
                Tenure(p),longest,Skill(p,SkillDefOf.Social),p.MarketValue,maxValue,Skill(p,SkillDefOf.Intellectual))})
                .OrderByDescending(x=>x.score).ThenByDescending(x=>Tenure(x.pawn))
                .ThenBy(x=>x.pawn.thingIDNumber).First();
            score=ranked.score;return ranked.pawn;
        }
        [HarmonyPatch(typeof(Pawn),nameof(Pawn.SetFaction))]
        static class Rejoined
        {
            static void Postfix(Pawn __instance)
            {
                if(Current.ProgramState==ProgramState.Playing&&Eligible(__instance))
                    UNUltimatum.Instance?.RestoreRejoinedPawn(__instance);
            }
        }
        // Only a completed native banishment qualifies, not an arbitrary faction
        // change, caravan, abduction, job change or removal from a map.
        [HarmonyPatch(typeof(PawnBanishUtility),nameof(PawnBanishUtility.Banish),new[]{typeof(Pawn),typeof(PlanetTile),typeof(bool)})]
        static class Banish
        {
            static void Prefix(Pawn __0,out bool __state)
            {__state=Current.ProgramState==ProgramState.Playing&&Eligible(__0);}
            static void Postfix(Pawn __0,bool __state)
            {
                if(__state&&(__0.Dead||__0.Faction!=Faction.OfPlayer))
                    UNUltimatum.Instance?.ResolveLeaderDeparture(__0,true);
            }
        }
    }
}
