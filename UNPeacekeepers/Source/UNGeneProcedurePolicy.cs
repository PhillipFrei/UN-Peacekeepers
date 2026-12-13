namespace UNPeacekeepers
{
    internal static class UNGeneProcedurePolicy
    {
        internal enum Procedure { Archotech, RipperFinish, RipperCancel, Remover }
        // Completed genetic intervention or actual death during the verified device procedure.
        // Cancellation without death uses the same no-charge rule as cancelled vanilla extraction.
        internal static bool Charge(Procedure procedure,bool died,bool applied)
            =>died||(procedure!=Procedure.RipperCancel&&applied);
    }
}
