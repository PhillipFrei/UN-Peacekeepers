"""Apply the three side-view corrections to an exact final installation ZIP."""
from pathlib import Path
import hashlib, json, zipfile, sys, xml.etree.ElementTree as ET
from PIL import Image
from io import BytesIO
folder=Path(__file__).resolve().parent
def sha(data): return hashlib.sha256(data).hexdigest()
source,output=map(Path,sys.argv[1:])
assert source.resolve()!=output.resolve()
assert sha(source.read_bytes()) in {'3c020d676ada6fc69fdc2ed201868d7ed36f230d65ab8a6db707b6257d8fe3a9','ffb072f9aab18713a5d3485657c8a1b66a49b9d82dc403b797991a37a901e624'}
prefix='UNPeacekeepers/'
manifest=prefix+'Documentation/APPROVED_ASSETS_SHA256.json'
with zipfile.ZipFile(source) as z:
 assert z.testzip() is None
 original={n:z.read(n) for n in z.namelist()}
 assert len(original)==len(z.namelist())
data=original.copy()
assets=json.loads(data[manifest])
assert len(assets)==29
for n,h in assets.items():assert sha(data[prefix+n])==h
changes=json.loads((folder/'hashes.json').read_text())
assert set(changes)=={f'Textures/Things/Pawn/Humanlike/Apparel/UNArmor/UNArmor_{b}_east.png' for b in ('Thin','Fat','Female')}
for n,h in changes.items():
 sprite=(folder/Path(n).name).read_bytes()
 assert sha(sprite)==h
 im=Image.open(BytesIO(sprite))
 assert im.size==Image.open(BytesIO(data[prefix+n])).size==(256,256) and im.mode=='RGBA'
 assert im.getchannel('A').getextrema()==(0,255)
 data[prefix+n]=sprite
 assets[n]=h
data[manifest]=(json.dumps(assets,indent=2)+'\n').encode()
with zipfile.ZipFile(output,'w',zipfile.ZIP_DEFLATED) as z:
 for n,v in data.items():
  info=zipfile.ZipInfo(n,(2026,12,13,0,0,0));info.compress_type=zipfile.ZIP_DEFLATED
  z.writestr(info,v)
with zipfile.ZipFile(output) as z:
 assert z.testzip() is None and set(z.namelist())==set(original)
 assert {n for n in original if z.read(n)!=original[n]}=={manifest}|{prefix+n for n in changes}
 for n,h in assets.items():assert sha(z.read(prefix+n))==h
 for n in original:
  if n.endswith('.xml'):ET.fromstring(z.read(n))
digest=sha(output.read_bytes())
output.with_suffix('.zip.sha256').write_text(digest+'  '+output.name+'\n')
print(output.name,digest)
