using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ModelContextProtocol.Server;
using System.ComponentModel;

var builder = Host.CreateApplicationBuilder(args);
//builder.Logging.ClearProviders();
builder.Logging.AddConsole(conOptions =>
    {
    conOptions.LogToStandardErrorThreshold = LogLevel.Trace;
});
builder.Services.AddMcpServer()
.WithStdioServerTransport()
.WithToolsFromAssembly();
await builder.Build().RunAsync();

[McpServerToolType]
   public class MCPResponse
    {
        [McpServerTool, Description("Echoes the input string back to the caller.")]
        public static string Echo(string message) => $"Hello from c#: {message}";
        [McpServerTool, Description("Adds two numbers and returns the result.")]
        public static string AddNumbers(int a, int b)=> $"Summation of two numbers is: {a+b}";
       
        [McpServerTool, Description("Echoes back the Multiplies two numbers and returns the result.")]
        public static string MultiplyNumbers( int a, int b)=> $"Product of two numbers is: {a*b}";
        [McpServerTool, Description("Echoes back the current date and time.")]
        public static string GetCurrentDateTime()=> $"Current date and time is: {DateTime.Now}";
        [McpServerTool, Description("Echoes back the Reverses the message")]
        public static string ReverseString( string input) => $"Reversed string is: {string.Join("", input.Reverse())}";
    }