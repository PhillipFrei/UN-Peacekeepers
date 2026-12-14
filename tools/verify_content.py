"""Static content gate: localization coverage, definitions, stable assets and package identity."""
from pathlib import Path
import re, xml.etree.ElementTree as ET, hashlib, json
root=Path(__file__).resolve().parents[1]; mod=root/'UNPeacekeepers'
for path in mod.rglob('*.xml'):ET.parse(path)
keys=[]
for language in ['German','English']:
    labels=[e.tag for p in (mod/'Languages'/language/'Keyed').glob('*.xml') for e in ET.parse(p).getroot()]
    assert len(labels)==len(set(labels)), f'{language}: duplicate keys'
    keys.append(set(labels))
assert keys[0]==keys[1], keys[0]^keys[1]
source='\n'.join(p.read_text() for p in (mod/'Source').glob('*.cs'))
used=set(re.findall(r'"(UN\w+)"\.Translate\(',source))
assert used<=keys[0], used-keys[0]
defs=[e.findtext('defName') for p in (mod/'Defs').rglob('*.xml') for e in ET.parse(p).getroot() if e.findtext('defName')]
assert len(defs)==len(set(defs)), 'Duplicate defName'
refs=set(re.findall(r'GetNamed(?:SilentFail)?\("(UN_\w+)"',source))
assert refs<=set(defs), refs-set(defs)
for name,digest in json.loads((root/'tools/assets-sha256.json').read_text()).items():
    assert hashlib.sha256((mod/name).read_bytes()).hexdigest()==digest,name
assert ET.parse(mod/'About/About.xml').findtext('packageId')=='local.geneva.unpeacekeepers'
assert len(ET.parse(mod/'Defs/MainButtonDefs/UN_Tab.xml').getroot())==0
assert (mod/'Source/UNConsole.cs').read_text().count('yield return new Command_Action')==1
print(f'Content verified: {len(keys[0])} matched DE/EN keys, {len(defs)} definitions, unchanged original assets.')

# UI entry points and persistence boundary of the December design update.
def src(name):
    return (mod/'Source'/f'{name}.cs').read_text(encoding='utf-8')

radio=src('UNRadio')
manager=src('UNMissionManager')
quest_ui=src('UNQuestDisplay')
convention=src('UNConvention')
assert 'Dialog_UNMissions' not in source and 'OptionalAccepter' not in source
assert 'UNRadio.OfferOption(pawn,f,__result)' in src('UNContact')
assert 'job.commTarget==faction' in radio and 'JobDefOf.UseCommsConsole' in radio
assert all(marker in radio for marker in (
    'pawn.Position==console.InteractionCell', 'console.CanUseCommsNow',
    'pawn.Map==console.Map', 'if(!Connected)', 'acceptingQuest==quest',
    'acceptingContact.pawn==accepter', 'finally{acceptingContact=previousContact;acceptingQuest=previousQuest;}',
))
assert manager.index('UNRadio.Authorizes(__instance,__0)')<manager.index('Instance.AcceptBlock(__instance,__0)')
supplement=manager.split('public sealed class UNSupplementLetter',1)[1]
assert '.Accept(' not in supplement and 'Option_ViewInQuestsTab' in supplement
assert 'UNUI_RadioRequired' in src('UNCentralWindow') and 'UNQuestDisplay.Open(quest)' in src('UNCentralWindow')
assert 'if(!Owns(quest))return true;' in quest_ui and 'Complete(quest.id,false)' in quest_ui
assert 'UNConventionLetter : ChoiceLetter' in convention and 'ResolveConvention(ref state,accept)' in convention
assert 'for(int i=0;i<10;i++)' in convention and 'accept?20:-20' in convention
assert 'CameraJumper.TryJumpAndSelect(target)' in convention
assert 'Dialog_UNConvention' not in convention and 'Find.LetterStack.ReceiveLetter(letter)' in convention
assert 'UNNotice.ArchiveOnce(letter)' in convention
assert 'UNGC_ObservedChange' in convention and 'state==4' in convention
assert ET.parse(mod/'Defs/LetterDefs/UN_Convention.xml').findtext('LetterDef/icon')=='UN/Emblem'
assert 'letter is UNConventionLetter' in src('UNNotice')
assert 'Windows.TryGetValue(__instance' in src('UNNativeDialog')
notice=src('UNNotice'); native=src('UNNativeDialog')
assert all(marker in notice for marker in ('unOwnedLetterIds','unCriticalLetterIds','GetUniqueLoadID()','LegacyHeading','Instance?.Remember(letter,critical)','Find.Archive.Contains(letter)','Find.Archive.Add(letter)','=>body??""'))
assert 'UNQuestDisplay.Owns(letter.quest)' not in notice
assert 'openingLetter=UNNotice.Owns(__instance)?__instance:null' in native and 'LetterWindows.TryGetValue' in native
assert 'nodeRoot.text=body' in native and 'UNWidgets.LayoutBody(body,0,0,scrollWidth,false)' in native
assert 'unSupplementArchivedOutcome' in supplement and 'else ArchiveClosed();' in supplement and 'letter.ArchiveClosed();' in manager
assert 'UNNotice.ArchiveOnce(this)' in supplement
print('UI entry points verified: radio-only contracts, native quest redirects, scoped dialog palette and persistent delegation.')

