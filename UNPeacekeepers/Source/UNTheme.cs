using System;
using UnityEngine;
using Verse;

namespace UNPeacekeepers
{
    // UN-owned presentation only. No Harmony patches or global skin changes.
    internal static class UNTheme
    {
        public static readonly Color Window=new Color32(9,15,24,255);
        public static readonly Color Panel=new Color32(21,35,51,255);
        public static readonly Color Primary=new Color32(33,76,135,255);
        public static readonly Color Border=new Color32(82,127,168,255);
        public static readonly Color SubtleBorder=new Color32(49,77,105,255);
        public static readonly Color Active=new Color32(53,231,245,255);
        // Keep the existing optional letter's blue as the informational accent.
        public static readonly Color Info=new Color(0.35f,0.65f,0.95f);
        public static readonly Color Foreground=new Color32(229,237,245,255);
        public static readonly Color Muted=new Color32(135,169,206,255);
        public static readonly Color Disabled=new Color32(82,96,108,255);
        public static readonly Color Success=new Color32(102,199,138,255);
        public static readonly Color Warning=new Color32(230,183,90,255);
        public static readonly Color Critical=new Color32(230,107,112,255);
        public const float Gap=8f, Padding=12f, ButtonHeight=32f, HeaderHeight=64f;
        private static Texture2D emblem;
        private static bool emblemLoaded;
        public static Texture2D Emblem
        {
            get
            {
                if(!emblemLoaded){emblemLoaded=true;emblem=ContentFinder<Texture2D>.Get("UN/Icon",false);}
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
        public static void Panel(Rect rect,Color? border=null)
        {
            Fill(rect,UNTheme.Panel);
            Frame(rect,border??UNTheme.SubtleBorder);
        }
        public static float Height(string label,float width,GameFont font=GameFont.Small)
        {
            using(new UNTheme.Scope()){Text.Font=font;return Text.CalcHeight(label,Math.Max(1f,width));}
        }
        public static void Label(Rect rect,string label,Color? color=null,GameFont font=GameFont.Small,TextAnchor anchor=TextAnchor.UpperLeft)
        {
            using(new UNTheme.Scope())
            {
                Text.Font=font;Text.Anchor=anchor;GUI.color=color??UNTheme.Foreground;
                Widgets.Label(rect,label);
            }
        }
        // Native input and sounds remain in charge; only the UN-owned button surface is drawn here.
        public static bool Button(Rect rect,string label,bool selected=false,bool primary=false,bool enabled=true)
        {
            using(new UNTheme.Scope())
            {
                bool hovered=enabled&&Mouse.IsOver(rect);
                Color fill=!enabled?UNTheme.Panel:selected||primary?UNTheme.Primary:UNTheme.Panel;
                if(hovered)fill=Color.Lerp(fill,UNTheme.Info,0.18f);
                Fill(rect,fill);Frame(rect,selected||hovered?UNTheme.Active:UNTheme.Border);
                if(selected)Fill(new Rect(rect.x+1,rect.yMax-3,Math.Max(0,rect.width-2),2),UNTheme.Active);
                GUI.color=!enabled?UNTheme.Muted:selected?UNTheme.Active:UNTheme.Foreground;
                if(!enabled){Label(rect,label,UNTheme.Muted,GameFont.Small,TextAnchor.MiddleCenter);return false;}
                return Widgets.ButtonText(rect,label,false);
            }
        }
        public static void Header(Rect rect,string title,string subtitle)
        {
            Panel(rect,UNTheme.Border);
            Fill(new Rect(rect.x+1,rect.y+1,3,rect.height-2),UNTheme.Info);
            var icon=UNTheme.Emblem;
            float left=rect.x+UNTheme.Padding;
            if(icon!=null&&rect.width>=220)
            {
                using(new UNTheme.Scope())GUI.DrawTexture(new Rect(left,rect.y+10,44,44),icon,ScaleMode.ScaleToFit);
                left+=52;
            }
            float w=Math.Max(1,rect.xMax-left-12);
            Label(new Rect(left,rect.y+7,w,28),title,UNTheme.Foreground,GameFont.Medium);
            Label(new Rect(left,rect.y+34,w,26),subtitle,UNTheme.Muted,GameFont.Small);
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
        public static void Checkbox(Rect rect,string label,ref bool value)
        {
            using(new UNTheme.Scope())
            {
                Panel(rect);
                GUI.color=UNTheme.Foreground;
                Widgets.CheckboxLabeled(new Rect(rect.x+8,rect.y+4,Math.Max(1f,rect.width-16),Math.Max(1f,rect.height-8)),label,ref value);
            }
        }
        public static void Progress(Rect rect,float fraction,Color color)
        {
            Fill(rect,UNTheme.Window);Frame(rect,UNTheme.SubtleBorder);
            Fill(new Rect(rect.x+1,rect.y+1,Math.Max(0,rect.width-2)*Mathf.Clamp01(fraction),Math.Max(0,rect.height-2)),color);
        }
    }
}
