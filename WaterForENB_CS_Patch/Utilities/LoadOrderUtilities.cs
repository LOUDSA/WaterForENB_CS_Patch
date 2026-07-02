using System;
using System.Collections.Generic;
using System.Linq;
using Mutagen.Bethesda;
using Mutagen.Bethesda.Synthesis;
using Mutagen.Bethesda.Skyrim;
using System.Text;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Plugins.Order;
using Mutagen.Bethesda.Plugins.Records;

namespace WaterForENB_CS_Patch.Utilities
{
    public static class LoadOrderUtilities
    {
        public static ISkyrimModGetter? GetModByFileName(this ILoadOrder<IModListing<ISkyrimModGetter>> LoadOrder, string name)
        {
            var matchedModKey = LoadOrder.Keys.FirstOrDefault(x =>
                x.FileName.String.Equals(name, StringComparison.OrdinalIgnoreCase));

            if (matchedModKey == default)
            {
                return null;
            }

            return LoadOrder.ContainsKey(matchedModKey) ? LoadOrder[matchedModKey].Mod : null;
        }
        public static (List<String>, List<ISkyrimModGetter>) GetModsFromMasterIncludingMaster(this ILoadOrder<IModListing<ISkyrimModGetter>> LoadOrder, String masterName, ISkyrimModGetter master)
        {
            List<ISkyrimModGetter> modsToPatch = [];
            List<String> modNames = [];
            HashSet<string> selectedMods = new(StringComparer.OrdinalIgnoreCase) { masterName };
            HashSet<string> excludedMods = new(StringComparer.OrdinalIgnoreCase)
            {
                "synthesis.esp",
                "requiem for the indifferent.esp"
            };

            modsToPatch.Add(master);
            modNames.Add(masterName);

            foreach (ModKey modName in LoadOrder.Keys.ToList())
            {
                string modNameString = modName.ToString();
                if (excludedMods.Contains(modNameString) || selectedMods.Contains(modNameString))
                {
                    continue;
                }

                var mod = LoadOrder[modName].Mod;
                if (mod is null)
                {
                    continue;
                }

                // list mods that directly or indirectly inherit from master
                if (!mod.MasterReferences.Any(currentMaster => selectedMods.Contains(currentMaster.Master.ToString())))
                {
                    continue;
                }

                selectedMods.Add(modNameString);
                modsToPatch.Add(mod);
                modNames.Add(modNameString);
            }
            return (modNames, modsToPatch);
        }
        public static (List<String>, List<ISkyrimModGetter>) GetModsFromMaster(this ILoadOrder<IModListing<ISkyrimModGetter>> LoadOrder, String masterName)
        {
            List<ISkyrimModGetter> modsToPatch = [];
            List<String> modNames = [];
            foreach (ModKey modName in LoadOrder.Keys.ToList())
            {
                var mod = LoadOrder[modName].Mod;
                if (mod is not null)
                    foreach (IMasterReferenceGetter currentMaster in mod.MasterReferences)
                    {
                        //list mods that inherit from master
                        if (currentMaster.Master.ToString().Equals(masterName, StringComparison.OrdinalIgnoreCase) && !(modName.ToString().Equals("synthesis.esp", StringComparison.OrdinalIgnoreCase) || modName.ToString().Equals("requiem for the indifferent.esp", StringComparison.OrdinalIgnoreCase)))
                        {
                            modsToPatch.Add(mod);
                            modNames.Add(modName.ToString());
                        }
                    }
            }
            return (modNames, modsToPatch);
        }
    }
}