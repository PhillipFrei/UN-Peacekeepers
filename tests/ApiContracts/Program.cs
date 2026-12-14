using Mono.Cecil;
using Mono.Cecil.Cil;
using System.Security.Cryptography;

if (args.Length != 1) throw new Exception("Supply an Assembly-CSharp.dll path (reference or implementation).");
using var module = ModuleDefinition.ReadModule(args[0]);
int checks = 0;
void Check(bool ok, string description) { if (!ok) throw new Exception(description); checks++; }
TypeDefinition Type(string name) => module.GetType(name) ?? throw new Exception("Missing type " + name);
MethodDefinition Method(string type, string name, string returns, params string[] parameters)
{
    var methods = Type(type).Methods.Where(m => m.Name == name && m.Parameters.Select(p => p.ParameterType.FullName).SequenceEqual(parameters)).ToList();
    Check(methods.Count == 1, type + "." + name + " signature");
    Check(methods[0].ReturnType.FullName == returns, type + "." + name + " return type");
    return methods[0];
}
void Field(string type, string name, string fieldType) => Check(Type(type).Fields.Any(f => f.Name == name && f.FieldType.FullName == fieldType), type + "." + name);
Field("Verse.ThingDef", "tradeability", "RimWorld.Tradeability");
Field("Verse.ThingDef", "generateAllowChance", "System.Single");
Field("Verse.ThingDef", "thingSetMakerTags", "System.Collections.Generic.List`1<System.String>");
Check(!Type("Verse.ThingDef").Fields.Any(f => f.Name == "canBeSpawningInventory"), "Do not introduce a nonexistent XML field");
Field("Verse.PawnKindDef", "appearsRandomlyInCombatGroups", "System.Boolean");
Field("Verse.PawnKindDef", "canBeScattered", "System.Boolean");
Field("Verse.PawnKindDef", "defaultFactionDef", "RimWorld.FactionDef");
Check(Type("Verse.PawnKindDef").Fields.First(f => f.Name == "defaultFactionDef").CustomAttributes.Any(a => a.AttributeType.Name == "LoadAliasAttribute" && (string)a.ConstructorArguments[0].Value == "defaultFactionType"), "Legacy faction XML alias remains valid");
var capacity=Method("RimWorld.MassUtility", "Capacity", "System.Single", "Verse.Pawn", "System.Text.StringBuilder");
Method("RimWorld.MassUtility", "CanEverCarryAnything", "System.Boolean", "Verse.Pawn");
Method("RimWorld.ThingSetMakerUtility", "CanGenerate", "System.Boolean", "Verse.ThingDef");
Method("RimWorld.ThingSetMakerUtility", "GetAllowedThingDefs", "System.Collections.Generic.IEnumerable`1<Verse.ThingDef>", "RimWorld.ThingSetMakerParams");
Method("RimWorld.TradeDeal", "AddToTradeables", "System.Void", "Verse.Thing", "RimWorld.Transactor");
Method("RimWorld.PawnApparelGenerator", "CanUseStuff", "System.Boolean", "Verse.Pawn", "RimWorld.ThingStuffPair");
Method("Verse.PawnGenerator", "GeneratePawn", "Verse.Pawn", "Verse.PawnGenerationRequest");
Method("RimWorld.Pawn_AbilityTracker", "Notify_TemporaryAbilitiesChanged", "System.Void");
Method("LudeonTK.DebugTool", ".ctor", "System.Void", "System.String", "System.Action", "System.Action");
Field("LudeonTK.DebugActionAttribute", "allowedGameStates", "LudeonTK.AllowedGameStates");
Method("RimWorld.Ability","Activate","System.Boolean","Verse.LocalTargetInfo","Verse.LocalTargetInfo");
Method("RimWorld.Ability","GizmoDisabled","System.Boolean","System.String&");
Method("RimWorld.Ability","GetJob","Verse.AI.Job","Verse.LocalTargetInfo","Verse.LocalTargetInfo");
Method("RimWorld.Pawn_AbilityTracker","GetAbility","RimWorld.Ability","RimWorld.AbilityDef","System.Boolean");
Method("RimWorld.PawnGroupMakerUtility","GeneratePawns","System.Collections.Generic.IEnumerable`1<Verse.Pawn>","RimWorld.PawnGroupMakerParms","System.Boolean");
Method("Verse.MapComponent","MapComponentTick","System.Void");
Check(Type("RimWorld.Ability").Methods.Any(m=>m.Name=="get_CanCast"&&(m.ReturnType.FullName=="System.Boolean"||m.ReturnType.FullName=="Verse.AcceptanceReport")),"Ability.CanCast API");
var menuProvider=Type("RimWorld.FloatMenuOptionProvider");
foreach(var property in new[]{"Drafted","Undrafted","Multiselect","RequiresManipulation"})
    Check(menuProvider.Methods.Any(m=>m.Name=="get_"+property&&m.IsVirtual&&m.ReturnType.FullName=="System.Boolean"),"Native context menu provider "+property);
