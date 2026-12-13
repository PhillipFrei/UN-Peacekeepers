using System;

namespace UNPeacekeepers
{
    internal static class UNLeadershipPolicy
    {
        internal const int SeniorCandidates=3;
        internal static double Unit(double v)=>double.IsNaN(v)||v<0?0:Math.Min(1,v);
        internal static double Score(double tenure,double longest,int social,double value,double maxValue,int intellectual)
            =>50*Unit(longest>0?tenure/longest:1)+25*Unit(social/20.0)
                +15*Unit(maxValue>0?value/maxValue:0)+10*Unit(intellectual/20.0);
        internal static int AfterDeath(int points)=>Math.Max(0,points)/2;
        internal static bool Open(bool consumed,bool locked,bool inWindow)=>!consumed&&(locked||inWindow);
    }
}
