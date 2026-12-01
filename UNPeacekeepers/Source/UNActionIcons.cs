using System;
using System.Collections.Generic;
using UnityEngine;
using Verse;

namespace UNPeacekeepers
{
    // Small local-only cached raster icons. No additional image files or changes to vanilla gizmos.
    internal static class UNActionIcons
    {
        enum Kind { Radio, Delivery, Custody, Close }
        static readonly Dictionary<Kind,Texture2D> cache=new Dictionary<Kind,Texture2D>();
        const int N=64;
        public static Texture2D Radio=>Get(Kind.Radio);
        public static Texture2D Delivery=>Get(Kind.Delivery);
        public static Texture2D Custody=>Get(Kind.Custody);
        public static Texture2D Close=>Get(Kind.Close);

        static Texture2D Get(Kind kind)
        {
            if(cache.TryGetValue(kind,out var texture))return texture;
            try
            {
                var image=new Color32[N*N];
                Color32 panel=UNTheme.Panel, border=UNTheme.Border, ink=Color.white, blue=UNTheme.Info;
                for(int y=3;y<N-3;y++)for(int x=3;x<N-3;x++)
                    image[y*N+x]=x<=4||y<=4||x>=N-5||y>=N-5?border:panel;
                Action<int,int,int,int,Color32> line=(x,y,u,v,col)=>Line(image,x,y,u,v,col,2);
                Action<int,int,int,Color32> dot=(x,y,r,col)=>Dot(image,x,y,r,col);
                switch(kind)
                {
                    case Kind.Radio:
                        line(32,13,32,39,ink);line(21,13,43,13,ink);
                        line(22,16,32,39,ink);line(42,16,32,39,ink);
                        dot(32,42,3,blue);
                        line(23,36,19,42,blue);line(19,42,23,48,blue);
                        line(41,36,45,42,blue);line(45,42,41,48,blue);
                        line(15,32,10,42,blue);line(10,42,15,52,blue);
                        line(49,32,54,42,blue);line(54,42,49,52,blue);
                        break;
                    case Kind.Delivery:
                        line(13,17,32,9,ink);line(32,9,51,17,ink);line(51,17,51,43,ink);
                        line(51,43,32,53,ink);line(32,53,13,43,ink);line(13,43,13,17,ink);
                        line(13,43,32,34,ink);line(32,34,51,43,ink);line(32,34,32,9,ink);
                        line(23,48,41,39,blue);line(41,39,41,30,blue);
                        break;
                    case Kind.Custody:
                        dot(23,45,7,ink);dot(42,43,6,blue);
                        line(13,20,13,30,ink);line(13,30,18,35,ink);line(18,35,28,35,ink);
                        line(28,35,33,30,ink);line(33,30,33,20,ink);line(13,20,33,20,ink);
                        line(37,34,48,34,blue);line(48,34,53,29,blue);line(53,29,53,20,blue);
                        line(53,20,39,20,blue);
                        line(30,12,48,12,ink);line(48,12,43,16,ink);line(48,12,43,8,ink);
                        break;
                    case Kind.Close:
                        line(15,13,15,51,ink);line(15,51,41,51,ink);line(41,51,41,43,ink);
                        line(15,13,41,13,ink);line(41,13,41,21,ink);
                        line(27,32,53,32,blue);line(53,32,44,41,blue);line(53,32,44,23,blue);
                        break;
                }
                texture=new Texture2D(N,N,TextureFormat.RGBA32,false);
                texture.name="UN_Action_"+kind;
                texture.wrapMode=TextureWrapMode.Clamp;
                texture.filterMode=FilterMode.Bilinear;
                texture.hideFlags=HideFlags.HideAndDontSave;
                texture.SetPixels32(image);
                texture.Apply(false,true);
            }
            catch(Exception ex)
            {
                Log.Warning("[UN Peacekeepers] Action icon fallback: "+kind+" "+ex.Message);
                texture=TexButton.Info;
            }
            cache[kind]=texture;
            return texture;
        }
        static void Dot(Color32[] image,int cx,int cy,int radius,Color32 color)
        {
            for(int y=cy-radius;y<=cy+radius;y++)for(int x=cx-radius;x<=cx+radius;x++)
                if(x>=0&&y>=0&&x<N&&y<N&&(x-cx)*(x-cx)+(y-cy)*(y-cy)<=radius*radius)
                    image[y*N+x]=color;
        }
        static void Line(Color32[] image,int x,int y,int u,int v,Color32 color,int radius)
        {
            int steps=Math.Max(Math.Abs(u-x),Math.Abs(v-y));
            if(steps==0){Dot(image,x,y,radius,color);return;}
            for(int i=0;i<=steps;i++)
            {
                float f=(float)i/steps;
                Dot(image,Mathf.RoundToInt(Mathf.Lerp(x,u,f)),Mathf.RoundToInt(Mathf.Lerp(y,v,f)),radius,color);
            }
        }
        internal static string MissionTooltip(UNMissionObjective objective,Map map=null)
        {
            if(objective==null)return "";
            string hint=objective.kind==0?"UNUI_DeliveryHint".Translate().ToString():"UNUI_CustodyHint".Translate().ToString();
            var status=objective.HandoverHint(map);
            string title=objective.kind==0?"UNMS_Deliver".Translate():"UNMS_TakeCustody".Translate();
            return UNWidgets.AccentText(title)+"\n"+hint+(status.NullOrEmpty()?"":"\n\n"+
                UNQuestDisplay.Section("UNUI_ActionStatus",status));
        }
    }
}
