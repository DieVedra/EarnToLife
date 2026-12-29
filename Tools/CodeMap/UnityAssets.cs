using Microsoft.CodeAnalysis;

internal static class UnityAssets
{
    // Match the script GUID inside each Unity YAML document. A field name alone is ambiguous.
    public static void Find(INamedTypeSymbol type, string? field)
    {
        string? script = type.Locations.Select(location => location.SourceTree?.FilePath)
            .FirstOrDefault(path => Path.GetFileNameWithoutExtension(path) == type.Name);
        if (script == null)
        {
            throw new InvalidOperationException($"Expected a Unity script named {type.Name}.cs");
        }
        string guid = File.ReadLines(script + ".meta").First(line => line.StartsWith("guid: "))[6..].Trim();
        int count = 0;
        foreach (string path in Directory.EnumerateFiles("Assets", "*", SearchOption.AllDirectories)
                     .Where(path => Path.GetExtension(path) is ".prefab" or ".unity" or ".asset").Order())
        {
            using StreamReader reader = File.OpenText(path);
            if (reader.Peek() != '%')
            {
                continue;
            }

            bool matches = false;
            int number = 0;
            while (reader.ReadLine() is { } line)
            {
                number++;
                if (line.StartsWith("--- !u!"))
                {
                    matches = false;
                }
                if (line.StartsWith("  m_Script: ") && line.Contains("guid: " + guid + ","))
                {
                    matches = true;
                    if (field == null)
                    {
                        Console.WriteLine($"{path}:{number}  {type.Name}");
                        count++;
                    }
                }
                if (matches && field != null && line.StartsWith($"  {field}:", StringComparison.Ordinal))
                {
                    Console.WriteLine($"{path}:{number}  {line.Trim()}");
                    count++;
                }
            }
        }
        Console.WriteLine($"{count} direct Unity YAML matches. Nested prefab overrides and runtime changes are not resolved.");
    }
}