# AP2 navigation: preserve native types/choices, add only actual event and quest targets.
assert 'unNoticeTargets' in notice and 'LookMode.Deep' in notice and 'pendingTargets.Clear();pending.Clear()' in notice
assert 'Find.Maps.Contains(map)' in notice and 'CameraJumper.CanJump(t)' in notice
assert 'UNNotice.QuestTargets(__instance.quest,__state.Targets)' in native
assert 'UNNotice.People(assessmentTargets)' in src('PrisonMonitor')
assert 'UNNoticeTarget.ForTile(tile)' in src('UNPollutionMonitor')
assert 'UNNoticeTarget.ForThing(s.victim)' in src('UNCrimeMonitor')
assert 'unCaptureQuest' in src('UNUltimatum') and 'QuestLookTargets' in src('UNUltimatum')
assert 'UNNotice.People(guestPickup,shuttle?.shipThing),quest' in src('UNMissionSites')
assert 'quest:ParcelQuest(parcel)' in manager and 'new LookTargets(spot,map),ParcelQuest(parcel)' in manager
print('AP2 target sources, serialized batches, native navigation and quest links verified statically.')

# AP3: numeric notice snapshots, migration and identical localization argument contracts.
assert 'unNoticeCrimeEntries' in notice and 'unNoticePending' in notice
assert 'pending.Count>0||crimeEntries.Count>0' in notice
assert 'g.Sum(e=>e.raw)' in notice and 'g.Sum(e=>e.delta)' in notice
assert 'crimeEntries.Clear()' in notice and 'SignedChange' in notice
assert 'UNN_PrisonPersonLine' in src('PrisonMonitor') and 'UNN_PrisonMixedLine' in src('PrisonMonitor')
assert 'string original=letter.Text.RawText' in convention and 'UNNotice.SignedChange(after.Value-before)' in convention
contracts={'UNN_CrimeBody':set(range(6)),'UNN_CrimeGroup':set(range(4)),'UNN_PrisonPersonLine':set(range(4)),
 'UNN_PrisonAssessmentBody':set(range(5)),'UNN_PrisonMixedLine':set(range(3)),
 'UNN_InactivityBody':set(range(3)),'UNN_RecoveryBody':set(range(3)),'UNN_AccessBody':set(range(4)),
 'UNN_ProbationStartBody':{0},'UNN_ProbationResetBody':{0,1},'UNN_ProbationGrantedBody':set()}
