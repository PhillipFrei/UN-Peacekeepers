"""Check approved AP21 scope against the exact AP20 base; not an in-game test."""
from pathlib import Path
import subprocess,xml.etree.ElementTree as ET
root=Path(__file__).resolve().parents[1]
base='c959a2c72bf94693ab8a5ad3705fdc5af6cc11b9'
def old(path):return subprocess.check_output(['git','show',base+':'+path],cwd=root)
def now(path):return (root/path).read_bytes()
approved_paths={
'UNPeacekeepers/Source/UNLiberation.cs','UNPeacekeepers/Source/UNLiberationPattern.cs',
'UNPeacekeepers/Patches/UN_LiberationMovement.xml',
'UNPeacekeepers/Defs/ThingDefs/UN_AbsoluteLiberation.xml',
'UNPeacekeepers/Languages/German/DefInjected/ThingDef/UN_AbsoluteLiberation.xml',
'UNPeacekeepers/Languages/German/Keyed/UN_Liberation.xml',
'UNPeacekeepers/Languages/English/Keyed/UN_Liberation.xml',
'UNPeacekeepers/About/About.xml','README.md',
'UNPeacekeepers/Documentation/DESIGN_DECISIONS.md',
'UNPeacekeepers/Documentation/DEVELOPMENT_RULES.md',
'UNPeacekeepers/Documentation/AP21_ACCEPTANCE.md',
'tools/verify_ap20.py','tools/verify_ap21.py','tools/verify_regression.py','tools/package.py',
'tests/RulesTests.csproj','tests/Program.cs','.github/workflows/ap21.yml',
'UNPeacekeepers/Source/UNWorldPresence.cs','UNPeacekeepers/Source/Authorization.cs',
'UNPeacekeepers/Languages/German/Keyed/UN_WorldPresence.xml','UNPeacekeepers/Languages/English/Keyed/UN_WorldPresence.xml',
'UNPeacekeepers/Documentation/AP22_ACCEPTANCE.md','tools/verify_ap22.py','.github/workflows/ap22.yml',
'UNPeacekeepers/Source/UNMissionSites.cs','UNPeacekeepers/Source/UNMissionPolicy.cs','UNPeacekeepers/Source/UNRescueArrival.cs','UNPeacekeepers/Languages/German/Keyed/UN_Missions.xml','UNPeacekeepers/Languages/English/Keyed/UN_Missions.xml','UNPeacekeepers/Languages/German/Keyed/UN_Convention.xml','UNPeacekeepers/Languages/English/Keyed/UN_Convention.xml','UNPeacekeepers/Documentation/AP23_ACCEPTANCE.md','tools/verify_content.py','tools/verify_ap20.py','tools/verify_ap22.py','tools/verify_ap23.py','.github/workflows/ap23.yml','tests/Program.cs',
}
changed=set(subprocess.check_output(['git','diff','--name-only',base,'e2e870a943dc304b588f2fddd2f68ddfd73b1a5e'],cwd=root,text=True).splitlines())
assert changed<=approved_paths,changed-approved_paths
p='UNPeacekeepers/Defs/ThingDefs/UN_AbsoluteLiberation.xml'
a,b=ET.fromstring(old(p)),ET.fromstring(now(p))
assert b[0].findtext('defName')=='UN_AbsoluteLiberation'
assert 'randomly distributed' in b[0].findtext('description') and '−75%' in b[0].findtext('description')
b[0].find('description').text=a[0].findtext('description')
for field in ('statBases/RangedWeapon_Cooldown','verbs/li/warmupTime'):
    assert a[0].findtext(field)=='4.5' and b[0].findtext(field)=='5.4'
    b[0].find(field).text=a[0].findtext(field)
assert ET.tostring(a)==ET.tostring(b),'All gameplay XML except approved description and timing must match AP20.'
p='UNPeacekeepers/About/About.xml'
a,b=ET.fromstring(old(p)),ET.fromstring(now(p))
b.find('description').text=a.findtext('description')
assert ET.tostring(a)==ET.tostring(b),'About identity changed'
patch=ET.fromstring(now('UNPeacekeepers/Patches/UN_LiberationMovement.xml'))
assert patch.findtext('Operation/xpath')=='Defs/StatDef[defName="MoveSpeed"]/parts'
assert len(list(patch.iter('li')))==2 and all(n.get('Class')=='UNPeacekeepers.StatPart_UNLiberationMovement' for n in patch.iter('li'))
s=now('UNPeacekeepers/Source/UNLiberation.cs').decode()
pattern=now('UNPeacekeepers/Source/UNLiberationPattern.cs').decode()
assert 'Radius = 22, MinimumSpacing = 8, ShotCount = 9' in pattern
assert 'MoveSpeedFactor = 0.25f' in pattern
assert 'pawn.equipment?.Primary?.def?.defName=="UN_AbsoluteLiberation"' in s
assert 'cell.InBounds(map)&&DistanceSquared(root,cell)>=safe*safe' in s
assert 'float safe=Projectile.projectile.explosionRadius+SafetyBuffer' in s
assert s.count('Rand.RangeInclusive(')==1 and s.index('Rand.RangeInclusive(')>s.index('protected override bool TryCastShot()')
assert 'if(!UNLiberationPattern.TrySelect(candidates,0,out var fallback))return false;' in s
assert 'plan=fallback;' in s
assert 'foreach(var offset in plan)' in s
print('AP21.1 scope PASS: exact 120% base timings, AP20 identity, other gameplay XML and code retained; bounded pattern, eligibility and native movement part checked.')
