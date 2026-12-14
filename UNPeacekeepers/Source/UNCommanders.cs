using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using RimWorld.Planet;
using Verse;

namespace UNPeacekeepers
{
    // One composition rule for native groups and directly generated UN deployments.
    // Replace slots, never inflate group strength or change the native points budget.
    internal static class UNCommanders
    {
        internal const string KindName=UNEquipmentPolicy.Commander;
        [ThreadStatic] static bool captureGroup;
        internal static bool HeavyAllowed=>!captureGroup;
        internal static bool IsCommander(Pawn p)=>p?.kindDef?.defName==KindName;
        static bool Military(Pawn p,Faction faction)=>p!=null&&p.Faction==faction&&
            p.RaceProps.Humanlike&&UNEquipmentPolicy.MilitaryKind(p.kindDef?.defName);
        static bool Replaceable(Pawn p)=>p!=null&&!p.Spawned&&p.ParentHolder==null;
        static bool CombatMech(Pawn p,Faction faction)=>p!=null&&p.Faction==faction&&
            p.RaceProps.IsMechanoid;
        // Keep the number of generated combat slots, replacing only excess
        // unspawned UN mechs. Never recruit, delete or re-equip a held pawn.
        // Prefer replacing high combatPower mechs first to limit upward drift
        // in realized points; the incident's original points are not changed.
        static bool LimitCombatMechs(List<Pawn> pawns,Faction faction)
        {
            int humans=pawns.Count(p=>Military(p,faction));
            var mechs=pawns.Where(p=>CombatMech(p,faction)).ToList();
            int excess=UNEquipmentPolicy.ExcessMechs(humans,mechs.Count);
            if(excess==0)return true;
            int replaced=0;
            foreach(var mech in mechs.Where(Replaceable).OrderByDescending(p=>p.kindDef.combatPower))
            {
                if(replaced>=excess)break;
                if(Replace(pawns,mech,UNEquipmentPolicy.Rifleman,faction))replaced++;
            }
            bool exact=replaced==excess;
            if(!exact)Log.Error("[UN Peacekeepers AP30] Mech cap could not be fulfilled safely: replaced "+replaced+" of "+excess+"; original protected or failed slots retained.");
            return exact;
        }
        internal static bool GearMatches(Pawn p)
        {
            if(p==null)return false;
            string kind=p.kindDef?.defName;
            bool commander=kind==KindName;
            string armor=commander?UNEquipmentPolicy.CommanderArmor:"UN_PeacekeeperArmor";
            string helmet=commander?UNEquipmentPolicy.CommanderHelmet:"UN_PeacekeeperHelmet";
            string weapon=kind==UNEquipmentPolicy.Heavy?"UN_AbsoluteLiberation":"UN_ChargeRifle";
            return p.apparel?.WornApparel.Any(a=>a.def.defName==armor)==true&&
                p.apparel.WornApparel.Any(a=>a.def.defName==helmet)&&p.equipment?.Primary?.def?.defName==weapon;
        }
        internal static Pawn GenerateFieldPawn(string kindName,Faction faction)
        {
            var kind=DefDatabase<PawnKindDef>.GetNamed(kindName);
            var p=PawnGenerator.GeneratePawn(new PawnGenerationRequest(kind,faction,
                forceGenerateNewPawn:true,mustBeCapableOfViolence:true));
            // Never mutate a faction leader or a pre-existing held pawn. Native
            // required-apparel generation normally succeeds; equip a fresh pawn
            // explicitly only when another generator prevented the required gear.
            if(p==null||p==faction.leader||!Replaceable(p))
                throw new InvalidOperationException("UN field generation did not return a fresh unheld pawn.");
            if(!GearMatches(p)&&(!UNManualSoldiers.Equip(p,kindName==UNEquipmentPolicy.Heavy,kindName==KindName)||!GearMatches(p)))
            {
                Release(p);
                throw new InvalidOperationException("Could not equip required UN field gear for "+kindName);
            }
            return p;
        }
        // Keep reused/world pawns safe, including the actual faction leader.
        internal static void Release(Pawn p)
        {
            if(Replaceable(p)&&!Find.WorldPawns.Contains(p))
                Find.WorldPawns.PassToWorld(p,PawnDiscardDecideMode.Decide);
        }
        static bool Replace(List<Pawn> pawns,Pawn old,string kind,Faction faction)
        {
            if(!Replaceable(old))return false;
            Pawn fresh;
            try{fresh=GenerateFieldPawn(kind,faction);}
            catch(Exception ex)
            {Log.Warning("[UN Peacekeepers] UN field slot replacement failed; native pawn retained: "+ex.Message);return false;}
            if(fresh.kindDef?.defName!=kind||!GearMatches(fresh)){Release(fresh);return false;}
            pawns[pawns.IndexOf(old)]=fresh;
            Release(old);
            return true;
        }
        internal static List<Pawn> GenerateCapture(PawnGroupMakerParms parms)
        {
            bool previous=captureGroup;captureGroup=true;
            try
            {
                var all=PawnGroupMakerUtility.GeneratePawns(parms).ToList();
                foreach(var nonhuman in all.Where(p=>!p.RaceProps.Humanlike))Release(nonhuman);
                return all.Where(p=>p.RaceProps.Humanlike).ToList();
            }
            finally{captureGroup=previous;}
        }
        internal static bool Ensure(List<Pawn> pawns,Faction faction,bool heavyAllowed=true,bool fieldGroup=true,bool combatGroup=false)
        {
            if(!UNContact.IsUN(faction)||pawns==null||pawns.Count==0)return false;
            // Do not send the saved faction leader as a field officer. A settlement
            // may legitimately contain its own leader; never move a spawned pawn.
            if(fieldGroup)
            {
                foreach(var leader in pawns.Where(p=>p==faction.leader&&Military(p,faction)).ToList())
                    if(!Replace(pawns,leader,leader.kindDef.defName,faction))
                        Log.WarningOnce("[UN Peacekeepers] Native group contains an already held/spawned UN leader; left intact.",83228001);
            }
            // Nonlethal capture keeps its existing dedicated human-only path.
            bool mechCap=!combatGroup||!heavyAllowed||LimitCombatMechs(pawns,faction);
            var military=pawns.Where(p=>Military(p,faction)).ToList();
            int total=military.Count;
            if(total==0)return false;
            var roles=new[]{KindName,UNEquipmentPolicy.Heavy,UNEquipmentPolicy.Rifleman};
            var desired=new Dictionary<string,int>{
                {roles[0],UNEquipmentPolicy.Commanders(total)},
                {roles[1],UNEquipmentPolicy.Heavies(total,heavyAllowed)},
                {roles[2],total-UNEquipmentPolicy.Commanders(total)-UNEquipmentPolicy.Heavies(total,heavyAllowed)}};
            var missing=new Dictionary<string,int>(desired);
            var surplus=new List<Pawn>();
            foreach(var p in military.OrderBy(p=>p==faction.leader||!Replaceable(p)?0:1))
            {
                string kind=p.kindDef.defName;
                if(missing[kind]>0)missing[kind]--;
                else if(p!=faction.leader&&Replaceable(p))surplus.Add(p);
            }
            foreach(string role in roles)
                for(int i=0;i<missing[role]&&surplus.Count>0;i++)
                {
                    var p=surplus[0];surplus.RemoveAt(0);
                    if(!Replace(pawns,p,role,faction))
                    {Log.WarningOnce("[UN Peacekeepers] Could not assign a UN role; native pawn retained.",83228002);break;}
                }
            // An old world pawn may have the right kind but obsolete AP27 armor
            // or the former randomly assigned launcher. Replace its deployment
            // slot with a fresh correctly equipped pawn instead of altering it.
            foreach(var p in pawns.Where(p=>Military(p,faction)&&p!=faction.leader&&!GearMatches(p)).ToList())
                if(Replaceable(p))Replace(pawns,p,p.kindDef.defName,faction);
            bool exact=roles.All(role=>pawns.Count(p=>Military(p,faction)&&p.kindDef.defName==role)==desired[role])&&
                pawns.Where(p=>Military(p,faction)&&p!=faction.leader).All(GearMatches);
            if(!exact)Log.WarningOnce("[UN Peacekeepers] UN group role quota could not be satisfied without replacing protected pawns.",83228003);
            return exact&&mechCap;
        }
        internal static string Composition(IEnumerable<Pawn> pawns,Faction faction)
        {
            var members=pawns.Where(p=>Military(p,faction)).ToList();
            int mechs=pawns.Count(p=>CombatMech(p,faction));
            return "military="+members.Count+" mechs="+mechs+" mechLimit="+UNEquipmentPolicy.MaxMechs(members.Count+mechs)+" commander="+members.Count(IsCommander)+
                " heavy="+members.Count(p=>p.kindDef.defName==UNEquipmentPolicy.Heavy)+
                " rifleman="+members.Count(p=>p.kindDef.defName==UNEquipmentPolicy.Rifleman)+
                " fullyEquipped="+members.Count(GearMatches);
        }
    }
}
