using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;
using UnityEngine;

namespace UNPeacekeepers
{
    // Nine independent native projectiles at randomized eligible map cells.
    // Preview/validation uses a private deterministic RNG; only a real shot consumes game RNG.
    public sealed class Verb_UNLiberation : Verb_Shoot
    {
        public const float MinimumRange=30f, MaximumRange=120f, SafetyBuffer=5f;
        Map previewMap;
        IntVec3 previewRoot, previewTarget;
        float previewRadius;
        List<IntVec3> previewArea;
        static float DistanceSquared(IntVec3 a,IntVec3 b)
        {
            float dx=a.x-b.x,dz=a.z-b.z;
            return dx*dx+dz*dz;
        }
        bool BasicTarget(LocalTargetInfo target)
        {
            bool npc=UNContact.IsUN(CasterPawn?.Faction);
            return target.IsValid&&Caster?.Map!=null&&target.Cell.InBounds(Caster.Map)&&(!target.HasThing||npc);
        }
        bool TargetRange(IntVec3 root,LocalTargetInfo target)
        {
            if(!target.IsValid||Projectile?.projectile==null)return false;
            float distance=DistanceSquared(root,target.Cell);
            return distance>=MinimumRange*MinimumRange&&distance<=MaximumRange*MaximumRange;
        }
        static IntVec3 Cell(IntVec3 center,UNLiberationPattern.Offset offset)
            =>center+new IntVec3(offset.X,0,offset.Z);
        List<UNLiberationPattern.Offset> Candidates(IntVec3 root,IntVec3 center)
        {
            var map=Caster.Map;
            float safe=Projectile.projectile.explosionRadius+SafetyBuffer;
            return UNLiberationPattern.Candidates((x,z)=>{
                var cell=center+new IntVec3(x,0,z);
                return cell.InBounds(map)&&DistanceSquared(root,cell)>=safe*safe;
            });
        }
        bool CanPlan(IntVec3 root,LocalTargetInfo target)
            =>BasicTarget(target)&&TargetRange(root,target)&&
                UNLiberationPattern.TrySelect(Candidates(root,target.Cell),0,out _);
        public override bool CanHitTarget(LocalTargetInfo target)
            =>CanPlan(Caster.Position,target)&&base.CanHitTarget(target);
        public override bool CanHitTargetFrom(IntVec3 root,LocalTargetInfo target)
            =>CanPlan(root,target)&&base.CanHitTargetFrom(root,target);
        public override bool ValidateTarget(LocalTargetInfo target,bool showMessages=true)
        {
            if(!BasicTarget(target))
            {
                if(showMessages)Messages.Message("UNL_InvalidGrid".Translate(),MessageTypeDefOf.RejectInput,false);
                return false;
            }
            if(!TargetRange(Caster.Position,target))
            {
                if(showMessages)Messages.Message("UNL_UnsafeRange".Translate(),MessageTypeDefOf.RejectInput,false);
                return false;
            }
            if(!UNLiberationPattern.TrySelect(Candidates(Caster.Position,target.Cell),0,out _))
            {
                if(showMessages)Messages.Message("UNL_InvalidGrid".Translate(),MessageTypeDefOf.RejectInput,false);
                return false;
            }
            return base.ValidateTarget(target,showMessages);
        }
        public override void DrawHighlight(LocalTargetInfo target)
        {
            if(Caster?.Map==null)return;
            Vector3 center=Caster.Position.ToVector3ShiftedWithAltitude(AltitudeLayer.MetaOverlays);
            GenDraw.DrawCircleOutline(center,MinimumRange,SimpleColor.Red);
            GenDraw.DrawCircleOutline(center,MaximumRange,SimpleColor.White);
            if(target.IsValid)GenDraw.DrawTargetHighlight(target);
            if(!CanHitTarget(target)||Projectile==null)return;
            var map=Caster.Map;
            var root=Caster.Position;
            float radius=Projectile.projectile.explosionRadius;
            // Show the envelope of legal impact cells and their blasts, not a secretly fixed pattern.
            // Cache only the geometry, never the chosen salvo; it cannot affect game RNG.
            if(previewArea==null||previewMap!=map||previewRoot!=root||previewTarget!=target.Cell||previewRadius!=radius)
            {
                var area=new HashSet<IntVec3>();
                foreach(var offset in Candidates(root,target.Cell))
                    foreach(var c in GenRadial.RadialCellsAround(Cell(target.Cell,offset),radius,true))
                        if(c.InBounds(map))area.Add(c);
                previewArea=area.ToList();
                previewMap=map;previewRoot=root;previewTarget=target.Cell;previewRadius=radius;
            }
            GenDraw.DrawFieldEdges(previewArea);
        }
        protected override bool TryCastShot()
        {
            if(!BasicTarget(currentTarget)||!TargetRange(Caster.Position,currentTarget)||Projectile==null||
                !TryFindShootLineFromTo(Caster.Position,currentTarget,out ShootLine line))return false;
            var map=Caster.Map;
            var candidates=Candidates(Caster.Position,currentTarget.Cell);
            // Verify a complete legal salvo before consuming a gameplay RNG value or spawning anything.
            if(!UNLiberationPattern.TrySelect(candidates,0,out var fallback))return false;
            if(!UNLiberationPattern.TrySelect(candidates,Rand.RangeInclusive(0,int.MaxValue-1),out var plan))plan=fallback;
            foreach(var offset in plan)
            {
                var cell=Cell(currentTarget.Cell,offset);
                var rocket=(Projectile)GenSpawn.Spawn(Projectile,line.Source,map);
                LocalTargetInfo fixedTarget=new LocalTargetInfo(cell);
                rocket.Launch(Caster,Caster.DrawPos,fixedTarget,fixedTarget,ProjectileHitFlags.None,false,EquipmentSource);
                if(CasterIsPawn)CasterPawn.records?.Increment(RecordDefOf.ShotsFired);
            }
            lastShotTick=Find.TickManager.TicksGame;
            return true;
        }
    }

    // Native MoveSpeed stat part. Only the equipped primary weapon qualifies, not inventory cargo.
    public sealed class StatPart_UNLiberationMovement : StatPart
    {
        static bool Equipped(StatRequest req)
            => req.HasThing&&req.Thing is Pawn pawn&&pawn.equipment?.Primary?.def?.defName=="UN_AbsoluteLiberation";
        public override void TransformValue(StatRequest req,ref float val)
            => val=UNLiberationPattern.Movement(val,Equipped(req));
        public override string ExplanationPart(StatRequest req)
            => Equipped(req)?"UNL_MoveSpeedMalus".Translate().ToString():null;
    }
}
