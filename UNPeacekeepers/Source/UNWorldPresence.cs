using System;
using System.Linq;
using RimWorld;
using RimWorld.Planet;
using Verse;

namespace UNPeacekeepers
{
    // One idempotent presence check per load/start, retried only if initialization or a tile is unavailable.
    internal static class UNWorldPresence
    {
        static bool HasBase()
            => Find.WorldObjects.Settlements.Any(s => s != null && !s.Destroyed && UNContact.IsUN(s.Faction));

        static bool FreeTile(PlanetTile tile)
            => tile.Valid && tile.Layer == Find.WorldGrid.Surface
                && !Find.WorldObjects.AnyWorldObjectAt(tile)
                && !UNMissionSites.Pending.Any(o => o.tile == tile);

        internal static bool Ensure()
        {
            if (Find.World == null || Find.WorldObjects == null || Find.WorldGrid?.Surface == null ||
                Find.FactionManager == null || Find.QuestManager == null || Faction.OfPlayerSilentFail == null)
                return false;
            try
            {
                var def = DefDatabase<FactionDef>.GetNamedSilentFail("UN_Peacekeepers");
                if (def == null) return false;
                var un = Authorization.GetUN();
                if (un == null)
                {
                    if (HasBase())
                    {
                        Log.WarningOnce("[UN Peacekeepers] A UN settlement references a missing faction; presence repair deferred rather than duplicating it.", 822001);
                        return false;
                    }
                    // Native generation builds the relations of this NEW faction; existing pairs are untouched.
                    un = FactionGenerator.NewGeneratedFaction(new FactionGeneratorParms(def, hidden:true));
                    if (un == null) return false;
                    Find.FactionManager.Add(un);
                    Log.Message("[UN Peacekeepers] Missing UN faction generated.");
                }
                if (HasBase()) return true;
                // Do not counteract another mod deliberately deactivating the faction.
                if (un.deactivated)
                {
                    Log.WarningOnce("[UN Peacekeepers] UN faction is deactivated; automatic settlement repair skipped.", 822002);
                    return true;
                }
                var surface = Find.WorldGrid.Surface;
                PlanetTile tile = TileFinder.RandomSettlementTileFor(surface, un, extraValidator:FreeTile);
                // Recheck the returned cell, including native constraints and mission reservations;
                // some tile-finder versions/mods can return a fallback when no candidate exists.
                if (!FreeTile(tile) || !TileFinder.IsValidTileForNewSettlement(tile))
                {
                    Log.WarningOnce("[UN Peacekeepers] No safe free settlement tile for the UN; will retry.", 822003);
                    return false;
                }
                if (HasBase()) return true;
                var settlement = WorldObjectMaker.MakeWorldObject(surface.Def.SettlementWorldObjectDef) as Settlement;
                if (settlement == null)
                {
                    Log.WarningOnce("[UN Peacekeepers] Surface settlement definition did not create a native Settlement; will retry.", 822004);
                    return false;
                }
                settlement.SetFaction(un);
                settlement.Tile = tile;
                settlement.Name = "UNW_BaseName".Translate().ToString();
                if (!FreeTile(tile) || HasBase()) return HasBase();
                Find.WorldObjects.Add(settlement);
                if (!HasBase()) return false;
                // The user approved replacing a missing/destroyed last base.
                // Reactivate only the UN if the native game marked it defeated; never rewrite goodwill.
                if (un.defeated) un.defeated = false;
                Log.Message("[UN Peacekeepers] Missing UN settlement created at tile " + tile + ".");
                return true;
            }
            catch (Exception ex)
            {
                Log.WarningOnce("[UN Peacekeepers] UN presence repair deferred: " + ex, 822005);
                return false;
            }
        }
    }
}
