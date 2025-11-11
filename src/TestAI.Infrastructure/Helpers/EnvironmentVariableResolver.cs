using System.Text.RegularExpressions;

namespace TestAI.Infrastructure.Helpers;

public static class EnvironmentVariableResolver
{
    private static readonly Regex VariablePattern = new(@"\$\{([^}]+)\}", RegexOptions.Compiled);

    public static string Resolve(string input)
    {
        if (string.IsNullOrEmpty(input))
        {
            return input;
        }

        return VariablePattern.Replace(input, match =>
        {
            var variableName = match.Groups[1].Value;
            var value = Environment.GetEnvironmentVariable(variableName);
            
            if (string.IsNullOrEmpty(value))
            {
                // Try with different case variations
                value = Environment.GetEnvironmentVariable(variableName.ToUpper()) 
                     ?? Environment.GetEnvironmentVariable(variableName.ToLower());
            }

            return value ?? match.Value; // Return original if not found
        });
    }

    public static string ResolveWithDefaults(string input, Dictionary<string, string>? defaults = null)
    {
        if (string.IsNullOrEmpty(input))
        {
            return input;
        }

        defaults ??= new Dictionary<string, string>();

        return VariablePattern.Replace(input, match =>
        {
            var variableName = match.Groups[1].Value;
            var value = Environment.GetEnvironmentVariable(variableName);
            
            if (string.IsNullOrEmpty(value))
            {
                // Try with different case variations
                value = Environment.GetEnvironmentVariable(variableName.ToUpper()) 
                     ?? Environment.GetEnvironmentVariable(variableName.ToLower());
            }

            // Try defaults
            if (string.IsNullOrEmpty(value) && defaults.TryGetValue(variableName, out var defaultValue))
            {
                value = defaultValue;
            }

            return value ?? match.Value; // Return original if not found
        });
    }
}

