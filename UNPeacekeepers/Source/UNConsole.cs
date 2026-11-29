using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace UNPeacekeepers
{
    public sealed class CompProperties_UNConsole : CompProperties
    { public CompProperties_UNConsole(){compClass=typeof(CompUNConsole);} }
    public sealed class CompUNConsole : ThingComp
    {
        public override IEnumerable<Gizmo> CompGetGizmosExtra()
        {
            if(!(parent is Building_CommsConsole) || parent.Faction!=Faction.OfPlayer)yield break;
            // This local dashboard is intentionally independent of power and negotiator jobs.
            yield return new Command_Action
            {
                groupable=true,
                defaultLabel="UN_Central_Title".Translate(),
                defaultDesc="UN_Central_ConsoleDescription".Translate(),
                icon=UNActionIcons.Radio,
                action=UNCentralWindow.Open
            };
        }
    }
    public sealed class Dialog_UNSettings:Window
    {
        readonly UNSettingsView settingsView=new UNSettingsView();
        public override Vector2 InitialSize=>new Vector2(Mathf.Min(720f,UI.screenWidth-80f),Mathf.Min(720f,UI.screenHeight-100f));
        public Dialog_UNSettings(){doCloseX=true;doCloseButton=true;absorbInputAroundWindow=true;}
        public override void DoWindowContents(Rect rect)
        {
            UNMod.Instance?.DrawDirectSettings(new Rect(rect.x,rect.y,rect.width,Mathf.Max(1f,rect.height-44)),settingsView);
        }
        public override void PostClose(){UNMod.Instance?.WriteSettings();base.PostClose();}
    }
}
