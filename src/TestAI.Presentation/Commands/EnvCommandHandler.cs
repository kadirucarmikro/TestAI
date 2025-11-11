using TestAI.Presentation.Helpers;

namespace TestAI.Presentation.Commands;

public class EnvCommandHandler : ICommandHandler
{
    public Task ExecuteAsync(string[] args)
    {
        var subCommand = args.Length > 1 ? args[1].ToLower() : "list";

        switch (subCommand)
        {
            case "list":
                ListEnvironmentVariables();
                break;
            case "set":
                SetEnvironmentVariable(args);
                break;
            case "get":
                GetEnvironmentVariable(args);
                break;
            default:
                Console.WriteLine($"❌ Unknown subcommand: {subCommand}");
                PrintUsage();
                break;
        }

        return Task.CompletedTask;
    }

    private void ListEnvironmentVariables()
    {
        var variables = Environment.GetEnvironmentVariables()
            .Cast<System.Collections.DictionaryEntry>()
            .OrderBy(e => e.Key.ToString())
            .ToList();

        if (variables.Count == 0)
        {
            Console.WriteLine("No environment variables found.");
            return;
        }

        Console.WriteLine($"\n📋 Environment Variables ({variables.Count}):\n");
        Console.WriteLine($"{"Variable",-40} {"Value",-50}");
        Console.WriteLine(new string('-', 100));

        foreach (var entry in variables)
        {
            var key = entry.Key.ToString() ?? "";
            var value = entry.Value?.ToString() ?? "";
            
            // Truncate long values
            if (value.Length > 50)
            {
                value = value.Substring(0, 47) + "...";
            }

            Console.WriteLine($"{key,-40} {value,-50}");
        }
    }

    private void SetEnvironmentVariable(string[] args)
    {
        var name = ArgumentParser.GetArgValue(args, "--name");
        var value = ArgumentParser.GetArgValue(args, "--value");

        if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(value))
        {
            Console.WriteLine("❌ Both --name and --value are required");
            Console.WriteLine("Usage: dotnet run -- env set --name <name> --value <value>");
            return;
        }

        Environment.SetEnvironmentVariable(name, value);
        Console.WriteLine($"✅ Environment variable '{name}' set to '{value}'");
        Console.WriteLine("💡 Note: This is only set for the current process. Use export/setenv for persistence.");
    }

    private void GetEnvironmentVariable(string[] args)
    {
        var name = ArgumentParser.GetArgValue(args, "--name");

        if (string.IsNullOrEmpty(name))
        {
            Console.WriteLine("❌ --name is required");
            Console.WriteLine("Usage: dotnet run -- env get --name <name>");
            return;
        }

        var value = Environment.GetEnvironmentVariable(name);
        
        if (string.IsNullOrEmpty(value))
        {
            // Try case variations
            value = Environment.GetEnvironmentVariable(name.ToUpper()) 
                 ?? Environment.GetEnvironmentVariable(name.ToLower());
        }

        if (string.IsNullOrEmpty(value))
        {
            Console.WriteLine($"❌ Environment variable '{name}' not found.");
        }
        else
        {
            Console.WriteLine($"{name}={value}");
        }
    }

    private void PrintUsage()
    {
        Console.WriteLine("\nEnvironment Variable Commands:");
        Console.WriteLine("  env list                                    - List all environment variables");
        Console.WriteLine("  env set --name <name> --value <value>      - Set an environment variable");
        Console.WriteLine("  env get --name <name>                       - Get an environment variable value");
    }
}