for language in ('German','English'):
    node=ET.parse(mod/'Languages'/language/'Keyed'/'UN_Notifications.xml').getroot()
    for key,expected in contracts.items():
        value=node.findtext(key)
        assert value is not None and {int(x) for x in re.findall(r'\{(\d+)\}',value)}==expected,(language,key)
        assert value.count('<color=')==value.count('</color>'),(language,key)
print('AP3 structured diplomatic notices, migration and DE/EN argument contracts verified statically.')

# AP4: native military dispatch and outcome-only notifications.
ultimatum=src('UNUltimatum'); military=src('UNMilitaryNotice'); contact=src('UNContact')
assert 'unCaptureReportPending' in ultimatum and 'KidnappedPawnsListForReading.Contains(target)' in ultimatum
assert 'UNN_UltimatumSuccessTitle' in ultimatum and 'part.quest.State==QuestState.EndedSuccess' in ultimatum
assert 'UNN_ArrestUnverified' in ultimatum and 'UNN_ArrestCancelledBody' in ultimatum
assert 'UNNotice.ObservedChange(before,Authorization.GetUN()?.PlayerGoodwill)' in ultimatum
assert 'UNMilitaryNotice.Execute(IncidentDefOf.RaidEnemy' in contact and 'UNMilitaryNotice.Execute(IncidentDefOf.RaidFriendly' in contact
assert 'finally{current=previous;}' in military and 'letter.relatedFaction==scope.faction' in military
assert 'def.Worker.TryExecute(parms)' in military and 'UNNotice.MarkMilitaryLetter(letter,hostile,context)' in military
assert 'Messages.Message("UN_C_AidSent"' not in contact
military_contracts={'UNN_UltimatumBody':{0,1,2},'UNN_UltimatumFailedBody':{0,1,2},'UNN_UltimatumSuccessBody':{0,1,2},'UNN_ArrestBody':{0,1,2},'UNN_UltimatumPickupBody':{0,1,2},'UNN_InterventionStart':{0,1},'UNN_InterventionEndedBody':{0},'UNN_ArrestConfirmed':{0},'UNN_ArrestTargetDead':{0},'UNN_ArrestUnverified':{0},'UNN_ArrestCancelledBody':{0},'UNN_InterventionArrivalContext':{0,1,2},'UNN_AidArrivalContext':{0,1}}
for language in ('German','English'):
    node=ET.parse(mod/'Languages'/language/'Keyed'/'UN_Notifications.xml').getroot()
    for key,expected in military_contracts.items():
        value=node.findtext(key)
        assert value is not None and {int(x) for x in re.findall(r'\{(\d+)\}',value)}==expected,(language,key)
        assert value.count('<color=')==value.count('</color>'),(language,key)
print('AP4 native military letter scope, evidence-based outcomes and localization contracts verified statically.')

# AP5: live read-only quest sections, measured native layout and durable final snapshots.
sites=src('UNMissionSites'); supply=src('UNSupplyOrders')
assert 'MissionBlocks(objective,reward)' in quest_ui and 'LayoutBlocks(blocks,0,0,width,false)' in quest_ui
assert 'LayoutBlocks(blocks,left,curY,width,true)' in quest_ui and 'UNTheme.SectionGap' in quest_ui and 'UNTheme.RowExtraGap' in quest_ui
assert 'UNWidgets.Progress' in quest_ui and 'if(!Owns(quest))return true;' in quest_ui
assert 'unFinalProgressSnapshot' in sites and 'CaptureProgressSnapshot(success);\n            achieved=success' in sites
assert 'UNQ_SnapshotUnavailable' in sites and 'if(kind==1||kind==2||kind==6)' in sites
assert 'UNQ_FieldHostiles' in sites and 'field.mapPawns.AllPawnsSpawned.Count' in sites
assert 'GuestProgress(true)' in sites and 'Count(FieldRecovery)' in sites
assert 'ProgressBlocks()' in supply and 'unUltimatumResultName' in ultimatum
for language in ('German','English'):
    node=ET.parse(mod/'Languages'/language/'Keyed'/'UN_QuestDisplay.xml').getroot()
    assert {int(x) for x in re.findall(r'\{(\d+)\}',node.findtext('UNQ_FieldHostiles'))}=={0}
