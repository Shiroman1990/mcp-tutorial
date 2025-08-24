using System.ComponentModel;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using ModelContextProtocol.Server;
using ModelContextProtocol; 


var builder = Host.CreateEmptyApplicationBuilder(settings: null);

builder
.Services
.AddMcpServer()
.WithStdioServerTransport()
.WithTools<GreetingTools>();

await builder.Build().RunAsync();

[McpServerToolType]
public class GreetingTools
{
    [McpServerTool, Description("Says hello to the specified name.")]
    public string SayHello(string name) =>
     $"Hello, {name}!";
}


