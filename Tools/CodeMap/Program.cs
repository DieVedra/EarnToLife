using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

internal static class Program
{
    private static int Main(string[] args)
    {
        if (args is not ["check"] and not ["refs", _] and not ["assets", _])
        {
            Console.Error.WriteLine("Run from project root: dotnet run --project Tools/CodeMap -- check | refs Type[.Member] | assets Type[.field]");
            return 2;
        }

        try
        {
            CSharpCompilation compilation = LoadUnityAssembly();
            if (args[0] == "check")
            {
                Diagnostic[] errors = compilation.GetDiagnostics().Where(d => d.Severity == DiagnosticSeverity.Error).ToArray();
                foreach (Diagnostic error in errors)
                {
                    Console.Error.WriteLine(error);
                }
                Console.WriteLine($"Assembly-CSharp (Roslyn, no generators): {compilation.SyntaxTrees.Length} files, {errors.Length} errors");
                return errors.Length == 0 ? 0 : 1;
            }

            string query = args[1];
            INamedTypeSymbol? type = compilation.Assembly.GetTypeByMetadataName(query);
            string? member = null;
            int separator = query.LastIndexOf('.');
            if (type == null && separator > 0)
            {
                type = compilation.Assembly.GetTypeByMetadataName(query[..separator]);
                member = query[(separator + 1)..];
            }
            if (type == null)
            {
                throw new InvalidOperationException($"Type not found in Assembly-CSharp: {query}");
            }

            ISymbol[] symbols = member == null ? [type] : FindMembers(type, member);
            if (symbols.Length == 0)
            {
                throw new InvalidOperationException($"Member not found on {type}: {member}");
            }

            if (args[0] == "assets")
            {
                if (member != null && symbols[0] is not IFieldSymbol)
                {
                    throw new InvalidOperationException("For assets specify a component type or field.");
                }
                UnityAssets.Find(type, member);
            }
            else
            {
                PrintReferences(compilation, symbols);
            }
            return 0;
        }
        catch (Exception exception) when (exception is IOException or InvalidOperationException or ArgumentException or BadImageFormatException)
        {
            Console.Error.WriteLine(exception.Message);
            return 2;
        }
    }

    private static ISymbol[] FindMembers(INamedTypeSymbol type, string name)
    {
        // The script GUID belongs to the actual component, even for a field declared on its base class.
        for (INamedTypeSymbol? owner = type; owner != null && owner.Locations.Any(l => l.IsInSource); owner = owner.BaseType)
        {
            ISymbol[] declared = owner.GetMembers(name).Where(s => !s.IsImplicitlyDeclared)
                .Select(s => s.OriginalDefinition).ToArray();
            if (declared.Length > 0)
            {
                return declared;
            }
        }
        return [];
    }

    private static CSharpCompilation LoadUnityAssembly()
    {
        const string artifacts = "Library/Bee/artifacts";
        string? response = Directory.Exists(artifacts)
            ? Directory.EnumerateFiles(artifacts, "Assembly-CSharp.rsp", SearchOption.AllDirectories)
                .OrderByDescending(File.GetLastWriteTimeUtc).FirstOrDefault()
            : null;
        if (response == null)
        {
            throw new InvalidOperationException("Open EarnToLife in Unity and wait for compilation, then run from the project root.");
        }

        string root = Directory.GetCurrentDirectory();
        CSharpCommandLineArguments options = CSharpCommandLineParser.Default.Parse(["@" + response], root, null);
        Diagnostic? error = options.Errors.FirstOrDefault(e => e.Severity == DiagnosticSeverity.Error);
        if (error != null)
        {
            throw new InvalidOperationException(error.ToString());
        }

        string[] sources = options.SourceFiles.Select(file => Path.GetFullPath(file.Path)).ToArray();
        // Scripts moved or added since the last Unity import must not silently disappear from the results.
        string[] missing = Directory.EnumerateFiles("Assets/Scripts", "*.cs", SearchOption.AllDirectories)
            .Select(Path.GetFullPath)
            .Where(file => !file.Split(Path.DirectorySeparatorChar).Contains("Editor", StringComparer.OrdinalIgnoreCase))
            .Except(sources, StringComparer.OrdinalIgnoreCase).ToArray();
        if (missing.Length != 0 || sources.Any(file => !File.Exists(file)))
        {
            throw new InvalidOperationException($"Stale {response}. Refresh Unity and wait for compilation. {missing.FirstOrDefault()}");
        }

        var references = options.MetadataReferences.Select(r => MetadataReference.CreateFromFile(Path.GetFullPath(r.Reference), r.Properties));
        var trees = sources.Select(file => CSharpSyntaxTree.ParseText(File.ReadAllText(file), options.ParseOptions, Path.GetRelativePath(root, file)));
        return CSharpCompilation.Create("Assembly-CSharp", trees, references, options.CompilationOptions);
    }

    private static void PrintReferences(CSharpCompilation compilation, ISymbol[] targets)
    {
        foreach (ISymbol target in targets)
        {
            foreach (Location location in target.Locations.Where(l => l.IsInSource))
            {
                PrintLine("def", location, target.ToDisplayString());
            }
        }

        int count = 0;
        string name = targets[0].Name;
        foreach (SyntaxTree tree in compilation.SyntaxTrees)
        {
            SemanticModel model = compilation.GetSemanticModel(tree);
            foreach (SimpleNameSyntax node in tree.GetRoot().DescendantNodes().OfType<SimpleNameSyntax>())
            {
                if (node.Identifier.ValueText != name)
                {
                    continue;
                }
                ISymbol? symbol = model.GetSymbolInfo(node).Symbol;
                if (symbol is IMethodSymbol { ReducedFrom: { } method })
                {
                    symbol = method;
                }
                if (symbol != null && targets.Contains(symbol.OriginalDefinition, SymbolEqualityComparer.Default))
                {
                    PrintLine("ref", node.GetLocation(), tree.GetText().Lines.GetLineFromPosition(node.SpanStart).ToString().Trim());
                    count++;
                }
            }
        }
        Console.WriteLine($"{count} explicit C# references in Assembly-CSharp");
    }

    private static void PrintLine(string kind, Location location, string text)
    {
        FileLinePositionSpan span = location.GetLineSpan();
        Console.WriteLine($"{kind} {span.Path}:{span.StartLinePosition.Line + 1}  {text}");
    }
}