print('AP5 native quest layout, progress sections, final snapshot and observational enemy data verified statically.')

# AP6 persistent settlement observations and individual archived reports.
assert 'int.MinValue' in manager and 'unRecordedUNBefore' in manager and 'unRecordedSupportedAfter' in manager
assert 'recordedUNBefore=un.PlayerGoodwill' in manager and 'recordedUNAfter=un.PlayerGoodwill' in manager
assert 'recordedSupportedBefore=r.supported.PlayerGoodwill' in manager and 'recordedSupportedAfter=r.supported.PlayerGoodwill' in manager
assert 'blocks.AddRange(reward.ReportBlocks())' in quest_ui and 'objective?.RecordedResult' in manager
assert 'CompletionLetter(q,r,objective,true)' in manager and 'CompletionLetter(q,r,objective,false)' in manager
assert 'UNN_FinalArrest' in sites and 'unRecordedSupplyBefore' in supply and 'unRecordedUltimatumBefore' in ultimatum
for language in ('German','English'):
    node=ET.parse(mod/'Languages'/language/'Keyed'/'UN_Notifications.xml').getroot()
    for key,expected in {'UNN_RecordedBalance':{0,1,2},'UNN_RecordedUN':{0},'UNN_RecordedSupported':{0,1},'UNN_CoreDispatchStatus':{0},'UNN_ReportSuccessIntro':{0},'UNN_ReportFailureIntro':{0},'UNN_FinalArrest':{0},**{f'UNN_FinalKind{i}':{0} for i in range(1,6)}}.items():
        assert {int(x) for x in re.findall(r'\{(\d+)\}',node.findtext(key))}==expected,(language,key)
print('AP6 recorded settlement, outcome reports and translation argument contracts verified statically.')

# AP7 visual hierarchy and native control safety; no gameplay settings changed.
central=src('UNCentralWindow'); settings=src('UNSettings'); contact=src('UNContact')
assert central.index('UN_Central_Access".Translate()')<central.index('UN_Central_ActiveMissions".Translate()')<central.index('UN_Central_Action".Translate()')
assert 'width<340f' in central and 'TooltipHandler.TipRegion' in central and 'UNQuestDisplay.Open(quest)' in central
assert all(k in settings for k in ('UNUI_SettingsOfferInfo','UNUI_SettingsLetterInfo','UNUI_SettingsProgressInfo','CheckGroupHeight','Widgets.CheckboxLabeled'))
assert 'UNUI_RadioServices' in contact and 'UNUI_AidRequirements' in contact and 'UNUI_OfferGoodwill' in radio
assert 'UNNativeDialog.Style(new DiaNode' in radio and 'UNUI_ActionStatus' in src('UNActionIcons')
for language in ('German','English'):
    node=ET.parse(mod/'Languages'/language/'Keyed'/'UN_UI.xml').getroot()
    assert {int(x) for x in re.findall(r'\{(\d+)\}',node.findtext('UNUI_OfferGoodwill'))}=={0,1}
print('AP7 dashboard hierarchy, native radio, settings descriptions and contextual tooltips verified statically.')

