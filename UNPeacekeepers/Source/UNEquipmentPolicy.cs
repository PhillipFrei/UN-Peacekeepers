namespace UNPeacekeepers
{
    internal static class UNEquipmentPolicy
    {
        internal const string Rifleman="UN_Peacekeeper", Commander="UN_Commander", Heavy="UN_HeavySoldier";
        internal const string CommanderArmor="UN_CommanderArmor", CommanderHelmet="UN_CommanderHelmet";
        internal static bool Armor(string name) => name=="UN_PeacekeeperArmor" || name==CommanderArmor;
        internal static bool Exclusive(string name) => Armor(name) || name=="UN_PeacekeeperHelmet" ||
            name==CommanderHelmet || name=="UN_ChargeRifle" || name=="UN_AbsoluteLiberation";
        internal static bool ManualKind(string name) => name=="UN_ManualRifleman" || name=="UN_ManualHeavy" || name=="UN_ManualCommander";
        internal static bool MilitaryKind(string name) => name==Rifleman || name==Commander || name==Heavy;
        // Count only UN human military slots and UN combat mechs, not animals or traders.
        internal static int MaxMechs(int total) => total<=0 ? 0 : total/5;
        internal static int ExcessMechs(int humans,int mechs)
            => mechs>0 ? System.Math.Max(0,mechs-MaxMechs(humans+mechs)) : 0;
        internal static int Commanders(int count) => count<=0 ? 0 : 1+(count-1)/30;
        internal static int Heavies(int count, bool heavyAllowed=true) => count<=0 || !heavyAllowed ? 0 : count/10;
        internal static string KindForSlot(int index,int total,bool heavyAllowed=true)
            => index<Commanders(total) ? Commander : index<Commanders(total)+Heavies(total,heavyAllowed) ? Heavy : Rifleman;
        internal static float CargoBonus(bool wearingArmor, bool canCarry) => wearingArmor && canCarry ? 150f : 0f;
    }
}
