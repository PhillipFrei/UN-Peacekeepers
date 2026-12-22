using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using RimWorld;
using HarmonyLib;
using UnityEngine;
using Verse;

namespace UNPeacekeepers
{
    // Replace only the content of positively identified UN native dialogs. Keep the Window,
    // DiaNode, DiaOption activation, letter stack, archive and pause native. AP38 replaces only the UN radio opening sound.
    internal static class UNNativeDialog
    {
        private static readonly ConditionalWeakTable<DiaNode,object> Nodes=new ConditionalWeakTable<DiaNode,object>();
        private static readonly ConditionalWeakTable<DiaNode,object> RadioRoots=new ConditionalWeakTable<DiaNode,object>();
        private static readonly ConditionalWeakTable<Dialog_NodeTree,object> Windows=new ConditionalWeakTable<Dialog_NodeTree,object>();
        private static readonly ConditionalWeakTable<Dialog_NodeTree,ChoiceLetter> LetterWindows=new ConditionalWeakTable<Dialog_NodeTree,ChoiceLetter>();
        private static ChoiceLetter openingLetter;

        internal static DiaNode Style(DiaNode node)
        {
            Nodes.GetOrCreateValue(node);
            return node;
        }

        internal static void StyleRadio(DiaNode node)
        {
            Style(node);
            RadioRoots.GetOrCreateValue(node);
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
                // Replace only this UN radio window's opening cue. Native Window
                // lifecycle plays it once, never during repaint or node navigation.
                if(RadioRoots.TryGetValue(nodeRoot,out _)&&UNSoundEvents.Get(UNSoundEvents.Radio) is SoundDef radio)
                    __instance.soundAppear=radio;
                if(openingLetter==null||nodeRoot.text.RawText!=openingLetter.Text.RawText)return;
                // The exact native letter dialog, not another window opened by a mod.
                Windows.GetOrCreateValue(__instance);
                LetterWindows.Add(__instance,openingLetter);
                string body=UNNotice.DisplayBody(nodeRoot.text.RawText);
                if(body!=nodeRoot.text.RawText)nodeRoot.text=body;
            }
        }

        // Verified against the supplied RimWorld 1.6 Assembly-CSharp.dll:
        // DiaOption.text is protected, Activate is protected, OptOnGUI is public virtual.
        // Invoke the original activation; do not reconstruct action/link/resolveTree semantics.
        static readonly FieldInfo OptionText=AccessTools.Field(typeof(DiaOption),"text");
        static readonly MethodInfo ActivateOption=AccessTools.Method(typeof(DiaOption),"Activate",Type.EmptyTypes);
        static readonly ConditionalWeakTable<Dialog_NodeTree,ViewState> ViewStates=new ConditionalWeakTable<Dialog_NodeTree,ViewState>();
        sealed class ViewState
        {
            internal DiaNode lastNode;
        }
        sealed class OptionRow
        {
            internal DiaOption option;
            internal string label;
            internal bool native;
            internal float height;
        }

        [HarmonyPatch(typeof(Dialog_NodeTree),"get_InitialSize")]
        private static class StyleSize
        {
            private static void Postfix(Dialog_NodeTree __instance,ref Vector2 __result)
            {
                if(!Windows.TryGetValue(__instance,out _))return;
                __result=new Vector2(Mathf.Max(1,Mathf.Min(780,UI.screenWidth-40)),
                    Mathf.Max(1,Mathf.Min(690,UI.screenHeight-60)));
            }
        }

        static string Header(Dialog_NodeTree dialog,string nativeTitle)
        {
            if(LetterWindows.TryGetValue(dialog,out var letter))
            {
                string label=letter.Label.Resolve();
                if(!string.IsNullOrWhiteSpace(label))return label;
            }
            return string.IsNullOrWhiteSpace(nativeTitle)?"UNUI_RadioTitle".Translate().ToString():nativeTitle;
        }

        static List<OptionRow> MeasureOptions(DiaNode node,float width)
        {
            var rows=new List<OptionRow>();
            foreach(var option in node.options)
            {
                if(option==null)continue;
                string label=(string)OptionText.GetValue(option)??"";
                bool useNative=option.GetType()!=typeof(DiaOption)||option.hyperlink.def!=null;
                if(option.disabled&&!string.IsNullOrEmpty(option.disabledReason))
                    label+="\n"+option.disabledReason;
                rows.Add(new OptionRow{option=option,label=label,native=useNative,
                    height=Math.Max(UNTheme.ButtonHeight,UNWidgets.Height(label,width-12)+10)});
            }
            return rows;
        }

