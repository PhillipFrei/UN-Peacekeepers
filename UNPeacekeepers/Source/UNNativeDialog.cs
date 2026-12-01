using System.Linq;
using System.Runtime.CompilerServices;
using RimWorld;
using HarmonyLib;
using UnityEngine;
using Verse;

namespace UNPeacekeepers
{
    // Attach the palette to individual native dialogs. Do not change their layout or choices.
    internal static class UNNativeDialog
    {
        private static readonly ConditionalWeakTable<DiaNode,object> Nodes=new ConditionalWeakTable<DiaNode,object>();
        private static readonly ConditionalWeakTable<Dialog_NodeTree,object> Windows=new ConditionalWeakTable<Dialog_NodeTree,object>();
        private static readonly ConditionalWeakTable<Dialog_NodeTree,ChoiceLetter> LetterWindows=new ConditionalWeakTable<Dialog_NodeTree,ChoiceLetter>();
        private static ChoiceLetter openingLetter;

        internal static DiaNode Style(DiaNode node)
        {
            Nodes.GetOrCreateValue(node);
            return node;
        }

        [HarmonyPatch(typeof(ChoiceLetter),nameof(ChoiceLetter.OpenLetter))]
        private static class LetterScope
        {
            private static void Prefix(ChoiceLetter __instance,out (ChoiceLetter Previous,LookTargets Targets,Quest Quest,bool Filter) __state)
            {
                bool filter=__instance is StandardLetter&&UNNotice.Owns(__instance);
                __state=(openingLetter,__instance.lookTargets,__instance.quest,filter);
                openingLetter=UNNotice.Owns(__instance)?__instance:null;
                if(!filter)return;
                try{__instance.lookTargets=UNNotice.QuestTargets(__instance.quest,__state.Targets);}
                catch(System.Exception ex)
                {
                    __instance.lookTargets=LookTargets.Invalid;
                    Log.WarningOnce("[UN Peacekeepers] Native letter navigation unavailable: "+ex,83197036);
                }
                try{if(!UNQuestDisplay.CanOpen(__instance.quest))__instance.quest=null;}
                catch(System.Exception ex)
                {
                    __instance.quest=null;
                    Log.WarningOnce("[UN Peacekeepers] Native letter quest link unavailable: "+ex,83197037);
                }
            }

            private static void Finalizer(ChoiceLetter __instance,(ChoiceLetter Previous,LookTargets Targets,Quest Quest,bool Filter) __state)
            {
                if(__state.Filter)
                {
                    __instance.lookTargets=__state.Targets;
                    __instance.quest=__state.Quest;
                }
                openingLetter=__state.Previous;
            }
        }

        [HarmonyPatch(typeof(Dialog_NodeTree),MethodType.Constructor,
            new[]{typeof(DiaNode),typeof(bool),typeof(bool),typeof(string)})]
        private static class StyleWindow
        {
            private static void Postfix(Dialog_NodeTree __instance,DiaNode nodeRoot)
            {
                if(Nodes.TryGetValue(nodeRoot,out _))Windows.GetOrCreateValue(__instance);
                if(openingLetter==null||nodeRoot.text.RawText!=openingLetter.Text.RawText)return;
                // The exact native letter dialog, not another window opened by a mod.
                Windows.GetOrCreateValue(__instance);
                LetterWindows.Add(__instance,openingLetter);
                string body=UNNotice.DisplayBody(nodeRoot.text.RawText);
                if(body!=nodeRoot.text.RawText)nodeRoot.text=body;
            }
        }

        [HarmonyPatch(typeof(Dialog_NodeTree),"DrawNode")]
        private static class StyleContent
        {
            private static void Prefix(Dialog_NodeTree __instance,ref Rect rect)
            {
                if(!Windows.TryGetValue(__instance,out _)||rect.width<96||rect.height<176)return;
                UNWidgets.Fill(rect,UNTheme.Window);
                // Respect the original native content bounds on tight/small dialogs.
                // Only reserve a decorative header if measured text and native actions have room.
                if(!LetterWindows.TryGetValue(__instance,out var letter))
                {
                    // Radio and linked native nodes may be longer than the original greeting.
                    // Keep the full native content bounds rather than reducing scroll/action space.
                    return;
                }
                float contentWidth=rect.width-2*UNTheme.Padding;
                if(contentWidth<128)return;
                float bodyHeight=UNWidgets.Height(UNNotice.DisplayBody(letter.Text.RawText),contentWidth);
                float choiceReserve=letter is UNConventionLetter||letter is UNSupplementLetter?180f:120f;
                if(rect.height<bodyHeight+choiceReserve+2*UNTheme.Padding)return;
                rect=rect.ContractedBy(UNTheme.Padding);
                if(UNNotice.Important(letter)&&UNTheme.Emblem!=null&&
                    rect.height>=bodyHeight+choiceReserve+36+UNTheme.ParagraphGap)
                {
                    using(new UNTheme.Scope())GUI.DrawTexture(new Rect(rect.x,rect.y,36,36),UNTheme.Emblem,ScaleMode.ScaleToFit);
                    UNWidgets.Fill(new Rect(rect.x+36+UNTheme.Gap,rect.y+18,
                        Mathf.Max(0,rect.width-36-UNTheme.Gap),1),UNNotice.Accent(letter));
                    rect.yMin+=36+UNTheme.ParagraphGap;
                }
            }
        }
    }
}
