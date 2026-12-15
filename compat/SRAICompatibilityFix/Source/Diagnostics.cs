using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using HarmonyLib;
using Verse;
using Verse.AI;

namespace SRAICompatibilityFix
{
    // AP33.1: observation only. No replacement, mutation, exception suppression
    // or change to a return value. The original SRAI method always runs.
    [StaticConstructorOnStartup]
    public static class Diagnostics
    {
        private const string Tag = "[SRAI Fix AP33.1]";
        private const string Owner = "local.geneva.srai.compat";
        private const int MaxReports = 100;
        private const float RadialLimit = 200f;
        private static readonly HashSet<string> Seen = new HashSet<string>();
        private static readonly object Gate = new object();
        private static bool firstCall;
        private static bool limitReported;
        private static bool failureReported;

        static Diagnostics()
        {
            try
            {
                if (!ModsConfig.IsActive("pogo.ai"))
                {
                    Log.Message(Tag + " SRAI not active; no patch installed.");
                    return;
                }
                Type type = AccessTools.TypeByName("PogoAI.Patches.AvoidGrid_Regenerate");
                MethodInfo target = type == null ? null : AccessTools.DeclaredMethod(type,
                    "PrintAvoidGridLOSThing", new[] { typeof(AvoidGrid), typeof(Map), typeof(IntVec3), typeof(Verb) });
                if (target == null || !target.IsStatic || target.ReturnType != typeof(void))
                {
                    Log.Warning(Tag + " Unsupported SRAI method signature; no patch installed.");
                    return;
                }
                var prefix = new HarmonyMethod(AccessTools.DeclaredMethod(typeof(Diagnostics), nameof(Observe)));
                prefix.priority = Priority.Last;
                new Harmony(Owner).Patch(target, prefix: prefix);
                Log.Message(Tag + " Observation installed; target=" + target.DeclaringType.FullName +
                    "." + target.Name + " assembly=" + target.Module.Assembly.GetName().Version +
                    " mvid=" + target.Module.ModuleVersionId + " token=0x" +
                    target.MetadataToken.ToString("X8", CultureInfo.InvariantCulture));
            }
            catch (Exception e)
            {
                Log.Warning(Tag + " Installation failed: " + e.GetType().Name + ": " + e.Message);
            }
        }

        public static void Observe(Map __1, IntVec3 __2, Verb __3)
        {
            try
            {
                lock (Gate)
                {
                    if (!firstCall)
                    {
                        firstCall = true;
                        Log.Message(Tag + " First AvoidGrid LOS call observed.");
                    }
                    Verb verb = __3;
                    if (verb == null || verb.verbProps == null) return;
                    float max = verb.verbProps.range;
                    float min = verb.verbProps.EffectiveMinRange(true);
                    if (!Suspicious(max, min)) return;

                    Thing caster = verb.Caster;
                    Thing weapon = verb.EquipmentSource;
                    // Turret verbs may not expose EquipmentSource; keep the caster
                    // identity, its def and origin even in that case.
                    string source = Describe(caster);
                    string equipment = Describe(weapon);
                    string map = __1 == null ? "unknown" : __1.uniqueID.ToString(CultureInfo.InvariantCulture);
                    string ranges = " range=" + F(max) + " effectiveMinRange=" + F(min);
                    string key = map + "|" + source + "|" + equipment + "|" +
                        verb.GetType().FullName + "|" + ranges;
                    if (Seen.Contains(key)) return;
                    if (Seen.Count >= MaxReports)
                    {
                        if (!limitReported)
                        {
                            limitReported = true;
                            Log.Warning(Tag + " Diagnostic limit reached (100 unique sources); no more reports this session.");
                        }
                        return;
                    }
                    Seen.Add(key);
                    Log.Warning(Tag + " SUSPICIOUS LOS" + ranges + " map=" + map +
                        " position=" + __2 + " caster=" + source + " equipment=" + equipment +
                        " verb=" + verb.GetType().FullName);
                }
            }
            catch (Exception e)
            {
                lock (Gate)
                {
                    if (failureReported) return;
                    failureReported = true;
                    Log.Warning(Tag + " Observation failed (original unchanged): " + e.GetType().Name + ": " + e.Message);
                }
            }
        }

        internal static bool Suspicious(float max, float min)
        {
            return float.IsNaN(max) || float.IsInfinity(max) || float.IsNaN(min) ||
                   float.IsInfinity(min) || max >= RadialLimit || min >= RadialLimit ||
                   max < 0f || min < 0f || min > max;
        }
        private static string F(float value) => value.ToString("R", CultureInfo.InvariantCulture);
        private static string Describe(Thing thing)
        {
            if (thing == null) return "(none)";
            return "(" + thing.ThingID + ",def=" + (thing.def?.defName ?? "?") +
                ",mod=" + (thing.def?.modContentPack?.PackageId ?? "?") + ")";
        }
    }
}
