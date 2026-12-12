using System;

namespace UNPeacekeepers
{
    internal static class UNPeacefulArrestPolicy
    {
        internal const int HoldTicks=300;
        internal static bool Adjacent(int ax,int az,int bx,int bz)
            => Math.Abs((long)ax-bx)<=1 && Math.Abs((long)az-bz)<=1;
        internal static bool CanHold(bool actorReady,bool escaping,bool sameMap,bool adjacent,bool bedReady)
            => actorReady&&escaping&&sameMap&&adjacent&&bedReady;
        internal static bool ShouldReturn(bool succeeded,bool completed,bool prisoner,bool bedReady)
            => succeeded&&completed&&prisoner&&bedReady;
    }
}
