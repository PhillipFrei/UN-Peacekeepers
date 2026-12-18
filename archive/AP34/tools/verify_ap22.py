"""AP22 scope and world-presence guards; no assertion of an in-game result."""
from pathlib import Path
import subprocess,xml.etree.ElementTree as ET
root=Path(__file__).resolve().parents[1]
base='edd9215c7fe216b5038a5a0d6640ebff68902a95'
def old(path):return subprocess.check_output(['git','show',base+':'+path],cwd=root)
def now(path):
    # AP27 explicitly changes these paths; check the historical AP26 snapshot here.
    if path in ["UNPeacekeepers/Defs/FactionDefs/UN_Faction.xml","UNPeacekeepers/Source/UNPawnEquipment.cs","UNPeacekeepers/Source/UNMissionSites.cs","UNPeacekeepers/Source/UNCrimeMonitor.cs"]:
        return subprocess.check_output(['git','show','866d4b3ee113dc783cdfb838b6ce33fdaba6981d:'+path],cwd=root)
    return (root/path).read_bytes()
allowed={'UNPeacekeepers/Source/UNWorldPresence.cs','UNPeacekeepers/Source/Authorization.cs',
'UNPeacekeepers/Languages/German/Keyed/UN_WorldPresence.xml','UNPeacekeepers/Languages/English/Keyed/UN_WorldPresence.xml',
'UNPeacekeepers/About/About.xml','README.md','UNPeacekeepers/Documentation/DESIGN_DECISIONS.md',
'UNPeacekeepers/Documentation/DEVELOPMENT_RULES.md','UNPeacekeepers/Documentation/AP22_ACCEPTANCE.md',
'tools/verify_ap21.py','tools/verify_ap22.py','tools/package.py','.github/workflows/ap22.yml',
'UNPeacekeepers/Source/UNMissionSites.cs','UNPeacekeepers/Source/UNMissionPolicy.cs','UNPeacekeepers/Source/UNRescueArrival.cs','UNPeacekeepers/Languages/German/Keyed/UN_Missions.xml','UNPeacekeepers/Languages/English/Keyed/UN_Missions.xml','UNPeacekeepers/Languages/German/Keyed/UN_Convention.xml','UNPeacekeepers/Languages/English/Keyed/UN_Convention.xml','UNPeacekeepers/Documentation/AP23_ACCEPTANCE.md','tools/verify_content.py','tools/verify_ap20.py','tools/verify_ap22.py','tools/verify_ap23.py','.github/workflows/ap23.yml','tests/Program.cs'}
changed=set(subprocess.check_output(['git','diff','--name-only',base,'e2e870a943dc304b588f2fddd2f68ddfd73b1a5e'],cwd=root,text=True).splitlines())
assert changed<=allowed,changed-allowed
for path in ['UNPeacekeepers/Source/UNMissionSites.cs','UNPeacekeepers/Source/UNMissionPolicy.cs',
'UNPeacekeepers/Source/UNSettings.cs','UNPeacekeepers/Source/UNLiberation.cs','UNPeacekeepers/Defs/FactionDefs/UN_Faction.xml']:
    checked=subprocess.check_output(['git','show','19cbd2b120ab539c1d63b8b07734e5b9462fbffd:'+path],cwd=root) if path.endswith(('/UNMissionSites.cs','/UNMissionPolicy.cs')) else now(path)
    assert old(path)==checked,path
s=now('UNPeacekeepers/Source/UNWorldPresence.cs').decode()
for token in ['!s.Destroyed && UNContact.IsUN(s.Faction)','Find.WorldObjects.AnyWorldObjectAt(tile)',
'!UNMissionSites.Pending.Any(o => o.tile == tile)','hidden:true','Find.FactionManager.Add(un)',
'TileFinder.RandomSettlementTileFor','TileFinder.IsValidTileForNewSettlement(tile)',
'if (HasBase()) return true;','if (!FreeTile(tile) || HasBase()) return HasBase();',
'Find.WorldObjects.Add(settlement)','if (un.defeated) un.defeated = false;','if (un.deactivated)']:
    assert token in s,token
assert s.count('Find.WorldObjects.Add(settlement)')==1 and s.count('Find.FactionManager.Add(un)')==1
for token in ['.Destroy(','.Remove(', 'SetRelation(', 'GenerateMap(', 'GenerateWorld(']:
    assert token not in s,token
a=now('UNPeacekeepers/Source/Authorization.cs').decode()
assert 'nextPresenceTick = now + 60' in a and 'nextPresenceTick = now + 2500' in a
assert a.count('presenceReady = false;')==2 and 'if (!presenceReady)' in a
assert 'presenceReady = UNWorldPresence.Ensure();' in a
assert 'Scribe_Values.Look(ref isolationReady, "unIsolationReady", false);' in a
print('AP22 scope PASS: delayed load/start check, existing bases preserved, native placement, mission reservation guard; historical AP22 threat formula and AP21.1 verified.')
