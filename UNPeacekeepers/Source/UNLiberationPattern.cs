using System;
using System.Collections.Generic;

namespace UNPeacekeepers
{
    // Pure rules for the in-game tile pattern; independent of the game's RNG and map API.
    internal static class UNLiberationPattern
    {
        internal const int Radius = 22, MinimumSpacing = 8, ShotCount = 9;
        internal const float MoveSpeedFactor = 0.25f;
        internal struct Offset
        {
            internal readonly int X, Z;
            internal Offset(int x, int z) { X = x; Z = z; }
        }
        internal static List<Offset> Candidates(Func<int, int, bool> allowed)
        {
            var cells = new List<Offset>();
            for (int z = -Radius; z <= Radius; z++)
                for (int x = -Radius; x <= Radius; x++)
                    if (x*x + z*z <= Radius*Radius && allowed(x, z))
                        cells.Add(new Offset(x, z));
            return cells;
        }
        internal static bool TrySelect(IReadOnlyList<Offset> candidates, int seed, out Offset[] result)
        {
            result = null;
            if (candidates.Count < ShotCount) return false;
            var order = new Offset[candidates.Count];
            for (int i = 0; i < order.Length; i++) order[i] = candidates[i];
            var random = new Random(seed);
            // Bounded randomized selection. Never return a partial salvo.
            for (int attempt = 0; attempt < 16; attempt++)
            {
                var selected = new Offset[ShotCount];
                int count = 0;
                for (int i = 0; i < order.Length; i++)
                {
                    int j = random.Next(i, order.Length);
                    Offset candidate = order[j];
                    order[j] = order[i];
                    order[i] = candidate;
                    bool spaced = true;
                    for (int k = 0; k < count; k++)
                    {
                        int dx = candidate.X - selected[k].X, dz = candidate.Z - selected[k].Z;
                        if (dx*dx + dz*dz < MinimumSpacing*MinimumSpacing) { spaced = false; break; }
                    }
                    if (!spaced) continue;
                    selected[count++] = candidate;
                    if (count == ShotCount) { result = selected; return true; }
                }
            }
            return false;
        }
        internal static float Movement(float original, bool equipped)
            => equipped ? original * MoveSpeedFactor : original;
    }
}
