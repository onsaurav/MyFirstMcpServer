using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

// IMPORTANT: With the stdio transport, standard OUTPUT is reserved for
// JSON-RPC protocol messages. Anything else written to stdout corrupts the
// stream and the client fails to connect, so write diagnostics to stderr.
Console.Error.WriteLine("My first MCP server!");

// Ensure the SQLite database and Book table exist before serving requests.
MyFirstMcpServer.BookRepository.Initialize();

var builder = Host.CreateApplicationBuilder(args);

// IMPORTANT: stdio uses standard OUTPUT for protocol messages,
// so all logs must be redirected to standard ERROR instead.
builder.Logging.AddConsole(options =>
{
    options.LogToStandardErrorThreshold = LogLevel.Trace;
});

builder.Services
    .AddMcpServer()                 // register the MCP server
    .WithStdioServerTransport()     // talk over stdin/stdout
    .WithToolsFromAssembly();       // auto-discover [McpServerTool] methods

await builder.Build().RunAsync();
