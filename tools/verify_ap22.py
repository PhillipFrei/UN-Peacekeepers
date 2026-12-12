"""AP22 scope and world-presence guards; no assertion of an in-game result."""
from pathlib import Path
import subprocess,xml.etree.ElementTree as ET
root=Path(__file__).resolve().parents[1]
base='edd9215c7fe216b5038a5a0d6640ebff68902a95'
def old(path):return subprocess.check_output(['git','show',base+':'+path],cwd=root)
def now(path):return (root/path).read_bytes()
allowed={'UNPeacekeepers/Source/UNWorldPresence.cs','UNPeacekeepers/Source/Authorization.cs',
'UNPeacekeepers/Languages/German/Keyed/UN_WorldPresence.xml','UNPeacekeepers/Languages/English/Keyed/UN_WorldPresence.xml',
'UNPeacekeepers/About/About.xml','README.md','UNPeacekeepers/Documentation/DESIGN_DECISIONS.md',
'UNPeacekeepers/Documentation/DEVELOPMENT_RULES.md','UNPeacekeepers/Documentation/AP22_ACCEPTANCE.md',
'tools/verify_ap21.py','tools/verify_ap22.py','tools/package.py','.github/workflows/ap22.yml'}
changed=set(subprocess.check_output(['git','diff','--name-only',base,'HEAD'],cwd=root,text=True).splitlines())
assert changed<=allowed,changed-allowed
for path in ['UNPeacekeepers/Source/UNMissionSites.cs','UNPeacekeepers/Source/UNMissionPolicy.cs',
'UNPeacekeepers/Source/UNSettings.cs','UNPeacekeepers/Source/UNLiberation.cs','UNPeacekeepers/Defs/FactionDefs/UN_Faction.xml']:
    assert old(path)==now(path),path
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
print('AP22 scope PASS: delayed load/start check, existing bases preserved, native placement, mission reservation guard; mission threat formula and AP21.1 unchanged.')
