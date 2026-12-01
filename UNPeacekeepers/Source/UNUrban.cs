using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace UNPeacekeepers
{
    // Post-map-generation layout. Never modifies player homes or existing settlements.
    // CBF is purely optional XML; this code has no reference to its assembly.
    internal static class UNUrban
    {
        static bool OwnSite(Map map)=>map!=null&&!map.IsPlayerHome&&map.Parent is UNMissionSite;

        static bool FreeCell(Map map,IntVec3 c)
        {
            if(!c.InBounds(map)||!c.Standable(map)||map.roofGrid.RoofAt(c)!=null)return false;
            var terrain=map.terrainGrid.TerrainAt(c);
            if(terrain?.affordances==null||!terrain.affordances.Contains(TerrainAffordanceDefOf.Heavy))return false;
            // Do not wipe existing buildings, pawns, items, or modded objects.
            return c.GetThingList(map).All(t=>t.def.category==ThingCategory.Plant||t.def.category==ThingCategory.Filth);
        }
        static bool FreePlot(Map map,CellRect area)
        {
            foreach(var c in area)if(!FreeCell(map,c))return false;
            return true;
        }
        static bool ReachableFromEdge(Map map,IntVec3 c)
            =>map.reachability.CanReachMapEdge(c,TraverseParms.For(TraverseMode.PassDoors));

        static List<IntVec3> Buildings(Map map)=>map.listerThings.AllThings.OfType<Building>()
            .Where(b=>b.Spawned&&b.def.building!=null&&!b.def.building.isNaturalRock)
            .Select(b=>b.Position).ToList();

        // One spatial index per initial map generation. A dense CBF city can
        // contain thousands of wall cells; do not compare every cell with every wall.
        sealed class UrbanIndex
        {
            const int BucketSize=26;
            readonly Dictionary<(int,int),List<IntVec3>> buckets=new Dictionary<(int,int),List<IntVec3>>();
            internal UrbanIndex(IEnumerable<IntVec3> buildings)
            {
                foreach(var b in buildings)
                {
                    var key=(b.x/BucketSize,b.z/BucketSize);
                    if(!buckets.TryGetValue(key,out var list))buckets[key]=list=new List<IntVec3>();
                    list.Add(b);
                }
            }
            internal int Score(IntVec3 c)
            {
                int count=0,x=c.x/BucketSize,z=c.z/BucketSize;
                for(int dz=-1;dz<=1;dz++)
                for(int dx=-1;dx<=1;dx++)
                    if(buckets.TryGetValue((x+dx,z+dz),out var list))
                        foreach(var b in list)if(b.InHorDistOf(c,26f))count++;
                return count;
            }
        }

        static IntVec3 FindCenter(Map map,UrbanIndex index,int size,int stride=3)
        {
            var candidates=new List<(IntVec3 cell,int urban,float distance)>();
            int margin=Math.Max(5,size/2+2);
            for(int z=margin;z<map.Size.z-margin;z+=stride)
            for(int x=margin;x<map.Size.x-margin;x+=stride)
            {
                var c=new IntVec3(x,0,z);
                if(!FreePlot(map,CellRect.CenteredOn(c,size,size)))continue;
                candidates.Add((c,index.Score(c),(c-map.Center).LengthHorizontalSquared));
            }
            foreach(var candidate in candidates.OrderByDescending(c=>c.urban).ThenBy(c=>c.distance))
                if(ReachableFromEdge(map,candidate.cell))return candidate.cell;
            return IntVec3.Invalid;
        }

        internal static IntVec3 Prepare(Map map)
        {
            if(!OwnSite(map))return IntVec3.Invalid;
            var buildings=Buildings(map);
            var index=new UrbanIndex(buildings);
            // Prefer a broad plaza for movement and potential landing; a narrower
            // street is valid on a dense CBF or other modded map.
            var center=FindCenter(map,index,11);
            if(buildings.Count>0)
            {
                var street=FindCenter(map,index,3);
                if(street.IsValid&&(!center.IsValid||index.Score(street)>index.Score(center)+8))
                    center=street;
            }
            if(!center.IsValid)center=FindCenter(map,index,3);
            if(!center.IsValid)center=FindCenter(map,index,1);
            // On a very dense city the stride-3 sampling can miss narrow openings.
            if(!center.IsValid)center=FindCenter(map,index,3,1);
            if(!center.IsValid)center=FindCenter(map,index,1,1);
            if(!center.IsValid)return center;

            // An existing urban area is authoritative, regardless of which mod built it.
            if(index.Score(center)>=12)return center;
            // Independent vanilla fallback: central plaza and a street grid with
            // small buildings/partly damaged shells. Every plot is checked first.
            if(FreePlot(map,CellRect.CenteredOn(center,11,11)))
                Pave(map,CellRect.CenteredOn(center,11,11));
            int built=0;
            foreach(int dz in new[]{-13,0,13})
            foreach(int dx in new[]{-13,0,13})
            {
                if(dx==0&&dz==0)continue;
                var area=CellRect.CenteredOn(center+new IntVec3(dx,0,dz),9,9);
                if(!FreePlot(map,area)||!ReachableFromEdge(map,area.CenterCell))continue;
                // Two corner buildings are open ruins; others provide roofed rooms.
                bool ruined=dx!=0&&dz!=0&&((dx>0)==(dz>0));
                BuildShell(map,area,ruined,null,null);
                built++;
            }
            // Connect the plaza to adjacent blocks, but never pave over a structure.
            foreach(int offset in new[]{-7,7})
            {
                Pave(map,CellRect.CenteredOn(center+new IntVec3(offset,0,0),3,39));
                Pave(map,CellRect.CenteredOn(center+new IntVec3(0,0,offset),39,3));
            }
            if(built<3)
                Log.WarningOnce("[UN Peacekeepers] Urban fallback has limited safe plots; preserved existing terrain and buildings.",83197071);
            return center;
        }

        static void Pave(Map map,CellRect area)
        {
            foreach(var c in area)if(FreeCell(map,c))map.terrainGrid.SetTerrain(c,TerrainDefOf.Concrete);
        }
        static void SpawnStructure(Map map,IntVec3 c,ThingDef def,ThingDef stuff,Faction faction,List<Thing> owned)
        {
            // Clear only plants on our own checked building tile; never destroy another building.
            foreach(var t in c.GetThingList(map).Where(t=>t.def.category==ThingCategory.Plant).ToList())
                t.Destroy(DestroyMode.Vanish);
            var thing=ThingMaker.MakeThing(def,stuff);
            if(faction!=null)thing.SetFaction(faction);
            GenSpawn.Spawn(thing,c,map);
            owned?.Add(thing);
        }
        static void BuildShell(Map map,CellRect area,bool ruined,Faction faction,List<Thing> owned)
        {
            Pave(map,area);
            foreach(var c in area)
            {
                bool border=c.x==area.minX||c.x==area.maxX||c.z==area.minZ||c.z==area.maxZ;
                if(!border)continue;
                if(ruined&&c.z==area.maxZ&&Math.Abs(c.x-area.CenterCell.x)<=1)continue;
                bool door=c.x==area.CenterCell.x&&c.z==area.minZ;
                SpawnStructure(map,c,door?ThingDefOf.Door:ThingDefOf.Wall,ThingDefOf.Steel,faction,owned);
            }
            if(!ruined)foreach(var c in area)map.roofGrid.SetRoof(c,RoofDefOf.RoofConstructed);
        }

        internal static void TryHospital(Map map,IntVec3 center,int beds,List<Thing> owned)
        {
            if(!OwnSite(map)||beds<=0)return;
            // Existing medical facilities are usable; the ward remains optional,
            // not a quest success condition. Do not seize or change their faction.
            if(map.listerThings.AllThings.OfType<Building_Bed>().Count(b=>b.Spawned&&b.Medical&&
                b.Position.InHorDistOf(center,35f))>=beds)return;
            // 15 x 10 fits twelve north-oriented 1 x 2 beds in two rows,
            // with aisle space and no out-of-bounds placements.
            var candidates=new List<IntVec3>();
            for(int z=-32;z<=32;z+=3)
            for(int x=-32;x<=32;x+=3)
            {
                var c=center+new IntVec3(x,0,z);
                if(!c.InHorDistOf(center,13f)&&FreePlot(map,CellRect.CenteredOn(c,15,10)))candidates.Add(c);
            }
            foreach(var c in candidates.OrderBy(c=>(c-center).LengthHorizontalSquared))
            {
                var area=CellRect.CenteredOn(c,15,10);
                var door=new IntVec3(area.CenterCell.x,0,area.minZ-1);
                if(!door.InBounds(map)||!door.Standable(map)||!ReachableFromEdge(map,door))continue;
                // The building must not surround the plaza, and the entrance must
                // be on the same accessible network as the actual handover point.
                if(!map.reachability.CanReach(center,door,PathEndMode.OnCell,TraverseParms.For(TraverseMode.PassDoors)))continue;
                BuildShell(map,area,false,Faction.OfPlayer,owned);
                for(int i=0;i<Math.Min(12,beds);i++)
                {
                    var pos=new IntVec3(area.minX+2+(i%6)*2,0,area.minZ+2+(i/6)*4);
                    var bed=(Building_Bed)ThingMaker.MakeThing(ThingDefOf.Bed,ThingDefOf.WoodLog);
                    bed.SetFaction(Faction.OfPlayer);bed.Medical=true;
                    GenSpawn.Spawn(bed,pos,map,Rot4.North);
                    owned.Add(bed);
                }
                return;
            }
            Log.WarningOnce("[UN Peacekeepers] No free medical ward plot; existing buildings left intact.",83197072);
        }
    }
}
