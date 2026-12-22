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
        // A per-window, per-tab presentation snapshot. Nothing here changes game state.
        private sealed class DrawRow
        {
            internal Rect bounds;
            internal Action draw;
        }
        private sealed class Page
        {
            internal readonly List<DrawRow> rows=new List<DrawRow>();
            internal float height,width,nextRefresh;
            internal int screenWidth,screenHeight;
            internal string languageStamp;
            internal Game game;
        }
        private readonly Page[] pages=new Page[4];
        private List<DrawRow> recording;
        private readonly Dictionary<(string,float,GameFont,float),float> heights=
            new Dictionary<(string,float,GameFont,float),float>();
        private string layoutStamp;
        private int layoutScreenWidth,layoutScreenHeight;
        private float nextPrisonRefresh=-1f;
        private Game prisonGame;
        private int forecast;
        private int problemCount,problemTotal;
        private static readonly string[] TabKeys={"UN_Central_Overview","UN_Central_Prison","UN_Central_History","UN_Central_Rules"};
        private List<Pawn> prisoners=new List<Pawn>();
        private Dictionary<Pawn,List<KeyValuePair<string,int>>> inspections=new Dictionary<Pawn,List<KeyValuePair<string,int>>>();
        private bool mixed;
        private static readonly Color Blue=UNTheme.Info,Green=UNTheme.Success,Amber=UNTheme.Warning,Red=UNTheme.Critical,Muted=UNTheme.Muted;
        public override Vector2 InitialSize=>new Vector2(Mathf.Max(1f,Mathf.Min(900f,UI.screenWidth-80f)),Mathf.Max(1f,Mathf.Min(800f,UI.screenHeight-120f)));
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
        public static void Open()=>OpenCore(false);
        internal static void OpenFromRadio()=>OpenCore(true);
        static void OpenCore(bool alreadyInRadio)
        {
            if(Find.WindowStack.WindowOfType<UNCentralWindow>()!=null)return;
            var window=new UNCentralWindow();
            if(UNSoundEvents.Get(UNSoundEvents.Radio) is SoundDef radio)
                window.soundAppear=alreadyInRadio?null:radio;
            Find.WindowStack.Add(window);
        }
        private void RefreshPrisonSnapshot(float now)
        {
            if(prisonGame==Current.Game&&now<nextPrisonRefresh)return;
            // Real time, not ticks: paused games also reflect changed prisoner conditions.
            var current=PrisonMonitor.Prisoners();
            var results=current.ToDictionary(p=>p,p=>PrisonMonitor.Inspect(p,current));
            bool mixedNow=PrisonMonitor.HasMixedHousing(current);
            int nextForecast=PrisonMonitor.Instance?.ForecastFromSnapshot(current,results,mixedNow)??0;
            prisoners=current;inspections=results;mixed=mixedNow;forecast=nextForecast;
            problemCount=results.Count(p=>p.Value.Any(v=>v.Value<0));
            problemTotal=results.Values.Sum(items=>items.Sum(v=>v.Value));
            prisonGame=Current.Game;
            nextPrisonRefresh=now+2f;
        }

        private float Height(string label,float width,GameFont font=GameFont.Small,float scale=1f)
        {
            var key=(label??"",width,font,scale);
            if(heights.TryGetValue(key,out float height))return height;
            height=UNWidgets.Height(label,width,font,scale);
            // Bound memory even with constantly changing countdowns/history.
            if(heights.Count>=4096)heights.Clear();
            heights[key]=height;
            return height;
        }
        private void Record(Rect bounds,Action draw)=>recording.Add(new DrawRow{bounds=bounds,draw=draw});
        private void DrawLabel(Rect rect,string label,Color? color=null,GameFont font=GameFont.Small,
            TextAnchor anchor=TextAnchor.UpperLeft,float scale=1f)
            =>Record(rect,()=>UNWidgets.Label(rect,label,color,font,anchor,scale));
        private void DrawFill(Rect rect,Color color)=>Record(rect,()=>UNWidgets.Fill(rect,color));
        private void DrawProgress(Rect rect,float fraction,Color color)=>Record(rect,()=>UNWidgets.Progress(rect,fraction,color));

        private Page GetPage(float width,string stamp)
        {
            float now=Time.realtimeSinceStartup;
            var old=pages[tab];
            bool invalid=old==null||old.game!=Current.Game||old.width!=width||
                old.screenWidth!=UI.screenWidth||old.screenHeight!=UI.screenHeight||old.languageStamp!=stamp;
            // Do not run game scans or rebuild changing controls on wheel/mouse/layout events.
            if(!invalid&&(tab==3||now<old.nextRefresh||Event.current.type!=EventType.Repaint))return old;
            var fresh=new Page{width=width,game=Current.Game,screenWidth=UI.screenWidth,screenHeight=UI.screenHeight,
                languageStamp=stamp,nextRefresh=now+(tab==0?0.75f:1f)};
            recording=fresh.rows;
            try
            {
                if(tab==0||tab==1)RefreshPrisonSnapshot(now);
                float y=0;
                if(tab==0)Overview(width,ref y);
                else if(tab==1)Prison(width,ref y);
                else if(tab==2)History(width,ref y);
                else Rules(width,ref y);
                fresh.height=y+10;
                pages[tab]=fresh;
                return fresh;
            }
            catch(Exception ex)
            {
                Log.WarningOnce("[UN Peacekeepers] Dashboard snapshot unavailable: "+ex,83197051+tab);
                if(!invalid){old.nextRefresh=now+1f;return old;}
                fresh.rows.Clear();
                float y=0;Label(width,ref y,"UN_C_Unavailable".Translate(),Amber);
                fresh.height=y+10;
                pages[tab]=fresh;
                // Rules normally stay cached, but a failed snapshot must retry.
                if(tab==3)pages[tab]=null;
                return fresh;
            }
            finally{recording=null;}
        }

        public override void DoWindowContents(Rect rect)
        {
            using(new UNTheme.Scope())
            {
                // Invalidate layout caches on language or screen/UI-size changes.
                string stamp=string.Join("|",TabKeys.Select(k=>k.Translate().ToString()))+"|"+
                    Text.CurFontStyle.fontSize+"|"+Text.LineHeight;
                if(layoutStamp!=stamp||layoutScreenWidth!=UI.screenWidth||layoutScreenHeight!=UI.screenHeight)
                {
                    heights.Clear();Array.Clear(pages,0,pages.Length);
                    layoutStamp=stamp;layoutScreenWidth=UI.screenWidth;layoutScreenHeight=UI.screenHeight;
                }
                UNWidgets.Fill(rect,UNTheme.Window);
                float left=rect.x+UNTheme.Padding,width=Math.Max(1f,rect.width-2*UNTheme.Padding);
                float titleHeight=UNWidgets.Title(left,rect.y+UNTheme.Padding,width,"UN_Central_Title".Translate());
                int columns=width>=500?4:2;
                float tabWidth=(width-(columns-1)*UNTheme.Gap)/columns;
                float tabHeight=Math.Max(UNTheme.ButtonHeight,TabKeys.Max(key=>Height(key.Translate(),tabWidth-12))+10);
                float tabTop=rect.y+UNTheme.Padding+titleHeight+UNTheme.ParagraphGap;
                for(int i=0;i<TabKeys.Length;i++)
                {
                    var area=new Rect(left+(i%columns)*(tabWidth+UNTheme.Gap),tabTop+(i/columns)*(tabHeight+UNTheme.Gap),tabWidth,tabHeight);
                    if(UNWidgets.Button(area,TabKeys[i].Translate(),selected:tab==i)&&tab!=i)
                    {
                        tab=i;scroll=Vector2.zero;
                        // Refresh only the selected live tab, never all four.
                        if(tab!=3)pages[tab]=null;
                    }
                }
                float top=tabTop+(TabKeys.Length/columns)*(tabHeight+UNTheme.Gap);
                var viewport=new Rect(left,top,width,Math.Max(1f,rect.yMax-top-UNTheme.Padding));
                float contentWidth=Math.Max(1,viewport.width-22);
                var page=GetPage(contentWidth,stamp);
                // Exact extent is available before BeginScrollView; no provisional 1000px or
                // per-frame layout changes. Clamp only when the real content shrinks.
                scroll.y=Mathf.Clamp(scroll.y,0,Math.Max(0,page.height-viewport.height));
                Widgets.BeginScrollView(viewport,ref scroll,new Rect(0,0,contentWidth,Math.Max(viewport.height,page.height)));
                try
                {
                    float visibleTop=scroll.y-8f,visibleBottom=scroll.y+viewport.height+8f;
                    foreach(var row in page.rows)
                        if(row.bounds.yMax>=visibleTop&&row.bounds.yMin<=visibleBottom)row.draw();
                }
                finally{Widgets.EndScrollView();}
            }
        }
        private void Label(float width,ref float y,string text,Color? color=null,GameFont font=GameFont.Small)
        {
            float height=Math.Max(Height(text,width,font),Text.LineHeight);
            DrawLabel(new Rect(0,y,width,height),text,color,font);
            y+=height+UNTheme.RowExtraGap;
        }
        private void Section(float width,ref float y,string text)
        {
            y+=UNTheme.SectionGap;
            float height=Height(text,width,GameFont.Medium);
            DrawLabel(new Rect(0,y,width,height),text,Blue,GameFont.Medium);
            y+=height+UNTheme.Gap;
        }
        private void Pair(float width,ref float y,string label,string value,Color? color=null)
        {
            if(width<340f)
            {
                Label(width,ref y,label,Muted);
                Label(width,ref y,value,color??UNTheme.Foreground);
                return;
            }
            float right=width*0.38f,left=width-right-UNTheme.Gap;
            float height=Math.Max(22,Math.Max(Height(label,left),Height(value,right)));
            DrawLabel(new Rect(0,y,left,height),label,Color.white);
            DrawLabel(new Rect(width-right,y,right,height),value,color??Color.white,GameFont.Small,TextAnchor.UpperRight);
            y+=height+UNTheme.RowExtraGap;
        }
        private void Overview(float width,ref float y)
        {
            var un=Authorization.GetUN();
            if(un==null || un.defeated || un.deactivated){Label(width,ref y,"UN_C_Unavailable".Translate(),Amber);return;}
            int goodwill=un.PlayerGoodwill;
            var color=goodwill<=-50?Red:goodwill<0?Amber:goodwill<50?Blue:Green;
            string status=Status(goodwill);
            string raidNote=!UNRules.InterventionActive(goodwill)?"UN_C_NoRaid".Translate().ToString():null;
            Label(width,ref y,"UN_Central_Goodwill".Translate(),Blue);
            string amount=goodwill.ToString("+0;-0;0");
            float numberHeight=Height(amount,width,GameFont.Medium,1.55f);
            DrawLabel(new Rect(0,y,width,numberHeight),amount,color,GameFont.Medium,TextAnchor.UpperLeft,1.55f);
            y+=numberHeight+UNTheme.RowExtraGap;
            Label(width,ref y,status,Color.white,GameFont.Medium);
            if(raidNote!=null)Label(width,ref y,raidNote,Muted);
            Scale(width,ref y,goodwill);
            Section(width,ref y,"UNUI_CentralMissionSummary".Translate());
            var manager=UNMissionManager.Instance;
            var crime=UNCrimeMonitor.Instance;
            Pair(width,ref y,"UNUI_RegularMissions".Translate(),manager==null?"—":manager.ActiveCount+" / "+UNMissionPolicy.MaxActive,Blue);
            Pair(width,ref y,"UNUI_OptionalMissions".Translate(),manager==null?"—":manager.OptionalActiveCount.ToString(),Blue);
            Pair(width,ref y,"UNUI_CrimePoints".Translate(),crime==null?"—":crime.UnconsumedPoints+" / 100",
                crime==null?Muted:crime.UnconsumedPoints>=100?Red:crime.UnconsumedPoints>0?Amber:Green);
            Section(width,ref y,"UN_Central_Access".Translate());
            Permission(width,ref y,"UNUI_CentralBasic".Translate(),goodwill>=0,"0");
            Permission(width,ref y,"UNUI_CentralAdvanced".Translate(),goodwill>=50,"+50");
            Permission(width,ref y,"UN_C_Aid".Translate(),goodwill>=75 && un.PlayerRelationKind==FactionRelationKind.Ally,"+75 · "+"UN_Central_Alliance".Translate());
            Permission(width,ref y,"UN_Central_Elite".Translate(),goodwill>=80,"+80");
            Permission(width,ref y,"UN_Central_Manufacturing".Translate(),Authorization.Granted,"+100 · "+"UN_Central_15Days".Translate());
            if(goodwill==100 && !Authorization.Granted)
                Label(width,ref y,"UN_DaysLine".Translate(UNQuestDisplay.DaysTime(Authorization.Instance?.ProgressDays??0f)),Amber);
            if(Authorization.Granted)Label(width,ref y,"UN_Central_Permanent".Translate(),Green);
            Section(width,ref y,"UN_Central_ActiveMissions".Translate());
            Label(width,ref y,"UNUI_RadioRequired".Translate(),Blue);
            var active=Find.QuestManager.QuestsListForReading.Where(q=>q.State==QuestState.Ongoing&&
                UNQuestDisplay.Owns(q)&&UNQuestDisplay.CanOpen(q)).ToList();
            if(active.Count==0)Label(width,ref y,"UN_Central_NoMissions".Translate(),Muted);
            foreach(var quest in active)
                ActionButton(width,ref y,quest.name,()=>
                {
                    if(quest.State!=QuestState.Ongoing||!UNQuestDisplay.CanOpen(quest))return;
                    Close();
                    UNQuestDisplay.Open(quest);
                },tooltip:"UNUI_OpenQuestHint".Translate());
            Section(width,ref y,"UN_Central_Action".Translate());
            int count=problemCount;
            if(mixed)Pair(width,ref y,"UN_Central_MixedAction".Translate(),"−10",Red);
            if(count>0)Pair(width,ref y,"UN_Central_PrisonAction".Translate(count),problemTotal.ToString("+0;-0;0"),Red);
            if(!mixed && count==0)Label(width,ref y,"UN_Central_NoPrisonAction".Translate(),Green);
            var pollution=UNPollutionMonitor.Instance;
            int environmentalPenalty=ModsConfig.BiotechActive&&pollution!=null?pollution.AssessmentPenalty:0;
            if(environmentalPenalty>0)
                Pair(width,ref y,"UN_Central_EnvironmentAction".Translate(),(-environmentalPenalty).ToString(),Red);
            var monitor=PrisonMonitor.Instance;
            if(monitor!=null)
            {
                Pair(width,ref y,"UN_Central_Next".Translate(),UNQuestDisplay.DaysTime(monitor.NextAssessmentDays));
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
            Section(width,ref y,"UN_Central_Leadership".Translate());
            var ultimatum=UNUltimatum.Instance;
            if(ultimatum!=null)
            {
                // The live quest contains the full deadline and pickup progress; do not duplicate it here.
                if(ultimatum.Active?.quest is Quest accountability&&UNQuestDisplay.CanOpen(accountability))
                    Label(width,ref y,"UNUI_AccountabilityQuestHint".Translate(),Amber);
                else Label(width,ref y,ultimatum.StatusText,ultimatum.HasActive?Amber:Muted);
                Label(width,ref y,ultimatum.AutomaticLeaderText,Muted);
            }
        }
        private void ActionButton(float width,ref float y,string label,Action action,bool primary=false,string tooltip=null)
        {
            float buttonWidth=width;
            float height=Math.Max(UNTheme.ButtonHeight,Height(label,buttonWidth-16)+10);
            var button=new Rect(0,y,buttonWidth,height);
            Record(button,()=>
            {
                if(!string.IsNullOrEmpty(tooltip))TooltipHandler.TipRegion(button,tooltip);
                if(UNWidgets.Button(button,label,primary:primary))action();
            });
            y+=height+UNTheme.RowExtraGap;
        }
        private static string Status(int goodwill)
        {
            return (goodwill<=-50?"UN_Central_StatusIntervention":goodwill<0?"UN_Central_StatusProbation":goodwill<50?"UN_Central_StatusCooperation":goodwill<80?"UN_Central_StatusTrusted":"UN_Central_StatusPartner").Translate();
        }
        private void Permission(float width,ref float y,string name,bool unlocked,string threshold)
        {
            Pair(width,ref y,(unlocked?"✓ ":"— ")+name,
                (unlocked?"UNUI_Unlocked":"UNUI_Locked").Translate().ToString()+" · "+"UN_Central_From".Translate(threshold),unlocked?Green:Muted);
        }
        private void Scale(float width,ref float y,int goodwill)
        {
            if(width<150)return; // numeric status above remains readable at very small widths
            y+=UNTheme.Gap;float x=18,w=width-36;
            Color[] colors={Red,Amber,Blue,Green};
            for(int i=0;i<4;i++)DrawFill(new Rect(x+i*w/4,y,w/4-1,12),colors[i]);
            float position=x+(Mathf.Clamp(goodwill,-100,100)+100)/200f*w;
            DrawFill(new Rect(position-1.5f,y-7,3,26),UNTheme.Foreground);
            y+=21;
            for(int i=0;i<5;i++)
            {
                if(width<250&&i%2!=0)continue;
                float tickX=Mathf.Clamp(x+i*w/4-25,0,Math.Max(0,width-50));
                DrawLabel(new Rect(tickX,y,50,22),(i*50-100).ToString("+0;-0;0"),Muted,GameFont.Small,TextAnchor.UpperCenter);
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
        private void Bar(float width,ref float y,string label,float fraction,Color color)
        {
            fraction=Mathf.Clamp01(fraction);
            float labelWidth=width*0.28f;
            float height=Math.Max(26,Height(label,labelWidth));
            DrawLabel(new Rect(0,y,labelWidth,height),label);
            float x=labelWidth+8,w=Math.Max(1,width-x-60);
            DrawProgress(new Rect(x,y+4,w,16),fraction,color);
            DrawLabel(new Rect(width-55,y,55,height),fraction.ToStringPercent(),UNTheme.Foreground,GameFont.Small,TextAnchor.UpperRight);
            y+=height+6;
        }
        private void History(float width,ref float y)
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
                float height=Math.Max(28,Height(entries[i],width-16))+14;
                if(i%2==0)DrawFill(new Rect(0,y,width,height),UNTheme.Panel);
                DrawLabel(new Rect(8,y+7,width-16,height-14),entries[i]);y+=height+4;
            }
        }
        private void Rules(float width,ref float y)
        {
            foreach(string key in new[]{"UN029_PrisonRules","UN029_RecoveryRules","UN_Central_ActivityRules","UNCrime_Rules","UN_Central_AccessRules","UN_Central_InterventionRules"})
            {
                bool first=true;
                foreach(var line in key.Translate().ToString().Split('\n'))
                {
                    if(string.IsNullOrWhiteSpace(line)){y+=7;continue;}
                    if(!line.Contains("|")){Label(width,ref y,line,first?Blue:Color.white,first?GameFont.Medium:GameFont.Small);first=false;continue;}
                    first=false;
                    var cells=line.Split('|');float x=0;
                    if(width<340||cells.Length>3){Label(width,ref y,string.Join(" · ",cells));continue;}
                    float[] fractions=cells.Length==3?new[]{0.48f,0.22f,0.30f}:new[]{0.42f,0.58f};
                    float height=0;
                    for(int i=0;i<cells.Length;i++)height=Math.Max(height,Height(cells[i],width*fractions[i]-16));
                    height+=18;
                    DrawFill(new Rect(0,y+height-1,width,1),UNTheme.SubtleBorder);
                    for(int i=0;i<cells.Length;i++)
                    {
                        float cw=width*fractions[i];
                        DrawLabel(new Rect(x+8,y+7,Math.Max(1,cw-16),height-14),cells[i]);x+=cw;
                    }
                    y+=height+2;
                }
                y+=UNTheme.SectionGap;
            }
        }
    }
}

