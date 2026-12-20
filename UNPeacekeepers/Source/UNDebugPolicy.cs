using System;

namespace UNPeacekeepers
{
    internal static class UNDebugPolicy
    {
        internal static int GoodwillDelta(int current,int requested)
            => Math.Max(-100,Math.Min(100,current+requested))-current;
        internal static int TierForKind(int kind)
            =>kind<0||kind>6?-1:kind==6?2:kind>=3?1:0;
        internal static int UltimatumTestPoints(int points)
            =>Math.Max(0,100-Math.Max(0,points));
    }
}
