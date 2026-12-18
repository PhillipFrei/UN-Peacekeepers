"""AP27 approved scope and static integration contracts (not an in-game test)."""
from pathlib import Path
import subprocess,xml.etree.ElementTree as ET
root=Path(__file__).resolve().parents[1]
base='866d4b3ee113dc783cdfb838b6ce33fdaba6981d'
def old(p):return subprocess.check_output(['git','show',base+':'+p],cwd=root)
def now(p):return (root/p).read_bytes()
allowed=set(["UNPeacekeepers/Source/UNLeadershipPolicy.cs","UNPeacekeepers/Source/UNLeadership.cs","UNPeacekeepers/Source/UNCommanders.cs","UNPeacekeepers/Source/UNCrimeMonitor.cs","UNPeacekeepers/Source/UNUltimatum.cs","UNPeacekeepers/Source/UNCentralWindow.cs","UNPeacekeepers/Source/UNMissionSites.cs","UNPeacekeepers/Source/UNMilitaryNotice.cs","UNPeacekeepers/Source/UNPawnEquipment.cs","UNPeacekeepers/Defs/FactionDefs/UN_Faction.xml","UNPeacekeepers/Defs/PawnKindDefs/UN_Commander.xml","UNPeacekeepers/Languages/German/DefInjected/PawnKindDef/UN_Commander.xml","UNPeacekeepers/Languages/German/Keyed/UN_Leadership.xml","UNPeacekeepers/Languages/English/Keyed/UN_Leadership.xml","UNPeacekeepers/Languages/German/Keyed/UN_Central.xml","UNPeacekeepers/Languages/German/Keyed/UN_Conventions.xml","UNPeacekeepers/Languages/German/Keyed/UN_QuestDisplay.xml","UNPeacekeepers/Languages/German/Keyed/UN_UI.xml","UNPeacekeepers/Languages/German/Keyed/UN_Notifications.xml","UNPeacekeepers/Languages/English/Keyed/UN_Central.xml","UNPeacekeepers/Languages/English/Keyed/UN_Conventions.xml","UNPeacekeepers/Languages/English/Keyed/UN_QuestDisplay.xml","UNPeacekeepers/Languages/English/Keyed/UN_UI.xml","UNPeacekeepers/Languages/English/Keyed/UN_Notifications.xml","UNPeacekeepers/About/About.xml","UNPeacekeepers/Documentation/DESIGN_DECISIONS.md","UNPeacekeepers/Documentation/DEVELOPMENT_RULES.md","README.md","UNPeacekeepers/Documentation/AP27_ACCEPTANCE.md","tests/RulesTests.csproj","tests/Program.cs","tools/verify_ap20.py","tools/verify_ap22.py","tools/verify_ap23.py","tools/verify_ap25.py","tools/verify_ap26.py","tools/verify_regression.py","tools/package.py",".github/workflows/ap27.yml","tools/verify_ap27.py"])
changed=set(subprocess.check_output(['git','diff','--name-only',base,'HEAD'],cwd=root,text=True).splitlines())
assert changed<=allowed,changed-allowed
for path in ['UNPeacekeepers/Source/UNMissionPolicy.cs','UNPeacekeepers/Source/UNPeacefulArrest.cs','UNPeacekeepers/Source/UNGeneProcedureCompatibility.cs','UNPeacekeepers/Source/UNPrisonCrimeRules.cs','UNPeacekeepers/Source/UNContact.cs','UNPeacekeepers/Source/PrisonMonitor.cs']:
    assert old(path)==now(path),path
s='UNPeacekeepers/Source/'
l=now(s+'UNLeadership.cs').decode()
for token in ['RecordDefOf.TimeAsColonistOrColonyAnimal','AllMapsCaravansAndTravellingTransporters_Alive_FreeColonists_NoLodgers','Take(UNLeadershipPolicy.SeniorCandidates)','p.IsFreeNonSlaveColonist','PawnBanishUtility.Banish','RestoreRejoinedPawn']:
    assert token in l,token
u=now(s+'UNUltimatum.cs').decode()
for token in ['ObserveViolation()','LockPoints();','ReduceForLeaderDeparture(banished)','RestoreBanishedPoints(points)','UNLeadership.Choose(out leaderScore)','unBanishedLeaderDebt','UNCommanders.Ensure(pawns,un)','part.departureResolution=banished?1:2','UNCrimeMonitor.Instance?.ConsumePoints()']:
    assert token in u,token
assert 'SelectLeaderMenu' not in u and 'SelectLeaderMenu' not in now(s+'UNCentralWindow.cs').decode()
c=now(s+'UNCrimeMonitor.cs').decode()
assert 'unAccountabilityLocked' in c and 'UNLeadershipPolicy.AfterDeath(before)' in c and 'UNUltimatum.Instance?.ObserveViolation()' in c
path='UNPeacekeepers/Defs/FactionDefs/UN_Faction.xml'
assert now(path)==old(path).replace(b'<fixedLeaderKinds><li>UN_Peacekeeper</li></fixedLeaderKinds>',b'<fixedLeaderKinds><li>UN_Commander</li></fixedLeaderKinds>')
assert now('UNPeacekeepers/Defs/PawnKindDefs/UN_Commander.xml')==old('UNPeacekeepers/Defs/PawnKindDefs/UN_Pawns.xml').replace(b'<defName>UN_Peacekeeper</defName><label>UN peacekeeper</label>',b'<defName>UN_Commander</defName><label>UN commander</label>')
assert 'scope.commanderAssigned=UNCommanders.Ensure' in now(s+'UNMilitaryNotice.cs').decode()
path=s+'UNMissionSites.cs'
expected=old(path).replace(b'if(kind==6&&(targets.Count!=1||targets[0]==null||targets[0].Dead||',b'if(kind==6&&(targets.Count!=1||targets[0]==null||targets[0]!=enemyFaction?.leader||targets[0].Dead||').replace(b'if(leader.Dead||leader.Spawned||leader.ParentHolder!=null)',b'if(leader!=enemyFaction?.leader||leader.Dead||leader.Spawned||leader.ParentHolder!=null)')
assert now(path)==expected,path
print('AP27 scope PASS: native tenure, senior candidates, saved liability and readmission, commanders and real leader revalidation; prior systems unchanged.')
