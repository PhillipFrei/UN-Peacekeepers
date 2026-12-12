using System;
using System.Collections.Generic;
namespace UNPeacekeepers
{
    public static class UNMissionPolicy
    {
        public static bool NeedsRescueGuards(int kind)=>kind==1||kind==2;
        public static int MilitaryDeficit(int kind,int spawned)=>kind>=3&&kind<=6?Math.Max(0,6-Math.Max(0,spawned)):0;
        // -1 excludes a faction; neutral templates are handled by the isolated fallback.
        public static int ExistingEnemyRank(bool suitable,bool hostilePlayer,bool hostileSupported,bool requireLeader,bool leaderAvailable)
            =>!suitable||!hostilePlayer||(requireLeader&&!leaderAvailable)?-1:hostileSupported?0:1;
        // 300 points / 75 = four early-game guards before the existing mission slider.
        public static float RescueGuardBudget(float threat,float difficulty)
            =>Math.Max(300f,Math.Max(0f,threat)*1.5f)*Math.Max(.25f,Math.Min(5f,difficulty));
        public const int MaxMissionEnemies=200;
        // The slider applies once to the point budget and separately bounds the number
        // of bodies; the latter is a ceiling, not a second point multiplier.
        public static int MissionEnemyCap(float difficulty)
            =>(int)Math.Round(MaxMissionEnemies*Math.Max(.25f,Math.Min(1f,float.IsNaN(difficulty)?1f:difficulty)),MidpointRounding.AwayFromZero);
        public static int EnemySlots(int existing,float difficulty=1f)
        {
            int cap=MissionEnemyCap(difficulty);
            return cap-Math.Min(cap,Math.Max(0,existing));
        }
        public static int LimitEnemySpawn(int requested,int existing,float difficulty=1f)
            =>Math.Min(Math.Max(0,requested),EnemySlots(existing,difficulty));
        // A nominal support faction may have become hostile between offer and arrival.
        // Do not impose the enemy cap on actual friendly reinforcements.
        public static int SupportSpawnLimit(bool hostile,int remainingSlots)
            =>hostile?Math.Max(0,Math.Min(MaxMissionEnemies,remainingSlots)):int.MaxValue;
        // Clamp before integer conversion: huge modded storyteller budgets cannot overflow.
        public static int RescueGuardCount(float budget,float difficulty=1f)=>float.IsNaN(budget)?1:
            (int)Math.Min(MissionEnemyCap(difficulty),Math.Max(1,Math.Round(budget/75f,MidpointRounding.AwayFromZero)));
        // If the count is capped, do not transfer the unused budget into stronger guards.
        public static float RescueSpawnBudget(float budget,int count)
            =>count<=0||float.IsNaN(budget)?0f:
                budget/75f>=count+.5f?75f*count:Math.Max(0f,budget);
        public const int RescueEdgeDepth=12, RescuePlayerClearance=12, RescuePatientClearance=20;
        public static int EdgeDepth(int x,int z,int width,int height)
            =>Math.Min(Math.Min(x,width-1-x),Math.Min(z,height-1-z));
        public static long TileDistanceSquared(int ax,int az,int bx,int bz)
        {
            long dx=(long)ax-bx,dz=(long)az-bz;
            return dx*dx+dz*dz;
        }
        public static bool FairRescueEdge(int depth,long playerDistance,long patientDistance,long playerToPatients)
            =>depth>=0&&depth<RescueEdgeDepth&&
                playerDistance>=RescuePlayerClearance*RescuePlayerClearance&&
                patientDistance>=RescuePatientClearance*RescuePatientClearance&&patientDistance>=playerToPatients;
        // Persisted state: 0 waiting, 1 offered, 2 signed, 3 declined.
        public static bool ResolveConvention(ref int state,bool accept)
        {if(state!=1)return false;state=accept?2:3;return true;}
        public const int RefillTicks=180000, InactivityTicks=600000, MaxActive=5;
        // 60,000 ticks = 24 game hours. Round UP so a live deadline never displays zero early.
        public static int RemainingTicks(int limit,int elapsed)
            =>(int)Math.Min(int.MaxValue,Math.Max(0L,(long)limit-Math.Max(0,elapsed)));
        public static int TicksUntil(int deadline,int now)
            =>(int)Math.Min(int.MaxValue,Math.Max(0L,(long)deadline-now));
        public static int DisplayMinutes(int ticks)
            =>(int)(((long)Math.Max(0,ticks)*1440+59999)/60000);
        public static bool HasOfferDeadline(int tick)=>tick>0&&tick<int.MaxValue;
        public static int SupplementBaseAmount(int tier)=>tier==0?30:90;
        // 0=valid/unrecorded total, 1=already fully dispatched, 2=inconsistent.
        public static int ParcelLedgerState(int total,int dispatched,int pending)
            =>total<0||dispatched<0||pending<=0||dispatched>total?2:total==0?0:
              dispatched==total?1:(long)dispatched+pending==total?0:2;
        public static bool OfferExpired(int deadline,int now)=>HasOfferDeadline(deadline)&&now>=deadline;
        public static int SupplyRemaining(int required,int delivered)=>Math.Max(0,required-Math.Max(0,delivered));
        public static int SupplyTake(int required,int delivered,int available)=>Math.Min(SupplyRemaining(required,delivered),Math.Max(0,available));
        public static bool CanQueueSilver(bool queued,int recordedTotal,bool existingParcel)=>!queued&&recordedTotal==0&&!existingParcel;
        // An exception during an attempted spawn is ambiguous without positive spawn evidence.
        // 0=retryable, 1=dispatched, 2=hold for review (never auto-replay).
        public static int DispatchOutcome(bool spawned,bool spawnAttempted,bool cargoExposed)
            =>spawned?1:spawnAttempted||cargoExposed?2:0;
        public static bool CanDispatchSilver(int pending,bool uncertain,int now,int retryAt)
            =>pending>0&&!uncertain&&now>=retryAt;
        public static int RemainingAfterDropDispatch(int pending,bool dispatched)=>dispatched?0:Math.Max(0,pending);
        public static int RemainingAfterPlacement(int pending,int placed)=>Math.Max(0,pending-Math.Max(0,placed));
        // A native terminal state, acceptance and a proven objective are required for success.
        public static bool CanSettle(bool accepted,bool settled,bool endedSuccess,bool endedFailed,bool achieved)
            =>accepted&&!settled&&((endedSuccess&&achieved)||(!endedSuccess&&endedFailed));
        // A successful placement means the full requested amount was placed, even if a callback
        // was omitted. A failed placement can still have merged part of the stack.
        public static int RemainingAfterAttempt(int before,int callbackRemaining,int requested,bool placed)
            =>placed?Math.Min(callbackRemaining,RemainingAfterPlacement(before,requested)):callbackRemaining;
        // Loose cargo, loot and ordinary NPCs are intentionally not cleanup blockers.
        public static bool CanCloseSite(bool reserved,bool playerHome,bool protectedUnits,bool nativeBlocked)
            =>!reserved&&!playerHome&&!protectedUnits&&!nativeBlocked;
        public const int GuestStayTicks=60000, GuestExitGraceTicks=15000, GuestPickupRetryTicks=2500;
        public static int ValidGuestCountdown(int since,int now,bool eligible)
            =>eligible&&since>=0?GuestTicksRemaining(since,now):-1;
        public static int GroupGuestCountdown(int expectedRemaining,IEnumerable<int> countdowns)
        {
            if(expectedRemaining<0||countdowns==null)return -1;
            int count=0,max=0;
            foreach(int ticks in countdowns){if(ticks<0)return -1;count++;max=Math.Max(max,ticks);}
            return count==expectedRemaining?max:-1;
        }
        public static int ExitGraceRemaining(int since,int now)
            =>since<0?GuestExitGraceTicks:(int)Math.Max(0L,Math.Min(GuestExitGraceTicks,(long)since+GuestStayTicks+GuestExitGraceTicks-now));
        public static bool NeedsGuestPickup(int since,int now,bool eligible,bool downed,bool exitAvailable)
            =>eligible&&GuestStayComplete(since,now)&&(downed||!exitAvailable||ExitGraceRemaining(since,now)==0);
        public static bool CanConfirmGuestLaunch(bool active,bool aborting,bool beforeDeadline,bool allBoarded,bool allEligible,bool satisfied)
            =>active&&!aborting&&beforeDeadline&&allBoarded&&allEligible&&satisfied;
        public static bool UsesGuestStay(int kind)=>kind==1||kind==2||kind==3;
        public static bool GuestStayComplete(int since,int now)=>since>=0&&(long)now-since>=GuestStayTicks;
        public static int GuestTicksRemaining(int since,int now)=>since<0?GuestStayTicks:(int)Math.Max(0,Math.Min(GuestStayTicks,(long)since+GuestStayTicks-now));
        public static int DefenseRemaining(int began,int duration,int now)
            =>began<0?Math.Max(0,duration):RemainingTicks(duration,TicksUntil(now,began));
        public static bool EnemyNeutralized(bool known,bool dead,bool downed,bool detained,bool confirmedExit,bool returned)
            =>known&&(dead||downed||detained||(confirmedExit&&!returned));
        public static bool DefenseComplete(bool beforeDeadline,bool timerStarted,int remaining,bool peopleSafe,bool structureSafe,bool enemiesNeutralized)
            =>beforeDeadline&&timerStarted&&remaining==0&&peopleSafe&&structureSafe&&enemiesNeutralized;
        public static bool DirectPickupComplete(bool beforeDeadline,bool targetAlive,bool boarded,bool eligible,bool satisfied)
            =>beforeDeadline&&targetAlive&&boarded&&eligible&&satisfied;
        public static bool AllDeparted(int required,int departed)=>required>0&&departed==required;
        // Only mutually exclusive, verified patient routes may contribute to success.
        public static bool MedicalObjectivesComplete(int required,int remaining,int fieldRecovered,int departed)
            =>required>0&&remaining>=0&&departed>=0&&fieldRecovered>=0&&
              (long)remaining+departed==required&&fieldRecovered==remaining;
        public static bool CanCountFieldRecovery(bool atField,bool homePath,bool recovered)
            =>atField&&!homePath&&recovered;
        public static bool MedicalRecoveryComplete(bool alive,bool bleeding,bool anesthetized,int acuteInjuries,int activeIllnesses,bool requiredImplantPresent)
            =>alive&&!bleeding&&!anesthetized&&acuteInjuries==0&&activeIllnesses==0&&requiredImplantPresent;
        // A saved explicit outcome takes precedence over reconstruction; never turn a recorded failure into success.
        public static int RecordedOutcome(bool finished,bool achieved,bool delivered,bool shuttleConfirmed,bool guestsDeparted)
            =>finished?(achieved?1:-1):achieved||delivered||shuttleConfirmed||guestsDeparted?1:0;
        public static bool StoredDeliveryComplete(IList<int> required,IList<int> delivered,int goodsCount)
        {
            if(required==null||delivered==null||goodsCount<=0||required.Count!=goodsCount||delivered.Count!=goodsCount)return false;
            for(int i=0;i<goodsCount;i++)if(required[i]<=0||delivered[i]!=required[i])return false;
            return true;
        }
        public static bool LegacyPaymentUncertain(bool settled,bool silverQueued,bool unAttempted,bool supportedAttempted)
            =>settled&&!silverQueued&&!unAttempted&&!supportedAttempted;
        public static int RestoredRefillAt(int existing,int acceptedAt)
            =>Math.Max(existing,acceptedAt+RefillTicks);
        public const int PersonaCoreBit=1,TechprofCoreBit=2;
        public const float PersonaCoreChance=0.05f,TechprofCoreChance=0.10f,LauncherChance=0.10f;
        public static bool CoreEligible(int tier)=>tier==1||tier==2;
        public static int CoreMask(int tier,float personaRoll,float techprofRoll)
            =>!CoreEligible(tier)?0:(personaRoll<PersonaCoreChance?PersonaCoreBit:0)|(techprofRoll<TechprofCoreChance?TechprofCoreBit:0);
        public static int Threshold(int tier)=>tier==2?80:tier==1?50:0;
        public static int Goodwill(int tier)=>tier==2?30:tier==1?20:10;
        public static int BaseSilver(int tier)=>tier==2?10000:tier==1?5000:1500;
        public static int SlotTier(int slot,int goodwill)=>goodwill<0?-1:slot<5?0:goodwill<50?0:slot==9&&goodwill>=80?2:1;
        public static int InactivityPenalty(int goodwill)=>goodwill<=50?0:-Math.Min(10,goodwill-50);
        public static int ExcessSilver(int goodwill,int earned)=>100*Math.Max(0,goodwill+earned-100);
        public static int ScaledSilver(int tier,float difficulty)=>(int)Math.Round(BaseSilver(tier)*Math.Max(.25f,Math.Min(5f,difficulty)),MidpointRounding.AwayFromZero);
    }
}
