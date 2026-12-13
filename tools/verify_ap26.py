"""AP26 scope and exact optional procedure wiring."""
from pathlib import Path
import subprocess
root=Path(__file__).resolve().parents[1]
base='c3bdbfcf8abbcab0764f243e2d9ceae62b3ed646'
def old(p):return subprocess.check_output(['git','show',base+':'+p],cwd=root)
def now(p):
    # AP27 explicitly changes these paths; check the historical AP26 snapshot here.
    if p in ["UNPeacekeepers/Defs/FactionDefs/UN_Faction.xml","UNPeacekeepers/Source/UNPawnEquipment.cs","UNPeacekeepers/Source/UNMissionSites.cs","UNPeacekeepers/Source/UNCrimeMonitor.cs"]:
        return subprocess.check_output(['git','show','866d4b3ee113dc783cdfb838b6ce33fdaba6981d:'+p],cwd=root)
    return (root/p).read_bytes()
allowed={'UNPeacekeepers/Source/UNGeneProcedurePolicy.cs','UNPeacekeepers/Source/UNGeneProcedureCompatibility.cs','UNPeacekeepers/About/About.xml','UNPeacekeepers/Documentation/DESIGN_DECISIONS.md','UNPeacekeepers/Documentation/DEVELOPMENT_RULES.md','README.md','UNPeacekeepers/Documentation/AP26_ACCEPTANCE.md','tests/RulesTests.csproj','tests/Program.cs','tools/verify_ap25.py','tools/package.py','.github/workflows/ap26.yml','tools/verify_ap26.py','tools/finalize_ap26.py'}
changed=set(subprocess.check_output(['git','diff','--name-only',base,'866d4b3ee113dc783cdfb838b6ce33fdaba6981d'],cwd=root,text=True).splitlines())
assert changed<=allowed,changed-allowed
for path in ['UNPeacekeepers/Source/UNPrisonCrimeRules.cs','UNPeacekeepers/Source/UNCrimeMonitor.cs','UNPeacekeepers/Source/PrisonMonitor.cs','UNPeacekeepers/Source/UNPeacefulArrest.cs','UNPeacekeepers/Source/UNMissionSites.cs','UNPeacekeepers/Source/UNMissionPolicy.cs','UNPeacekeepers/Defs/UNCrimeRuleDefs/UN_PrisonCrimeRules.xml']:
    assert old(path)==now(path),path
s=now('UNPeacekeepers/Source/UNGeneProcedureCompatibility.cs').decode()
for token in ['"MAG_ArchoGeneExtractor","MoreArchotechGarbage.ArchotechGeneExtractor","FinishOverride"','"MAG_ArchotechGeneRipper","MoreArchotechGarbage.ArchotechGeneRipper","FinishOverride"','"GeneRipper","GeneRipper.Building_GeneRipper","Finish"','"GeneRipper","GeneRipper.Building_GeneRipper","Cancel"','"GeneRemover","GeneRemoverCont.Building_GeneRemover","Finish"','"KillOccupant",new[]{typeof(Pawn)}','"ExtractXenogerm",new[]{typeof(Pawn),typeof(int)}','UNPrisonCrimeRules.Protected(pawn)','__instance?.Faction!=Faction.OfPlayer','FindRule("GeneExtraction","GeneExtractor")','UNPrisonCrimeRules.RecordExperiment(__state.observation)','parent.recorded=true','finally{active=__state.previous;}','if(def==null)return','priorGenes.Any(g=>!remaining.Contains(g))']:
    assert token in s,token
for banned in ['.Kill(','.RemoveGene(','.TakeDamage(','.SetFaction(','RecordCrime(']:
    assert banned not in s,banned
print('AP26 scope PASS: optional four devices; native Biotech rule reused, no game-state changes, existing AP25 and crime rules untouched.')
