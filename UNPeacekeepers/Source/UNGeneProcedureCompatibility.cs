using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using Verse;
using static UNPeacekeepers.UNGeneProcedurePolicy;

namespace UNPeacekeepers
{
    // Optional integrations by exact observed Def/class/method, not by name fragments.
    // No compile-time references or dependency on the third-party assemblies.
    [StaticConstructorOnStartup]
    internal static class UNGeneProcedureCompatibility
    {
        static readonly Dictionary<MethodBase,Binding> bindings=new Dictionary<MethodBase,Binding>();
        sealed class Binding
        {
            public ThingDef def;
            public MethodInfo getter;
            public Procedure procedure;
        }
        sealed class State
        {
            public State previous;
            public UNPrisonCrimeRules.Event observation;
            public Procedure procedure;
            public HashSet<Gene> priorGenes;
            public bool applied,recorded;
        }
        [ThreadStatic] static State active;

        static UNGeneProcedureCompatibility()
        {
            if(!ModsConfig.BiotechActive)return;
            var harmony=new Harmony("local.geneva.unpeacekeepers.geneprocedures");
            try
            {
                // Both MAG versions replace vanilla Finish with a separate FinishOverride.
                // Observe the actual native genetic effect within that method only.
                var extract=AccessTools.DeclaredMethod(typeof(GeneUtility),"ExtractXenogerm",new[]{typeof(Pawn),typeof(int)});
                if(extract!=null)
                {
                    harmony.Patch(extract,postfix:new HarmonyMethod(typeof(UNGeneProcedureCompatibility),nameof(ExtractionApplied)));
                    Register(harmony,"MAG_ArchoGeneExtractor","MoreArchotechGarbage.ArchotechGeneExtractor","FinishOverride",Procedure.Archotech);
                    Register(harmony,"MAG_ArchotechGeneRipper","MoreArchotechGarbage.ArchotechGeneRipper","FinishOverride",Procedure.Archotech);
                }
                else Log.Warning("[UN Peacekeepers] AP26 native extraction signature unavailable; MAG compatibility skipped.");
            }
            catch(Exception e){Log.Warning("[UN Peacekeepers] AP26 MAG compatibility: "+e.Message);}
            try
            {
                var def=DefDatabase<ThingDef>.GetNamedSilentFail("GeneRipper");
                if(def?.thingClass?.FullName=="GeneRipper.Building_GeneRipper")
                {
                    var kill=AccessTools.DeclaredMethod(def.thingClass,"KillOccupant",new[]{typeof(Pawn)});
                    if(kill!=null)
                    {
                        harmony.Patch(kill,postfix:new HarmonyMethod(typeof(UNGeneProcedureCompatibility),nameof(RipperApplied)));
                        Register(harmony,"GeneRipper","GeneRipper.Building_GeneRipper","Cancel",Procedure.RipperCancel);
                        Register(harmony,"GeneRipper","GeneRipper.Building_GeneRipper","Finish",Procedure.RipperFinish);
                    }
                    else Log.Warning("[UN Peacekeepers] AP26 GeneRipper KillOccupant signature unavailable.");
                }
            }
            catch(Exception e){Log.Warning("[UN Peacekeepers] AP26 Gene Ripper compatibility: "+e.Message);}
            Register(harmony,"GeneRemover","GeneRemoverCont.Building_GeneRemover","Finish",Procedure.Remover);
        }

