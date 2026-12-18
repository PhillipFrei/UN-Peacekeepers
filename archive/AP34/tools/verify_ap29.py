"""AP29 scope gate: only the user interface changes, not the existing job."""
from pathlib import Path
import subprocess,xml.etree.ElementTree as ET
root=Path(__file__).resolve().parents[1]
base='9d157f75b6d304f17a86394dfc9371bffb48cbd6'
def old(p):return subprocess.check_output(['git','show',base+':'+p],cwd=root).decode()
def new(p):return (root/p).read_text()
path='UNPeacekeepers/Source/UNPeacefulArrest.cs'
a,b=old(path),new(path)
start=a.index('        [HarmonyPatch(typeof(Pawn),nameof(Pawn.GetGizmos))]')
end=a.index('        // Restrict only the active holder',start)
expected=(a[:start]+a[end:]).replace('using UnityEngine;\n','').replace('using System.Linq;\n','').replace('        static void Order(Pawn actor,Pawn target)','        internal static void Order(Pawn actor,Pawn target)')
i=b.index('    // Native RimWorld 1.6/1.7 discovers')
j=b.index('    public sealed class JobDriver_UNPeacefulArrest : JobDriver')
assert b[:i]+b[j:]==expected, 'AP25 job or guard code unexpectedly changed'
provider=b[i:j]
for token in ['UNPeacefulArrestMenuProvider : FloatMenuOptionProvider','Drafted=>true','Undrafted=>true','Multiselect=>false','RequiresManipulation=>true','UNPeacefulArrest.ActorReady(actor)','UNPeacefulArrest.Escaping(clickedPawn)','actor.Map!=clickedPawn.Map)return null','actor.CanReserveAndReach(clickedPawn,PathEndMode.Touch,Danger.Deadly)','UNPeacefulArrest.FindBed(actor,clickedPawn)','UNPeacefulArrest.BedReady(actor,bed)','actor.CanReach(bed,PathEndMode.Touch,Danger.Deadly)','"UNA_NoBed".Translate(),null','"UNA_Unreachable".Translate(),null','()=>UNPeacefulArrest.Order(actor,clickedPawn)']:
    assert token in provider,token
for token in ['GetGizmos','Command_Action','BeginTargeting','TargetingParameters']:
    assert token not in b,token
allowed={path,'UNPeacekeepers/About/About.xml','UNPeacekeepers/Documentation/AP29_ACCEPTANCE.md','UNPeacekeepers/Documentation/DESIGN_DECISIONS.md','UNPeacekeepers/Documentation/DEVELOPMENT_RULES.md','tests/ApiContracts/Program.cs','tools/package.py','tools/verify_ap29.py','.github/workflows/ap29.yml'}
changed=set(subprocess.check_output(['git','diff','--name-only',base,'HEAD'],cwd=root,text=True).splitlines())
assert changed<=allowed,changed-allowed
for lang in ['German','English']:
    keys={e.tag for e in ET.parse(root/f'UNPeacekeepers/Languages/{lang}/Keyed/UN_PeacefulArrest.xml').getroot()}
    assert {'UNA_Label','UNA_Unreachable','UNA_NoBed'}<=keys
print('AP29 scope PASS: native context-only option; AP25 job, holding and escort unchanged; all unrelated paths preserved.')