Check(Method("RimWorld.FloatMenuOptionProvider","GetSingleOptionFor","Verse.FloatMenuOption","Verse.Pawn","RimWorld.FloatMenuContext").IsVirtual,"Native pawn context option");
Method("RimWorld.FloatMenuContext","get_FirstSelectedPawn","Verse.Pawn");
var menuInit=Method("RimWorld.FloatMenuMakerMap","Init","System.Void");
Method("Verse.RaceProperties","get_IsMechanoid","System.Boolean");
var workerCandidates=Type("RimWorld.PawnGroupKindWorker_Normal").Methods.Where(m=>m.Name=="GeneratePawns").ToList();
var directWorker=workerCandidates.SingleOrDefault(m=>m.ReturnType.FullName=="System.Void"&&m.Parameters.Select(p=>p.ParameterType.FullName).SequenceEqual(new[]{"RimWorld.PawnGroupMakerParms","RimWorld.PawnGroupMaker","System.Collections.Generic.List`1<Verse.Pawn>","System.Boolean"}));
Console.WriteLine("AP30 optional direct worker signature present="+(directWorker!=null)+"; candidates: "+string.Join("; ",workerCandidates.Select(m=>m.FullName)));
Method("RimWorld.PawnGroupMaker","GeneratePawns","System.Collections.Generic.IEnumerable`1<Verse.Pawn>","RimWorld.PawnGroupMakerParms","System.Boolean");
Method("RimWorld.PawnsArrivalModeWorker","Arrive","System.Void","System.Collections.Generic.List`1<Verse.Pawn>","RimWorld.IncidentParms");
Method("RimWorld.PawnsArrivalModeWorker_EdgeWalkIn","Arrive","System.Void","System.Collections.Generic.List`1<Verse.Pawn>","RimWorld.IncidentParms");
Method("Verse.AI.AttackTargetsCache","GetPotentialTargetsFor","System.Collections.Generic.List`1<Verse.AI.IAttackTarget>","Verse.AI.IAttackTargetSearcher");
Method("Verse.AI.IAttackTargetSearcher","get_Thing","Verse.Thing");
Method("Verse.Pawn","TryGetAttackVerb","Verse.Verb","Verse.Thing","System.Boolean","System.Boolean");
Method("RimWorld.Pawn_MeleeVerbs","TryGetMeleeVerb","Verse.Verb","Verse.Thing");
Method("Verse.AI.Pawn_JobTracker","CheckForJobOverride","System.Void","System.Single","System.Boolean");
Check(Method("Verse.AI.ThinkNode_Conditional","Satisfied","System.Boolean","Verse.Pawn").IsAbstract,"Native conditional think-node contract");
Check(Type("RimWorld.JobGiver_AIFightEnemies").BaseType.FullName=="RimWorld.JobGiver_AIFightEnemy","Native combat job giver");
Field("Verse.ThinkTreeDef","insertTag","System.String");
Field("Verse.ThinkTreeDef","insertPriority","System.Single");
// Reference assemblies have stub bodies. Only run implementation checks on real code.
bool realBody=capacity.HasBody && capacity.Body.Instructions.Any(i => i.OpCode == OpCodes.Ldc_R4 && (float)i.Operand == 35f);
if (realBody)
{
    bool Calls(MethodDefinition m, string type, string name) => m.HasBody && m.Body.Instructions.Any(i => i.Operand is MethodReference r && r.DeclaringType.FullName == type && r.Name == name);
    Check(Calls(capacity,"RimWorld.MassUtility","CanEverCarryAnything"), "Capacity respects native eligibility");
    Check(!capacity.Body.Instructions.Any(i => i.Operand is FieldReference f && f.Name == "CarryingCapacity"), "Hand-carry stat is not cargo capacity");
    Check(Type("RimWorld.CollectionsMassCalculator").Methods.Any(m => Calls(m,"RimWorld.MassUtility","Capacity")), "Caravans use the same capacity path");
    Check(Calls(Type("RimWorld.MassUtility").Methods.Single(m => m.Name == "FreeSpace"),"RimWorld.MassUtility","Capacity"), "Inventory uses the same capacity path");
    Check(Calls(Type("RimWorld.Pawn_ApparelTracker").Methods.Single(m => m.Name == "Notify_ApparelChanged"),"RimWorld.Pawn_AbilityTracker","Notify_TemporaryAbilitiesChanged"), "Wearing armor refreshes native temporary abilities");
}
Console.WriteLine($"PASS {checks} API checks; implementation-body checks: {realBody}; SHA256 {Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(args[0]))).ToLowerInvariant()}");