        static void Register(Harmony harmony,string defName,string fullType,string method,Procedure procedure)
        {
            var def=DefDatabase<ThingDef>.GetNamedSilentFail(defName);
            if(def==null)return; // Optional mod not present.
            try
            {
                var type=def.thingClass;
                if(type==null||type.FullName!=fullType||!typeof(Building).IsAssignableFrom(type))
                {Log.Warning("[UN Peacekeepers] AP26 unsupported device class: "+defName);return;}
                var target=AccessTools.DeclaredMethod(type,method,Type.EmptyTypes);
                var getter=AccessTools.PropertyGetter(type,"ContainedPawn");
                if(target==null||target.ReturnType!=typeof(void)||getter==null||getter.ReturnType!=typeof(Pawn))
                {Log.Warning("[UN Peacekeepers] AP26 unsupported completion signature: "+defName+"."+method);return;}
                bindings[target]=new Binding{def=def,getter=getter,procedure=procedure};
                var prefix=new HarmonyMethod(typeof(UNGeneProcedureCompatibility),nameof(Begin)){priority=Priority.First};
                harmony.Patch(target,prefix:prefix,
                    finalizer:new HarmonyMethod(typeof(UNGeneProcedureCompatibility),nameof(End)));
                Log.Message("[UN Peacekeepers] AP26 gene procedure registered: "+defName+"."+method);
            }
            catch(Exception e){Log.Warning("[UN Peacekeepers] AP26 optional device patch failed: "+defName+"."+method+": "+e.Message);}
        }

        static void Begin(Building __instance,MethodBase __originalMethod,out State __state)
        {
            __state=null;
            try
            {
                if(__instance?.Faction!=Faction.OfPlayer||!bindings.TryGetValue(__originalMethod,out var binding)||
                    __instance.def!=binding.def)return;
                var pawn=binding.getter.Invoke(__instance,null) as Pawn;
                if(!UNPrisonCrimeRules.Protected(pawn))return;
                // Always inherit the actual vanilla GeneExtractor rule (currently 20),
                // including its existing deduplication and translated experiment report.
                var rule=UNPrisonCrimeRules.FindRule("GeneExtraction","GeneExtractor");
                if(rule==null)return;
                var state=new State{
                    previous=active,procedure=binding.procedure,
                    observation=new UNPrisonCrimeRules.Event{
                        pawn=pawn,rule=rule,targetLabel=__instance.def.label,tick=Find.TickManager.TicksGame},
                    priorGenes=binding.procedure==Procedure.Remover&&pawn.genes!=null?
                        new HashSet<Gene>(pawn.genes.GenesListForReading):null
                };
                active=__state=state;
            }
            catch(Exception e){Log.Warning("[UN Peacekeepers] AP26 procedure observation failed: "+e.Message);}
        }

        static void ExtractionApplied(Pawn __0)
        {
            if(active?.procedure==Procedure.Archotech&&active.observation.pawn==__0)
                active.applied=true;
        }
        static void RipperApplied(Pawn __0)
        {
            // Cancel also invokes KillOccupant; a separate nested Cancel scope ensures
            // that an unsuccessful nonlethal cancellation is not counted as extraction.
            if(active?.procedure==Procedure.RipperFinish&&active.observation.pawn==__0)
                active.applied=true;
        }

        static Exception End(Exception __exception,State __state)
        {
            if(__state==null)return __exception;
            try
            {
                var pawn=__state.observation.pawn;
                if(__state.procedure==Procedure.Remover&&__state.priorGenes!=null&&pawn.genes!=null)
                {
                    var remaining=new HashSet<Gene>(pawn.genes.GenesListForReading);
                    __state.applied=__state.priorGenes.Any(g=>!remaining.Contains(g));
                }
                if(!__state.recorded&&Charge(__state.procedure,pawn.Dead,__state.applied))
                {
                    __state.recorded=true;
                    // If Finish called a lethal Cancel, the nested procedure owns the
                    // event. The existing per-pawn/per-tick crime key is a second guard.
                    for(var parent=__state.previous;parent!=null;parent=parent.previous)
                        if(parent.observation.pawn==pawn)parent.recorded=true;
                    UNPrisonCrimeRules.RecordExperiment(__state.observation);
                    Log.Message("[UN Peacekeepers] AP26 gene experiment: "+pawn.ThingID+"; "+
                        __state.observation.targetLabel+"; points="+__state.observation.rule.points+
                        "; dead="+pawn.Dead+"; applied="+__state.applied);
                }
            }
            catch(Exception e){Log.Warning("[UN Peacekeepers] AP26 procedure accounting failed: "+e.Message);}
            finally{active=__state.previous;}
            // Never swallow the underlying mod's exception or modify its behavior.
            return __exception;
        }
    }
}
