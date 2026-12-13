"""AP20 scope regressions against the exact approved AP19/1.7 branch base.
These are source/data checks, not a claim that RimWorld has been played.
"""
from pathlib import Path
import subprocess,xml.etree.ElementTree as ET
root=Path(__file__).resolve().parents[1]
base='af722e0a3305aa63d0bdd0a5ec5a651b40abea50'
def old(path):return subprocess.check_output(['git','show',base+':'+path],cwd=root)
def now(path):
    # AP27 explicitly changes these paths; check the historical AP26 snapshot here.
    if path in ["UNPeacekeepers/Defs/FactionDefs/UN_Faction.xml","UNPeacekeepers/Source/UNPawnEquipment.cs","UNPeacekeepers/Source/UNMissionSites.cs","UNPeacekeepers/Source/UNCrimeMonitor.cs"]:
        return subprocess.check_output(['git','show','866d4b3ee113dc783cdfb838b6ce33fdaba6981d:'+path],cwd=root)
    return (root/path).read_bytes()
for path in ['UNPeacekeepers/Defs/PawnKindDefs/UN_Pawns.xml','UNPeacekeepers/Defs/FactionDefs/UN_Faction.xml',
             'UNPeacekeepers/Source/UNPawnEquipment.cs','UNPeacekeepers/Source/UNMissionSites.cs',
             'UNPeacekeepers/Source/UNMissionManager.cs','UNPeacekeepers/Source/UNMissionPolicy.cs',
             'UNPeacekeepers/Defs/AbilityDefs/UN_DeployShield.xml']:
    # AP23 explicitly changes these two mission files; AP20 is still checked against AP22.
    checked=subprocess.check_output(['git','show','19cbd2b120ab539c1d63b8b07734e5b9462fbffd:'+path],cwd=root) if path.endswith(('/UNMissionSites.cs','/UNMissionPolicy.cs')) else now(path)
    assert old(path)==checked,path
exclusive={'UN_PeacekeeperArmor','UN_PeacekeeperHelmet','UN_ChargeRifle','UN_AbsoluteLiberation'}
for file in ['UN_Equipment.xml','UN_AbsoluteLiberation.xml']:
    path='UNPeacekeepers/Defs/ThingDefs/'+file
    before,after=ET.fromstring(old(path)),ET.fromstring(now(path))
    for node in after:
        if node.findtext('defName') in exclusive:
            assert node.findtext('tradeability')=='None'
            assert node.findtext('generateAllowChance')=='0'
            tags=node.find('thingSetMakerTags');assert tags.attrib=={'Inherit':'False'} and len(tags)==0
            for key in ['tradeability','generateAllowChance','thingSetMakerTags']:node.remove(node.find(key))
    # AP21.1 additionally changes two explicitly approved ranged timing values; compare all other AP20 fields as before.
    if file=='UN_AbsoluteLiberation.xml':
        orig=next(n for n in before if n.findtext('defName')=='UN_AbsoluteLiberation')
        changed=next(n for n in after if n.findtext('defName')=='UN_AbsoluteLiberation')
        assert 'randomly distributed' in changed.findtext('description') and '−75%' in changed.findtext('description')
        changed.find('description').text=orig.findtext('description')
        for field in ('statBases/RangedWeapon_Cooldown','verbs/li/warmupTime'):
            assert changed.findtext(field)=='5.4' and orig.findtext(field)=='4.5'
            changed.find(field).text=orig.findtext(field)
    for tree in [before,after]:
        for n in tree.iter():
            if n.text is not None and not n.text.strip():n.text=None
            if n.tail is not None and not n.tail.strip():n.tail=None
    assert ET.tostring(before)==ET.tostring(after),file+' unapproved gameplay change'
manual=ET.fromstring(now('UNPeacekeepers/Defs/PawnKindDefs/UN_ManualSoldiers.xml'))
parent=manual[0]
assert parent.findtext('appearsRandomlyInCombatGroups')=='false'
assert parent.findtext('canBeScattered')=='false'
assert parent.findtext('defaultFactionType')=='UN_Peacekeepers'
assert {n.findtext('defName') for n in manual[1:]}=={'UN_ManualRifleman','UN_ManualHeavy'}
for p in (root/'UNPeacekeepers/Defs/FactionDefs').glob('*.xml'):
    assert b'UN_Manual' not in p.read_bytes(),p
loads=ET.fromstring(now('UNPeacekeepers/LoadFolders.xml'))
for version in ['1.6','1.7']:assert [n.text for n in loads.find('v'+version)]==['/',version]
assert not (root/'UNPeacekeepers/Assemblies/UNPeacekeepers.dll').exists()
s=now('UNPeacekeepers/Source/UNEquipmentAccess.cs').decode()
assert s.count('nameof(MassUtility.Capacity)')==1
assert '__result += bonus' in s and '.WornApparel.Any(' in s
assert 'allGeneratableItems.RemoveAll(Exclusive)' in s
assert 'GetInnerIfMinified' in s and '"AddToTradeables"' in s
assert 'ThingMaker' not in s and 'Destroy(' not in s and 'Scribe_' not in s
manual_source=now('UNPeacekeepers/Source/UNManualSoldiers.cs').decode()
assert manual_source.count('[DebugAction(')==4
assert 'DestroyAllEquipment' not in manual_source and 'GainAbility(' not in manual_source
assert 'TryAdd(old, false)' in manual_source
assert b'PawnEditor' not in now('UNPeacekeepers/Source/UNPeacekeepers.csproj')
meta=ET.fromstring(now('UNPeacekeepers/About/About.xml'))
assert meta.findtext('packageId')=='local.geneva.unpeacekeepers'
assert now('UNPeacekeepers/About/PublishedFileId.txt').decode().strip()=='3848015589'
assert [n.text for n in meta.find('supportedVersions')]==['1.6','1.7']
print('AP20 scope PASS: four restricted defs; combat, costs, missions and shield unchanged; isolated manual kinds; one cargo hook; non-destructive stock gate; version routing and IDs preserved.')
