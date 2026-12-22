"""Static AP38 checks: event definitions, replacement, scope and exact asset hashes."""
import hashlib
import json
from pathlib import Path
import xml.etree.ElementTree as ET

root=Path(__file__).resolve().parents[1]
mod=root/"UNPeacekeepers"
version=mod/"1.7"
names={
    "WeaponShot": "UNP_Sound_WeaponShot",
    "ArrivalFriendly": "UNP_Sound_ArrivalFriendly",
    "RadioOpen": "UNP_Sound_RadioOpen",
    "Attack": "UNP_Sound_Attack",
    "MissionSuccess": "UNP_Sound_MissionSuccess",
    "MissionAccepted": "UNP_Sound_MissionAccepted",
    "Threat": "UNP_Sound_Threat",
    "RatingLose": "UNP_Sound_RatingLose",
}
defs=ET.parse(version/"Defs/SoundDefs/UNPeacekeepers_Sounds.xml").getroot()
actual={d.findtext("defName"):d for d in defs.findall("SoundDef")}
assert set(actual)==set(names.values()) and len(defs.findall("SoundDef"))==8
for clip,name in names.items():
    d=actual[name]
    assert d.findtext(".//clipPath")=="UNPeacekeepers/"+clip
    p=version/"Sounds/UNPeacekeepers"/(clip+".ogg")
    audio=p.read_bytes()
    assert audio[:4]==b"OggS" and b"\x01vorbis" in audio[:512],p
    assert (d.findtext(".//onCamera")=="True") == (clip!="WeaponShot")
    if clip=="WeaponShot":
        assert d.findtext("context")=="MapOnly"
    else:
        assert d.findtext("maxSimultaneous")=="1"
old_defs=ET.parse(mod/"Defs/SoundDefs/UN_Sounds.xml").getroot()
old=old_defs.find("SoundDef")
assert old.findtext("defName")=="UN_Peacekeeper_Fire"
assert old.findtext(".//clipPath")=="UN/Peacekeeper_Crack"
for field in ("volumeRange","pitchRange","distRange"):
    assert old.findtext(".//"+field)==actual[names["WeaponShot"]].findtext(".//"+field)
old_audio=mod/"Sounds/UN/Peacekeeper_Crack.wav"
assert old_audio.is_file()
original=json.loads((root/"tools/assets-ap35.json").read_text())
assert hashlib.sha256(old_audio.read_bytes()).hexdigest()==original["Sounds/UN/Peacekeeper_Crack.wav"]
weapon=ET.parse(mod/"Defs/ThingDefs/UN_Equipment.xml").getroot()
assert len(weapon.findall("./ThingDef[defName='UN_ChargeRifle']/verbs/li[soundCast='UN_Peacekeeper_Fire']/soundCast"))==1
patch=ET.parse(version/"Patches/UN_Peacekeeper_NewSound.xml").getroot()
op=patch.find("Operation")
assert op.attrib["Class"]=="PatchOperationReplace"
assert op.findtext("xpath")=='Defs/ThingDef[defName="UN_ChargeRifle"]/verbs/li[soundCast="UN_Peacekeeper_Fire"]/soundCast'
assert op.findtext("value/soundCast")==names["WeaponShot"]
manifest=json.loads((root/"tools/assets-ap38-sounds.json").read_text())
assert len(manifest)==10
for f,h in manifest.items():
    assert hashlib.sha256((mod/f).read_bytes()).hexdigest()==h,f
# Wiring checks supplement compilation; they do not simulate RimWorld runtime.
checks={
    "UNMilitaryNotice.cs":["BeginArrival(parms,hostile)","sound?.Complete(success)"],
    "UNVisitors.cs":["InstallHospitalitySpawn(harmony,spawn)"],
    "UNConvention.cs":["Play(UNSoundEvents.Arrival)"],
    "UNNativeDialog.cs":["StyleRadio","soundAppear=radio"],
    "UNCentralWindow.cs":["OpenFromRadio","window.soundAppear=alreadyInRadio?null:radio"],
    "UNContact.cs":["!UNRules.InterventionActive(before)&&UNRules.InterventionActive(after)","Play(UNSoundEvents.Threat)","suppressNative:UNSoundEvents.Has(UNSoundEvents.Threat)"],
    "UNNotice.cs":["sound:UNSoundEvents.Get(UNSoundEvents.RatingLose)","quest?.State==QuestState.EndedSuccess","playSound:sound==null&&!suppressNative"],
    "UNMissionManager.cs":["BeginAcceptance()","Play(UNSoundEvents.MissionAccepted)","UNSoundEvents.Has(UNSoundEvents.MissionSuccess))__2=false"],
    "UNSupplyOrders.cs":["BeginAcceptance()","UNSoundEvents.MissionSuccess"],
    "UNUltimatum.cs":["sound:UNSoundEvents.Attack"],
    "UNSoundEvents.cs":["NativeVisitors","NativeArrivalLetter","NativeAcceptSound","Finalizer","PlayOneShotOnCamera(sound,null)"]
}
for file,needles in checks.items():
    text=(mod/"Source"/file).read_text()
    for needle in needles:assert needle in text,(file,needle)
print("AP38 sound checks passed: 8 OGGs, 8 SoundDefs, 1 scoped weapon patch, original WAV retained.")
