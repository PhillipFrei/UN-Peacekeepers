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

    // Both entry points share native controls and give each view its own scroll position.
    internal sealed class UNSettingsView
    {
        private Vector2 scroll;

        private static void Label(float width,ref float y,string text,Color color,GameFont font=GameFont.Small)
        {
            float height=UNWidgets.Height(text,width,font);
            UNWidgets.Label(new Rect(0,y,width,height),text,color,font);
            y+=height+UNTheme.RowExtraGap;
        }

        private static float Slider(float width,ref float y,string group,string key,string explanation,float value)
        {
            Label(width,ref y,group,UNTheme.Info,GameFont.Medium);
            Label(width,ref y,key.Translate((value*100f).ToString("0")),Color.white);
            float next=UNWidgets.Slider(new Rect(0,y,width,28),value,0.25f,5f);
            y+=28+UNTheme.RowExtraGap;
            Label(width,ref y,explanation,UNTheme.Muted);
            y+=UNTheme.SectionGap-UNTheme.RowExtraGap;
            return Mathf.Clamp(Mathf.Round(next*20f)/20f,0.25f,5f);
        }

        private static float SliderHeight(float width,string group,string title,string explanation)
            =>UNWidgets.Height(group,width,GameFont.Medium)+UNWidgets.Height(title,width)+UNWidgets.Height(explanation,width)+
                28+3*UNTheme.RowExtraGap+UNTheme.SectionGap;

        private static float CheckHeight(string label,float width)=>Math.Max(30,UNWidgets.Height(label,width-32));
        private static float CheckGroupHeight(string label,string explanation,float width)
            =>CheckHeight(label,width)+UNTheme.RowExtraGap+UNWidgets.Height(explanation,width)+UNTheme.RowExtraGap+UNTheme.ParagraphGap;

        private static void Check(float width,ref float y,string label,string explanation,ref bool value)
        {
            float height=CheckHeight(label,width);
            Widgets.CheckboxLabeled(new Rect(0,y,width,height),"",ref value);
            UNWidgets.Label(new Rect(0,y,Math.Max(1,width-32),height),label,Color.white,GameFont.Small,TextAnchor.MiddleLeft);
            y+=height+UNTheme.RowExtraGap;
            Label(width,ref y,explanation,UNTheme.Muted);
            y+=UNTheme.ParagraphGap;
        }

        public void Draw(Rect rect,UNSettings settings)
        {
            if(settings==null)return;
            using(new UNTheme.Scope())
            {
                UNWidgets.Fill(rect,UNTheme.Window);
                float left=rect.x+UNTheme.Padding,outerWidth=Math.Max(1f,rect.width-2*UNTheme.Padding);
                float yTitle=rect.y+UNTheme.Padding;
                float titleHeight=UNWidgets.Title(left,yTitle,outerWidth,"UNUI_SettingsTitle".Translate());
                float top=yTitle+titleHeight+UNTheme.ParagraphGap;
                var viewport=new Rect(left,top,outerWidth,Math.Max(1,rect.yMax-top-UNTheme.Padding));
                float width=Math.Max(1,viewport.width-22);
                string intervention="UNUI_InterventionGroup".Translate();
                string attackInfo="UN_Settings_Desc".Translate();
                string missions="UNUI_DifficultyGroup".Translate();
                string difficultyInfo="UNM_DifficultyInfo".Translate();
                string notices="UNN_SettingsTitle".Translate();
                string offers="UNN_SettingsOffers".Translate(),letters="UNN_SettingsLetters".Translate(),progress="UNN_SettingsProgress".Translate();
                string note="UNN_SettingsNoticeInfo".Translate();
                string offerInfo="UNUI_SettingsOfferInfo".Translate(),letterInfo="UNUI_SettingsLetterInfo".Translate(),
                    progressInfo="UNUI_SettingsProgressInfo".Translate();
                string reset="UN_Settings_Reset".Translate();
                float resetHeight=Math.Max(UNTheme.ButtonHeight,UNWidgets.Height(reset,width-12)+10);
                float total=SliderHeight(width,missions,"UNM_Difficulty".Translate((UNMod.MissionDifficulty*100f).ToString("0")),difficultyInfo)+
                    SliderHeight(width,intervention,"UN_Settings_Strength".Translate((UNMod.Strength*100f).ToString("0")),attackInfo)+
                    UNWidgets.Height(notices,width,GameFont.Medium)+CheckGroupHeight(offers,offerInfo,width)+CheckGroupHeight(letters,letterInfo,width)+
                    CheckGroupHeight(progress,progressInfo,width)+UNWidgets.Height(note,width)+2*UNTheme.RowExtraGap+UNTheme.ParagraphGap+resetHeight;
                Widgets.BeginScrollView(viewport,ref scroll,new Rect(0,0,width,Math.Max(total,viewport.height)));
                try
                {
                    float y=0;
                    settings.missionDifficulty=Slider(width,ref y,missions,"UNM_Difficulty",difficultyInfo,UNMod.MissionDifficulty);
                    settings.raidStrength=Slider(width,ref y,intervention,"UN_Settings_Strength",attackInfo,UNMod.Strength);
                    Label(width,ref y,notices,UNTheme.Info,GameFont.Medium);
                    Check(width,ref y,offers,offerInfo,ref settings.supplementalOffers);
                    Check(width,ref y,letters,letterInfo,ref settings.supplementalLetters);
                    Check(width,ref y,progress,progressInfo,ref settings.progressNotices);
                    Label(width,ref y,note,UNTheme.Muted);
                    y+=UNTheme.ParagraphGap;
                    if(UNWidgets.Button(new Rect(0,y,width,resetHeight),reset))
                    {
                        settings.raidStrength=1f;
                        settings.missionDifficulty=1f;
                        settings.supplementalOffers=true;
                        settings.supplementalLetters=true;
                        settings.progressNotices=true;
                    }
                }
                finally{Widgets.EndScrollView();}
            }
        }
    }
}
