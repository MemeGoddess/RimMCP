using Verse;

namespace RimMCP.MCP;

[StaticConstructorOnStartup]
internal static class McpBootstrap
{
    static McpBootstrap()
    {
        RimWorldMcpServer.Start();
    }
}