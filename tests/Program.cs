using System;
using UNPeacekeepers;
class Program
{
    static void Check(bool ok,string message){if(!ok)throw new Exception(message);}
    static void Main()
    {
        foreach (var name in new[] {"UN_PeacekeeperArmor","UN_PeacekeeperHelmet","UN_ChargeRifle","UN_AbsoluteLiberation","UN_CommanderArmor","UN_CommanderHelmet"})
            Check(UNEquipmentPolicy.Exclusive(name), "Exclusive equipment: " + name);
        foreach (var name in new[] {null,"","UN_ChargeBullet","UN_LiberationRocket","UN_StationaryShield","Apparel_PowerArmor","Gun_ChargeRifle"})
            Check(!UNEquipmentPolicy.Exclusive(name), "Unrelated item remains available: " + name);
        Check(UNEquipmentPolicy.ManualKind("UN_ManualRifleman") && UNEquipmentPolicy.ManualKind("UN_ManualHeavy"), "Manual kinds recognized");
        Check(!UNEquipmentPolicy.ManualKind("UN_Peacekeeper") && !UNEquipmentPolicy.ManualKind(null), "Mission kind and null untouched");
        foreach (bool worn in new[] {false,true}) foreach (bool canCarry in new[] {false,true})
            Check(UNEquipmentPolicy.CargoBonus(worn,canCarry)==(worn && canCarry ? 150f : 0f), "Cargo eligibility");
        foreach (float original in new[] {0f,17.5f,35f,70f,200f})
        {
            Check(original+UNEquipmentPolicy.CargoBonus(true,true)==original+150f, "Additive cargo capacity at every body size");
            Check(original+UNEquipmentPolicy.CargoBonus(false,true)==original, "No bonus after armor removal");
        }
        Console.WriteLine("AP20 equipment scope, manual-kind isolation and cargo boundaries passed.");
        foreach(var n in new[]{0,1,2,3,9,10,20,29,30,31,59,60,61,100,150,200,300})
        {
            int c=0,h=0,r=0;
            for(int i=0;i<n;i++)
            {
                string kind=UNEquipmentPolicy.KindForSlot(i,n);
                if(kind==UNEquipmentPolicy.Commander)c++;
                else if(kind==UNEquipmentPolicy.Heavy)h++;
                else if(kind==UNEquipmentPolicy.Rifleman)r++;
                Check(UNEquipmentPolicy.KindForSlot(i,n,false)!=UNEquipmentPolicy.Heavy,"Nonlethal capture role");
            }
            Check(c==(int)Math.Ceiling(n/30.0)&&h==n/10&&c+h+r==n,"AP28 fixed troop quotas "+n);
        }
        Check(UNEquipmentPolicy.ManualKind("UN_ManualCommander")&&UNEquipmentPolicy.Armor("UN_CommanderArmor")&&!UNEquipmentPolicy.Armor("UN_CommanderHelmet"),"AP28 commander gear/manual");
        Check(!UNEquipmentPolicy.MilitaryKind("UN_Trader")&&!UNEquipmentPolicy.MilitaryKind("Mech_Militor"),"AP28 civilian/mech exclusion");
        Console.WriteLine("AP28 group composition and equipment boundaries passed.");
        // Exhaustively check generated mixtures, including mech-only and no-mech groups.
        for(int total=0;total<=300;total++)
            for(int initialMechs=0;initialMechs<=total;initialMechs++)
            {
                int excess=UNEquipmentPolicy.ExcessMechs(total-initialMechs,initialMechs);
                int mechs=initialMechs-excess,human=total-mechs;
                Check(mechs==Math.Min(initialMechs,total/5)&&mechs*5<=total,"AP30 strict mech cap");
                Check(human+mechs==total&&human*5>=total*4,"AP30 count/human majority");
                Check(total==0||UNEquipmentPolicy.Commanders(human)>=1,"AP30 commander in nonempty combat group");
                Check(UNEquipmentPolicy.ExcessMechs(human,mechs)==0,"AP30 idempotent composition");
            }
        Check(UNEquipmentPolicy.MaxMechs(3)==0&&UNEquipmentPolicy.MaxMechs(10)==2&&UNEquipmentPolicy.MaxMechs(20)==4&&UNEquipmentPolicy.MaxMechs(200)==40,"AP30 agreed examples");
        Console.WriteLine("AP30 human majority and mech ceiling: 45,451 initial mixtures passed.");
        // The persisted convention state survives a reload; duplicate or stale callbacks do nothing.
        foreach(bool accept in new[]{false,true})
        {
            int state=0;
            Check(!UNMissionPolicy.ResolveConvention(ref state,accept),"No answer before arrival");
            state=1; int restored=state;
            Check(UNMissionPolicy.ResolveConvention(ref restored,accept),"Pending answer survives reload");
            Check(restored==(accept?2:3),"Durable answer");
            int reloaded=restored;
            Check(!UNMissionPolicy.ResolveConvention(ref reloaded,accept)&&!UNMissionPolicy.ResolveConvention(ref reloaded,!accept),"No repeated or reversed answer after reload");
        }
        for(int kind=0;kind<7;kind++)Check(UNMissionPolicy.NeedsRescueGuards(kind)==(kind==1||kind==2),"Only missions missing guards receive new groups");
        foreach(float threat in new[]{0f,50f,100f,150f,200f,250f})
        {
            int count=UNMissionPolicy.RescueGuardCount(UNMissionPolicy.RescueGuardBudget(threat,1f));
            Check(count>=3&&count<=5,"Early-game target of 3-5 guards");
        }
        Check(UNMissionPolicy.RescueGuardCount(UNMissionPolicy.RescueGuardBudget(100,0.25f))==1,"Easy mission slider");
        Check(UNMissionPolicy.RescueGuardCount(UNMissionPolicy.RescueGuardBudget(100,5f))==20,"Hard mission slider");
        Check(UNMissionPolicy.RescueGuardBudget(1000,1)==1500,"Storyteller scaling");
        Check(UNMissionPolicy.RescueGuardBudget(1000,2)==3000,"Slider applies once");
        Check(UNMissionPolicy.MaxMissionEnemies==200,"Absolute mission enemy limit");
        Check(UNMissionPolicy.MissionEnemyCap(.25f)==50&&UNMissionPolicy.MissionEnemyCap(.5f)==100&&
            UNMissionPolicy.MissionEnemyCap(.75f)==150&&UNMissionPolicy.MissionEnemyCap(1f)==200&&
            UNMissionPolicy.MissionEnemyCap(5f)==200,"Difficulty cap staircase");
        Check(UNMissionPolicy.MissionEnemyCap(.3f)==60&&UNMissionPolicy.MissionEnemyCap(.7f)==140,"Percent rounding");
        Check(UNMissionPolicy.MissionEnemyCap(float.NaN)==200&&UNMissionPolicy.MissionEnemyCap(float.NegativeInfinity)==50&&
            UNMissionPolicy.MissionEnemyCap(float.PositiveInfinity)==200,"Invalid/extreme cap safety");
        // Observed 106 uncapped guards at 25% implies approximately 21,200 storyteller points.
        // Test the reference input without asserting that this was the actual game's point value.
        foreach(float d in new[]{.25f,.5f,.75f,1f,5f})
        {
            int cap=UNMissionPolicy.MissionEnemyCap(d);
            Check(UNMissionPolicy.RescueGuardCount(UNMissionPolicy.RescueGuardBudget(21200,d),d)==cap,"High-threat reference saturates at slider cap");
            Check(UNMissionPolicy.RescueGuardCount(UNMissionPolicy.RescueGuardBudget(100,d),d)<cap,"Small colonies are not forced to cap");
            Check(UNMissionPolicy.RescueGuardCount(75*(cap-1),d)==cap-1&&
                UNMissionPolicy.RescueGuardCount(75*cap,d)==cap&&UNMissionPolicy.RescueGuardCount(75*(cap+1),d)==cap,"Medical cap boundary");
            Check(UNMissionPolicy.RescueGuardCount(float.MaxValue,d)==cap&&UNMissionPolicy.RescueGuardCount(float.PositiveInfinity,d)==cap,"Extreme points saturate safely");
            Check(UNMissionPolicy.RescueSpawnBudget(7950,50)==3750f&&UNMissionPolicy.RescueSpawnBudget(31800,200)==15000f,
                "Excess headcount budget not converted into stronger guards");
            Check(UNMissionPolicy.RescueSpawnBudget(300,4)==300&&UNMissionPolicy.RescueSpawnBudget(375,5)==375,"Normal guard power unchanged");
            for(int existing=0;existing<=300;existing++)
            for(int requested=0;requested<=300;requested++)
            {
                int accepted=UNMissionPolicy.LimitEnemySpawn(requested,existing,d);
                Check(accepted==Math.Min(requested,Math.Max(0,cap-existing)),"Remaining mission enemy slots");
                int extra=UNMissionPolicy.LimitEnemySpawn(UNMissionPolicy.MilitaryDeficit(6,accepted),existing+accepted,d);
                Check(existing>=cap?accepted+extra==0:existing+accepted+extra<=cap,"Native group and military fallback share slider cap");
            }
            Check(UNMissionPolicy.EnemySlots(1,d)==cap-1&&UNMissionPolicy.EnemySlots(cap-1,d)==1&&UNMissionPolicy.EnemySlots(cap,d)==0,"Leader and existing opponents count");
            Check(UNMissionPolicy.EnemySlots(int.MaxValue,d)==0&&UNMissionPolicy.EnemySlots(int.MinValue,d)==cap,"Safe slot bounds");
            for(int existing=0;existing<=300;existing++)
            {
                int slots=UNMissionPolicy.EnemySlots(existing,d);
                Check(UNMissionPolicy.SupportSpawnLimit(false,slots)==int.MaxValue,"Friendly support retains original scaling");
                Check(UNMissionPolicy.SupportSpawnLimit(true,slots)==slots,"Hostile support consumes only remaining enemy slots");
                int first=Math.Min(100,UNMissionPolicy.SupportSpawnLimit(true,slots));
                int second=Math.Min(100,UNMissionPolicy.SupportSpawnLimit(true,UNMissionPolicy.EnemySlots(existing+first,d)));
                Check(existing>=cap?first+second==0:existing+first+second<=cap,"Sequential hostile support respects slider cap");
            }
        }
        Check(UNMissionPolicy.EdgeDepth(0,100,250,250)==0&&UNMissionPolicy.EdgeDepth(238,100,250,250)==11&&
            UNMissionPolicy.EdgeDepth(237,100,250,250)==12,"Edge band boundaries");
        Check(UNMissionPolicy.FairRescueEdge(11,144,400,400),"Fair border cell");
        Check(!UNMissionPolicy.FairRescueEdge(12,100000,100000,0)&&
            !UNMissionPolicy.FairRescueEdge(0,143,100000,0)&&
            !UNMissionPolicy.FairRescueEdge(0,100000,399,0)&&
            !UNMissionPolicy.FairRescueEdge(0,100000,9999,10000),"No center, entry overlap, patient proximity or distance advantage");
        for(int x=0;x<250;x++)for(int z=0;z<250;z++)
        {
            long player=UNMissionPolicy.TileDistanceSquared(x,z,0,125);
            long patient=UNMissionPolicy.TileDistanceSquared(x,z,125,125);
            bool ok=UNMissionPolicy.FairRescueEdge(UNMissionPolicy.EdgeDepth(x,z,250,250),player,patient,15625);
            if(ok)Check((x<12||x>=238||z<12||z>=238)&&player>=144&&patient>=15625,"Reference map fairness");
        }
        Check(UNMissionPolicy.FairRescueEdge(0,249L*249,124L*124+125L*125,15625),"Opposite-side border candidate");
        Console.WriteLine("AP23 difficulty cap, high-threat reference, guard budget and arrival geometry tests passed.");
        // The floor is independent of budget/difficulty, based on actual spawned count.
        for(int kind=-1;kind<=7;kind++)
        for(int actual=0;actual<=100;actual++)
        {
            int missing=UNMissionPolicy.MilitaryDeficit(kind,actual);
            bool military=kind>=3&&kind<=6;
            Check(military?actual+missing==Math.Max(6,actual):missing==0,"Six actual enemies, no changes outside kinds 3-6");
            Check(UNMissionPolicy.MilitaryDeficit(kind,actual+missing)==0,"No second supplement after filling the deficit");
        }
        Check(UNMissionPolicy.MilitaryDeficit(6,1)==5,"Reserved leader counts toward six");
        Check(UNMissionPolicy.MilitaryDeficit(3,0)==6,"Empty native generator still receives six fighters");
        Check(UNMissionPolicy.MilitaryDeficit(4,9)==0,"Do not duplicate an adequate native group");
        foreach(bool suitable in new[]{false,true})
        foreach(bool playerEnemy in new[]{false,true})
        foreach(bool supportedEnemy in new[]{false,true})
        foreach(bool arrest in new[]{false,true})
        foreach(bool leader in new[]{false,true})
        {
            int rank=UNMissionPolicy.ExistingEnemyRank(suitable,playerEnemy,supportedEnemy,arrest,leader);
            Check((rank>=0)==(suitable&&playerEnemy&&(!arrest||leader)),"Reject unsuitable/neutral factions and unavailable arrest leaders");
            if(rank>=0)Check(rank==(supportedEnemy?0:1),"Prefer double hostility without requiring it");
        }
        // Exhaustive goodwill boundaries: empty and compliant prisons share recovery policy.
        for(int g=-100;g<=100;g++)
        {
            int next=g+UNRules.Recovery(g,false);
            Check(next==(g<0?Math.Min(0,g+10):g),"Recovery at "+g);
            Check(UNRules.Recovery(g,true)==0,"Violation must block recovery at "+g);
        }
        for(int count=0;count<100;count++)Check(UNRules.MixedHousingPenalty(count)==(count==0?0:-10),"Mixed penalty must not scale with prisoner count");
        Check(UNRules.AssignmentThreshold(false)==0,"Ordinary threshold");
        Check(UNRules.AssignmentThreshold(true)==50,"Advanced threshold");
        int[] tiers={-50,-65,-80,-90,-100};
        float[] multipliers={1.5f,2f,3f,4f,5f}, days={12f,9f,6f,4f,3f};
        for(int i=0;i<tiers.Length;i++)
        {
            Check(Math.Abs(UNRules.InterventionMultiplier(tiers[i])-multipliers[i])<0.0001f,"Multiplier at "+tiers[i]);
            Check(Math.Abs(UNRules.InterventionDays(tiers[i])-days[i])<0.0001f,"Days at "+tiers[i]);
        }
        for(int g=-100;g<=100;g++) Check(UNRules.InterventionActive(g)==(g<=-50),"Intervention boundary "+g);
        for(int g=-99;g<=-50;g++)
        {
            Check(UNRules.InterventionMultiplier(g)<UNRules.InterventionMultiplier(g-1),"Increasing strength at "+g);
            Check(UNRules.InterventionDays(g)>UNRules.InterventionDays(g-1),"Shorter interval at "+g);
        }
        Check(Math.Abs(UNRules.InterventionMultiplier(-57)-(1.5f+7f/15f*0.5f))<0.0001f,"Linear interpolation");
        Check(UNRules.InterventionDays(-95)==3.5f,"Linear days interpolation");
        foreach(int required in new[]{30,40})
        {
            var delivery=new UNSupplyProgress();
            Check(!delivery.TryClaim(required),"No reward without goods");
            foreach(int stack in new[]{7,0,12})delivery.Delivered+=delivery.TakeCount(required,stack);
            Check(delivery.Delivered==19 && !delivery.TryClaim(required),"Partial delivery does not pay");
            // Simulate a save/reload using the two persisted values.
            delivery=new UNSupplyProgress{Delivered=delivery.Delivered,Rewarded=delivery.Rewarded};
            int take=delivery.TakeCount(required,75);
            Check(take==required-19,"Only the missing goods are removed after reload");
            delivery.Delivered+=take;
            Check(delivery.TryClaim(required),"Completed objective pays");
            Check(!delivery.TryClaim(required) && delivery.TakeCount(required,75)==0,"Repeated callback cannot pay or consume again");
            delivery=new UNSupplyProgress{Delivered=delivery.Delivered,Rewarded=delivery.Rewarded};
            Check(!delivery.TryClaim(required),"Reward guard survives reload");
        }
        Check(!UNSupplyProgress.Expired(599999) && UNSupplyProgress.Expired(600000),"Deadline boundary");
        for(int goodwill=-100;goodwill<=100;goodwill++)
        {
            int[] counts=new int[3];
            for(int slot=0;slot<10;slot++){int tier=UNMissionPolicy.SlotTier(slot,goodwill);if(tier>=0)counts[tier]++;}
            Check(counts[0]==(goodwill<0?0:goodwill<50?10:5),"Ordinary pool count at "+goodwill);
            Check(counts[1]==(goodwill<50?0:goodwill<80?5:4),"Advanced pool count at "+goodwill);
            Check(counts[2]==(goodwill<80?0:1),"Elite pool count at "+goodwill);
            int penalty=UNMissionPolicy.InactivityPenalty(goodwill);
            Check(penalty<=0&&penalty>=-10,"Inactivity magnitude");
            Check(goodwill<=50?penalty==0:goodwill+penalty>=50,"Inactivity floor");
        }
        Check(UNMissionPolicy.ExcessSilver(95,20)==1500,"+95 plus 20 pays 1500 overflow");
        Check(UNMissionPolicy.ExcessSilver(100,10)+UNMissionPolicy.ScaledSilver(0,1)==2500,"Ordinary at cap");
        Check(UNMissionPolicy.ExcessSilver(100,20)+UNMissionPolicy.ScaledSilver(1,1)==7000,"Advanced at cap");
        Check(UNMissionPolicy.ExcessSilver(100,30)+UNMissionPolicy.ScaledSilver(2,1)==13000,"Elite at cap");
        Check(UNMissionPolicy.ScaledSilver(1,5)==25000&&UNMissionPolicy.ExcessSilver(95,20)==1500,"Difficulty scales regular silver only");
        // Native End must be confirmed before rewards; duplicate callbacks and partial objectives never pay.
        foreach(bool accepted in new[]{false,true})
        foreach(bool settled in new[]{false,true})
        foreach(bool achieved in new[]{false,true})
        {
            Check(!UNMissionPolicy.CanSettle(accepted,settled,false,false,achieved),"Ongoing quest never settles");
            Check(UNMissionPolicy.CanSettle(accepted,settled,true,false,achieved)==(accepted&&!settled&&achieved),"Success requires accepted proven objective");
            Check(UNMissionPolicy.CanSettle(accepted,settled,false,true,achieved)==(accepted&&!settled),"Failure settles once");
        }
        Check(UNMissionPolicy.RemainingAfterAttempt(1500,1000,500,true)==1000,"Placement callback not counted twice");
        Check(UNMissionPolicy.RemainingAfterAttempt(1500,1500,500,true)==1000,"Successful placement without callback");
        Check(UNMissionPolicy.RemainingAfterAttempt(1500,1350,500,false)==1350,"Partial merge on failure");
        Check(UNMissionPolicy.RemainingAfterAttempt(1500,1500,500,false)==1500,"Blocked placement preserves balance");
        Check(UNMissionPolicy.RemainingAfterDropDispatch(1500,false)==1500,"No pod: keep pending silver");
        Check(UNMissionPolicy.RemainingAfterDropDispatch(1500,true)==0,"Dispatched pod clears full payment");
        Check(UNMissionPolicy.RemainingAfterDropDispatch(0,true)==0,"Dispatched payment cannot be replayed");
        // Display arithmetic: one game day is 60,000 ticks, round up until deadline.
        Check(UNMissionPolicy.DisplayMinutes(60000)==1440,"24 hours per game day");
        Check(UNMissionPolicy.DisplayMinutes(2500)==60,"Game hour");
        Check(UNMissionPolicy.DisplayMinutes(1)==1&&UNMissionPolicy.DisplayMinutes(0)==0&&UNMissionPolicy.DisplayMinutes(-1)==0,"No premature zero");
        Check(UNMissionPolicy.DisplayMinutes(62500)==1500,"Day and hour");
        Check(UNMissionPolicy.DisplayMinutes(int.MaxValue)>0,"Long display avoids overflow");
        Check(UNMissionPolicy.RemainingTicks(60000,60000)==0&&UNMissionPolicy.RemainingTicks(60000,60001)==0&&UNMissionPolicy.RemainingTicks(60000,59999)==1,"Exact mission deadline display");
        Check(UNMissionPolicy.TicksUntil(100,101)==0&&UNMissionPolicy.TicksUntil(100,99)==1,"Absolute deadline display");
        Check(!UNMissionPolicy.HasOfferDeadline(-1)&&!UNMissionPolicy.HasOfferDeadline(0)&&!UNMissionPolicy.HasOfferDeadline(int.MaxValue)&&UNMissionPolicy.HasOfferDeadline(180000),"Offer deadline sentinels");
        Check(UNMissionPolicy.DefenseRemaining(-1,60000,100)==60000,"Defense timer starts on visit");
        Check(UNMissionPolicy.DefenseRemaining(100,60000,60099)==1&&UNMissionPolicy.DefenseRemaining(100,60000,60100)==0,"Exact defense timer");
        for(int mask=0;mask<64;mask++)
        {
            bool known=(mask&1)!=0,dead=(mask&2)!=0,downed=(mask&4)!=0,detained=(mask&8)!=0,exit=(mask&16)!=0,returned=(mask&32)!=0;
            Check(UNMissionPolicy.EnemyNeutralized(known,dead,downed,detained,exit,returned)==(known&&(dead||downed||detained||exit&&!returned)),"Enemy proof "+mask);
            Check(UNMissionPolicy.DefenseComplete(known,dead,downed?0:1,detained,exit,returned)==(mask==63),"Defense proof "+mask);
        }
        for(int mask=0;mask<32;mask++)
            Check(UNMissionPolicy.DirectPickupComplete((mask&1)!=0,(mask&2)!=0,(mask&4)!=0,(mask&8)!=0,(mask&16)!=0)==(mask==31),"Direct pickup proof "+mask);
        Check(!UNMissionPolicy.OfferExpired(180000,179999)&&UNMissionPolicy.OfferExpired(180000,180000)&&UNMissionPolicy.OfferExpired(180000,180001),"Offer exact expiry");
        Check(!UNMissionPolicy.OfferExpired(-1,int.MaxValue)&&!UNMissionPolicy.OfferExpired(int.MaxValue,int.MaxValue),"No expiry sentinel");
        for(int required=1;required<=40;required++)for(int delivered=0;delivered<=required;delivered++)for(int available=0;available<=45;available++)
            Check(UNMissionPolicy.SupplyTake(required,delivered,available)==Math.Min(required-delivered,available),"Supply exact remainder");
        for(int mask=0;mask<8;mask++)
        {
            bool a=(mask&1)!=0,b=(mask&2)!=0,c=(mask&4)!=0;
            Check(UNMissionPolicy.CanQueueSilver(a,b?1500:0,c)==(mask==0),"Queue once "+mask);
            Check(UNMissionPolicy.DispatchOutcome(a,b,c)==(a?1:b||c?2:0),"Spawn proof "+mask);
        }
        Check(UNMissionPolicy.CanDispatchSilver(1500,false,100,100)&&!UNMissionPolicy.CanDispatchSilver(1500,false,99,100),"Retry timing");
        Check(!UNMissionPolicy.CanDispatchSilver(1500,true,int.MaxValue,0)&&!UNMissionPolicy.CanDispatchSilver(0,false,100,0),"Never replay uncertain or paid");
        Check(UNMissionPolicy.SupplementBaseAmount(0)==30&&UNMissionPolicy.SupplementBaseAmount(1)==90,"Original follow-up base");
        Check(UNMissionPolicy.ParcelLedgerState(1500,0,1500)==0&&UNMissionPolicy.ParcelLedgerState(1500,500,1000)==0,"Exact remaining payment");
        Check(UNMissionPolicy.ParcelLedgerState(1500,1500,1500)==1,"Stale parcel cannot replay paid balance");
        Check(UNMissionPolicy.ParcelLedgerState(1500,500,1500)==2&&UNMissionPolicy.ParcelLedgerState(0,1,100)==2,"Inconsistent ledger held");
        Check(UNMissionPolicy.ParcelLedgerState(0,0,1500)==0,"Legacy unknown total remains payable");
        foreach(int missionDays in new[]{3,15,20,25,30,40})
        {
            int deadline=missionDays*60000;
            Check(UNMissionPolicy.RemainingTicks(deadline,deadline-1)==1&&UNMissionPolicy.RemainingTicks(deadline,deadline)==0&&
                UNMissionPolicy.RemainingTicks(deadline,deadline+1)==0,"Mission deadline boundary "+missionDays);
        }
        // Only active site reservations, home maps, protected units and native safety block removal.
        for(int mask=0;mask<16;mask++)
            Check(UNMissionPolicy.CanCloseSite((mask&1)!=0,(mask&2)!=0,(mask&4)!=0,(mask&8)!=0)==(mask==0),"Cleanup blockers "+mask);
        Check(UNMissionPolicy.CanCloseSite(false,false,false,false),"Finished site closes regardless of abandoned cargo or ordinary NPCs");
        for(int kind=0;kind<=6;kind++)
            Check(UNMissionPolicy.UsesGuestStay(kind)==(kind==1||kind==2||kind==3),"Civilian guest types only "+kind);
        Check(!UNMissionPolicy.GuestStayComplete(-1,60000),"No stay without recovery");
        Check(!UNMissionPolicy.GuestStayComplete(1234,61233)&&UNMissionPolicy.GuestStayComplete(1234,61234),"Exactly 24 game hours");
        Check(UNMissionPolicy.GuestTicksRemaining(1234,31234)==30000,"Individual remaining stay");
        Check(UNMissionPolicy.GuestTicksRemaining(-1,70000)==60000,"Relapse restarts stay");
        Check(UNMissionPolicy.GuestTicksRemaining(1234,61235)==0,"No negative countdown");
        Check(UNMissionPolicy.ValidGuestCountdown(0,30000,true)==30000,"Live valid timer");
        Check(UNMissionPolicy.ValidGuestCountdown(-1,30000,true)==-1&&UNMissionPolicy.ValidGuestCountdown(0,30000,false)==-1,"No ETA for unstarted or invalid stay");
        Check(UNMissionPolicy.GroupGuestCountdown(3,new[]{0,1200,6000})==6000,"Latest individual defines group ETA");
        Check(UNMissionPolicy.GroupGuestCountdown(3,new[]{0,-1,6000})==-1&&UNMissionPolicy.GroupGuestCountdown(3,new[]{0,6000})==-1,"Pending or missing guest invalidates ETA");
        Check(UNMissionPolicy.GroupGuestCountdown(0,new int[0])==0,"All departed");
        Check(!UNMissionPolicy.NeedsGuestPickup(0,59999,true,true,false),"No pickup before full day");
        Check(UNMissionPolicy.NeedsGuestPickup(0,60000,true,true,true)&&UNMissionPolicy.NeedsGuestPickup(0,60000,true,false,false),"Immediate fallback for downed or no route");
        Check(!UNMissionPolicy.NeedsGuestPickup(0,74999,true,false,true)&&UNMissionPolicy.NeedsGuestPickup(0,75000,true,false,true),"Six game hours for natural exit");
        Check(!UNMissionPolicy.NeedsGuestPickup(0,100000,false,true,false)&&!UNMissionPolicy.NeedsGuestPickup(-1,100000,true,true,false),"Relapse invalidates fallback");
        Check(UNMissionPolicy.ExitGraceRemaining(0,60000)==15000&&UNMissionPolicy.ExitGraceRemaining(0,75000)==0,"Fallback countdown");
        for(int mask=0;mask<64;mask++)
            Check(UNMissionPolicy.CanConfirmGuestLaunch((mask&1)!=0,(mask&2)!=0,(mask&4)!=0,(mask&8)!=0,(mask&16)!=0,(mask&32)!=0)==(mask==61),"Guest launch proof "+mask);
        Check(!UNMissionPolicy.AllDeparted(5,4)&&UNMissionPolicy.AllDeparted(5,5)&&!UNMissionPolicy.AllDeparted(0,0),"No partial or empty group completion");
        for(int required=1;required<=20;required++)
        for(int departed=0;departed<=required;departed++)
        for(int remaining=0;remaining<=required;remaining++)
        for(int field=0;field<=remaining;field++)
            Check(UNMissionPolicy.MedicalObjectivesComplete(required,remaining,field,departed)==
                (remaining+departed==required&&field==remaining),"Medical group accounting");
        Check(!UNMissionPolicy.MedicalObjectivesComplete(0,0,0,0),"No empty medical success");
        Check(!UNMissionPolicy.MedicalObjectivesComplete(4,3,3,2),"No duplicated credit");
        for(int mask=0;mask<8;mask++)
            Check(UNMissionPolicy.CanCountFieldRecovery((mask&1)!=0,(mask&2)!=0,(mask&4)!=0)==(mask==5),"Field route proof "+mask);
        for(int mask=0;mask<64;mask++)
            Check(UNMissionPolicy.MedicalRecoveryComplete((mask&1)!=0,(mask&2)!=0,(mask&4)!=0,
                (mask&8)!=0?1:0,(mask&16)!=0?1:0,(mask&32)!=0)==(mask==33),"Medical recovery conditions "+mask);
        // Migration only trusts persisted outcomes or complete positive evidence.
        for(int mask=0;mask<32;mask++)
        {
            bool finished=(mask&1)!=0,achieved=(mask&2)!=0,deliveryProof=(mask&4)!=0,shuttleProof=(mask&8)!=0,guestProof=(mask&16)!=0;
            int expected=finished?(achieved?1:-1):(achieved||deliveryProof||shuttleProof||guestProof?1:0);
            Check(UNMissionPolicy.RecordedOutcome(finished,achieved,deliveryProof,shuttleProof,guestProof)==expected,"Saved outcome "+mask);
        }
        Check(UNMissionPolicy.StoredDeliveryComplete(new[]{10,20},new[]{10,20},2),"Complete saved delivery");
        Check(!UNMissionPolicy.StoredDeliveryComplete(new[]{10,20},new[]{10,19},2),"Partial saved delivery");
        Check(!UNMissionPolicy.StoredDeliveryComplete(new int[0],new int[0],0),"Empty saved delivery is not proof");
        Check(!UNMissionPolicy.StoredDeliveryComplete(new[]{0},new[]{0},1),"Zero demand is not proof");
        Check(!UNMissionPolicy.StoredDeliveryComplete(new[]{10},new[]{11},1),"Corrupt overdelivery is not proof");
        Check(!UNMissionPolicy.StoredDeliveryComplete(new[]{10},null,1),"Missing saved data is not proof");
        for(int mask=0;mask<16;mask++)
            Check(UNMissionPolicy.LegacyPaymentUncertain((mask&1)!=0,(mask&2)!=0,(mask&4)!=0,(mask&8)!=0)==(mask==1),"Legacy payment guard "+mask);
        Check(UNMissionPolicy.RestoredRefillAt(300000,100000)==300000,"Preserve later refill");
        Check(UNMissionPolicy.RestoredRefillAt(0,100000)==280000,"Restore cooldown from original acceptance");
        // Failure after merging some silver must leave only the undelivered remainder.
        int pending=1500, physical=0;
        foreach(int actual in new[]{120,380}){pending=UNMissionPolicy.RemainingAfterPlacement(pending,actual);physical+=actual;}
        Check(pending==1000&&physical==500,"Partly failed placement ledger");
        int restoredPending=pending;
        foreach(int actual in new[]{500,500}){restoredPending=UNMissionPolicy.RemainingAfterPlacement(restoredPending,actual);physical+=actual;}
        Check(restoredPending==0&&physical==1500,"Reload retries only unpaid silver");
        Check(UNCrimePolicy.PollutionPenalty(0,100)==0,"Unattributed and clean cells cause no periodic penalty");
        Check(UNCrimePolicy.PollutionPenalty(1,100)==10&&UNCrimePolicy.PollutionPenalty(24,100)==10,"Low pollution tier");
        Check(UNCrimePolicy.PollutionPenalty(25,100)==20&&UNCrimePolicy.PollutionPenalty(74,100)==20,"Middle pollution tier");
        Check(UNCrimePolicy.PollutionPenalty(75,100)==50&&UNCrimePolicy.PollutionPenalty(100,100)==50,"High pollution tier");
        int wasteRemainder=0;
        Check(UNCrimePolicy.WastePenalty(ref wasteRemainder,4)==0&&wasteRemainder==4,"First waste remainder");
        Check(UNCrimePolicy.WastePenalty(ref wasteRemainder,4)==1&&wasteRemainder==3,"4 plus 4 waste packs");
        Check(UNCrimePolicy.InWindow(600000,1)&&!UNCrimePolicy.InWindow(600000,0),"Rolling ten-day crime boundary");
        Check(UNCrimePolicy.Aggression(true,true,false)==75,"Aggression uses highest tier once");
        Check(UNCrimePolicy.UNAttackPoints(false,false)==50&&UNCrimePolicy.UNAttackPoints(true,false)==75&&UNCrimePolicy.UNAttackPoints(false,true)==75,"UN attack minimum and existing aggravating tiers");
        Check(UNCrimePolicy.UNAttackQualifies(true,true,true,true,true,true),"Forced direct attack counts even during hostilities");
        Check(!UNCrimePolicy.UNAttackQualifies(true,true,true,false,true,false),"Automatic defense against hostile UN excluded");
        Check(UNCrimePolicy.UNAttackQualifies(true,true,true,false,false,false),"Initial uncommanded aimed attack on neutral UN");
        Check(!UNCrimePolicy.UNAttackQualifies(true,true,true,false,false,true),"Automatic counterfire during local UN defence excluded");
        Check(UNCrimePolicy.UNAttackQualifies(true,true,true,true,false,true),"Explicit new order during local UN defence still counted");
        Check(!UNCrimePolicy.UNAttackQualifies(true,true,false,true,false,false),"Accidental impact not a direct attack");
        Check(!UNCrimePolicy.UNAttackQualifies(true,false,true,true,false,false),"Other factions unchanged");
        Check(!UNCrimePolicy.UNAttackQualifies(false,true,true,true,false,false),"Third party excluded");
        Check(UNCrimePolicy.NewUNAttack(-1,5,-1,100),"First forced attack");
        Check(!UNCrimePolicy.NewUNAttack(5,5,100,100000),"Same persistent order never double charged");
        Check(UNCrimePolicy.NewUNAttack(5,6,100,101),"New order immediately counted");
        Check(!UNCrimePolicy.NewUNAttack(5,-1,100,101)&&UNCrimePolicy.NewUNAttack(5,-1,100,280),"Jobless shot needs a quiet gap after explicit order");
        Check(!UNCrimePolicy.NewUNAttack(-1,-1,100,279)&&UNCrimePolicy.NewUNAttack(-1,-1,100,280),"Jobless burst quiet interval");
        Check(UNCrimePolicy.NewUNAttack(-1,6,100,101),"Explicit order after jobless attack");
        Check(UNRules.DefenseEngagementTicks==1500&&UNRules.DefenseCheckTicks==30,"Defensive response timing");
        for(int mask=0;mask<8;mask++)
        {
            bool defender=(mask&1)!=0,attacker=(mask&2)!=0,map=(mask&4)!=0;
            Check(UNRules.DefenseActive(100,101,defender,attacker,map)==(mask==7),"Local defensive validity "+mask);
            Check(!UNRules.DefenseActive(101,101,defender,attacker,map),"Expiry stops defence "+mask);
        }
        Check(!UNMissionPolicy.CoreEligible(0)&&UNMissionPolicy.CoreEligible(1)&&UNMissionPolicy.CoreEligible(2),"Core reward ranks");
        foreach(int tier in new[]{0,1,2})
        {
            int persona=0,tech=0,both=0;
            for(int p=0;p<100;p++)for(int t=0;t<100;t++)
            {
                int mask=UNMissionPolicy.CoreMask(tier,(p+0.5f)/100f,(t+0.5f)/100f);
                if((mask&1)!=0)persona++;
                if((mask&2)!=0)tech++;
                if(mask==3)both++;
            }
            Check(persona==(tier==0?0:500)&&tech==(tier==0?0:1000)&&both==(tier==0?0:50),"Independent core reward probabilities "+tier);
        }
        Check(UNMissionPolicy.CoreMask(1,.05f,.10f)==0,"Exact probability boundaries");
        Check(UNMissionPolicy.LauncherChance==.10f,"UN launcher generation probability");
        // AP21: random pattern, bounded radius/spacing, safe map clipping, and equipment-only speed.
        var full=UNLiberationPattern.Candidates((x,z)=>true);
        var clipped=UNLiberationPattern.Candidates((x,z)=>x>=-5&&z>=-15&&(x+30)*(x+30)+z*z>=13*13);
        foreach(var candidates in new[]{full,clipped})
        {
            var patterns=new System.Collections.Generic.HashSet<string>();
            for(int seed=0;seed<128;seed++)
            {
                Check(UNLiberationPattern.TrySelect(candidates,seed,out var salvo),"AP21 complete salvo");
                Check(salvo.Length==9,"AP21 nine shots");
                for(int i=0;i<salvo.Length;i++)
                {
                    var p=salvo[i];
                    Check(p.X*p.X+p.Z*p.Z<=22*22,"AP21 radius");
                    Check(candidates.Exists(c=>c.X==p.X&&c.Z==p.Z),"AP21 eligible map cell");
                    for(int j=0;j<i;j++)
                    {
                        int dx=p.X-salvo[j].X,dz=p.Z-salvo[j].Z;
                        Check(dx*dx+dz*dz>=8*8,"AP21 spacing");
                    }
                }
                patterns.Add(string.Join(";",System.Linq.Enumerable.Select(salvo,p=>p.X+","+p.Z)));
            }
            Check(patterns.Count>120,"AP21 varied patterns");
        }
        Check(!UNLiberationPattern.TrySelect(UNLiberationPattern.Candidates((x,z)=>x*x+z*z<=1),0,out var partial)&&partial==null,"AP21 no partial salvo");
        Check(UNLiberationPattern.Movement(4.6f,true)==4.6f*0.25f&&UNLiberationPattern.Movement(4.6f,false)==4.6f,"AP21 equipped-only movement");
        Check(UNLiberationPattern.Movement(8f,true)==2f&&UNLiberationPattern.Movement(0f,true)==0f,"AP21 proportional movement");
        Console.WriteLine("AP21 pattern and movement tests passed.");
        Check(UNPeacefulArrestPolicy.HoldTicks==300,"AP25 five normal-speed seconds");
        for(int mask=0;mask<32;mask++)
            Check(UNPeacefulArrestPolicy.CanHold((mask&1)!=0,(mask&2)!=0,(mask&4)!=0,(mask&8)!=0,(mask&16)!=0)==(mask==31),"AP25 all hold prerequisites");
        for(int mask=0;mask<16;mask++)
            Check(UNPeacefulArrestPolicy.ShouldReturn((mask&1)!=0,(mask&2)!=0,(mask&4)!=0,(mask&8)!=0)==(mask==15),"AP25 return only after successful full hold");
        Check(UNPeacefulArrestPolicy.Adjacent(4,4,5,5)&&!UNPeacefulArrestPolicy.Adjacent(4,4,6,4),"AP25 adjacency");
        Console.WriteLine("AP25 arrest policy tests passed.");
        foreach(UNGeneProcedurePolicy.Procedure mode in Enum.GetValues(typeof(UNGeneProcedurePolicy.Procedure)))
        for(int mask=0;mask<4;mask++)
        {
            bool died=(mask&1)!=0,applied=(mask&2)!=0;
            Check(UNGeneProcedurePolicy.Charge(mode,died,applied)==
                (died||(mode!=UNGeneProcedurePolicy.Procedure.RipperCancel&&applied)),"AP26 completed treatment or actual lethal cancellation");
        }
        Console.WriteLine("AP26 gene procedure policy tests passed.");
        Check(UNLeadershipPolicy.SeniorCandidates==3,"AP27 senior candidate count");
        Check(UNLeadershipPolicy.Score(100,100,20,1000,1000,20)==100,"AP27 full score");
        Check(UNLeadershipPolicy.Score(100,100,0,0,1000,0)==50,"AP27 tenure weight");
        Check(UNLeadershipPolicy.Score(50,100,20,1000,1000,20)==75,"AP27 other weights");
        Check(UNLeadershipPolicy.AfterDeath(101)==50&&UNLeadershipPolicy.AfterDeath(100)==50&&UNLeadershipPolicy.AfterDeath(1)==0,"AP27 death halves aggregate");
        Check(UNLeadershipPolicy.Open(false,true,false)&&!UNLeadershipPolicy.Open(true,true,true)&&!UNLeadershipPolicy.Open(false,false,false),"AP27 locked debts persist, consumed do not");
        Console.WriteLine("AP27 leadership policy tests passed.");
        Console.WriteLine("All convention state, rescue scaling, prison, intervention, supply, mission pool, silver, core reward, pollution and crime-window assertions passed.");
    }
}