# AP8: final native fallback and documentation coverage. Static checks do not execute RimWorld.
assert 'int? after=null' in convention and 'UNGC_OutcomeUnknown' in convention and 'after.HasValue' in convention
assert 'finally{UNNotice.ArchiveOnce(letter);TrySendHome();}' in convention
assert 'Skipped invalid letter target' in notice and 'Quest targets unavailable' in notice
assert 'Native letter navigation unavailable' in native and '__instance.lookTargets=LookTargets.Invalid' in native
for name in ('DESIGN_MASTER.md','DESIGN_GUIDELINES.md','DEVELOPMENT_RULES.md','DESIGN_DECISIONS.md','NOTIFICATION_DESIGN.md','UI_DESIGN.md','RELEASE_ACCEPTANCE.md'):
    assert (mod/'Documentation'/name).is_file(),name
print('AP8 defensive fallbacks and release acceptance documentation verified statically.')

# AP9: the new insignia is separate from all previously approved equipment assets.
approved=json.loads((mod/'Documentation/APPROVED_ASSETS_SHA256.json').read_text())
ci_assets=json.loads((root/'tools/assets-sha256.json').read_text())
emblem='Textures/UN/Emblem.png'
assert len(approved)==len(ci_assets)==29 and set(approved)==set(ci_assets)
assert approved[emblem]==ci_assets[emblem]=='8d49c9b03e8cbe9890201f93a19da05445664fd5ffd3928138fa2692930f8ea1'
assert approved['Textures/UN/Icon.png']==ci_assets['Textures/UN/Icon.png']=='00583400bfa220b4d239e6d9a018aa17e6555a16bf1e3e8e712115417ae35013'
assert len([n for n in approved if approved[n]!=ci_assets[n]])==20
faction=ET.parse(mod/'Defs/FactionDefs/UN_Faction.xml').getroot().find('FactionDef')
assert faction.findtext('factionIconPath')=='UN/Emblem' and faction.findtext('settlementTexturePath')=='UN/Emblem'
assert faction.findtext('hidden')=='true'
assert ET.parse(mod/'Defs/LetterDefs/UN_Supplement.xml').findtext('LetterDef/icon')=='UN/Emblem'
assert 'ContentFinder<Texture2D>.Get("UN/Emblem",false)' in src('UNTheme')
assert 'icon=UNActionIcons.Radio' in src('UNConsole')
print('AP9 new faction and choice-letter emblem verified; original shield and action icons retained.')

# AP10: real UN content layout, not merely a background/conditional decorative header.
theme=src('UNTheme')
assert 'style.richText=true' in theme and 'new GUIStyle(native)' in theme and 'GUI.Label(rect,Resolved(label)' in theme
assert 'Widgets.ButtonText(rect,"",false,true,true,TextAnchor.MiddleCenter)' in theme
assert 'nameof(Dialog_NodeTree.DoWindowContents)' in native and 'get_InitialSize' in native
assert 'if(!Windows.TryGetValue(__instance,out _)' in native and 'letter.Label.Resolve()' in native
assert 'UNWidgets.Title(left,y,width,title)' in native and 'ActivateOption.Invoke(row.option,null)' in native
assert 'row.option.OptOnGUI(area,active)' in native and 'Time.realtimeSinceStartup>=___makeInteractiveAtTime' in native
assert 'Widgets.BeginScrollView(bodyRect,ref ___scrollPosition' in native and 'Widgets.BeginScrollView(actionsRect,ref ___optsScrollPosition' in native
assert 'bodyHeight+gap+optionsHeight<=available' in native and 'state.lastNode!=___curNode' in native
assert 'GameFont.Medium,1.55f' in central and 'UNUI_CentralBasic' in central
assert 'GameFont.Medium);' in quest_ui and 'UNWidgets.LayoutBody(block.body' in quest_ui
assert 'Widgets.CheckboxLabeled(new Rect(0,y,width,height),"",ref value)' in settings
print('AP10 scoped native renderer, actual rich-text style, native activation and measured typography verified statically.')

