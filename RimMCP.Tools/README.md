# RimMCP.Tool
Contains an attribute allowing methods to be called from an MCP server, as well as returning some info. I made this originally to help with GiddyUp2 textures.

## Example:
```csharp
[MCPTool("get_textures", "Gets Texture Paths",
    "Returns the Texture Path by Animal DefName to be used for Overlays")]
internal static Dictionary<string, Texture> GetTextures()
{
    var mounted = Find.CurrentMap.mapPawns.ColonyAnimals
        .Select(x =>
        {
            if (!x.IsMountedAnimal(out _))
                return new KeyValuePair<string, Texture?>(x.def.defName, null);

            return new KeyValuePair<string, Texture?>(x.def.defName,
                    new Texture(x.RaceProps.AnyPawnKind.lifeStages.Last().bodyGraphicData, x.def.modContentPack.Name));
        })
        .Where(x => x.Value != null)
        .ToList();
    return mounted.ToDictionary(x => x.Key, x => x.Value)!;
}```