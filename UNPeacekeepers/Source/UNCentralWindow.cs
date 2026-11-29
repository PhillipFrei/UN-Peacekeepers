using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;

namespace UNPeacekeepers
{
    // A live, local dashboard. It neither pauses nor consumes input outside its rectangle.
    public sealed class UNCentralWindow : Window
    {
        private int tab;
        private Vector2 scroll;
        private float contentHeight=1000f;
        private int nextRefresh=-1;
        private List<Pawn> prisoners=new List<Pawn>();
        private Dictionary<Pawn,List<KeyValuePair<string,int>>> inspections=new Dictionary<Pawn,List<KeyValuePair<string,int>>>();
        private bool mixed;
        private static readonly Color Blue=UNTheme.Info,Green=UNTheme.Success,Amber=UNTheme.Warning,Red=UNTheme.Critical,Muted=UNTheme.Muted;
        public override Vector2 InitialSize=>new Vector2(Mathf.Min(900f,UI.screenWidth-80f),Mathf.Min(800f,UI.screenHeight-120f));
        public UNCentralWindow()
        {
            layer=WindowLayer.GameUI;
            doCloseX=true;
            draggable=true;
            forcePause=false;
            preventCameraMotion=false;
            absorbInputAroundWindow=false;
            closeOnClickedOutside=false;
            closeOnAccept=false;
            closeOnCancel=true;
            focusWhenOpened=false;
        }
        public static void Open()
        {
            if(Find.WindowStack.WindowOfType<UNCentralWindow>()==null)Find.WindowStack.Add(new UNCentralWindow());
        }
        private void Refresh()
        {
            int now=Find.TickManager.TicksGame;
            if(nextRefresh>=0 && now<nextRefresh)return;
            nextRefresh=now+250;
            prisoners=PrisonMonitor.Prisoners();
            inspections=prisoners.ToDictionary(p=>p,p=>PrisonMonitor.Inspect(p,prisoners));
            mixed=PrisonMonitor.HasMixedHousing(prisoners);
        }
        public override void DoWindowContents(Rect rect)
        {
            using(new UNTheme.Scope())
            {
                Refresh();
                UNWidgets.Fill(rect,UNTheme.Window);
                float left=rect.x+UNTheme.Padding, width=Math.Max(1f,rect.width-2*UNTheme.Padding);
                UNWidgets.Header(new Rect(left,rect.y+4,Math.Max(1f,width-24),UNTheme.HeaderHeight),
                    "UN_Central_Title".Translate(),"UN_Central_Subtitle".Translate());
                string[] tabs={"UN_Central_Overview","UN_Central_Prison","UN_Central_History","UN_Central_Rules"};
                int columns=width>=500?4:2;
                float tabWidth=(width-(columns-1)*UNTheme.Gap)/columns;
                float tabHeight=Math.Max(UNTheme.ButtonHeight,tabs.Max(key=>UNWidgets.Height(key.Translate(),tabWidth-8))+8);
                float tabTop=rect.y+4+UNTheme.HeaderHeight+UNTheme.Gap;
                for(int i=0;i<tabs.Length;i++)
                {
                    var area=new Rect(left+(i%columns)*(tabWidth+UNTheme.Gap),tabTop+(i/columns)*(tabHeight+UNTheme.Gap),tabWidth,tabHeight);
                    if(UNWidgets.Button(area,tabs[i].Translate(),selected:tab==i))
                    {tab=i;scroll=Vector2.zero;contentHeight=1000f;}
                }
                float top=tabTop+(tabs.Length/columns)*(tabHeight+UNTheme.Gap);
                var viewport=new Rect(left,top,width,Math.Max(1f,rect.yMax-top-UNTheme.Padding));
                UNWidgets.Frame(viewport,UNTheme.SubtleBorder);
                var inner=new Rect(viewport.x+8,viewport.y+6,Math.Max(1,viewport.width-16),Math.Max(1,viewport.height-12));
                float contentWidth=Math.Max(1,inner.width-22);
                float y=0;
                Widgets.BeginScrollView(inner,ref scroll,new Rect(0,0,contentWidth,Math.Max(inner.height,contentHeight)));
                try
                {
                    if(tab==0)Overview(contentWidth,ref y);
                    else if(tab==1)Prison(contentWidth,ref y);
                    else if(tab==2)History(contentWidth,ref y);
                    else Rules(contentWidth,ref y);
                }
                finally{Widgets.EndScrollView();}
                contentHeight=y+10;
            }
        }
        private static void Label(float width,ref float y,string text,Color? color=null,GameFont font=GameFont.Small)
        {
            float height=Math.Max(25,UNWidgets.Height(text,width,font));
            UNWidgets.Label(new Rect(0,y,width,height),text,color,font);
            y+=height+UNTheme.Gap;
        }
        private static void Section(float width,ref float y,string text)
        {
            y+=12;
            float height=Math.Max(36,UNWidgets.Height(text,width-24,GameFont.Medium)+14);
            UNWidgets.Panel(new Rect(0,y,width,height));
            UNWidgets.Fill(new Rect(0,y,3,height),UNTheme.Info);
            UNWidgets.Label(new Rect(12,y+7,Math.Max(1,width-24),height-14),text,UNTheme.Foreground,GameFont.Medium);
            y+=height+UNTheme.Gap;
        }
        private static void Pair(float width,ref float y,string label,string value,Color? color=null)
        {
            float right=width*0.34f,left=width-right-24;
            float height=Math.Max(28,Math.Max(UNWidgets.Height(label,left-8),UNWidgets.Height(value,right-8)))+12;
            UNWidgets.Panel(new Rect(0,y,width,height));
            UNWidgets.Label(new Rect(8,y+6,Math.Max(1,left-8),height-12),label);
            UNWidgets.Label(new Rect(width-right-8,y+6,Math.Max(1,right),height-12),value,color,GameFont.Small,TextAnchor.UpperRight);
            y+=height+4;
        }
        private void Overview(float width,ref float y)
        {
            var un=Authorization.GetUN();
            if(un==null || un.defeated || un.deactivated){Label(width,ref y,"UN_C_Unavailable".Translate(),Amber);return;}
            int goodwill=un.PlayerGoodwill;
            var color=goodwill<=-50?Red:goodwill<0?Amber:goodwill<50?Blue:Green;
            string status=Status(goodwill);
            string raidNote=!UNRules.InterventionActive(goodwill)?"UN_C_NoRaid".Translate().ToString():null;
            float statusHeight=Math.Max(28,UNWidgets.Height(status,width-24,GameFont.Medium));
            float noteHeight=raidNote==null?0:Math.Max(24,UNWidgets.Height(raidNote,width-24))+6;
            float cardHeight=24+30+56+statusHeight+noteHeight+56;
            UNWidgets.Panel(new Rect(0,y,width,cardHeight),UNTheme.Border);
            UNWidgets.Label(new Rect(12,y+12,width-24,30),"UN_Central_Goodwill".Translate(),Muted,GameFont.Small,TextAnchor.UpperCenter);
            y+=42;
            UNWidgets.Label(new Rect(12,y,width-24,52),"<size=40>"+goodwill.ToString("+0;-0;0")+"</size>",color,GameFont.Medium,TextAnchor.UpperCenter);
            y+=56;
            UNWidgets.Label(new Rect(12,y,width-24,statusHeight),status,color,GameFont.Medium,TextAnchor.UpperCenter);
            y+=statusHeight;
            if(raidNote!=null){UNWidgets.Label(new Rect(12,y,width-24,noteHeight),raidNote,Muted,GameFont.Small,TextAnchor.UpperCenter);y+=noteHeight;}
            Scale(width,ref y,goodwill);
            y+=20;
            var manager=UNMissionManager.Instance;
            var crime=UNCrimeMonitor.Instance;
            Pair(width,ref y,"UNUI_RegularMissions".Translate(),manager==null?"—":manager.ActiveCount+" / "+UNMissionPolicy.MaxActive,Blue);
            Pair(width,ref y,"UNUI_OptionalMissions".Translate(),manager==null?"—":manager.OptionalActiveCount.ToString(),Blue);
            Pair(width,ref y,"UNUI_CrimePoints".Translate(),crime==null?"—":crime.UnconsumedPoints+" / 100",
                crime==null?Muted:crime.UnconsumedPoints>=100?Red:crime.UnconsumedPoints>0?Amber:Green);
            Section(width,ref y,"UN_Central_Action".Translate());
            int count=inspections.Count(p=>p.Value.Any(v=>v.Value<0));
            if(mixed)Pair(width,ref y,"UN_Central_MixedAction".Translate(),"−10",Red);
            if(count>0)Pair(width,ref y,"UN_Central_PrisonAction".Translate(count),inspections.Values.Sum(items=>items.Sum(v=>v.Value)).ToString("+0;-0;0"),Red);
            if(!mixed && count==0)Label(width,ref y,"UN_Central_NoPrisonAction".Translate(),Green);
            var pollution=UNPollutionMonitor.Instance;
            if(ModsConfig.BiotechActive && pollution!=null && pollution.AssessmentPenalty>0)
                Pair(width,ref y,"UN_Central_EnvironmentAction".Translate(),(-pollution.AssessmentPenalty).ToString(),Red);
            var monitor=PrisonMonitor.Instance;
            if(monitor!=null)
            {
                Pair(width,ref y,"UN_Central_Next".Translate(),UNQuestDisplay.DaysTime(monitor.NextAssessmentDays));
                int forecast=monitor.ExpectedAssessmentDelta;
                Pair(width,ref y,"UN_Central_Forecast".Translate(),forecast.ToString("+0;-0;0"),forecast<0?Red:forecast>0?Green:Muted);
                Label(width,ref y,"UN_Central_ForecastNote".Translate(),Muted);
            }
            if(goodwill>50 && UNMissionManager.Instance!=null)
                Pair(width,ref y,"UN_Central_InactivityDue".Translate(),UNQuestDisplay.DaysTime(UNMissionManager.Instance.InactivityDays),Amber);
            if(UNRules.InterventionActive(goodwill))
            {
                Section(width,ref y,"UN_Central_Intervention".Translate());
                Label(width,ref y,UNContact.Instance?.RaidStatus(un)??"—",Red);
                Label(width,ref y,UNContact.Instance?.RaidStrengthStatus(un)??"—");
            }
            Section(width,ref y,"UN_Central_Access".Translate());
            Permission(width,ref y,"UN_OrdinaryAssignments".Translate(),goodwill>=0,"0");
            Permission(width,ref y,"UN_AdvancedAssignments".Translate(),goodwill>=50,"+50");
            Permission(width,ref y,"UN_C_Aid".Translate(),goodwill>=75 && un.PlayerRelationKind==FactionRelationKind.Ally,"+75 · "+"UN_Central_Alliance".Translate());
            Permission(width,ref y,"UN_Central_Elite".Translate(),goodwill>=80,"+80");
            Permission(width,ref y,"UN_Central_Manufacturing".Translate(),Authorization.Granted,"+100 · "+"UN_Central_15Days".Translate());
            if(goodwill==100 && !Authorization.Granted)
                Label(width,ref y,"UN_DaysLine".Translate(UNQuestDisplay.DaysTime(Authorization.Instance?.ProgressDays??0f)),Amber);
            if(Authorization.Granted)Label(width,ref y,"UN_Central_Permanent".Translate(),Green);
            Section(width,ref y,"UN_Central_Leadership".Translate());
            var ultimatum=UNUltimatum.Instance;
            if(ultimatum!=null)
            {
                Label(width,ref y,ultimatum.StatusText,ultimatum.HasActive?Amber:Muted);
                ActionButton(width,ref y,"UN_Central_SelectLeader".Translate(),ultimatum.SelectLeaderMenu);
            }
            Section(width,ref y,"UN_Central_ActiveMissions".Translate());
            var active=Find.QuestManager.QuestsListForReading.Where(q=>q.State==QuestState.Ongoing && q.root!=null && q.root.defName.StartsWith("UN_",StringComparison.Ordinal)).ToList();
            if(active.Count==0)Label(width,ref y,"UN_Central_NoMissions".Translate(),Muted);
            foreach(var quest in active)
            {
                Label(width,ref y,"• "+quest.name,null,GameFont.Medium);
                var mission=quest.GetFirstPartOfType<UNMissionObjective>();
                var legacy=quest.GetFirstPartOfType<QuestPart_UNSupply>();
                var ultimatumPart=quest.GetFirstPartOfType<QuestPart_UNUltimatum>();
                // The detailed mission pool renders all objective conditions; the overview shows the live status.
                if(mission!=null)
                {
                    Label(width,ref y,UNQuestDisplay.Header(quest,mission.RemainingTicks),Muted);
                    var supplySummary=mission.SupplySummary();
                    if(!supplySummary.NullOrEmpty())Label(width,ref y,supplySummary,Muted);
                    var militarySummary=mission.MilitarySummary();
                    if(!militarySummary.NullOrEmpty())Label(width,ref y,militarySummary,Muted);
                    var medicalSummary=mission.MedicalSummary();
                    if(!medicalSummary.NullOrEmpty())Label(width,ref y,medicalSummary,Muted);
                    var guestSummary=mission.GuestSummary();
                    if(!guestSummary.NullOrEmpty())Label(width,ref y,guestSummary,Muted);
                }
                else if(legacy!=null)Label(width,ref y,legacy.DescriptionPart,Muted);
                else if(ultimatumPart!=null)Label(width,ref y,ultimatumPart.DescriptionPart,Muted);
            }
            ActionButton(width,ref y,"UN_Central_MissionPool".Translate(),()=>UNMissionManager.Open(),true);
        }
        private static void ActionButton(float width,ref float y,string label,Action action,bool primary=false)
        {
            float buttonWidth=Math.Min(420,width);
            float height=Math.Max(UNTheme.ButtonHeight,UNWidgets.Height(label,buttonWidth-16)+10);
            if(UNWidgets.Button(new Rect(0,y,buttonWidth,height),label,primary:primary))action();
            y+=height+UNTheme.Gap;
        }
        private static string Status(int goodwill)
        {
            return (goodwill<=-50?"UN_Central_StatusIntervention":goodwill<0?"UN_Central_StatusProbation":goodwill<50?"UN_Central_StatusCooperation":goodwill<80?"UN_Central_StatusTrusted":"UN_Central_StatusPartner").Translate();
        }
        private static void Permission(float width,ref float y,string name,bool unlocked,string threshold)
        {
            Pair(width,ref y,(unlocked?"✓ ":"— ")+name,
                (unlocked?"UNUI_Unlocked":"UNUI_Locked").Translate().ToString()+" · "+"UN_Central_From".Translate(threshold),unlocked?Green:Muted);
        }
        private static void Scale(float width,ref float y,int goodwill)
        {
            y+=10;float x=18,w=width-36;
            Color[] colors={Red,Amber,Blue,Green};
            for(int i=0;i<4;i++)UNWidgets.Fill(new Rect(x+i*w/4,y,w/4-1,12),colors[i]);
            float position=x+(Mathf.Clamp(goodwill,-100,100)+100)/200f*w;
            UNWidgets.Fill(new Rect(position-1.5f,y-7,3,26),UNTheme.Foreground);
            y+=21;
            for(int i=0;i<5;i++)
            {
                float tickX=Mathf.Clamp(x+i*w/4-25,0,Math.Max(0,width-50));
                UNWidgets.Label(new Rect(tickX,y,50,22),(i*50-100).ToString("+0;-0;0"),Muted,GameFont.Small,TextAnchor.UpperCenter);
            }
            y+=25;
        }
        private void Prison(float width,ref float y)
        {
            Label(width,ref y,"UN_Count".Translate(prisoners.Count),null,GameFont.Medium);
            Label(width,ref y,(mixed?"UN029_MixedBad":"UN029_MixedOK").Translate(),mixed?Red:Green);
            var monitor=PrisonMonitor.Instance;
            if(monitor!=null)Pair(width,ref y,"UN_Central_Next".Translate(),UNQuestDisplay.DaysTime(monitor.NextAssessmentDays));
            if(ModsConfig.BiotechActive && UNPollutionMonitor.Instance!=null)
            {
                Section(width,ref y,"UN_Central_Environment".Translate());
                var pollution=UNPollutionMonitor.Instance;
                Label(width,ref y,pollution.StatusText,pollution.AssessmentPenalty>0?Amber:Green);
                Pair(width,ref y,"UN_Central_NextEnvironment".Translate(),UNQuestDisplay.DaysTime(pollution.NextAssessmentDays));
                Label(width,ref y,"UN_Central_EnvironmentNote".Translate(),Muted);
            }
            if(prisoners.Count==0)Label(width,ref y,"UN_Empty".Translate(),Muted);
            foreach(var pawn in prisoners)
            {
                if(!PrisonMonitor.Eligible(pawn))continue;
                Section(width,ref y,pawn.LabelShortCap+" · "+pawn.gender.GetLabel());
                Pair(width,ref y,"UN_Central_NextIndividual".Translate(),UNQuestDisplay.DaysTime(monitor?.DaysUntil(pawn)??3f));
                Bar(width,ref y,"UN_Central_Health".Translate(),pawn.health.summaryHealth.SummaryHealthPercent,Green);
                if(pawn.needs?.food!=null)Bar(width,ref y,"UN_Central_Food".Translate(),pawn.needs.food.CurLevelPercentage,pawn.needs.food.CurLevelPercentage<0.25f?Red:Blue);
                var bed=RestUtility.FindBedFor(pawn);
                Label(width,ref y,"UN_Central_Bed".Translate(bed?.LabelCap.ToString()??"UN_Central_NoBed".Translate().ToString()),Muted);
                foreach(var issue in inspections[pawn])Pair(width,ref y,issue.Key,issue.Value.ToString("+0;-0;0"),issue.Value<0?Red:Green);
            }
        }
        private static void Bar(float width,ref float y,string label,float fraction,Color color)
        {
            fraction=Mathf.Clamp01(fraction);
            float labelWidth=width*0.28f;
            float height=Math.Max(26,UNWidgets.Height(label,labelWidth));
            UNWidgets.Label(new Rect(0,y,labelWidth,height),label);
            float x=labelWidth+8,w=Math.Max(1,width-x-60);
            UNWidgets.Progress(new Rect(x,y+4,w,16),fraction,color);
            UNWidgets.Label(new Rect(width-55,y,55,height),fraction.ToStringPercent(),UNTheme.Foreground,GameFont.Small,TextAnchor.UpperRight);
            y+=height+6;
        }
        private static void History(float width,ref float y)
        {
            var pending=UNMissionManager.Instance?.PendingPaymentLines.ToList()??new List<string>();
            if(pending.Count>0)
            {
                Section(width,ref y,"UNPAY_PendingTitle".Translate());
                foreach(var line in pending)Label(width,ref y,line,Amber);
            }
            Section(width,ref y,"UNPAY_HistoryTitle".Translate());
            var entries=UNContact.Instance?.Entries.ToList()??new List<string>();
            if(entries.Count==0)Label(width,ref y,"UN_C_Empty".Translate(),Muted);
            for(int i=0;i<entries.Count;i++)
            {
                float height=Math.Max(28,UNWidgets.Height(entries[i],width-16))+14;
                UNWidgets.Panel(new Rect(0,y,width,height));
                UNWidgets.Label(new Rect(8,y+7,width-16,height-14),entries[i]);y+=height+4;
            }
        }
        private static void Rules(float width,ref float y)
        {
            foreach(string key in new[]{"UN029_PrisonRules","UN029_RecoveryRules","UN_Central_ActivityRules","UNCrime_Rules","UN_Central_AccessRules","UN_Central_InterventionRules"})
            {
                foreach(var line in key.Translate().ToString().Split('\n'))
                {
                    if(string.IsNullOrWhiteSpace(line)){y+=7;continue;}
                    if(!line.Contains("|")){Label(width,ref y,line);continue;}
                    var cells=line.Split('|');float x=0;
                    float[] fractions=cells.Length==3?new[]{0.48f,0.22f,0.30f}:new[]{0.42f,0.58f};
                    float height=0;
                    for(int i=0;i<cells.Length;i++)height=Math.Max(height,UNWidgets.Height(cells[i],width*fractions[i]-16));
                    height+=18;
                    UNWidgets.Panel(new Rect(0,y,width,height));
                    for(int i=0;i<cells.Length;i++)
                    {
                        float cw=width*fractions[i];
                        UNWidgets.Label(new Rect(x+8,y+7,Math.Max(1,cw-16),height-14),cells[i]);x+=cw;
                    }
                    y+=height+2;
                }
                y+=16;
            }
        }
    }
}
