using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using TestAI.Presentation.Extensions;
using TestAI.Presentation.Routing;

var builder = Host.CreateApplicationBuilder(args);

// Configuration
builder.Configuration
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
    .AddEnvironmentVariables();

// Register services
builder.Services.AddApplicationServices(builder.Configuration);

var host = builder.Build();
var serviceProvider = host.Services;

// Handle CLI commands
if (args.Length == 0)
{
    CommandRouter.PrintUsage();
    return 0;
}

var command = args[0].ToLower();

try
{
    var router = serviceProvider.GetRequiredService<CommandRouter>();
    var routed = await router.RouteAsync(command, args);
    
    if (!routed)
    {
        Console.WriteLine($"Unknown command: {command}");
        Console.WriteLine("Use 'dotnet run' without arguments to see usage.");
        return 1;
    }
}
catch (Exception ex)
{
    Console.WriteLine($"Error: {ex.Message}");
    return 1;
}

return 0;
