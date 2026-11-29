using System;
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
        public static readonly Color SubtleBorder=new Color32(100,127,150,255);
        public static readonly Color Active=new Color32(131,232,247,255);
        // Readable blue-grey UN palette; use light text and reserve cyan mainly for accents.
        public static readonly Color Info=new Color32(157,214,255,255);
        public static readonly Color Foreground=new Color32(255,255,255,255);
        public static readonly Color Muted=new Color32(214,228,239,255);
        public static readonly Color Disabled=new Color32(184,198,211,255);
        public static readonly Color Success=new Color32(169,233,185,255);
        public static readonly Color Warning=new Color32(255,224,154,255);
        public static readonly Color Critical=new Color32(255,192,195,255);
        public const float Gap=8f, Padding=12f, ButtonHeight=36f, HeaderHeight=72f;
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
                if(hovered)fill=Color.Lerp(fill,UNTheme.Info,0.06f);
                Fill(rect,fill);Frame(rect,selected||hovered?UNTheme.Active:UNTheme.Border);
                if(selected)Fill(new Rect(rect.x+1,rect.yMax-3,Math.Max(0,rect.width-2),2),UNTheme.Active);
                GUI.color=UNTheme.Foreground;
                if(!enabled){Label(rect,label,UNTheme.Disabled,GameFont.Small,TextAnchor.MiddleCenter);return false;}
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
            Label(new Rect(left,rect.y+37,w,31),subtitle,UNTheme.Muted,GameFont.Small);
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
