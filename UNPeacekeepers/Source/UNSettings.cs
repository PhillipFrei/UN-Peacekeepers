using System;
using UnityEngine;
using Verse;

namespace UNPeacekeepers
{
    public sealed class UNSettings : ModSettings
    {
        public float raidStrength=1f;
        public float missionDifficulty=1f;
        public bool supplementalOffers=true;
        public bool supplementalLetters=true;
        public bool progressNotices=true;
        public override void ExposeData()
        {
            Scribe_Values.Look(ref raidStrength,"unRaidStrength",1f);
            if(float.IsNaN(raidStrength)||float.IsInfinity(raidStrength))raidStrength=1f;
            raidStrength=Mathf.Clamp(raidStrength,0.25f,5f);
            Scribe_Values.Look(ref missionDifficulty,"unMissionDifficulty",1f);
            if(float.IsNaN(missionDifficulty)||float.IsInfinity(missionDifficulty))missionDifficulty=1f;
            missionDifficulty=Mathf.Clamp(missionDifficulty,0.25f,5f);
            Scribe_Values.Look(ref supplementalOffers,"unSupplementalOffers",true);
            Scribe_Values.Look(ref supplementalLetters,"unSupplementalLetters",true);
            Scribe_Values.Look(ref progressNotices,"unProgressNotices",true);
            base.ExposeData();
        }
    }
    public sealed class UNMod : Mod
    {
        private static UNSettings settings;
        public static UNMod Instance { get; private set; }
        public UNMod(ModContentPack content):base(content) { Instance=this; settings=GetSettings<UNSettings>(); }
        public static float Strength => settings==null ? 1f : Mathf.Clamp(settings.raidStrength,0.25f,5f);
        public static float MissionDifficulty => settings==null?1f:Mathf.Clamp(settings.missionDifficulty,0.25f,5f);
        public static bool SupplementalOffers => settings?.supplementalOffers??true;
        public static bool SupplementalLetters => settings?.supplementalLetters??true;
        public static bool ProgressNotices => settings?.progressNotices??true;
        public override string SettingsCategory() => "UN Peacekeepers";
        readonly UNSettingsView settingsView=new UNSettingsView();
        public override void DoSettingsWindowContents(Rect rect)=>settingsView.Draw(rect,settings);
        internal void DrawDirectSettings(Rect rect,UNSettingsView view)=>view.Draw(rect,settings);
    }

