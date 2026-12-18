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
    # AP20 explicitly restricts the four equipment defs; no other equipment fields change.
    for node in updated:
        if node.findtext('defName') in {'UN_PeacekeeperArmor','UN_PeacekeeperHelmet','UN_ChargeRifle','UN_AbsoluteLiberation'}:
            for field,value in [('tradeability','None'),('generateAllowChance','0')]:
                assert node.findtext(field)==value
                node.remove(node.find(field))
            tags=node.find('thingSetMakerTags')
            assert tags is not None and tags.attrib=={'Inherit':'False'} and len(tags)==0
            node.remove(tags)
    if name==launcher:
        # Approved NPC launcher use: retain manual casting for player-controlled pawns.
        verb=next(x for x in updated if x.findtext('defName')=='UN_AbsoluteLiberation').find('verbs/li')
        ai=verb.find('ai_RangedAlawaysShootGroundBelowTarget')
        assert ai is not None and ai.text=='true'
        verb.remove(ai)
        before=next(x for x in original if x.findtext('defName')=='UN_AbsoluteLiberation')
        after=next(x for x in updated if x.findtext('defName')=='UN_AbsoluteLiberation')
        for path,value in [('statBases/RangedWeapon_Cooldown','5.4'),('verbs/li/warmupTime','5.4'),('verbs/li/range','120'),('verbs/li/minRange','30')]:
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
    elif name=='UNPeacekeepers/Defs/FactionDefs/UN_Faction.xml':
        # AP9 authorizes exactly two graphic path changes, nothing else.
        prior=old(name)
        expected=prior.replace(b'<factionIconPath>UN/Icon</factionIconPath>',b'<factionIconPath>UN/Emblem</factionIconPath>').replace(
            b'<settlementTexturePath>World/WorldObjects/DefaultSettlement</settlementTexturePath>',b'<settlementTexturePath>UN/Emblem</settlementTexturePath>')
        assert expected!=prior and current(name)==expected.replace(b'<fixedLeaderKinds><li>UN_Peacekeeper</li></fixedLeaderKinds>',b'<fixedLeaderKinds><li>UN_Commander</li></fixedLeaderKinds>'),name
    elif name=='UNPeacekeepers/Defs/LetterDefs/UN_Supplement.xml':
        prior=old(name)
        expected=prior.replace(b'    <arriveSound>LetterArrive</arriveSound>',b'    <arriveSound>LetterArrive</arriveSound>\n    <icon>UN/Emblem</icon>')
        assert expected!=prior and current(name)==expected,name
    elif name=='UNPeacekeepers/Defs/WorldObjectDefs/UN_MissionSites.xml':
        prior=old(name)
        expected=prior.replace(b'    <worldObjectClass>UNPeacekeepers.UNMissionSite</worldObjectClass>',b'    <worldObjectClass>UNPeacekeepers.UNMissionSite</worldObjectClass>\n    <texture>UN/MissionMarker</texture>\n    <expandingIcon>true</expandingIcon>\n    <expandingIconTexture>UN/MissionMarker</expandingIconTexture>\n    <mapGenerator MayRequire="EvilEyeGuy.CustomBaseFramework">CBF_Base_Faction</mapGenerator>')
        assert expected!=prior and current(name)==expected,name
    elif name=='UNPeacekeepers/Defs/SitePartDefs/UN_MissionCamp.xml':
        prior=old(name)
        expected=prior.replace(b'World/WorldObjects/Sites/ItemStash',b'UN/MissionMarker').replace(b'World/WorldObjects/Expanding/Sites/ItemStash',b'UN/MissionMarker').replace(b'    <gravShipsCanLandOn>true</gravShipsCanLandOn>',b'    <gravShipsCanLandOn>true</gravShipsCanLandOn>\n    <modExtensions MayRequire="EvilEyeGuy.CustomBaseFramework">\n      <li Class="CustomBaseFramework.CBFSiteExtension">\n        <plan>CBF_Plan_City</plan>\n        <ruin>UN_CBF_UrbanRuin</ruin>\n      </li>\n    </modExtensions>')
        assert expected!=prior and current(name)==expected,name
    else:assert current(name)==old(name),name
launcher_prior=subprocess.check_output(['git','show','152bddd7223edd12c853de253f3831a523c67f58:'+launcher],cwd=root)
check_recipe_rebalance(launcher,launcher_prior,{
    'UN_AbsoluteLiberation':({'Plasteel':320,'Uranium':120,'ComponentSpacer':16,'ComponentIndustrial':48},20,150000,13000),
})
# AP19 1.7 test branch explicitly adds supportedVersions; preserve that approved metadata.
assert [x.text for x in ET.fromstring(current('UNPeacekeepers/About/About.xml')).find('supportedVersions')]==['1.6','1.7']
for tag in ['packageId','modDependencies','loadAfter']:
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

# Native military generation/scaling remains; the new floor supplements actual pawns.
s=current(site).decode()
for line in [
    'var attackers=Group(map,enemyFaction,Math.Max(0,enemyBudget-existing),center+new IntVec3(30,0,0),RemainingEnemySlots(map));enemies.AddRange(attackers);',
    'if(generated||finished||quest.State!=QuestState.Ongoing)return;generated=true;',
    'UNMissionPolicy.MilitaryDeficit(kind,enemies.Count(p=>p!=null&&!p.Dead&&p.Spawned&&p.Map==map))',
    'public override bool QuestPartReserves(Faction faction)=>faction!=null&&faction==enemyFaction;',
    'Scribe_References.Look(ref enemyFaction,"unEnemy")',
    'Scribe_Values.Look(ref generated,"unGenerated")',
    'new FactionGeneratorParms(def,hidden:true)',
    'isolated.temporary=true;',
    'Find.FactionManager.Add(isolated);',
    'if(existing!=null||requireLeader)return existing;',
]: assert line in s,line
# Preserve the native budget and support lines exactly against the inspected live base.
live=subprocess.check_output(['git','show','85412a0be826324e5edd951995ef27d721b0c878:'+site],cwd=root).decode()
for line in live.splitlines():
    if 'o.enemyBudget=StorytellerUtility' in line:
        assert line in s,line
# AP19: only hostility-dependent caps and empty-group guards were added to support.
assert 'Group(map,un,enemyBudget*0.1f,center+new IntVec3(-12,0,0),SupportSlots(map,un))' in s
assert 'Group(map,supportedFaction,enemyBudget*0.25f,center,SupportSlots(map,supportedFaction))' in s
assert 'allies.AddRange(force)' in s and 'allies.AddRange(defenders)' in s
assert 'if(force.Count>0)LordMaker.MakeNewLord(un,new LordJob_DefendPoint(center,12f,45f),map,force)' in s
assert 'if(defenders.Count>0)LordMaker.MakeNewLord(supportedFaction,new LordJob_DefendPoint(center,15f,45f),map,defenders)' in s
assert 'TryAffectGoodwillWith' not in s
selection=s[s.index('internal static Faction RescueEnemy'):s.index('public static bool Supports')]
assert selection.count('.SetRelation(')==2 and selection.count('isolated.SetRelation(')==2
assert 'f!=supported' in s and 'def.defName!="UN_Peacekeepers"' in s
assert s.index('enemies.Add(leader)')<s.index('UNMissionPolicy.MilitaryDeficit')<s.index('var assaultTargets=')
print('Mission regression verified: native budgets/support retained, actual-count floor, leader accounting, initial-generation guard, faction reservation and serialized references.')
