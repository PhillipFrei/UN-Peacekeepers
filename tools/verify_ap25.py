"""Scope and code wiring; this does not execute RimWorld."""
from pathlib import Path
import subprocess,xml.etree.ElementTree as ET
root=Path(__file__).resolve().parents[1]
base='e1bf55ce19ce506e62d037b30747c5f6b9aa3eb8'
def old(p):return subprocess.check_output(['git','show',base+':'+p],cwd=root)
def now(p):
    # AP27 explicitly changes these paths; check the historical AP26 snapshot here.
    if p in ["UNPeacekeepers/Defs/FactionDefs/UN_Faction.xml","UNPeacekeepers/Source/UNPawnEquipment.cs","UNPeacekeepers/Source/UNMissionSites.cs","UNPeacekeepers/Source/UNCrimeMonitor.cs"]:
        return subprocess.check_output(['git','show','866d4b3ee113dc783cdfb838b6ce33fdaba6981d:'+p],cwd=root)
    return (root/p).read_bytes()
allowed={'UNPeacekeepers/Source/UNPeacefulArrestPolicy.cs','UNPeacekeepers/Source/UNPeacefulArrest.cs','UNPeacekeepers/Defs/JobDefs/UN_PeacefulArrest.xml','UNPeacekeepers/Languages/German/DefInjected/JobDef/UN_PeacefulArrest.xml','UNPeacekeepers/Languages/German/Keyed/UN_PeacefulArrest.xml','UNPeacekeepers/Languages/English/Keyed/UN_PeacefulArrest.xml','UNPeacekeepers/About/About.xml','UNPeacekeepers/Documentation/DESIGN_DECISIONS.md','UNPeacekeepers/Documentation/DEVELOPMENT_RULES.md','README.md','UNPeacekeepers/Documentation/AP25_ACCEPTANCE.md','tools/verify_ap21.py','tools/verify_ap22.py','tools/verify_ap23.py','tests/RulesTests.csproj','tests/Program.cs','tools/package.py','.github/workflows/ap25.yml','tools/verify_ap25.py','tools/finalize_ap25.py'}
changed=set(subprocess.check_output(['git','diff','--name-only',base,'c3bdbfcf8abbcab0764f243e2d9ceae62b3ed646'],cwd=root,text=True).splitlines())
assert changed<=allowed,changed-allowed
for path in ['UNPeacekeepers/Source/UNMissionSites.cs','UNPeacekeepers/Source/UNMissionPolicy.cs','UNPeacekeepers/Source/UNCrimeMonitor.cs','UNPeacekeepers/Source/PrisonMonitor.cs','UNPeacekeepers/Source/UNPrisonCrimeRules.cs','UNPeacekeepers/Source/UNLiberation.cs','UNPeacekeepers/Source/UNWorldPresence.cs']:
    assert old(path)==now(path),path
s=now('UNPeacekeepers/Source/UNPeacefulArrest.cs').decode()
for token in ['PrisonBreakUtility.IsPrisonBreaking(p)','p.GetLord()?.LordJob is LordJob_PrisonBreak','RestUtility.FindBedFor(target,actor,true,false,GuestStatus.Prisoner)','pawn.Reserve(TargetA,job,1,-1,null,errorOnFailed)','pawn.Reserve(TargetB,job,Bed.SleepingSlotsCount,-1,null,errorOnFailed)','Toils_General.Wait(UNPeacefulArrestPolicy.HoldTicks,TargetIndex.A)','hold.AddFailCondition(()=>!HoldValid())','hold.AddFinishAction(()=>holding=false)','Prisoner.jobs.StartJob(resist,JobCondition.InterruptForced,cancelBusyStances:false)','lord.Notify_PawnLost(target,PawnLostCondition.LeftVoluntarily)','JobMaker.MakeJob(JobDefOf.EscortPrisonerToBed,Prisoner,Bed)','SetFinalizerJob','TryEnterNextPathCell','driver.Holds(___pawn)','Scribe_Values.Look(ref holding,"unPeacefulArrestHolding",false)']:
    assert token in s,token
for banned in ['TakeDamage(','DamageInfo(','SetGuestStatus(','CapturedBy(','TryAffectGoodwillWith(','RecoverFromState(','AddHediff(','SetFaction(','Teleport','PrisonMonitor.Instance','UNCrimeMonitor.']:
    assert banned not in s,banned
assert 'HoldTicks=300' in now('UNPeacekeepers/Source/UNPeacefulArrestPolicy.cs').decode()
d=ET.fromstring(now('UNPeacekeepers/Defs/JobDefs/UN_PeacefulArrest.xml'))[0]
assert d.findtext('defName')=='UN_PeacefulArrest' and d.findtext('checkOverrideOnDamage')=='Never'
assert d.findtext('driverClass')=='UNPeacekeepers.JobDriver_UNPeacefulArrest'
print('AP25 scope PASS: physical job, no damage/crime bypass, native prison-break/escort, historical gameplay preserved.')