        [HarmonyPatch(typeof(Dialog_NodeTree),nameof(Dialog_NodeTree.DoWindowContents))]
        private static class StyleContent
        {
            private static bool Prefix(Dialog_NodeTree __instance,Rect inRect,DiaNode ___curNode,string ___title,
                float ___makeInteractiveAtTime,ref Vector2 ___scrollPosition,ref Vector2 ___optsScrollPosition)
            {
                if(!Windows.TryGetValue(__instance,out _)||___curNode==null||inRect.width<240||inRect.height<240||
                    OptionText==null||ActivateOption==null)return true;
                Rect bounds=new Rect(0,0,inRect.width,inRect.height);
                float left=UNTheme.Padding,width=bounds.width-2*left;
                // Keep scrollbar space in both panes so wrapping does not change while scrolling.
                float scrollWidth=Math.Max(1,width-18);
                string title,body;
                float titleHeight,bodyHeight,optionsHeight,bodyViewport,optionViewport;
                List<OptionRow> rows;
                try
                {
                    title=Header(__instance,___title);
                    body=UNNotice.DisplayBody(___curNode.text.RawText);
                    titleHeight=UNWidgets.TitleHeight(width,title);
                    bodyHeight=UNWidgets.LayoutBody(body,0,0,scrollWidth,false);
                    rows=MeasureOptions(___curNode,scrollWidth);
                    optionsHeight=rows.Sum(r=>r.height)+Math.Max(0,rows.Count-1)*UNTheme.Gap;
                    float available=bounds.height-2*UNTheme.Padding-titleHeight-UNTheme.ParagraphGap;
                    if(available<100)return true;
                    // If both fit, actions follow the body immediately. Otherwise keep a
                    // bounded independent native action pane reachable without reading all text.
                    float gap=rows.Count==0?0:UNTheme.ParagraphGap;
                    if(bodyHeight+gap+optionsHeight<=available)
                    {bodyViewport=bodyHeight;optionViewport=optionsHeight;}
                    else
                    {
                        optionViewport=rows.Count==0?0:Math.Min(optionsHeight,available*0.43f);
                        bodyViewport=Math.Max(1,Math.Min(bodyHeight,available-gap-optionViewport));
                        optionViewport=Math.Max(0,Math.Min(optionsHeight,available-gap-bodyViewport));
                    }
                }
                catch(Exception ex)
                {
                    Log.WarningOnce("[UN Peacekeepers] Native UN content measurement unavailable: "+ex,83197040);
                    return true; // no drawing or input has happened
                }

                var state=ViewStates.GetValue(__instance,_=>new ViewState());
                if(state.lastNode!=___curNode)
                {
                    ___scrollPosition=Vector2.zero;___optsScrollPosition=Vector2.zero;state.lastNode=___curNode;
                }
                using(new UNTheme.Scope())
                {
                    UNWidgets.Fill(bounds,UNTheme.Window);
                    float y=left;
                    UNWidgets.Title(left,y,width,title);
                    y+=titleHeight+UNTheme.ParagraphGap;
                    if(bodyViewport>0)
                    {
                        var bodyRect=new Rect(left,y,width,bodyViewport);
                        if(bodyHeight>bodyViewport+0.5f)
                        {
                            Widgets.BeginScrollView(bodyRect,ref ___scrollPosition,new Rect(0,0,scrollWidth,bodyHeight));
                            try{UNWidgets.LayoutBody(body,0,0,scrollWidth,true);}
                            finally{Widgets.EndScrollView();}
                        }
                        else UNWidgets.LayoutBody(body,left,y,scrollWidth,true);
                        y+=bodyViewport;
                    }
                    if(optionViewport>0)
                    {
                        y+=UNTheme.ParagraphGap;
                        var actionsRect=new Rect(left,y,width,optionViewport);
                        bool overflow=optionsHeight>optionViewport+0.5f;
                        if(overflow)Widgets.BeginScrollView(actionsRect,ref ___optsScrollPosition,new Rect(0,0,scrollWidth,optionsHeight));
                        try
                        {
                            float actionY=overflow?0:y,actionX=overflow?0:left;
                            bool active=Time.realtimeSinceStartup>=___makeInteractiveAtTime;
                            foreach(var row in rows)
                            {
                                var area=new Rect(actionX,actionY,scrollWidth,row.height);
                                if(row.native)
                                {
                                    // Hyperlinks and subclass overrides remain original.
                                    row.option.OptOnGUI(area,active);
                                }
                                else if(UNWidgets.Button(area,row.label,enabled:active&&!row.option.disabled))
                                {
                                    ActivateOption.Invoke(row.option,null);
                                    break; // an original action can close the window or change the node
                                }
                                actionY+=row.height+UNTheme.Gap;
                            }
                        }
                        finally{if(overflow)Widgets.EndScrollView();}
                    }
                }
                return false;
            }
        }
    }
}

