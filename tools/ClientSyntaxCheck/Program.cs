using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

// Parses the Unity client's C# scripts and fails on any syntax error.
//
// Why this exists: CI builds and tests the server solution, but nothing compiles
// the Unity client, so a client-only change can merge with a file that does not
// parse. See PR #23, which deleted a closing brace and still showed no failures.
//
// This is deliberately a parser and not a compiler. It needs no Unity install and
// no licence, and it runs in about a second. It cannot see type errors, missing
// fields, or bad API calls -- catching those means running the real Unity
// compiler, tracked separately in issue #24.

var roots = args.Length > 0
    ? args
    : new[] { Path.Combine("client-unity", "v2", "Assets", "Scripts") };

// Unity 6 (6000.x) compiles against C# 9. Parsing at that level also flags newer
// syntax that would build locally under the .NET 10 SDK but fail inside Unity.
var parseOptions = new CSharpParseOptions(LanguageVersion.CSharp9);

int fileCount = 0;
int errorCount = 0;
int missingRoots = 0;

foreach (var root in roots)
{
    if (!Directory.Exists(root))
    {
        Console.Error.WriteLine($"error: no such directory: {root}");
        missingRoots++;
        continue;
    }

    foreach (var path in Directory.EnumerateFiles(root, "*.cs", SearchOption.AllDirectories).Order())
    {
        fileCount++;
        var text = File.ReadAllText(path);
        var tree = CSharpSyntaxTree.ParseText(text, parseOptions, path: path);

        foreach (var diagnostic in tree.GetDiagnostics())
        {
            if (diagnostic.Severity != DiagnosticSeverity.Error)
                continue;

            var position = diagnostic.Location.GetLineSpan().StartLinePosition;
            Console.Error.WriteLine(
                $"{path}({position.Line + 1},{position.Character + 1}): " +
                $"error {diagnostic.Id}: {diagnostic.GetMessage()}");
            errorCount++;
        }
    }
}

if (missingRoots > 0)
    return 2;

Console.WriteLine($"ClientSyntaxCheck: parsed {fileCount} file(s), found {errorCount} syntax error(s).");
return errorCount == 0 ? 0 : 1;
