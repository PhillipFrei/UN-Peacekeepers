"""Static compatibility and regression checks against the previously installed v0.3.5.
Not an engine test or a claim that RimWorld saves have been loaded."""
from pathlib import Path
import subprocess, re, xml.etree.ElementTree as ET
root=Path(__file__).resolve().parents[1]
baseline='df57b3d248ec562c8f620181b77b6c44684bcf35'
def old(path):return subprocess.check_output(['git','show',baseline+':'+path],cwd=root)
def current(path):return (root/path).read_bytes()
def segment(data,start,end):
    return data[data.index(start):data.index(end,data.index(start))]
site='UNPeacekeepers/Source/UNMissionSites.cs'
assert segment(old(site),b'        bool Reserved\n',b'        public override string GetInspectString()')==segment(current(site),b'        bool Reserved\n',b'        public override string GetInspectString()'), 'Map cleanup changed'
# Original definitions and dependency identity remain unchanged except for approved crafting costs.
defs=subprocess.check_output(['git','ls-tree','-r','--name-only',baseline,'UNPeacekeepers/Defs'],cwd=root,text=True).splitlines()
# Explicitly approved crafting rebalance; preserve every other XML property.
equipment='UNPeacekeepers/Defs/ThingDefs/UN_Equipment.xml'
launcher='UNPeacekeepers/Defs/ThingDefs/UN_AbsoluteLiberation.xml'
def check_recipe_rebalance(name, prior, expected):
    original=ET.fromstring(prior)
    updated=ET.fromstring(current(name))
    for defname, (cost, skill, work, value) in expected.items():
        before=next(x for x in original if x.findtext('defName')==defname)
        after=next(x for x in updated if x.findtext('defName')==defname)
        assert {x.tag:int(x.text) for x in after.find('costList')}==cost,defname
        for field, target in [('recipeMaker/skillRequirements/Crafting',skill),
                              ('statBases/WorkToMake',work),('statBases/MarketValue',value)]:
            assert int(after.findtext(field))==target,(defname,field)
            after.find(field).text=before.findtext(field)
        index=list(after).index(after.find('costList'))
        after.remove(after.find('costList'))
        after.insert(index,before.find('costList'))
    if name==launcher:
        # Approved NPC launcher use: retain manual casting for player-controlled pawns.
        verb=next(x for x in updated if x.findtext('defName')=='UN_AbsoluteLiberation').find('verbs/li')
        ai=verb.find('ai_RangedAlawaysShootGroundBelowTarget')
        assert ai is not None and ai.text=='true'
        verb.remove(ai)
        before=next(x for x in original if x.findtext('defName')=='UN_AbsoluteLiberation')
        after=next(x for x in updated if x.findtext('defName')=='UN_AbsoluteLiberation')
        for path,value in [('statBases/RangedWeapon_Cooldown','4.5'),('verbs/li/warmupTime','4.5'),('verbs/li/range','120'),('verbs/li/minRange','30')]:
            assert after.findtext(path)==value,path
            if before.find(path) is None: verb.remove(after.find(path))
            else: after.find(path).text=before.findtext(path)
        assert 'five cells' in after.findtext('description')
        after.find('description').text=before.findtext('description')
    for tree in (updated,original):
        for node in tree.iter():
            if node.text is not None and not node.text.strip(): node.text=None
            if node.tail is not None and not node.tail.strip(): node.tail=None
    assert ET.tostring(updated)==ET.tostring(original),name+' unexpected non-recipe change'
for name in defs:
    if name==equipment:
        check_recipe_rebalance(name,old(name),{
            'UN_PeacekeeperArmor':({'Plasteel':450,'Uranium':150,'ComponentSpacer':18,'TechprofSubpersonaCore':1},15,150000,13000),
            'UN_PeacekeeperHelmet':({'Plasteel':150,'Uranium':150,'ComponentSpacer':3,'AIPersonaCore':1},15,52500,3000),
            'UN_ChargeRifle':({'Plasteel':160,'ComponentSpacer':8,'ComponentIndustrial':24},16,90000,6000),
        })
    else:assert current(name)==old(name),name
launcher_prior=subprocess.check_output(['git','show','152bddd7223edd12c853de253f3831a523c67f58:'+launcher],cwd=root)
check_recipe_rebalance(launcher,launcher_prior,{
    'UN_AbsoluteLiberation':({'Plasteel':320,'Uranium':120,'ComponentSpacer':16,'ComponentIndustrial':48},20,150000,13000),
})
for tag in ['packageId','supportedVersions','modDependencies','loadAfter']:
    p='UNPeacekeepers/About/About.xml'
    assert ET.tostring(ET.fromstring(current(p)).find(tag))==ET.tostring(ET.fromstring(old(p)).find(tag)),tag
# All saved fields used in the old sources still exist in each corresponding source file.
source=subprocess.check_output(['git','ls-tree','-r','--name-only',baseline,'UNPeacekeepers/Source'],cwd=root,text=True).splitlines()
def keys(data):
    return set(re.findall(rb'Scribe_\w+\.Look\(ref\s+[^,]+,\s*"([^"]+)"',data))
count=0
for name in source:
    if name.endswith('.cs'):
        prior=keys(old(name));assert prior<=keys(current(name)),(name,prior-keys(current(name)))
        count+=len(prior)
# Original timing formula and core reward/cleanup constants are retained.
for marker in [b'o.durationTicks=(kind==0?',b'o.defenceTicks=Rand.RangeInclusive(1,3)*60000;']:
    line=next(l for l in old(site).splitlines() if marker in l)
    assert line in current(site).splitlines(),line
policy='UNPeacekeepers/Source/UNMissionPolicy.cs'
for marker in [b'const int RefillTicks=',b'int Goodwill(int tier)',b'int BaseSilver(int tier)',b'int ExcessSilver(',b'int ScaledSilver(',b'bool CanCloseSite(']:
    line=next(l for l in old(policy).splitlines() if marker in l)
    assert line in current(policy).splitlines(),line
print(f'Regression verified: unchanged cleanup, {len(defs)} original definition files (approved crafting rebalance checked separately), {count} saved field keys, timing/reward formulas and package identity.')

# The existing military enemy generation stays byte-for-byte unchanged.
start=b'                    float existing=enemies.Where'
end=b'                    UpdateEnemyRoster();'
requested_head=subprocess.check_output(['git','show','12599e4a59b47352fc34f9678b04c3615c4c5907:'+site],cwd=root)
assert segment(requested_head,start,end)==segment(current(site),start,end), 'Existing military groups changed'
print('Existing prisoner rescue, protection, intervention and arrest enemy groups retained.')
