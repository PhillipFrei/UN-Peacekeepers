using System;
using System.Text.RegularExpressions;
using System.Linq;
using UnityEngine;
using Verse;

namespace UNPeacekeepers
{
    // UN-owned presentation only. No Harmony patches or global skin changes.
    internal static class UNTheme
    {
        public static readonly Color Window=new Color32(37,54,70,255);
        public static readonly Color Panel=new Color32(53,75,96,255);
        public static readonly Color Primary=new Color32(50,108,157,255);
        public static readonly Color Border=new Color32(120,150,175,255);
        public static readonly Color SubtleBorder=new Color32(72,96,119,255);
        public static readonly Color Active=new Color32(131,232,247,255);
        // Readable blue-grey UN palette; use light text and reserve cyan mainly for accents.
        public static readonly Color Info=new Color32(157,214,255,255);
        public static readonly Color Foreground=new Color32(229,233,239,255);
        public static readonly Color Muted=new Color32(214,228,239,255);
        public static readonly Color Disabled=new Color32(184,198,211,255);
        public static readonly Color Success=new Color32(169,233,185,255);
        public static readonly Color Warning=new Color32(255,224,154,255);
        public static readonly Color Critical=new Color32(255,192,195,255);
        public const float Gap=8f, Padding=16f, ButtonHeight=40f, RowExtraGap=6f, ParagraphGap=12f, SectionGap=24f;
        private static Texture2D emblem;
        private static bool emblemLoaded;
        internal static Texture2D Emblem
        {
            get
            {
                if(!emblemLoaded)
                {
                    emblem=ContentFinder<Texture2D>.Get("UN/Emblem",false);
                    emblemLoaded=true;
                }
                return emblem;
            }
        }

        // Every drawing entry point can scope GUI changes, including exceptional exits.
        internal sealed class Scope:IDisposable
        {
            readonly Color color=GUI.color,background=GUI.backgroundColor,content=GUI.contentColor;
            readonly GameFont font=Text.Font;
            readonly TextAnchor anchor=Text.Anchor;
            readonly bool wrap=Text.WordWrap;
            public Scope(){GUI.color=Color.white;GUI.backgroundColor=Color.white;GUI.contentColor=Color.white;Text.Font=GameFont.Small;Text.Anchor=TextAnchor.UpperLeft;Text.WordWrap=true;}
            public void Dispose(){GUI.color=color;GUI.backgroundColor=background;GUI.contentColor=content;Text.Font=font;Text.Anchor=anchor;Text.WordWrap=wrap;}
        }
    }

    internal static class UNWidgets
    {
        public static void Fill(Rect rect,Color color)
        {
            if(rect.width<=0||rect.height<=0)return;
            using(new UNTheme.Scope())Widgets.DrawBoxSolid(rect,color);
        }
        public static void Frame(Rect rect,Color color)
        {
            if(rect.width<2||rect.height<2)return;
            Fill(new Rect(rect.x,rect.y,rect.width,1),color);
            Fill(new Rect(rect.x,rect.yMax-1,rect.width,1),color);
            Fill(new Rect(rect.x,rect.y,1,rect.height),color);
            Fill(new Rect(rect.xMax-1,rect.y,1,rect.height),color);
        }
        // Do not mutate RimWorld's shared Text.CurFontStyle. Its native labels can be
        // tinted by the surrounding GUI and do not provide the required rich-text styling.
        static readonly GUIStyle[] richStyles=new GUIStyle[3];
        static readonly GUIStyle[] sourceStyles=new GUIStyle[3];
        static readonly Regex headingPattern=new Regex(@"\A<color=#(?:9DD6FF|FFE09A)>([^<>\n]+)</color>\z",RegexOptions.IgnoreCase|RegexOptions.CultureInvariant);
        static readonly Regex colorStart=new Regex(@"<color=",RegexOptions.IgnoreCase|RegexOptions.CultureInvariant);
        static readonly Regex colorEnd=new Regex(@"</color>",RegexOptions.IgnoreCase|RegexOptions.CultureInvariant);
        static GUIStyle RichStyle(GameFont font,TextAnchor anchor,Color color,float scale)
        {
            Text.Font=font;
            var native=Text.CurFontStyle;
            int index=(int)font;
            if(richStyles[index]==null||sourceStyles[index]!=native)
            {
                sourceStyles[index]=native;
                richStyles[index]=new GUIStyle(native);
            }
            var style=richStyles[index];
            style.font=native.font;
            int size=native.fontSize>0?native.fontSize:(native.font!=null?native.font.fontSize:16);
            style.fontSize=Math.Max(1,Mathf.RoundToInt(size*scale));
            style.fontStyle=scale>1.1f?FontStyle.Bold:native.fontStyle;
            style.richText=true;
            style.wordWrap=true;
            style.alignment=anchor;
            style.normal.textColor=color;
            return style;
        }
        static string Resolved(string text)=>((TaggedString)(text??"")).Resolve()??"";
        public static float Height(string label,float width,GameFont font=GameFont.Small,float scale=1f)
        {
            using(new UNTheme.Scope())
                return Mathf.Ceil(RichStyle(font,TextAnchor.UpperLeft,Color.white,scale)
                    .CalcHeight(new GUIContent(Resolved(label)),Math.Max(1f,width)));
        }
        public static void Label(Rect rect,string label,Color? color=null,GameFont font=GameFont.Small,TextAnchor anchor=TextAnchor.UpperLeft,float scale=1f)
        {
            if(rect.width<=0||rect.height<=0)return;
            using(new UNTheme.Scope())
                GUI.Label(rect,Resolved(label),RichStyle(font,anchor,color??Color.white,scale));
        }

