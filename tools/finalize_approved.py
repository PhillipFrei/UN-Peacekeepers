"""Finalize the CI build with exact approved assets from the original user ZIP.
Usage: python tools/finalize_approved.py CI-base.zip approved-assets.zip output.zip
The approved source is supplied by the user; no graphics are regenerated.
"""
from pathlib import Path
import hashlib, json, zipfile, sys, xml.etree.ElementTree as ET
root=Path(__file__).resolve().parents[1]
manifest=json.loads((root/'UNPeacekeepers/Documentation/APPROVED_ASSETS_SHA256.json').read_text())
base_manifest=json.loads((root/'tools/assets-sha256.json').read_text())
assert len(manifest)==29 and set(manifest)==set(base_manifest)
changed={name for name in manifest if manifest[name]!=base_manifest[name]}
assert len(changed)==20 and all(n.endswith('.png') for n in changed)
base,approved,out=map(Path,sys.argv[1:])
assert out.resolve() not in (base.resolve(),approved.resolve())
def digest(b):return hashlib.sha256(b).hexdigest()
prefix='UNPeacekeepers/'
preview=prefix+'About/Preview.png'
preview_hash='3368a08c1b0f6b3eabbaaadb0ce256f873cab5a8820c19a723a741dee945724e'
with zipfile.ZipFile(base) as b,zipfile.ZipFile(approved) as a:
    assert b.testzip() is None and a.testzip() is None
    names=b.namelist()
    assert digest(a.read(preview))==preview_hash
    if preview in names:assert digest(b.read(preview))==preview_hash
    workshop_id=prefix+'About/PublishedFileId.txt'
    preserve_workshop_id=workshop_id not in names and workshop_id in a.namelist()
    if preserve_workshop_id:
        installed_id=a.read(workshop_id).decode('utf-8-sig').strip()
        assert installed_id.isascii() and installed_id.isdecimal() and 0<int(installed_id)<2**64
    assert len(names)==len(set(names))
    for n,h in base_manifest.items():assert digest(b.read(prefix+n))==h,n
    for n,h in manifest.items():
        # An earlier approved package may lack a newly added asset identical in CI and approved manifests.
        if n in changed or prefix+n in a.namelist():assert digest(a.read(prefix+n))==h,n
        else:assert base_manifest[n]==h and digest(b.read(prefix+n))==h,n
    with zipfile.ZipFile(out,'w',zipfile.ZIP_DEFLATED) as z:
        for name in names:
            assert name.startswith(prefix) and '..' not in Path(name).parts
            if name.endswith('/'):continue
            data=a.read(name) if name[len(prefix):] in changed else b.read(name)
            z.writestr(name,data)
        if preview not in names:z.writestr(preview,a.read(preview))
        if preserve_workshop_id:z.writestr(workshop_id,a.read(workshop_id))
with zipfile.ZipFile(out) as z,zipfile.ZipFile(base) as b:
    assert z.testzip() is None
    for n,h in manifest.items():assert digest(z.read(prefix+n))==h,n
    for version in ['1.6','1.7']:
        dll=prefix+version+'/Assemblies/UNPeacekeepers.dll'
        assert z.read(dll)==b.read(dll) and z.read(dll)[:2]==b'MZ'
    assert digest(z.read(preview))==preview_hash
    assert not any({'Source','bin','obj','__MACOSX'}.intersection(Path(n).parts) or n.endswith('/Assembly-CSharp.dll') for n in z.namelist())
    for name in z.namelist():
        if name.endswith('.xml'):ET.fromstring(z.read(name))
    meta=ET.fromstring(z.read(prefix+'About/About.xml'))
    assert meta.findtext('packageId')=='local.geneva.unpeacekeepers'
    assert '0.3.6' in meta.findtext('description')
    for n in z.namelist():
        if n in b.namelist() and n[len(prefix):] not in changed:assert z.read(n)==b.read(n),n
sha=digest(out.read_bytes())
out.with_suffix('.zip.sha256').write_text(sha+'  '+out.name+'\n')
print(f'Final verified: {len(changed)} exact approved PNGs, {len(manifest)} assets, compiled DLL retained, {out.name} ({sha})')