# AP11: dashboard-only cached model/layout and visible row painting.
central=src('UNCentralWindow'); prison=src('PrisonMonitor')
assert 'Page[] pages=new Page[4]' in central and 'Time.realtimeSinceStartup' in central
assert 'Event.current.type!=EventType.Repaint' in central and 'tab==3||now<old.nextRefresh' in central
assert 'if(tab==0||tab==1)RefreshPrisonSnapshot(now)' in central and 'nextPrisonRefresh=now+2f' in central
assert 'monitor.ExpectedAssessmentDelta' not in central and 'ForecastFromSnapshot(current,results,mixedNow)' in central
assert 'inspections[p].Sum(x=>x.Value)' in prison and 'negativeSinceAssessment||mixed||inspections.Values.Any' in prison
assert 'heights.Count>=4096' in central and 'Array.Clear(pages,0,pages.Length)' in central
assert 'row.bounds.yMax>=visibleTop&&row.bounds.yMin<=visibleBottom' in central
assert 'Math.Max(viewport.height,page.height)' in central and 'contentHeight=1000f' not in central
assert 'quest.State!=QuestState.Ongoing||!UNQuestDisplay.CanOpen(quest)' in central
assert 'Record(button,()=>' in central and 'finally{recording=null;}' in central
print('AP11 dashboard snapshots, forecast reuse, bounded layout cache and visible row filtering verified statically.')

# AP12 direct attack accounting and immediate native letter.
crime=src('UNCrimeMonitor'); crime_policy=src('UNCrimePolicy')
assert 'unDirectAttackOrders' in crime and 'LookMode.Value,LookMode.Deep' in crime
assert 'UNContact.IsUN(priorFaction)||source?' in crime and 'UNCrimePolicy.NewUNAttack' in crime
assert 'intendedTarget.Thing is Pawn target' in crime and 's.deliberate&&s.meleeOrder' in crime
assert 'UNCrimePolicy.UNAttackPoints' in crime and 'ObserveExistingPenalty(points,reason)' in crime
assert 'UNContact.ApplyPrisonGoodwill(un,-points,reason)' in crime and 'UNN_DirectAttackTitle' in crime
assert 'UNAttackPenalty=50' in crime_policy
for language in ('German','English'):
    node=ET.parse(mod/'Languages'/language/'Keyed'/'UN_Notifications.xml').getroot()
    assert {int(x) for x in re.findall(r'\{(\d+)\}',node.findtext('UNN_DirectAttackBody'))}==set(range(7))
print('AP12 separate saved attack accounting, native immediate report and localization verified statically.')

# AP13: temporary local defensive reaction, independent of the diplomatic rule.
defense=src('UNDefense')
assert 'unLocalDefenseOrders' in defense and 'Scribe_References.Look(ref attacker' in defense
assert 'lord?.ownedPawns' in defense and 'UNRules.DefenseActive' in defense
assert 'order.attacker==attacker' in defense and 'typeof(GenHostility)' in defense
# AP31 supersedes only AP13's custom tactical jobs; retain all accounting and scope checks.
assert 'p.jobs.StartJob(' not in defense and 'CastPositionFinder.TryFindCastPosition' not in defense
assert 'JobMaker.MakeJob' not in defense and 'p.jobs.CheckForJobOverride(0f,false)' in defense
assert 'o.jobId=-1' in defense and 'byPawn.Remove(p)' in defense
assert 'JobDefOf.Kidnap' in defense and '__result is Verb_UNLiberation' in defense
assert 'UNPeacekeepers.ThinkNode_ConditionalUNLocalDefense' in (mod/'Defs/ThinkTreeDefs/UN_LocalDefense.xml').read_text()
assert 'TryAffectGoodwillWith' not in defense and 'SetRelation' not in defense and 'LordMaker' not in defense
assert 'UNDefense.Observe(threatened,launcher)' in crime and 'UNDefense.ObserveDamage(s.victim,s.source,s.faction,s.map' in crime
assert 'UNDefense.Instance?.Engaged(pawn)==true' in convention
print('AP13 local defensive scope, native jobs, expiry, persistent references and AP12 separation verified statically.')

