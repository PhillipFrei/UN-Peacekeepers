using System.Collections.Generic;
using System.Linq;
using RimWorld;
using RimWorld.Planet;
using Verse;

namespace UNPeacekeepers
{
    internal static class UNCommanders
    {
        internal const string KindName="UN_Commander";
        internal static bool IsCommander(Pawn p)=>p?.kindDef?.defName==KindName;
        // A separate field commander; never relocate the faction's saved leader.
        // Match the normal soldier's combat power and replace a generated slot
        // whenever possible. Do not remove a preexisting faction leader.
        internal static bool Ensure(List<Pawn> pawns,Faction faction)
        {
            if(!UNContact.IsUN(faction)||pawns.Count==0)return false;
            if(pawns.Any(IsCommander))return true;
            var kind=DefDatabase<PawnKindDef>.GetNamedSilentFail(KindName);
            if(kind==null)return false;
            var replaced=pawns.Where(p=>p!=null&&p!=faction.leader&&!p.Spawned&&p.ParentHolder==null)
                .OrderBy(p=>p.kindDef.defName=="UN_Peacekeeper"?0:p.kindDef.combatPower>=kind.combatPower?1:2)
                .ThenBy(p=>System.Math.Abs(p.kindDef.combatPower-kind.combatPower)).FirstOrDefault();
            var commander=PawnGenerator.GeneratePawn(kind,faction);
            if(commander==null)return false;
            if(replaced!=null)
            {
                pawns[pawns.IndexOf(replaced)]=commander;
                if(!Find.WorldPawns.Contains(replaced))Find.WorldPawns.PassToWorld(replaced,PawnDiscardDecideMode.Decide);
            }
            else pawns.Add(commander); // native leader-only group: never remove the real leader
            Log.Message("[UN Peacekeepers] AP27 commander assigned to UN operation: "+commander.ThingID);
            return true;
        }
    }
}
