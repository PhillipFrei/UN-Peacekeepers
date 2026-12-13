"""AP28 data and scope gate. CI base is not the final art-overlay install package."""
from pathlib import Path
import subprocess,xml.etree.ElementTree as ET
from decimal import Decimal
root=Path(__file__).resolve().parents[1]
mod=root/'UNPeacekeepers'
base='4827b44c36a30e26918bc3969c4dd122b329b99e'
def old(p):return subprocess.check_output(['git','show',base+':'+p],cwd=root)
def new(p):return (root/p).read_bytes()
def nodes(path):return {d.findtext('defName'):d for d in ET.parse(mod/path).getroot() if d.findtext('defName')}
allowed={
'UNPeacekeepers/Source/UNEquipmentPolicy.cs','UNPeacekeepers/Source/UNCommanders.cs','UNPeacekeepers/Source/UNCommanderShield.cs','UNPeacekeepers/Source/UNMilitaryNotice.cs','UNPeacekeepers/Source/UNPawnEquipment.cs','UNPeacekeepers/Source/UNEquipmentAccess.cs','UNPeacekeepers/Source/Authorization.cs','UNPeacekeepers/Source/UNCrimeMonitor.cs','UNPeacekeepers/Source/UNManualSoldiers.cs','UNPeacekeepers/Source/UNConvention.cs','UNPeacekeepers/Source/UNMissionSites.cs','UNPeacekeepers/Source/UNUltimatum.cs',
'UNPeacekeepers/Defs/ThingDefs/UN_Equipment.xml','UNPeacekeepers/Defs/ThingDefs/UN_CommanderEquipment.xml','UNPeacekeepers/Defs/PawnKindDefs/UN_Commander.xml','UNPeacekeepers/Defs/PawnKindDefs/UN_HeavySoldier.xml','UNPeacekeepers/Defs/PawnKindDefs/UN_Trader.xml','UNPeacekeepers/Defs/PawnKindDefs/UN_ManualSoldiers.xml','UNPeacekeepers/Defs/FactionDefs/UN_Faction.xml','UNPeacekeepers/Defs/AbilityDefs/UN_DeployShield.xml',
'UNPeacekeepers/Languages/German/DefInjected/ThingDef/UN.xml','UNPeacekeepers/Languages/German/DefInjected/ThingDef/UN_CommanderEquipment.xml','UNPeacekeepers/Languages/German/DefInjected/PawnKindDef/UN_AP28.xml','UNPeacekeepers/Languages/German/DefInjected/AbilityDef/UN_Shield.xml','UNPeacekeepers/Languages/German/Keyed/UN_AP28.xml','UNPeacekeepers/Languages/English/Keyed/UN_AP28.xml',
'UNPeacekeepers/About/About.xml','README.md','UNPeacekeepers/Documentation/AP28_ACCEPTANCE.md','UNPeacekeepers/Documentation/DESIGN_DECISIONS.md','UNPeacekeepers/Documentation/DEVELOPMENT_RULES.md','UNPeacekeepers/Documentation/EQUIPMENT_DESIGN.md','tests/Program.cs','tests/ApiContracts/Program.cs','tools/package.py','tools/verify_ap28.py','.github/workflows/ap28.yml'}
changed=set(subprocess.check_output(['git','diff','--name-only',base,'HEAD'],cwd=root,text=True).splitlines())
assert changed<=allowed,changed-allowed
standard=nodes('Defs/ThingDefs/UN_Equipment.xml')
cmd=nodes('Defs/ThingDefs/UN_CommanderEquipment.xml')
def norm(e):
    for n in e.iter():
        if n.text is not None and not n.text.strip():n.text=None
        if n.tail is not None and not n.tail.strip():n.tail=None
    return ET.tostring(e)
for normal,commander in [('UN_PeacekeeperArmor','UN_CommanderArmor'),('UN_PeacekeeperHelmet','UN_CommanderHelmet')]:
    a,b=standard[normal],cmd[commander]
    for stat in ['Sharp','Blunt','Heat']:
        key='statBases/ArmorRating_'+stat
        assert Decimal(b.findtext(key))==Decimal(a.findtext(key))*Decimal('1.5')
    for stat in a.find('statBases'):
        if not stat.tag.startswith('ArmorRating_'):assert b.findtext('statBases/'+stat.tag)==stat.text
    for tag in ['equippedStatOffsets','recipeMaker','thingCategories','tradeability','generateAllowChance','thingSetMakerTags']:
        assert norm(a.find(tag))==norm(b.find(tag)),tag
    for cost in a.find('costList'):
        expected=int(cost.text) if 'Core' in cost.tag else (int(cost.text)*3+1)//2
        assert int(b.findtext('costList/'+cost.tag))==expected,cost.tag
    assert a.find('apparel/abilities') is None
assert cmd['UN_CommanderArmor'].findtext('apparel/abilities/li')=='UN_DeployShield'
assert cmd['UN_CommanderHelmet'].find('apparel/abilities') is None
for path in ['UNPeacekeepers/Defs/ThingDefs/UN_StationaryShield.xml','UNPeacekeepers/Defs/ThingDefs/UN_AbsoluteLiberation.xml','UNPeacekeepers/Source/UNMissionPolicy.cs','UNPeacekeepers/Source/UNLeadership.cs','UNPeacekeepers/Source/UNPeacefulArrest.cs','UNPeacekeepers/Source/UNGeneProcedureCompatibility.cs','UNPeacekeepers/LoadFolders.xml']:
    assert new(path)==old(path),path
for file,kind in [('UN_Pawns.xml','UN_Peacekeeper'),('UN_Commander.xml','UN_Commander'),('UN_HeavySoldier.xml','UN_HeavySoldier')]:
    assert nodes('Defs/PawnKindDefs/'+file)[kind].findtext('combatPower')=='70'
faction=ET.parse(mod/'Defs/FactionDefs/UN_Faction.xml').find('FactionDef')
for g in faction.find('pawnGroupMakers'):
    if g.findtext('kindDef')=='Trader':
        assert g.findtext('traders/UN_Trader')=='1'; options=g.find('guards'); total=Decimal(1)
    else:
        options=g.find('options'); total=Decimal(180 if g.findtext('kindDef')=='Combat' else 100)
    assert sum(Decimal(options.findtext(k)) for k in ('UN_Commander','UN_HeavySoldier','UN_Peacekeeper'))==total
assert 'LauncherChance' not in (mod/'Source/UNPawnEquipment.cs').read_text()
assert 'UNEquipmentPolicy.KindForSlot(i,10)' in (mod/'Source/UNConvention.cs').read_text()
assert 'UNCommanders.Ensure(pawns,un,false)' in (mod/'Source/UNUltimatum.cs').read_text()
assert 'UNCommanders.Ensure(pawns,__0.faction' in (mod/'Source/UNMilitaryNotice.cs').read_text()
assert 'UNEquipmentPolicy.Exclusive' in (mod/'Source/Authorization.cs').read_text()
assert 'UNEquipmentPolicy.Exclusive' in (mod/'Source/UNCrimeMonitor.cs').read_text()
assert 'UNEquipmentPolicy.Armor' in (mod/'Source/UNEquipmentAccess.cs').read_text()
assert 'WearsCommanderArmor' in (mod/'Source/UNCommanderShield.cs').read_text()
print('AP28 stat, crafting, shield ownership, native group, nonlethal capture and legacy boundaries verified.')
