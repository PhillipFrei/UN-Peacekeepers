using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;
using Verse.AI;

namespace UNPeacekeepers
{
    // Geometry is based on the actual first player party, not an assumed entry side.
    // Only the 12-cell border band is considered; no center fallback or relocation.
    internal static class UNRescueArrival
    {
        static long Distance(IntVec3 a,IntVec3 b)
            =>UNMissionPolicy.TileDistanceSquared(a.x,a.z,b.x,b.z);
        static long Nearest(IntVec3 c,IReadOnlyList<IntVec3> points)
        {
            long nearest=long.MaxValue;
            for(int i=0;i<points.Count;i++)nearest=Math.Min(nearest,Distance(c,points[i]));
            return nearest;
        }
        internal static bool Free(Map map,IntVec3 c)
            =>c.InBounds(map)&&c.Standable(map)&&
                !c.GetThingList(map).Any(t=>t is Pawn||t is Building);
        internal static int Side(Map map,IntVec3 c)
        {
            int d=UNMissionPolicy.EdgeDepth(c.x,c.z,map.Size.x,map.Size.z);
            return d==c.x?0:d==map.Size.x-1-c.x?1:d==c.z?2:3;
        }
        internal static int Sector(Map map,IntVec3 c)
        {
            int side=Side(map,c);
            return side*10000+(side<2?c.z:c.x)/30;
        }
        internal static List<IntVec3> Select(Map map,IntVec3 center,IReadOnlyList<IntVec3> arrivals,
            IReadOnlyList<IntVec3> patients,int count)
        {
            var chosen=new List<IntVec3>();
            if(count<=0||arrivals.Count==0||patients.Count==0)return chosen;
            long playerToPatients=arrivals.Min(a=>Nearest(a,patients));
            var candidates=new List<(IntVec3 cell,long separation,int depth)>();
            void Consider(int x,int z)
            {
                var cell=new IntVec3(x,0,z);
                int depth=UNMissionPolicy.EdgeDepth(x,z,map.Size.x,map.Size.z);
                long separation=Nearest(cell,arrivals);
                if(UNMissionPolicy.FairRescueEdge(depth,separation,Nearest(cell,patients),playerToPatients)&&Free(map,cell))
                    candidates.Add((cell,separation,depth));
            }
            int width=map.Size.x,height=map.Size.z,band=UNMissionPolicy.RescueEdgeDepth;
            for(int z=0;z<height;z++)
            {
                if(z<band||z>=height-band)
                    for(int x=0;x<width;x++)Consider(x,z);
                else
                {
                    for(int x=0;x<Math.Min(band,width);x++)Consider(x,z);
                    for(int x=Math.Max(band,width-band);x<width;x++)Consider(x,z);
                }
            }
            // Prefer the side farthest from the arrivals; retain only connected
            // cells. Spread the group, relaxing spacing but never the fairness rules.
            var ordered=candidates.OrderByDescending(c=>c.separation).ThenBy(c=>c.depth)
                .ThenBy(c=>c.cell.z).ThenBy(c=>c.cell.x).ToList();
            var unavailable=new HashSet<IntVec3>();
            var parms=TraverseParms.For(TraverseMode.PassDoors);
            foreach(int spacing in new[]{3,2,1})
            {
                foreach(var candidate in ordered)
                {
                    var c=candidate.cell;
                    if(unavailable.Contains(c)||chosen.Any(p=>Distance(c,p)<spacing*spacing))continue;
                    if(!map.reachability.CanReach(c,center,PathEndMode.Touch,parms))
                    {unavailable.Add(c);continue;}
                    chosen.Add(c);
                    unavailable.Add(c);
                    if(chosen.Count==count)return chosen;
                }
            }
            return chosen;
        }
    }
}