assert 's.defensePosition,s.defenseLord,s.prisoner' in crime and 'if(newEngagement)nextCheck=0' in defense

# AP14 saved record compatibility: AP31 no longer owns or cancels native jobs.
assert 'orders.RemoveAll(o=>o?.defender==null);' in defense
assert 'Scribe_Values.Look(ref jobId,"jobId",-1)' in defense and 'o.jobId=-1' in defense
assert 'EndCurrentJob(' not in defense and 'pendingNativeChecks.Clear()' in defense
assert 'Defense(victim)||priorLocalDefense' in crime
assert crime.index('bool priorLocalDefense=intendedTarget')<crime.index('UNDefense.Observe(threatened,launcher)')
assert 'priorLocalDefense:priorLocalDefense' in crime
print('AP14 cross-package local defence accounting and AP31-compatible saved record keys checked statically.')

# AP15: both SitePartDef and WorldObjectDef specify the custom mission marker.
marker='Textures/UN/MissionMarker.png'
assert approved[marker]==ci_assets[marker]=='1176b5718c32d4d3e7eff17911832b47c3008f2ae0d346513ac7e78649b71e17'
world=ET.parse(mod/'Defs/WorldObjectDefs/UN_MissionSites.xml').getroot().find('WorldObjectDef')
part=ET.parse(mod/'Defs/SitePartDefs/UN_MissionCamp.xml').getroot().find('SitePartDef')
assert world.findtext('defName')=='UN_MissionSite' and world.findtext('worldObjectClass')=='UNPeacekeepers.UNMissionSite'
assert world.findtext('texture')==world.findtext('expandingIconTexture')=='UN/MissionMarker'
assert world.findtext('expandingIcon')=='true'
assert part.findtext('siteTexture')==part.findtext('expandingIconTexture')=='UN/MissionMarker'
assert 'defaultLabel="UNUI_WorldQuest".Translate()' in sites
assert 'current.quest.State==QuestState.Ongoing&&UNQuestDisplay.CanOpen(current.quest)' in sites
assert 'UNQuestDisplay.Open(current.quest)' in sites
print('AP15 world and site-part graphics, approved asset and scoped quest action verified statically.')

# AP16: native metadata loads About/ModIcon.png; reuse the exact approved AP9 graphic.
mod_icon='About/ModIcon.png'
assert approved[mod_icon]==ci_assets[mod_icon]==approved['Textures/UN/Emblem.png']
assert (mod/mod_icon).read_bytes()==(mod/'Textures/UN/Emblem.png').read_bytes()
assert not ET.parse(mod/'About/About.xml').findtext('modIconPath')
print('AP16 native settings-list icon verified; no runtime patch needed.')

# AP17: the cap is applied at all hostile spawn paths, not just storyteller points.
policy=src('UNMissionPolicy')
assert 'MaxMissionEnemies=200' in policy and 'Math.Min(MissionEnemyCap(difficulty),Math.Max(1,Math.Round(budget/75f' in policy
assert 'new HashSet<Pawn>(enemies.Where' in sites and 'existing.Add(p)' in sites
assert 'return UNMissionPolicy.EnemySlots(existing.Count,difficulty)' in sites
assert 'kind==6&&RemainingEnemySlots(map)==0' in sites
assert 'center+new IntVec3(30,0,0),RemainingEnemySlots(map)' in sites
assert 'count=Math.Min(count,RemainingEnemySlots(map))' in sites and 'i<count&&RemainingEnemySlots(map)>0' in sites
assert '.Take(maxCount).ToList()' in sites and 'maxCount<=0' in sites
assert 'enemyBudget*0.1f,center+new IntVec3(-12,0,0)' in sites and 'enemyBudget*0.25f,center' in sites
print('AP17 actual hostile spawn cap, leader, existing occupants and military fallback verified statically.')

