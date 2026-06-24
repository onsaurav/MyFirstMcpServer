using ModelContextProtocol.Server;
using System.ComponentModel;

namespace MyFirstMcpServer
{
    [McpServerToolType]
    public static class Tools
    {
        [McpServerTool, Description("Adds two numbers and returns the sum.")]
        public static double Add(
            [Description("The first number")] double a,
            [Description("The second number")] double b)
            => a + b;

        [McpServerTool, Description("Returns a friendly greeting for the given name.")]
        public static string Greet(
            [Description("The person's name")] string name)
            => $"Hello, {name}! Your MCP server is working.";
    }
}
