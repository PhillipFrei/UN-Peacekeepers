"""AP30 scope, native combat group routing, and unchanged AP29 assets."""
from pathlib import Path
import subprocess,xml.etree.ElementTree as ET
from decimal import Decimal
root=Path(__file__).resolve().parents[1]
mod=root/'UNPeacekeepers'
base='204e7677fe246689000b10e3ba203ee76bd69875'
def old(p):return subprocess.check_output(['git','show',base+':'+p],cwd=root)
def new(p):return (root/p).read_bytes()
allowed={'UNPeacekeepers/Source/UNEquipmentPolicy.cs','UNPeacekeepers/Source/UNCommanders.cs','UNPeacekeepers/Source/UNMilitaryNotice.cs','UNPeacekeepers/Source/UNMissionSites.cs','UNPeacekeepers/Source/Authorization.cs','UNPeacekeepers/Defs/FactionDefs/UN_Faction.xml','UNPeacekeepers/About/About.xml','UNPeacekeepers/Documentation/AP30_ACCEPTANCE.md','UNPeacekeepers/Documentation/DESIGN_DECISIONS.md','UNPeacekeepers/Documentation/DEVELOPMENT_RULES.md','tests/Program.cs','tests/ApiContracts/Program.cs','tools/package.py','tools/verify_ap30.py','.github/workflows/ap30.yml'}
changed=set(subprocess.check_output(['git','diff','--name-only',base,'HEAD'],cwd=root,text=True).splitlines())
assert changed<=allowed,changed-allowed
path='UNPeacekeepers/Defs/FactionDefs/UN_Faction.xml'
a,b=ET.fromstring(old(path)),ET.fromstring(new(path))
aa=a.find('./FactionDef/pawnGroupMakers/li/options')
bb=b.find('./FactionDef/pawnGroupMakers/li/options')
assert aa is not None and bb is not None
assert sum(Decimal(x.text) for x in bb if x.tag.startswith('Mech_'))==45
assert sum(Decimal(x.text) for x in bb if not x.tag.startswith('Mech_'))==180
for x in bb:
    y=aa.find(x.tag);assert y is not None and x.attrib==y.attrib
    if x.tag.startswith('Mech_'):x.text=y.text
assert ET.tostring(a)==ET.tostring(b),'Unapproved FactionDef changes'
for path in ('UNPeacekeepers/Source/UNPeacefulArrest.cs','UNPeacekeepers/Source/UNConvention.cs','UNPeacekeepers/Source/UNUltimatum.cs','UNPeacekeepers/Source/UNContact.cs','UNPeacekeepers/Source/UNCommanderShield.cs','UNPeacekeepers/Source/UNPawnEquipment.cs','UNPeacekeepers/Source/UNMissionPolicy.cs','UNPeacekeepers/Defs/ThingDefs/UN_Equipment.xml','UNPeacekeepers/Defs/ThingDefs/UN_CommanderEquipment.xml','UNPeacekeepers/LoadFolders.xml'):
    assert new(path)==old(path),path
s=(mod/'Source/UNCommanders.cs').read_text()
for token in ('p.RaceProps.IsMechanoid','UNEquipmentPolicy.ExcessMechs(humans,mechs.Count)','mechs.Where(Replaceable)','Replace(pawns,mech,UNEquipmentPolicy.Rifleman,faction)','!combatGroup||!heavyAllowed||LimitCombatMechs','return exact&&mechCap','!p.Spawned&&p.ParentHolder==null'):
    assert token in s,token
s=(mod/'Source/UNMilitaryNotice.cs').read_text()
for token in ('class AssignCommander','class AssignDirectGroup','class AssignWorkerGroup','class BeforeRaidArrival','__0.groupKind==PawnGroupKindDefOf.Combat','!UNContact.IsUN(__1?.faction)','__1.raidStrategy==null','__0.Any(p=>p==null||p.Spawned)','UNCommanders.Ensure(__0,__1.faction,UNCommanders.HeavyAllowed,true,true)','Registered group hooks=','Before raid arrival: '):
    assert token in s,token
assert 'combatGroup:true' in (mod/'Source/UNMissionSites.cs').read_text()
assert 'UNMilitaryNotice.ReportAP30()' in (mod/'Source/Authorization.cs').read_text()
print('AP30 scope and combat generation gates passed; native nonlethal capture, AP29 arrest, faction identity, equipment and graphics unchanged.')
