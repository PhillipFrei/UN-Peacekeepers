"""AP23 bounded scope and static wiring; runtime arrival placement is not asserted."""
from pathlib import Path
import subprocess,xml.etree.ElementTree as ET
root=Path(__file__).resolve().parents[1]
base='19cbd2b120ab539c1d63b8b07734e5b9462fbffd'
def old(path):return subprocess.check_output(['git','show',base+':'+path],cwd=root)
def now(path):
    # AP27 explicitly changes these paths; check the historical AP26 snapshot here.
    if path in ["UNPeacekeepers/Defs/FactionDefs/UN_Faction.xml","UNPeacekeepers/Source/UNPawnEquipment.cs","UNPeacekeepers/Source/UNMissionSites.cs","UNPeacekeepers/Source/UNCrimeMonitor.cs"]:
        return subprocess.check_output(['git','show','866d4b3ee113dc783cdfb838b6ce33fdaba6981d:'+path],cwd=root)
    return (root/path).read_bytes()
allowed={'UNPeacekeepers/Source/UNMissionSites.cs','UNPeacekeepers/Source/UNMissionPolicy.cs','UNPeacekeepers/Source/UNRescueArrival.cs','UNPeacekeepers/Languages/German/Keyed/UN_Missions.xml','UNPeacekeepers/Languages/English/Keyed/UN_Missions.xml','UNPeacekeepers/Languages/German/Keyed/UN_Convention.xml','UNPeacekeepers/Languages/English/Keyed/UN_Convention.xml','UNPeacekeepers/Documentation/AP23_ACCEPTANCE.md','tools/verify_content.py','tools/verify_ap20.py','tools/verify_ap22.py','tools/verify_ap23.py','.github/workflows/ap23.yml','tests/Program.cs',
'UNPeacekeepers/About/About.xml','README.md','UNPeacekeepers/Documentation/DESIGN_DECISIONS.md',
'UNPeacekeepers/Documentation/DEVELOPMENT_RULES.md','tools/verify_ap21.py','tools/package.py'}
changed=set(subprocess.check_output(['git','diff','--name-only',base,'e2e870a943dc304b588f2fddd2f68ddfd73b1a5e'],cwd=root,text=True).splitlines())
assert changed<=allowed,changed-allowed
for path in ['UNPeacekeepers/Source/UNWorldPresence.cs','UNPeacekeepers/Source/Authorization.cs','UNPeacekeepers/Source/UNMissionManager.cs',
'UNPeacekeepers/Source/UNUrban.cs','UNPeacekeepers/Source/UNLiberation.cs','UNPeacekeepers/Defs/FactionDefs/UN_Faction.xml']:
    assert old(path)==now(path),path
p='UNPeacekeepers/Source/UNMissionPolicy.cs'
a,b=old(p).decode(),now(p).decode()
assert a[a.index('        // Persisted state:'):]==b[b.index('        // Persisted state:'):]
assert 'Math.Max(300f,Math.Max(0f,threat)*1.5f)*Math.Max(.25f,Math.Min(5f,difficulty))' in b
assert 'MaxMissionEnemies=200' in b and 'MissionEnemyCap(difficulty)' in b
p='UNPeacekeepers/Source/UNMissionSites.cs'
s=now(p).decode()
for token in ['Scribe_Values.Look(ref arrivalGuardsPending,"unArrivalGuardsPending",false)',
'if(arrivalGuardsPending&&RemainingTicks>0)TrySpawnArrivalGuards();',
'if(generated||finished||quest.State!=QuestState.Ongoing)return;generated=true;',
'arrivalGuardsPending=true;', 'p.Faction==Faction.OfPlayer&&!targets.Contains(p)',
'if(arrivals.Count==0)return;', 'arrivalGuardsPending=false;', 'EnemySlots(existing.Count,difficulty)',
'RescueGuardCount(enemyBudget,difficulty)','UNRescueArrival.Select(map,center,arrivals,patients,count)',
'RescueSpawnBudget(enemyBudget,cells.Count)','exactCells!=null?exactCells[i]:CellFinder.RandomClosewalkCellNear',
'existing hostiles preserved; rescue generation skipped','foreach(var group in enemies.GroupBy(p=>UNRescueArrival.Sector(map,p.Position)))',
'Rand.PushState(seed^0x17232023)','finally{Rand.PopState();}']:
    assert token in s,token
assert s.count('arrivalGuardsPending=true;')==1
assert s.index('arrivalGuardsPending=false;')<s.index('try{GenerateRescueGuards(')
r=now('UNPeacekeepers/Source/UNRescueArrival.cs').decode()
for token in ['FairRescueEdge(depth,separation,Nearest(cell,patients),playerToPatients)','arrivals.Min(a=>Nearest(a,patients))',
'OrderByDescending(c=>c.separation)','map.reachability.CanReach(c,center,PathEndMode.Touch,parms)',
'!c.GetThingList(map).Any(t=>t is Pawn||t is Building)','if(chosen.Count==count)return chosen;']:
    assert token in r,token
assert 'RandomClosewalkCellNear' not in r and '.Destroy(' not in r
print('AP23 scope PASS: saved slider cap, arrival flag, exact eligible edge cells, no interior fallback, historic AP22 and AP21 preserved.')
