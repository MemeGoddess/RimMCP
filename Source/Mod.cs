using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using Verse;

namespace RimMCP
{
    public class RimMCPMod : Verse.Mod
    {
        public RimMCPMod(ModContentPack content) : base(content)
        {

        }

        public override void DoSettingsWindowContents(Rect inRect)
        {
            base.DoSettingsWindowContents(inRect);
        }

        public override string SettingsCategory() => "RimMCP.Settings".Translate();
    }
}
