using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using HarmonyLib;
using RimWorld;
using Verse;

namespace UNPeacekeepers
{
    // Do not toggle hidden on either the faction or its definition. Change only the
    // relevant visitor predicates; all other faction/incident selection stays native.
    internal static class UNVisitors
    {
        static bool Eligible(Faction faction)
        {
            var player=Faction.OfPlayerSilentFail;
            return UNContact.IsUN(faction)&&player!=null&&Authorization.Instance?.IsolationReady==true
                &&!faction.defeated&&!faction.deactivated&&!faction.temporary
                &&!faction.HostileTo(player)&&!UNRules.InterventionActive(faction.PlayerGoodwill)
                &&faction.def.pawnGroupMakers!=null
                &&faction.def.pawnGroupMakers.Any(g=>g.kindDef==PawnGroupKindDefOf.Peaceful);
        }
        static bool IsVisitor(IncidentWorker worker)=>worker?.def==IncidentDefOf.VisitorGroup;
        static bool HiddenForVisitor(Faction faction,IncidentWorker worker)
            =>faction.Hidden&&!(IsVisitor(worker)&&Eligible(faction));
        static bool DefinitionHiddenForVisitor(FactionDef definition,Faction faction)
            =>definition.hidden&&!Eligible(faction);
        static IEnumerable<Faction> HospitalityCandidates(FactionManager manager)
        {
            // Preserve the original ordering and filter; append only the eligible UN.
            var visible=manager.AllFactionsVisible;
            var un=manager.AllFactions.FirstOrDefault(Eligible);
            return un==null||visible.Contains(un)?visible:visible.Concat(new[]{un});
        }
        static void VisitorEligibilityPostfix(IncidentWorker __instance,Faction __0,ref bool __result)
        {
            if(IsVisitor(__instance)&&UNContact.IsUN(__0)&&!Eligible(__0))__result=false;
        }
        static bool ResolvePrefix(IncidentWorker __instance,IncidentParms __0,ref bool __result)
        {
            if(!IsVisitor(__instance)||!UNContact.IsUN(__0?.faction)||Eligible(__0.faction))return true;
            __result=false;return false;
        }
        static bool HospitalityEligibilityPrefix(Faction __0,ref bool __result)
        {
            if(!UNContact.IsUN(__0)||Eligible(__0))return true;
            __result=false;return false;
        }
        static bool HospitalityExecutionPrefix(IncidentParms __0,ref bool __result)
        {
            if(!UNContact.IsUN(__0?.faction)||Eligible(__0.faction))return true;
            __result=false;return false;
        }
        static IEnumerable<CodeInstruction> ReplaceWithArgument(IEnumerable<CodeInstruction> instructions,
            object original,MethodInfo replacement,OpCode extra,string label)
        {
            var list=instructions.ToList();
            int matches=list.Count(i=>Equals(i.operand,original));
            if(matches!=1){Log.Warning("[UN Peacekeepers] "+label+" visitor compatibility not applied: expected one matching instruction, found "+matches);return list;}
            var output=new List<CodeInstruction>();
            foreach(var instruction in list)
            {
                if(!Equals(instruction.operand,original)){output.Add(instruction);continue;}
                var load=new CodeInstruction(extra);
                load.labels.AddRange(instruction.labels);instruction.labels.Clear();
                // These predicate instructions are not exception-block boundaries.
                output.Add(load);
                instruction.opcode=OpCodes.Call;instruction.operand=replacement;
                output.Add(instruction);
            }
            return output;
        }
        static IEnumerable<CodeInstruction> ReplaceCall(IEnumerable<CodeInstruction> instructions,
            MethodInfo original,MethodInfo replacement,string label)
        {
            var list=instructions.ToList();
            if(original==null||replacement==null)return list;
            int matches=0;
            foreach(var instruction in list)
                if(Equals(instruction.operand,original))
                {instruction.opcode=OpCodes.Call;instruction.operand=replacement;matches++;}
            if(matches==0)Log.Warning("[UN Peacekeepers] "+label+" compatibility hook not found; original behavior retained.");
            return list;
        }
        static MethodInfo Local(string name)=>AccessTools.Method(typeof(UNVisitors),name);
        static IEnumerable<CodeInstruction> VanillaPredicate(IEnumerable<CodeInstruction> instructions)
            =>ReplaceWithArgument(instructions,AccessTools.PropertyGetter(typeof(Faction),"Hidden"),
                Local(nameof(HiddenForVisitor)),OpCodes.Ldarg_0,"Vanilla");
        static IEnumerable<CodeInstruction> HospitalityPredicate(IEnumerable<CodeInstruction> instructions)
            =>ReplaceWithArgument(instructions,AccessTools.Field(typeof(FactionDef),"hidden"),
                Local(nameof(DefinitionHiddenForVisitor)),OpCodes.Ldarg_1,"Hospitality");
        static IEnumerable<CodeInstruction> HospitalityQueue(IEnumerable<CodeInstruction> instructions)
            =>ReplaceCall(instructions,AccessTools.PropertyGetter(typeof(FactionManager),"AllFactionsVisible"),
                Local(nameof(HospitalityCandidates)),"Hospitality visitor queue");
        static IEnumerable<CodeInstruction> HospitalityGoodwill(IEnumerable<CodeInstruction> instructions)
            =>ReplaceCall(instructions,AccessTools.Method(typeof(Faction),nameof(Faction.TryAffectGoodwillWith)),
                AccessTools.Method(typeof(UNContact),"ApplyHospitalityGoodwill"),"Hospitality goodwill");
        static void Patch(Harmony harmony,MethodInfo target,string prefix=null,string postfix=null,string transpiler=null)
        {
            if(target==null){Log.Warning("[UN Peacekeepers] Visitor compatibility target unavailable; skipping hook.");return;}
            try
            {
                harmony.Patch(target,prefix:prefix==null?null:new HarmonyMethod(Local(prefix)),
                    postfix:postfix==null?null:new HarmonyMethod(Local(postfix)),
                    transpiler:transpiler==null?null:new HarmonyMethod(Local(transpiler)));
            }
            catch(Exception ex){Log.Warning("[UN Peacekeepers] Visitor compatibility skipped for "+target.DeclaringType+"."+target.Name+": "+ex);}
        }
        internal static void Install()
        {
            var harmony=new Harmony("local.geneva.unpeacekeepers.visitors");
            var signature=new[]{typeof(Faction),typeof(IncidentParms),typeof(bool)};
            Patch(harmony,AccessTools.DeclaredMethod(typeof(IncidentWorker_NeutralGroup),"FactionCanBeGroupSource",signature),
                postfix:nameof(VisitorEligibilityPostfix),transpiler:nameof(VanillaPredicate));
            Patch(harmony,AccessTools.DeclaredMethod(typeof(IncidentWorker_NeutralGroup),"TryResolveParmsGeneral",new[]{typeof(IncidentParms)}),
                prefix:nameof(ResolvePrefix));

            // Optional compatibility: no reference to or dependency on Hospitality.dll.
            var hospitality=AccessTools.TypeByName("Hospitality.IncidentWorker_VisitorGroup");
            if(hospitality==null)return;
            Patch(harmony,AccessTools.DeclaredMethod(hospitality,"FactionCanBeGroupSource",signature),
                prefix:nameof(HospitalityEligibilityPrefix),transpiler:nameof(HospitalityPredicate));
            Patch(harmony,AccessTools.DeclaredMethod(hospitality,"TryExecuteWorker",new[]{typeof(IncidentParms)}),
                prefix:nameof(HospitalityExecutionPrefix));
            // Recheck delayed player permission callbacks before the actual guest spawn.
            var spawn=AccessTools.DeclaredMethod(hospitality,"SpawnGroup",new[]{typeof(IncidentParms),typeof(Map)});
            if(spawn!=null&&spawn.ReturnType==typeof(bool))
            {
                Patch(harmony,spawn,prefix:nameof(HospitalityExecutionPrefix));
                UNSoundEvents.InstallHospitalitySpawn(harmony,spawn);
            }
            var generic=AccessTools.TypeByName("Hospitality.Utilities.GenericUtility");
            if(generic!=null)
                Patch(harmony,AccessTools.DeclaredMethod(generic,"FillIncidentQueue",new[]{typeof(Map)}),
                    transpiler:nameof(HospitalityQueue));
            var visit=AccessTools.TypeByName("Hospitality.LordToil_VisitPoint");
            if(visit!=null)
                Patch(harmony,AccessTools.DeclaredMethod(visit,"AffectGoodwill",new[]{typeof(float),typeof(Faction),typeof(int)}),
                    transpiler:nameof(HospitalityGoodwill));
            var guest=AccessTools.TypeByName("Hospitality.Utilities.GuestUtility");
            if(guest!=null)
                Patch(harmony,AccessTools.DeclaredMethod(guest,"RecruitingSuccess",new[]{typeof(Pawn),typeof(int)}),
                    transpiler:nameof(HospitalityGoodwill));
        }
    }
}

