from pathlib import Path
src=Path('UNPeacekeepers/Source')
def code(n):return (src/(n+'.cs')).read_text()
assert 'DirectUNAttack(' not in code('UNCrimeMonitor')
assert 'attacker?.Faction?.IsPlayer==true||!Threat' in code('UNDefense')
for key in ['AttackedMember','AttackedBuilding','AttackedSettlement','UsedHarmfulAbility','!__1.Def.isExplosive','MilitaryKind','__1*1.25','AwayFromZero','SyncInterventionRelation']:
 assert key in code('UNIsolation'),key
assert 'JobGiver_AIFightEnemies' in Path('UNPeacekeepers/Defs/ThinkTreeDefs/UN_LocalDefense.xml').read_text()
print('AP34 static contracts OK; runtime tests separate')

# AP36: recruitment is permitted; enslavement and the mission-guest guard remain.
assert 'PrisonerRecruitment' not in code('UNCrimeMonitor')
assert 'RecruitUtility.Recruit' not in code('UNCrimeMonitor')
assert 'UNCrime_Recruit' not in code('UNCrimeMonitor')
assert 'RecordCrime(15,"UNCrime_Slavery"' in code('UNCrimeMonitor')
assert 'class UNGuestRecruitment' in code('UNMissionSites')
print('AP36 prisoner recruitment static contracts OK')

# AP37: debug entry points only; shared normal-game paths and saved debug slot.
import re
import xml.etree.ElementTree as ET
debug=code('UNDebugActions')
manual=code('UNManualSoldiers')
assert debug.count('[DebugAction(')==6
assert manual.count('[DebugAction(')==3
assert 'Prefs.DevMode' in debug and 'UNContact.ApplyPrisonGoodwill' in debug
assert 'RecordCrime(' not in debug and 'ObserveExistingPenalty(' not in debug
assert 'for(int i=0;i<7;i++)' in debug
assert 'RegisterOffer(DebugSlot,tier,home,supported,objective)' in code('UNMissionManager')
assert 'const int DebugSlot=-2' in code('UNMissionManager')
assert '.Concat(DebugOffers)' in code('UNMissionManager')
assert 'TryIntervention(un,map,g,now)' in code('UNContact')
assert 'UNRules.InterventionActive(g)' in code('UNContact')
assert 'TryIssueUltimatum(un,Find.TickManager.TicksGame)' in code('UNUltimatum')
assert 'GrantManufacturing(true)' in code('Authorization')
used=set(re.findall(r'"(UNDBG_[A-Za-z]+)"', '\n'.join(p.read_text() for p in src.glob('*.cs'))))
for lang in ['English','German']:
 keys={e.tag for e in ET.parse(Path('UNPeacekeepers/Languages')/lang/'Keyed/UN_Debug.xml').getroot()}
 assert keys==used,(lang,keys-used,used-keys)
print('AP37 debug action count, shared execution paths and translations OK')


# AP39e: preserve save keys, directed hostility and diplomacy boundaries.
defense=code('UNDefense')
for token in ['"unLocalDefenseOrders"', '"unBaseAlarm",false', 'o.attacker==null',
              'orders.Where(o=>Active(o,tick))','.GroupBy(o=>o.defender)',
              'home.Faction==order.defender.Faction','order.baseAlarm && p.RaceProps.IsMechanoid']:
    assert token in defense, token
for token in ['TryAffectGoodwillWith','RecordCrime(','ObserveExistingPenalty(','SetRelationDirect(']:
    assert token not in defense+code('UNBaseAttack'),token
print('AP39e save and diplomacy static checks OK')
