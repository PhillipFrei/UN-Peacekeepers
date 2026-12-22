"""Build from live sources and the two fresh 1.7 assemblies. Preserve 1.6 unchanged."""
from pathlib import Path
import hashlib,json,zipfile,xml.etree.ElementTree as ET,sys,re
root=Path(__file__).resolve().parents[1]
mod=root/'UNPeacekeepers'
sha=lambda b:hashlib.sha256(b).hexdigest()
label=sys.argv[1] if len(sys.argv)>1 else 'dev'
if not re.fullmatch('[a-zA-Z0-9._-]+',label):raise ValueError(label)
out=root/'artifacts'/('UNPeacekeepers-'+label+'-RW1.7.zip')
out.parent.mkdir(exist_ok=True)
data={}
for folder in ['About','Defs','Languages','Patches','Sounds','Textures','Documentation']:
 for p in (mod/folder).rglob('*'):
  if p.is_file() and not p.name.startswith('.'):data[p.relative_to(mod).as_posix()]=p.read_bytes()
# AP38 adds version-specific defs, patches and OGGs. The shared and historic
# 1.6 sound assets stay in their original paths.
for folder in ['Defs','Patches','Sounds']:
 for p in (mod/'1.7'/folder).rglob('*'):
  if p.is_file() and not p.name.startswith('.'):data[p.relative_to(mod).as_posix()]=p.read_bytes()
for path in ['README.md','LoadFolders.xml']:data[path]=(mod/path).read_bytes()
with zipfile.ZipFile(root/'dist/UNPeacekeepers-AP34-RW1.7.zip') as z:
 for name in ['UNPeacekeepers.dll','SRAICompatibilityFix.dll']:
  k='1.6/Assemblies/'+name
  data[k]=z.read('UNPeacekeepers/'+k)
for name,base in [('UNPeacekeepers',mod),('SRAICompatibilityFix',root/'compat/SRAICompatibilityFix')]:
 k='1.7/Assemblies/'+name+'.dll'
 data[k]=(base/k).read_bytes()
 assert data[k].startswith(b'MZ') and len(data[k])>1024,k
deps='1.7/Assemblies/UNPeacekeepers.deps.json'
data[deps]=(mod/deps).read_bytes()
json.loads(data[deps])
assert b'WeaponContext' in data['1.7/Assemblies/UNPeacekeepers.dll']
assert b'PrisonerRecruitment' not in data['1.7/Assemblies/UNPeacekeepers.dll']
assert b'UNGuestRecruitment' in data['1.7/Assemblies/UNPeacekeepers.dll']
assert b'UNDebugActions' in data['1.7/Assemblies/UNPeacekeepers.dll']
assert b'DebugCreateOffer' in data['1.7/Assemblies/UNPeacekeepers.dll']
assert b'DebugIntervention' in data['1.7/Assemblies/UNPeacekeepers.dll']
assert b'DebugUltimatum' in data['1.7/Assemblies/UNPeacekeepers.dll']
assert b'DebugGrantManufacturing' in data['1.7/Assemblies/UNPeacekeepers.dll']
assert b'UNSoundEvents' in data['1.7/Assemblies/UNPeacekeepers.dll']
assert b'UNSoundEvents' not in data['1.6/Assemblies/UNPeacekeepers.dll']
assert data['About/PublishedFileId.txt'].strip()==b'3848015589'
assert ET.fromstring(data['About/About.xml']).findtext('packageId')=='local.geneva.unpeacekeepers'
for k,v in data.items():
 if k.endswith('.xml'):ET.fromstring(v)
for k,h in json.loads((root/'tools/assets-ap35.json').read_text()).items():assert sha(data[k])==h,k
for k,h in json.loads((root/'tools/assets-ap38-sounds.json').read_text()).items():assert sha(data[k])==h,k
with zipfile.ZipFile(out,'w',8) as z:
 for k in sorted(data):z.writestr('UNPeacekeepers/'+k,data[k])
with zipfile.ZipFile(out) as z:
 assert z.testzip() is None and len(z.namelist())==len(data)
 for k,v in data.items():assert z.read('UNPeacekeepers/'+k)==v
out.with_suffix('.zip.sha256').write_text(sha(out.read_bytes())+'  '+out.name+'\n')
print(out,len(data))

