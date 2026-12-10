namespace UNPeacekeepers
{
    internal static class UNEquipmentPolicy
    {
        internal static bool Exclusive(string name) => name == "UN_PeacekeeperArmor" ||
            name == "UN_PeacekeeperHelmet" || name == "UN_ChargeRifle" || name == "UN_AbsoluteLiberation";
        internal static bool ManualKind(string name) => name == "UN_ManualRifleman" || name == "UN_ManualHeavy";
        internal static float CargoBonus(bool wearingArmor, bool canCarry) => wearingArmor && canCarry ? 150f : 0f;
    }
}