        // Measure and draw with identical font/style/line breaks. Only semantic full-line
        // section tags become Medium headings. Never split a multiline color span.
        internal static float LayoutBody(string text,float x,float y,float width,bool draw,float rowGap=UNTheme.RowExtraGap)
        {
            float top=y;string resolved=Resolved(text).Replace("\r\n","\n").Replace('\r','\n');
            var rows=resolved.Split('\n');
            if(rows.Length>1&&rows.Any(row=>colorStart.Matches(row).Count!=colorEnd.Matches(row).Count))
            {
                float h=Height(resolved,width);
                if(draw)Label(new Rect(x,y,width,h),resolved);
                return h;
            }
            bool first=true,blank=false,previousHeading=false;
            foreach(string line in rows)
            {
                if(string.IsNullOrWhiteSpace(line)){blank=true;continue;}
                bool heading=headingPattern.IsMatch(line.Trim());
                if(!first)y+=heading?(blank?UNTheme.SectionGap:UNTheme.ParagraphGap):
                    blank?UNTheme.ParagraphGap:previousHeading?UNTheme.Gap:rowGap;
                var font=heading?GameFont.Medium:GameFont.Small;
                float height=Height(line,width,font);
                if(draw)Label(new Rect(x,y,width,height),line,null,font);
                y+=height;first=false;blank=false;previousHeading=heading;
            }
            return y-top;
        }

        // Draw text ourselves (centred, high contrast, wrapped); use native input,
        // hover sound and click handling on the same full rectangle.
        public static bool Button(Rect rect,string label,bool selected=false,bool primary=false,bool enabled=true)
        {
            using(new UNTheme.Scope())
            {
                bool hovered=enabled&&Mouse.IsOver(rect);
                Color fill=!enabled?UNTheme.Panel:selected||primary?UNTheme.Primary:UNTheme.Panel;
                if(hovered)fill=Color.Lerp(fill,UNTheme.Info,0.07f);
                Fill(rect,fill);Frame(rect,selected||hovered?UNTheme.Active:UNTheme.Border);
                if(selected)Fill(new Rect(rect.x+1,rect.yMax-3,Math.Max(0,rect.width-2),2),UNTheme.Active);
                Label(new Rect(rect.x+6,rect.y+4,Math.Max(1,rect.width-12),Math.Max(1,rect.height-8)),
                    label,enabled?Color.white:UNTheme.Disabled,GameFont.Small,TextAnchor.MiddleCenter);
                return enabled&&Widgets.ButtonText(rect,"",false,true,true,TextAnchor.MiddleCenter);
            }
        }
        internal static float TitleHeight(float width,string title)
        {
            bool icon=width>=220&&UNTheme.Emblem!=null;
            return Math.Max(icon?44:0,Height(title,width-(icon?44+UNTheme.Gap:0),GameFont.Medium,1.12f));
        }
        public static float Title(float x,float y,float width,string title)
        {
            var icon=width>=220?UNTheme.Emblem:null;
            float offset=icon==null?0:44+UNTheme.Gap;
            float textHeight=Height(title,width-offset,GameFont.Medium,1.12f);
            float height=Math.Max(icon==null?0:44,textHeight);
            if(icon!=null)
                using(new UNTheme.Scope())GUI.DrawTexture(new Rect(x,y+(height-44)/2,44,44),icon,ScaleMode.ScaleToFit);
            Label(new Rect(x+offset,y+(height-textHeight)/2,width-offset,textHeight),title,Color.white,GameFont.Medium,TextAnchor.UpperLeft,1.12f);
            return height;
        }
        public static string ColorText(string text,Color color)=>"<color=#"+ColorUtility.ToHtmlStringRGB(color)+">"+text+"</color>";
        public static string AccentText(string text)=>ColorText(text,UNTheme.Info);
        public static float Slider(Rect rect,float value,float minimum,float maximum)
        {
            using(new UNTheme.Scope())
            {
                GUI.color=UNTheme.Foreground;
                return Widgets.HorizontalSlider(rect,value,minimum,maximum);
            }
        }
        public static void Progress(Rect rect,float fraction,Color color)
        {
            Fill(rect,UNTheme.Window);Frame(rect,UNTheme.SubtleBorder);
            Fill(new Rect(rect.x+1,rect.y+1,Math.Max(0,rect.width-2)*Mathf.Clamp01(fraction),Math.Max(0,rect.height-2)),color);
        }
    }
}
