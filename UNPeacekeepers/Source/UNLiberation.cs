using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;
using UnityEngine;

namespace UNPeacekeepers
{
    // One manually ordered attack, nine independent native explosive projectiles.
    // The target is a ground cell, not a moving pawn. No random tile selection.
    public sealed class Verb_UNLiberation : Verb_Shoot
    {
        public const int Spacing=9;
        public const float MinimumRange=30f, MaximumRange=120f, SafetyBuffer=5f;
        static float DistanceSquared(IntVec3 a,IntVec3 b)
        {
            float dx=a.x-b.x,dz=a.z-b.z;
            return dx*dx+dz*dz;
        }
        bool SafeRange(IntVec3 root,LocalTargetInfo target)
        {
            if(!target.IsValid||Projectile?.projectile==null)return false;
            float distance=DistanceSquared(root,target.Cell);
            if(distance<MinimumRange*MinimumRange||distance>MaximumRange*MaximumRange)return false;
            float safe=Projectile.projectile.explosionRadius+SafetyBuffer;
            return ImpactCells(target.Cell).All(c=>DistanceSquared(root,c)>=safe*safe);
        }
        public static IEnumerable<IntVec3> ImpactCells(IntVec3 center)
        {
            for(int z=-1;z<=1;z++)
                for(int x=-1;x<=1;x++)
                    yield return center+new IntVec3(x*Spacing,0,z*Spacing);
        }
        bool FullPattern(LocalTargetInfo target)
        {
            bool npc=UNContact.IsUN(CasterPawn?.Faction);
            return target.IsValid&&Caster?.Map!=null&&(!target.HasThing||npc)&&
                ImpactCells(target.Cell).All(c=>c.InBounds(Caster.Map));
        }
        public override bool CanHitTarget(LocalTargetInfo target)
            =>FullPattern(target)&&SafeRange(Caster.Position,target)&&base.CanHitTarget(target);
        public override bool CanHitTargetFrom(IntVec3 root,LocalTargetInfo target)
            =>FullPattern(target)&&SafeRange(root,target)&&base.CanHitTargetFrom(root,target);
        public override bool ValidateTarget(LocalTargetInfo target,bool showMessages=true)
        {
            if(!FullPattern(target))
            {
                if(showMessages)Messages.Message("UNL_InvalidGrid".Translate(),MessageTypeDefOf.RejectInput,false);
                return false;
            }
            if(!SafeRange(Caster.Position,target))
            {
                if(showMessages)Messages.Message("UNL_UnsafeRange".Translate(),MessageTypeDefOf.RejectInput,false);
                return false;
            }
            return base.ValidateTarget(target,showMessages);
        }
        public override void DrawHighlight(LocalTargetInfo target)
        {
            if(Caster?.Map==null)return;
            // Native radial-cell cache cannot represent a 120-cell range. Draw geometric rings instead.
            Vector3 center=Caster.Position.ToVector3ShiftedWithAltitude(AltitudeLayer.MetaOverlays);
            GenDraw.DrawCircleOutline(center,MinimumRange,SimpleColor.Red);
            GenDraw.DrawCircleOutline(center,MaximumRange,SimpleColor.White);
            if(target.IsValid)GenDraw.DrawTargetHighlight(target);
            if(!FullPattern(target)||!CanHitTarget(target)||Projectile==null)return;
            var map=Caster.Map;
            var area=ImpactCells(target.Cell).SelectMany(c=>GenRadial.RadialCellsAround(c,Projectile.projectile.explosionRadius,true))
                .Where(c=>c.InBounds(map)).Distinct().ToList();
            GenDraw.DrawFieldEdges(area);
        }
        protected override bool TryCastShot()
        {
            if(!FullPattern(currentTarget)||!SafeRange(Caster.Position,currentTarget)||Projectile==null||
                !TryFindShootLineFromTo(Caster.Position,currentTarget,out ShootLine line))return false;
            var map=Caster.Map;
            var impacts=ImpactCells(currentTarget.Cell).ToArray();
            foreach(var cell in impacts)
            {
                var rocket=(Projectile)GenSpawn.Spawn(Projectile,line.Source,map);
                LocalTargetInfo fixedTarget=new LocalTargetInfo(cell);
                rocket.Launch(Caster,Caster.DrawPos,fixedTarget,fixedTarget,ProjectileHitFlags.None,false,EquipmentSource);
                if(CasterIsPawn)CasterPawn.records?.Increment(RecordDefOf.ShotsFired);
            }
            lastShotTick=Find.TickManager.TicksGame;
            return true;
        }
    }
}
