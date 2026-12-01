using System;
namespace UNPeacekeepers
{
    public static class UNCrimePolicy
    {
        public static int PollutionPenalty(int owned,int eligible)=>owned<=0||eligible<=0?0:(owned*100L>=eligible*75L?50:owned*100L>=eligible*25L?20:10);
        public static int WastePenalty(ref int remainder,int packs){int total=remainder+Math.Max(0,packs);remainder=total%5;return total/5;}
        public static bool InWindow(int now,int tick)=>tick<=now && now-tick<600000;
        public static int Aggression(bool ally,bool peacefulSettlement,bool un)=>ally||peacefulSettlement?75:un?50:50;
        public const int UNAttackPenalty=50;
        public const int UNAttackBurstGap=180;
        // A forced attack order is an independent action even against a hostile UN faction.
        // Uncommanded fire against already hostile units is not a separate diplomatic offence.
        public static bool UNAttackQualifies(bool playerSource,bool unTarget,bool directTarget,bool forced,bool hostile,bool defense)
            =>playerSource&&unTarget&&directTarget&&(forced||(!hostile&&!defense));
        public static bool NewUNAttack(int previousOrder,int order,int lastTick,int now)
            =>lastTick<0||now<lastTick||(order>=0?previousOrder!=order:
                previousOrder<0&&now-lastTick>=UNAttackBurstGap);
        public static int UNAttackPoints(bool ally,bool peacefulSettlement)=>Math.Max(UNAttackPenalty,Aggression(ally,peacefulSettlement,true));
    }
}
