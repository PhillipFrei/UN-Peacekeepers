"""AP31 scope and native AI routing. The native AI itself requires an in-game test."""
from pathlib import Path
import subprocess,xml.etree.ElementTree as ET
root=Path(__file__).resolve().parents[1]
mod=root/'UNPeacekeepers'
base='ca274c5f4cb40376b225a27166bbf1ff6f5eeaa4'
def old(p):return subprocess.check_output(['git','show',base+':'+p],cwd=root)
def new(p):return (root/p).read_bytes()
allowed={'UNPeacekeepers/Source/UNDefense.cs','UNPeacekeepers/Defs/ThinkTreeDefs/UN_LocalDefense.xml','UNPeacekeepers/About/About.xml','UNPeacekeepers/Documentation/AP31_ACCEPTANCE.md','UNPeacekeepers/Documentation/DESIGN_DECISIONS.md','UNPeacekeepers/Documentation/DEVELOPMENT_RULES.md','tests/ApiContracts/Program.cs','tools/package.py','tools/verify_content.py','tools/verify_ap31.py','.github/workflows/ap31.yml'}
changed=set(subprocess.check_output(['git','diff','--name-only',base,'HEAD'],cwd=root,text=True).splitlines())
assert changed<=allowed,changed-allowed
p='UNPeacekeepers/Source/UNDefense.cs'
a,b=old(p).decode(),new(p).decode()
for token in ('Scribe_References.Look(ref defender,"defender")','Scribe_References.Look(ref attacker,"attacker")','Scribe_Values.Look(ref expires,"expires")','Scribe_Values.Look(ref jobId,"jobId",-1)','Scribe_Collections.Look(ref orders,"unLocalDefenseOrders",LookMode.Deep)','order.expires=now+UNRules.DefenseEngagementTicks','if(order.attacker!=attacker&&Active(order,now)&&p!=victim)continue;','internal bool LocalHostility(Pawn defender,Thing attacker)','order.attacker==attacker&&','static bool Active(UNDefenseOrder order,int now)'):
    assert token in a and token in b,token
for token in ('void Respond(','JobMaker.MakeJob','p.jobs.StartJob(','EndCurrentJob(','CastPositionFinder','new CastPositionRequest','enemyTarget=','maxNumStaticAttacks','maxNumMeleeAttacks'):
    assert token not in b,token
for token in ('MilitaryOperation(p)','LordJob_UNCapture','LordJob_AssaultColony','LordJob_AssistColony','LordJob_Siege','LordJob_StageThenAttack','LordJob_AssaultThings','p.Faction.HostileTo(target.Faction)?null:target','Instance?.NativeDefenseTarget(p)==b','new List<IAttackTarget>(__result)','__result.Add(target)','__instance.meleeVerbs?.TryGetMeleeVerb(target)','pendingNativeChecks.Clear()','p.jobs.CheckForJobOverride(0f,false)','ThinkNode_ConditionalUNLocalDefense : ThinkNode_Conditional','o.jobId=-1'):
    assert token in b,token
assert b.count('CheckForJobOverride(')==1
for path in ('UNPeacekeepers/Source/UNRules.cs','UNPeacekeepers/Source/UNCrimeMonitor.cs','UNPeacekeepers/Source/UNContact.cs','UNPeacekeepers/Source/UNIsolation.cs','UNPeacekeepers/Source/UNCommanderShield.cs','UNPeacekeepers/Source/UNUltimatum.cs','UNPeacekeepers/Source/UNLiberation.cs','UNPeacekeepers/Source/UNCommanders.cs','UNPeacekeepers/Source/UNMilitaryNotice.cs','UNPeacekeepers/Source/UNPeacefulArrest.cs','UNPeacekeepers/Defs/FactionDefs/UN_Faction.xml','UNPeacekeepers/LoadFolders.xml'):
    assert old(path)==new(path),path
tree=ET.parse(mod/'Defs/ThinkTreeDefs/UN_LocalDefense.xml').find('ThinkTreeDef')
assert tree.findtext('insertTag')=='Humanlike_PostMentalState'
r=tree.find('thinkRoot')
assert r.attrib['Class']=='UNPeacekeepers.ThinkNode_ConditionalUNLocalDefense'
children=r.findall('subNodes/li')
assert len(children)==1 and children[0].attrib['Class']=='JobGiver_AIFightEnemies'
assert children[0].findtext('targetAcquireRadius')=='65' and children[0].findtext('targetKeepRadius')=='72'
print('AP31 native defense routing PASS: no custom combat jobs, AP12-14 accounting/save fields, AP28 shield, special capture, AP29 arrest, AP30 group rules and all unrelated assets unchanged.')
