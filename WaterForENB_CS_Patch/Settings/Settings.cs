using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WaterForENB_CS_Patch.Settings
{
    public class Settings
    {
        public bool IgnoreIdenticalToWinningOverride { get; set; } = false;
        public string WaterForEnbModName { get; set; } = "Water for ENB (Shades of Skyrim).esp";
        public string ModsToSkip { get; set; } = "DynDOLOD.esm;Occlusion.esp;Synthesis.esp;Requiem for the Indifferent.esp;Bashed patch, 0.esp";

    }
}
