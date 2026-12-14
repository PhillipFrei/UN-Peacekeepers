"""Validate the complete distributable; fail rather than ship an asset-less mod."""
from pathlib import Path
import hashlib,json,zipfile,xml.etree.ElementTree as ET
root=Path(__file__).resolve().parents[1]
mod=root/'UNPeacekeepers'
required_design_docs = (
    'DESIGN_MASTER.md', 'DESIGN_GUIDELINES.md', 'UI_DESIGN.md', 'UI_THEME.json',
    'NOTIFICATION_DESIGN.md', 'EQUIPMENT_DESIGN.md',
    'DESIGN_DECISIONS.md', 'DEVELOPMENT_RULES.md',
    'APPROVED_ASSETS_SHA256.json', 'RELEASE_ACCEPTANCE.md', 'EMBLEM_AP9.md', 'AP14_ACCEPTANCE.md', 'MISSION_MARKER_AP15.md', 'MOD_ICON_AP16.md', 'URBAN_HANDOVER_AP18.md', 'AP19_ACCEPTANCE.md', 'AP20_ACCEPTANCE.md', 'AP21_ACCEPTANCE.md', 'AP22_ACCEPTANCE.md', 'AP23_ACCEPTANCE.md', 'AP25_ACCEPTANCE.md', 'AP26_ACCEPTANCE.md', 'AP27_ACCEPTANCE.md', 'AP28_ACCEPTANCE.md', 'AP29_ACCEPTANCE.md', 'AP30_ACCEPTANCE.md', 'AP31_ACCEPTANCE.md',
)
for name in required_design_docs:
    path = mod/'Documentation'/name
    assert path.is_file() and path.stat().st_size > 0, str(path)
    if path.suffix == '.json':
        json.loads(path.read_text(encoding='utf-8'))
# Once Steam assigns a real Workshop ID, keep it under About/ in every release.
workshop_id = mod/'About/PublishedFileId.txt'
if workshop_id.exists():
    value = workshop_id.read_text(encoding='utf-8-sig').strip()
    assert value.isascii() and value.isdecimal() and 0 < int(value) < 2**64, 'Invalid Workshop ID'
preview='About/Preview.png'
preview_sha='3368a08c1b0f6b3eabbaaadb0ce256f873cab5a8820c19a723a741dee945724e'
assert hashlib.sha256((mod/preview).read_bytes()).hexdigest()==preview_sha, preview
manifest=json.loads((root/'tools/assets-sha256.json').read_text())
for name,sha in manifest.items():
    assert hashlib.sha256((mod/name).read_bytes()).hexdigest()==sha, name
for file in mod.rglob('*.xml'):ET.parse(file)
assert ET.parse(mod/'About/About.xml').findtext('packageId')=='local.geneva.unpeacekeepers'
assert len(ET.parse(mod/'Defs/MainButtonDefs/UN_Tab.xml').getroot())==0
for lang in ['German','English']:
    keys=[e.tag for p in (mod/f'Languages/{lang}/Keyed').glob('*.xml') for e in ET.parse(p).getroot()]
    assert len(keys)==len(set(keys)), 'duplicate translation keys'
assert not (mod/'Assemblies/UNPeacekeepers.dll').exists(), 'Do not load a duplicate root DLL'
for version in ['1.6','1.7']:
    dll=mod/version/'Assemblies/UNPeacekeepers.dll'
    assert dll.read_bytes()[:2]==b'MZ' and dll.stat().st_size>10000
assert ET.parse(mod/'LoadFolders.xml').getroot().find('v1.7') is not None
out=root/'UN_Peacekeepers_v0.3.6-alpha_AP31-CI-base.zip'
with zipfile.ZipFile(out,'w',zipfile.ZIP_DEFLATED) as z:
    for p in sorted(mod.rglob('*')):
        if p.is_file() and not {'Source','bin','obj'}.intersection(p.relative_to(mod).parts) and p.suffix != '.pdb':
            z.write(p,'UNPeacekeepers/'+p.relative_to(mod).as_posix())
with zipfile.ZipFile(out) as z:
    assert z.testzip() is None
    assert all(n.startswith('UNPeacekeepers/') for n in z.namelist())
    assert ET.fromstring(z.read('UNPeacekeepers/About/About.xml')).findtext('packageId') == 'local.geneva.unpeacekeepers'
    for name in required_design_docs:
        rel = 'Documentation/'+name
        assert z.read('UNPeacekeepers/'+rel) == (mod/rel).read_bytes(), rel
    if workshop_id.exists():
        assert z.read('UNPeacekeepers/About/PublishedFileId.txt') == workshop_id.read_bytes()
    for version in ['1.6','1.7']: assert f'UNPeacekeepers/{version}/Assemblies/UNPeacekeepers.dll' in z.namelist()
    assert hashlib.sha256(z.read('UNPeacekeepers/'+preview)).hexdigest()==preview_sha
    for name,sha in manifest.items():assert hashlib.sha256(z.read('UNPeacekeepers/'+name)).hexdigest()==sha
sha=hashlib.sha256(out.read_bytes()).hexdigest()
(out.with_suffix('.zip.sha256')).write_text(sha+'  '+out.name+'\n')
print(f'Verified {len(manifest)} unchanged assets, XML, DLL and ZIP: {out.name} ({sha})')