    // Same controls and storage in both entry points; each view owns its scroll position.
    internal sealed class UNSettingsView
    {
        Vector2 scroll;
        static float HeadingHeight(string title,float width)=>Math.Max(34,UNWidgets.Height(title,width-20,GameFont.Medium)+12);
        static void Heading(float width,ref float y,string title)
        {
            float h=HeadingHeight(title,width);
            UNWidgets.Panel(new Rect(0,y,width,h));
            UNWidgets.Fill(new Rect(0,y,3,h),UNTheme.Info);
            UNWidgets.Label(new Rect(10,y+6,width-20,h-12),title,UNTheme.Foreground,GameFont.Medium);
            y+=h+UNTheme.Gap;
        }
        static float SliderHeight(string title,string description,float width)
            =>Math.Max(26,UNWidgets.Height(title,width-24))+38+UNWidgets.Height(description,width-24)+24;
        static float Slider(float width,ref float y,string title,string description,float value)
        {
            float h=SliderHeight(title,description,width);
            UNWidgets.Panel(new Rect(0,y,width,h));
            float top=y+10,inner=width-24;
            float titleHeight=Math.Max(26,UNWidgets.Height(title,inner));
            UNWidgets.Label(new Rect(12,top,inner,titleHeight),title,UNTheme.Foreground);
            top+=titleHeight;
            float next=UNWidgets.Slider(new Rect(12,top+3,inner,26),value,0.25f,5f);
            top+=38;
            UNWidgets.Label(new Rect(12,top,inner,h-(top-y)-8),description,UNTheme.Muted);
            y+=h+UNTheme.Gap;
            return next;
        }
        static float CheckHeight(string label,float width)=>Math.Max(36,UNWidgets.Height(label,width-48)+12);
        static void Check(float width,ref float y,string label,ref bool value)
        {
            float h=CheckHeight(label,width);
            UNWidgets.Checkbox(new Rect(0,y,width,h),label,ref value);
            y+=h+UNTheme.Gap;
        }
        public void Draw(Rect rect,UNSettings settings)
        {
            if(settings==null)return;
            using(new UNTheme.Scope())
            {
                UNWidgets.Fill(rect,UNTheme.Window);
                float left=rect.x+8,outerWidth=Math.Max(1,rect.width-16);
                UNWidgets.Header(new Rect(left,rect.y+4,outerWidth,UNTheme.HeaderHeight),
                    "UNUI_SettingsTitle".Translate(),"UNUI_SettingsSubtitle".Translate());
                float top=rect.y+4+UNTheme.HeaderHeight+UNTheme.Gap;
                var viewport=new Rect(left,top,outerWidth,Math.Max(1,rect.yMax-top-8));
                float width=Math.Max(1,viewport.width-22);
                string attack="UN_Settings_Strength".Translate((UNMod.Strength*100f).ToString("0"));
                string attackInfo="UN_Settings_Desc".Translate();
                string difficulty="UNM_Difficulty".Translate((UNMod.MissionDifficulty*100f).ToString("0"));
                string difficultyInfo="UNM_DifficultyInfo".Translate();
                string group="UNUI_DifficultyGroup".Translate();
                string notices="UNN_SettingsTitle".Translate();
                string offers="UNN_SettingsOffers".Translate(),letters="UNN_SettingsLetters".Translate(),progress="UNN_SettingsProgress".Translate();
                string note="UNN_SettingsNoticeInfo".Translate();
                string reset="UN_Settings_Reset".Translate();
                float resetHeight=Math.Max(UNTheme.ButtonHeight,UNWidgets.Height(reset,width-16)+10);
                float total=HeadingHeight(group,width)+HeadingHeight(notices,width)+SliderHeight(attack,attackInfo,width)+
                    SliderHeight(difficulty,difficultyInfo,width)+CheckHeight(offers,width)+CheckHeight(letters,width)+
                    CheckHeight(progress,width)+UNWidgets.Height(note,width-16)+resetHeight+12*UNTheme.Gap+24;
                Widgets.BeginScrollView(viewport,ref scroll,new Rect(0,0,width,Math.Max(total,viewport.height)));
                try
                {
                    float y=0;
                    Heading(width,ref y,group);
                    float value=Slider(width,ref y,attack,attackInfo,UNMod.Strength);
                    settings.raidStrength=Mathf.Clamp(Mathf.Round(value*20f)/20f,0.25f,5f);
                    settings.missionDifficulty=Mathf.Round(Slider(width,ref y,difficulty,difficultyInfo,UNMod.MissionDifficulty)*20f)/20f;
                    Heading(width,ref y,notices);
                    Check(width,ref y,offers,ref settings.supplementalOffers);
                    Check(width,ref y,letters,ref settings.supplementalLetters);
                    Check(width,ref y,progress,ref settings.progressNotices);
                    float h=UNWidgets.Height(note,width-16)+16;
                    UNWidgets.Panel(new Rect(0,y,width,h));
                    UNWidgets.Label(new Rect(8,y+8,width-16,h-16),note,UNTheme.Muted);
                    y+=h+UNTheme.Gap;
                    if(UNWidgets.Button(new Rect(0,y,width,resetHeight),reset))
                    {settings.raidStrength=1f;settings.missionDifficulty=1f;settings.supplementalOffers=true;settings.supplementalLetters=true;settings.progressNotices=true;}
                }
                finally{Widgets.EndScrollView();}
            }
        }
    }
}
