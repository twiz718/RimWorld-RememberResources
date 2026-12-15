using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using Verse;

namespace RememberResources
{
    public class Settings : ModSettings
    {
        public bool hasState;
        public List<string> open = new List<string>();

        public override void ExposeData()
        {
            Scribe_Values.Look(ref hasState, "hasState");
            Scribe_Collections.Look(ref open, "open", LookMode.Value);
            if (open == null) open = new List<string>();
        }
    }

    public class RememberResourcesMod : Mod
    {
        public static RememberResourcesMod Instance;
        public readonly Settings State;

        public RememberResourcesMod(ModContentPack content) : base(content)
        {
            Instance = this;
            State = GetSettings<Settings>();
            new Harmony("twiz718.rememberresources").PatchAll(typeof(RememberResourcesMod).Assembly);
        }
    }

    // The categorized readout is where the arrows get clicked, so that is where
    // the state is restored (once per loaded game) and then watched for changes.
    [HarmonyPatch(typeof(ResourceReadout), nameof(ResourceReadout.ResourceReadoutOnGUI))]
    public static class ResourceReadoutPatch
    {
        // Bit of TreeNode's open flags used by the resource readout.
        private const int ReadoutMask = 32;

        private static Game restoredFor;

        public static void Prefix()
        {
            if (Current.Game == restoredFor) return;
            restoredFor = Current.Game;

            Settings state = RememberResourcesMod.Instance.State;
            if (!state.hasState) return;

            var open = new HashSet<string>(state.open);
            foreach (ThingCategoryDef def in DefDatabase<ThingCategoryDef>.AllDefsListForReading)
                def.treeNode?.SetOpen(ReadoutMask, open.Contains(def.defName));
        }

        public static void Postfix()
        {
            Settings state = RememberResourcesMod.Instance.State;
            var open = new HashSet<string>(state.open);
            bool changed = !state.hasState;

            // Only loaded categories are touched, so entries belonging to a
            // temporarily disabled mod survive until it is enabled again.
            foreach (ThingCategoryDef def in DefDatabase<ThingCategoryDef>.AllDefsListForReading)
            {
                if (def.treeNode == null) continue;
                if (def.treeNode.IsOpen(ReadoutMask))
                    changed |= open.Add(def.defName);
                else
                    changed |= open.Remove(def.defName);
            }

            if (!changed) return;
            state.hasState = true;
            state.open = new List<string>(open);
            RememberResourcesMod.Instance.WriteSettings();
        }
    }
}