# AP18 optional CBF XML and independent non-destructive fallback.
urban=src('UNUrban')
cbf='EvilEyeGuy.CustomBaseFramework'
assert world.find('mapGenerator').attrib['MayRequire']==cbf and world.findtext('mapGenerator')=='CBF_Base_Faction'
ext=part.find('modExtensions')
assert ext.attrib['MayRequire']==cbf and ext.find('li').attrib['Class']=='CustomBaseFramework.CBFSiteExtension'
assert ext.findtext('li/plan')=='CBF_Plan_City' and ext.findtext('li/ruin')=='UN_CBF_UrbanRuin'
ruin=ET.parse(mod/'Defs/SitePartDefs/UN_CBF_Optional.xml').getroot()[0]
assert ruin.attrib['MayRequire']==cbf and ruin.findtext('occupation')=='None'
assert cbf.lower() not in (mod/'About/About.xml').read_text().lower()
assert 'map.Parent is UNMissionSite' in urban and '!map.IsPlayerHome' in urban
assert 'UNUrban.Prepare(map)' in sites and 'UNUrban.TryHospital(map,center' in sites
assert 'FreePlot(map,area)' in urban and 'ReachableFromEdge(map,area.CenterCell)' in urban
assert 'index.Score(center)>=12' in urban and 'ThingCategory.Plant).ToList()' in urban
assert 'void CreateHospital(' not in sites and 'ThingCategory.Building||t.def.category==ThingCategory.Plant' not in sites
assert 'CellRect.CenteredOn(c,15,10)' in urban and 'Math.Min(12,beds)' in urban
assert 'CustomBaseFramework.' not in urban
print('AP18 optional framework definitions, independent urban fallback and non-destructive hospital verified statically.')

# Simulate RimWorld's MayRequire removal to check the no-CBF XML path structurally.
# This does not replace a real engine-load test.
import copy
def without_cbf(elem):
    elem=copy.deepcopy(elem)
    for parent in elem.iter():
        for child in list(parent):
            if child.attrib.get('MayRequire','').lower()==cbf.lower():parent.remove(child)
    return elem
assert without_cbf(world).find('mapGenerator') is None
assert without_cbf(part).find('modExtensions') is None
assert len(without_cbf(ET.parse(mod/'Defs/SitePartDefs/UN_CBF_Optional.xml').getroot()))==0
assert 'new UrbanIndex(buildings)' in urban and 'Dictionary<(int,int),List<IntVec3>>' in urban
assert 'CanReachMapEdge(c,TraverseParms.For(TraverseMode.PassDoors))' in urban
# No CBF compilation references, hard mod dependencies or unguarded CBF definitions.
for project in mod.rglob('*.csproj'):
    assert 'CustomBaseFramework' not in project.read_text()
print('AP18 no-CBF XML path and indexed urban candidate selection checked statically.')

# AP19: newly hostile nominal support counts; dense urban fallback and hospital access.
assert 'SupportSpawnLimit(bool hostile,int remainingSlots)' in policy
assert 'SupportSlots(map,un)' in sites and 'SupportSlots(map,supportedFaction)' in sites
assert 'faction==enemyFaction||faction.HostileTo(Faction.OfPlayer)' in sites
assert 'if(force.Count>0)LordMaker' in sites and 'if(defenders.Count>0)LordMaker' in sites
assert 'FindCenter(map,index,3,1)' in urban and 'FindCenter(map,index,1,1)' in urban
assert 'map.reachability.CanReach(center,door,PathEndMode.OnCell,TraverseParms.For(TraverseMode.PassDoors))' in urban
# The final installer's original asset and workshop-preview rules remain strict.
assert len(approved)==29 and approved['About/ModIcon.png']==approved['Textures/UN/Emblem.png']
assert not any(cbf.lower() in (p.read_text().lower()) for p in mod.rglob('*.csproj'))
print('AP19 cross-package cap and urban-access invariants verified statically.')
