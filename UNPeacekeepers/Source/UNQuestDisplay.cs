using System;
using System.Linq;
using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace UNPeacekeepers
{
    // Stable values for persisted diagnostic codes. Do not renumber.
    public enum UNMissionFailure
    {
        Unknown=0, Deadline=1, TargetLost=2, DestinationLost=3, ProtectionLost=4,
        ShuttleLost=5, Cancelled=6, Technical=7, AcceptanceInvalid=8, GuestDepartureUnverified=9, PickupUnverified=10
    }
    public static class UNQuestDisplay
    {
        internal static bool Owns(Quest quest)=>UNMissionManager.IsManaged(quest)||
            quest?.GetFirstPartOfType<QuestPart_UNSupply>()!=null||quest?.GetFirstPartOfType<QuestPart_UNUltimatum>()!=null;

        internal static bool CanOpen(Quest quest)=>quest!=null&&!quest.hidden&&
            Find.QuestManager.QuestsListForReading.Contains(quest);

        internal static void Open(Quest quest)
        {
            if(!CanOpen(quest))return;
            Find.MainTabsRoot.SetCurrentTab(MainButtonDefOf.Quests);
            ((MainTabWindow_Quests)MainButtonDefOf.Quests.TabWindow).Select(quest);
        }

        internal static string Section(string key,string text)
            =>UNWidgets.AccentText(key.Translate())+"\n"+text;

        // One presentation model for the native quest pane and radio preview.
        internal sealed class Block
        {
            internal readonly string title,body;
            internal readonly float? fraction;
            internal Block(string key,string body,float? fraction=null)
            {title=key;this.body=body;this.fraction=fraction;}
            internal string AsText()=>string.IsNullOrEmpty(title)?body:Section(title,body);
        }
        internal static string BlocksText(IEnumerable<Block> blocks)
            =>string.Join("\n\n",blocks.Where(b=>!string.IsNullOrEmpty(b.body)).Select(b=>b.AsText()));
        internal static List<Block> MissionBlocks(UNMissionObjective objective,UNMissionReward reward)
        {
            var blocks=new List<Block>{new Block("UNUI_Brief",objective.OfferDescription)};
            blocks.AddRange(objective.ProgressBlocks());
            blocks.Add(new Block("UNUI_Reward",reward.DescriptionPart));
            return blocks;
        }
        internal static string MissionText(UNMissionObjective objective,UNMissionReward reward)
            =>BlocksText(MissionBlocks(objective,reward));

        // Measure the exact same rows used for drawing. Keep native scroll ownership.
        static float LayoutBlocks(List<Block> blocks,float left,float top,float width,bool draw)
        {
            float y=top;bool first=true;
            foreach(var block in blocks.Where(b=>!string.IsNullOrEmpty(b.body)))
            {
                if(!first)
                {
                    if(draw)UNWidgets.Fill(new Rect(left,y+UNTheme.SectionGap/2,width,1),UNTheme.SubtleBorder);
                    y+=UNTheme.SectionGap;
                }
                first=false;
                if(!string.IsNullOrEmpty(block.title))
                {
                    string heading=block.title.Translate();
                    float h=UNWidgets.Height(heading,width);
                    if(draw)UNWidgets.Label(new Rect(left,y,width,h),heading,UNTheme.Info);
                    y+=h+UNTheme.Gap;
                }
                // Plain rows and complete inline color spans can be wrapped independently.
                // Preserve multiline rich-text spans as a single native label.
                var rows=block.body.Split('\n');
                if(rows.Any(row=>row.Contains("<color=")&&!row.Contains("</color>")))rows=new[]{block.body};
                bool firstRow=true;
                foreach(var row in rows)
                {
                    if(string.IsNullOrWhiteSpace(row)){y+=UNTheme.ParagraphGap;continue;}
                    if(!firstRow)y+=UNTheme.RowExtraGap;
                    firstRow=false;
                    float h=UNWidgets.Height(row,width);
                    if(draw)UNWidgets.Label(new Rect(left,y,width,h),row);
                    y+=h;
                }
                if(block.fraction.HasValue)
                {
                    y+=UNTheme.Gap;
                    if(draw)UNWidgets.Progress(new Rect(left,y,width,8),block.fraction.Value,
                        block.fraction.Value>=1f?UNTheme.Success:UNTheme.Info);
                    y+=8;
                }
            }
            return y-top;
        }

        // Only UN quest details use this renderer. The native pane still provides the title,
        // scroll position, quest list, rewards from other parts, and navigation.
        [HarmonyPatch(typeof(MainTabWindow_Quests),"DoDescription")]
        private static class QuestBody
        {
            private static bool Prefix(Rect innerRect,ref float curY,Quest ___selected)
            {
                var quest=___selected;
                if(!Owns(quest))return true;
                var objective=quest.GetFirstPartOfType<UNMissionObjective>();
                var reward=quest.GetFirstPartOfType<UNMissionReward>();
                var blocks=objective!=null&&reward!=null?MissionBlocks(objective,reward):
                    new List<Block>{new Block("UNUI_Brief",quest.description.Resolve())};
                foreach(var part in quest.PartsListForReading.OrderBy(p=>(p as QuestPartActivable)?.EnableTick??0))
                {
                    if(part==objective&&reward!=null||part==reward&&objective!=null)continue;
                    bool ownPart=part is QuestPart_UNSupply||part is QuestPart_UNUltimatum||part==objective;
                    if(!ownPart&&part is QuestPartActivable active&&active.State!=QuestPartState.Enabled)continue;
                    if(part is QuestPart_UNSupply supply){blocks.AddRange(supply.ProgressBlocks());continue;}
                    if(part is QuestPart_UNUltimatum ultimatum){blocks.AddRange(ultimatum.ProgressBlocks());continue;}
                    if(part==objective){blocks.AddRange(objective.ProgressBlocks());continue;}
                    string description=part.DescriptionPart;
                    if(string.IsNullOrEmpty(description))continue;
                    blocks.Add(new Block(ownPart?"UNUI_Progress":null,description));
                }
                float width=Math.Max(1f,innerRect.width-2*UNTheme.Padding);
                float bodyHeight=LayoutBlocks(blocks,0,0,width,false);
                curY+=UNTheme.ParagraphGap;
                bool canCancel=UNMissionManager.IsManaged(quest)&&quest.State==QuestState.Ongoing;
                string cancel="UNM_Cancel".Translate();
                float buttonWidth=Math.Min(320f,width);
                float buttonHeight=canCancel?Math.Max(UNTheme.ButtonHeight,UNWidgets.Height(cancel,buttonWidth-12)+10):0;
                float actionSpace=canCancel?UNTheme.ParagraphGap+buttonHeight:0;
                UNWidgets.Fill(new Rect(innerRect.x,curY,innerRect.width,bodyHeight+2*UNTheme.Padding+actionSpace),UNTheme.Window);
                float left=innerRect.x+UNTheme.Padding;
                curY+=UNTheme.Padding;
                LayoutBlocks(blocks,left,curY,width,true);
                curY+=bodyHeight;
                if(canCancel)
                {
                    curY+=UNTheme.ParagraphGap;
                    if(UNWidgets.Button(new Rect(left,curY,buttonWidth,buttonHeight),cancel))
                        Find.WindowStack.Add(Dialog_MessageBox.CreateConfirmation(
                            UNNotice.Body("UNM_CancelConfirm".Translate(),LetterDefOf.NegativeEvent),
                            ()=>UNMissionManager.Instance?.Complete(quest.id,false),true));
                    curY+=buttonHeight;
                }
                curY+=UNTheme.Padding;
                return false;
            }
        }

        [HarmonyPatch(typeof(MainTabWindow_Quests),"DoAcceptButton")]
        private static class QuestAcceptButton
        {
            private static bool Prefix(Quest ___selected)
                =>!UNMissionManager.IsManaged(___selected)||___selected.State!=QuestState.NotYetAccepted;
        }

        public static string Time(int ticks)
        {
            int minutes=UNMissionPolicy.DisplayMinutes(ticks);
            return "UNQ_Time".Translate(minutes/1440,(minutes/60)%24,minutes%60);
        }
        public static string DaysTime(float days)=>Time((int)Math.Min(int.MaxValue,Math.Max(0d,Math.Round(days*60000d))));
        public static string OfferTime(Quest q)
        {
            if(q==null||q.State!=QuestState.NotYetAccepted)return "";
            return UNMissionPolicy.HasOfferDeadline(q.acceptanceExpireTick)?
                "UNQ_AcceptUntil".Translate(Time(UNMissionPolicy.TicksUntil(q.acceptanceExpireTick,Find.TickManager.TicksGame))).ToString():
                "UNQ_NoAcceptanceDeadline".Translate().ToString();
        }
        public static string State(Quest q)
        {
            if(q==null)return "UNQ_Closed".Translate();
            if(q.State==QuestState.NotYetAccepted)return "UNQ_Offered".Translate();
            if(q.State==QuestState.Ongoing)return "UNQ_Active".Translate();
            if(q.State==QuestState.EndedSuccess)return "UNQ_Success".Translate();
            if(q.State==QuestState.EndedFailed)return "UNQ_Failed".Translate();
            return "UNQ_Closed".Translate();
        }
        public static string Header(Quest q,int remaining)
        {
            Color color=q?.State==QuestState.EndedSuccess?UNTheme.Success:
                q?.State==QuestState.EndedFailed?UNTheme.Critical:UNTheme.Info;
            string text="UNQ_Status".Translate(UNWidgets.ColorText(State(q),color));
            if(q?.State==QuestState.Ongoing)text+="\n"+"UNQ_Remaining".Translate(
                UNWidgets.ColorText(Time(remaining),remaining<=60000?UNTheme.Warning:UNTheme.Foreground));
            else if(q?.State==QuestState.NotYetAccepted)text+="\n"+OfferTime(q);
            return text;
        }
        public static string Next(string action)=>"UNQ_Next".Translate(action);
        public static string Failure(UNMissionFailure reason)
        {
            switch(reason)
            {
                case UNMissionFailure.Deadline:return "UNQ_ReasonDeadline".Translate();
                case UNMissionFailure.TargetLost:return "UNQ_ReasonTargetLost".Translate();
                case UNMissionFailure.DestinationLost:return "UNQ_ReasonDestinationLost".Translate();
                case UNMissionFailure.ProtectionLost:return "UNQ_ReasonProtectionLost".Translate();
                case UNMissionFailure.ShuttleLost:return "UNQ_ReasonShuttleLost".Translate();
                case UNMissionFailure.Cancelled:return "UNQ_ReasonCancelled".Translate();
                case UNMissionFailure.Technical:return "UNQ_ReasonTechnical".Translate();
                case UNMissionFailure.AcceptanceInvalid:return "UNQ_ReasonAcceptance".Translate();
                case UNMissionFailure.GuestDepartureUnverified:return "UNG_ReasonUnverified".Translate();
                case UNMissionFailure.PickupUnverified:return "UNMIL_PickupUnverified".Translate();
                default:return "UNQ_ReasonUnknown".Translate();
            }
        }
        public static string Failed(UNMissionFailure reason)=>"UNQ_Failure".Translate(Failure(reason));
    }
}
