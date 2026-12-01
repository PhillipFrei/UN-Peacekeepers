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
        private static readonly ConditionalWeakTable<Dialog_NodeTree,object> ConventionWindows=new ConditionalWeakTable<Dialog_NodeTree,object>();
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
                openingLetter=__instance;
                if(!filter)return;
                var available=__state.Targets?.targets.Where(target=>CameraJumper.CanJump(target)).ToList();
                __instance.lookTargets=available?.Count>0?new LookTargets(available):LookTargets.Invalid;
                if(!UNQuestDisplay.CanOpen(__instance.quest))__instance.quest=null;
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
                if(Nodes.TryGetValue(nodeRoot,out _)||
                   openingLetter!=null&&UNNotice.Owns(openingLetter)&&nodeRoot.text.RawText==openingLetter.Text.RawText)
                    Windows.GetOrCreateValue(__instance);
                if(openingLetter is UNConventionLetter)ConventionWindows.GetOrCreateValue(__instance);
            }
        }

        [HarmonyPatch(typeof(Dialog_NodeTree),"DrawNode")]
        private static class StyleContent
        {
            private static void Prefix(Dialog_NodeTree __instance,ref Rect rect)
            {
                if(!Windows.TryGetValue(__instance,out _)||rect.width<96||rect.height<176)return;
                UNWidgets.Fill(rect,UNTheme.Window);
                rect=rect.ContractedBy(UNTheme.Padding);
                if(ConventionWindows.TryGetValue(__instance,out _)&&UNTheme.Emblem!=null&&rect.height>220)
                {
                    using(new UNTheme.Scope())GUI.DrawTexture(new Rect(rect.x,rect.y,42,42),UNTheme.Emblem,ScaleMode.ScaleToFit);
                    rect.yMin+=42+UNTheme.Gap;
                }
            }
        }
    }
}
