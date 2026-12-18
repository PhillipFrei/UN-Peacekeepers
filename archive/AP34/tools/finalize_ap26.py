"""Finalize exact AP25 overlay and AP26 CI base. Usage: python tools/finalize_ap26.py AP25.zip AP26-CI-base.zip AP26.zip"""
import sys,zipfile,hashlib,json,xml.etree.ElementTree as ET
from pathlib import Path
base,ci,out=map(Path,sys.argv[1:])
digest=lambda b:hashlib.sha256(b).hexdigest()
assert digest(base.read_bytes())=='3c020d676ada6fc69fdc2ed201868d7ed36f230d65ab8a6db707b6257d8fe3a9'
prefix='UNPeacekeepers/'
docs='Documentation/'
overlay=['1.6/Assemblies/UNPeacekeepers.dll','1.7/Assemblies/UNPeacekeepers.dll',docs+'AP26_ACCEPTANCE.md']
assert out.resolve() not in (base.resolve(),ci.resolve())
with zipfile.ZipFile(base) as b,zipfile.ZipFile(ci) as c:
    assert b.testzip() is None and c.testzip() is None
    data={n:b.read(n) for n in b.namelist() if not n.endswith('/')}
    manifest=json.loads(data[prefix+docs+'APPROVED_ASSETS_SHA256.json'])
    assert len(manifest)==29
    for n,h in manifest.items():assert digest(data[prefix+n])==h,n
    for n in overlay:
        data[prefix+n]=c.read(prefix+n)
        if n.endswith('.dll'):assert data[prefix+n][:2]==b'MZ' and data[prefix+n]!=b.read(prefix+n)
    for n in ['DESIGN_DECISIONS.md','DEVELOPMENT_RULES.md']:
        name=prefix+docs+n
        marker='## AP26 – optionale Genexperimente'
        ci_doc=c.read(name).decode()
        data[name]=(data[name].decode().rstrip()+'\n\n'+ci_doc[ci_doc.index(marker):]).encode()
    name=prefix+'About/About.xml'
    meta=ET.fromstring(data[name]);old=meta.findtext('description')
    assert 'AP25 Test' in old
    meta.find('description').text=old.replace('Version 0.3.6 Alpha – AP25 Test','Version 0.3.6 Alpha – AP26 Test').replace('AP25 Test: Gewaltfreie Festnahme','AP26 Test: Genexperimente durch vier optionale Modgeräte wie Biotech gewertet.\nAP26 Test: Optional prisoner gene devices use the vanilla Biotech rule.\nAP25 Test: Gewaltfreie Festnahme',1)
    data[name]=ET.tostring(meta,encoding='utf-8',xml_declaration=True)
    for n,h in manifest.items():assert digest(data[prefix+n])==h,n
    assert data[prefix+'About/PublishedFileId.txt'].decode().strip()=='3848015589'
    assert data[prefix+'About/Preview.png']==b.read(prefix+'About/Preview.png')
    for n,v in data.items():
        assert n.startswith(prefix) and '..' not in Path(n).parts
        if n.endswith('.xml'):ET.fromstring(v)
    with zipfile.ZipFile(out,'w',zipfile.ZIP_DEFLATED) as z:
        for n,v in data.items():z.writestr(n,v)
with zipfile.ZipFile(out) as z:
    assert z.testzip() is None
    for n,h in manifest.items():assert digest(z.read(prefix+n))==h,n
    assert len(z.namelist())==len(set(z.namelist()))
    assert not any({'Source','bin','obj','__MACOSX'}.intersection(Path(n).parts) for n in z.namelist())
sha=digest(out.read_bytes());out.with_suffix('.zip.sha256').write_text(sha+'  '+out.name+'\n')
print(f'AP26 package verified, 29 exact AP25 assets retained: {sha}')
