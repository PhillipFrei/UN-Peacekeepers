from pathlib import Path
src=Path('UNPeacekeepers/Source')
def code(n):return (src/(n+'.cs')).read_text()
assert 'DirectUNAttack(' not in code('UNCrimeMonitor')
assert 'attacker?.Faction?.IsPlayer==true||!Threat' in code('UNDefense')
for key in ['AttackedMember','AttackedBuilding','AttackedSettlement','UsedHarmfulAbility','!__1.Def.isExplosive','MilitaryKind','__1*1.25','AwayFromZero','SyncInterventionRelation']:
 assert key in code('UNIsolation'),key
assert 'JobGiver_AIFightEnemies' in Path('UNPeacekeepers/Defs/ThinkTreeDefs/UN_LocalDefense.xml').read_text()
print('AP34 static contracts OK; runtime tests separate')
