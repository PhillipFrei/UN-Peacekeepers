from pathlib import Path
import hashlib,json,subprocess
from PIL import Image,ImageChops,ImageDraw
folder=Path(__file__).resolve().parent
base='c3bdbfcf8abbcab0764f243e2d9ceae62b3ed646'
paths=subprocess.check_output(['git','diff','--name-only',base],cwd=folder.parents[1],text=True).splitlines()
assert all(p.startswith('tools/sidefit/') or p in ['tools/verify_ap25.py','.github/workflows/sidefit.yml'] for p in paths)
refs=json.loads((folder/'envelopes.json').read_text())
hashes=json.loads((folder/'hashes.json').read_text())
assert len(hashes)==3 and len(refs)==9
for b in ['Fat','Thin','Female']:
 p=folder/f'UNArmor_{b}_east.png'
 assert hashlib.sha256(p.read_bytes()).hexdigest()==hashes['Textures/Things/Pawn/Humanlike/Apparel/UNArmor/'+p.name]
 im=Image.open(p)
 assert im.size==(256,256) and im.mode=='RGBA'
 a=im.getchannel('A')
 assert a.getextrema()==(0,255) and all(0<x<256 for x in a.getbbox())
 for t in ['Naked','ShirtBasic','ShirtButton']:
  mask=Image.new('L',a.size)
  for y,x1,x2 in refs[f'{t}_{b}_east']:ImageDraw.Draw(mask).line((x1,y,x2,y),fill=255)
  for size in [(256,256),(308,308),(356,356),(205,346)]:
   def binary(img):return img.resize(size,Image.Resampling.BILINEAR).point(lambda x:255 if x>=128 else 0)
   assert ImageChops.subtract(binary(mask),binary(a)).getbbox() is None,(b,t,size)
print('3 transparent side views, 9 reference masks, 36 shared scale checks passed')
