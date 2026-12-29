using System.Text.RegularExpressions;
using Shorthand.PowerToys.SteamCommandPalette.Core.Models;

namespace Shorthand.PowerToys.SteamCommandPalette.Core.Services;

/// <summary>
/// Parses the text based KeyValues format (VDF) that Steam uses for its library and app manifest files.
/// </summary>
public static partial class VdfParser {
    /// <summary>
    /// Returns the root node, or <c>null</c> if the content is malformed or truncated.
    /// </summary>
    public static VdfNode? Parse(string content) {
        var container = new VdfNode { Name = string.Empty };
        var parents = new Stack<VdfNode>();
        parents.Push(container);
        string? name = null;

        foreach(Match token in TokenRegex().Matches(content)) {
            if(token.Value == "{") {
                if(name is null) {
                    return null;
                }

                var section = new VdfNode { Name = name };
                parents.Peek().Children.Add(section);
                parents.Push(section);
                name = null;
                continue;
            }

            if(token.Value == "}") {
                if(name is not null || parents.Count == 1) {
                    return null;
                }

                parents.Pop();
                continue;
            }

            var text = Unescape(token.Groups["text"].Value);
            if(name is null) {
                name = text;
                continue;
            }

            parents.Peek().Children.Add(new VdfNode { Name = name, Value = text });
            name = null;
        }

        if(name is not null || parents.Count != 1) {
            return null;
        }

        return container.Children.FirstOrDefault();
    }

    private static string Unescape(string text) =>
        EscapeRegex().Replace(text, match => match.Groups["character"].Value switch {
            "n" => "\n",
            "t" => "\t",
            var character => character
        });

    [GeneratedRegex("""
        "(?<text>(?:\\.|[^"\\])*)"|[{}]
        """, RegexOptions.Singleline | RegexOptions.ExplicitCapture)]
    private static partial Regex TokenRegex();

    [GeneratedRegex(@"\\(?<character>.)", RegexOptions.Singleline | RegexOptions.ExplicitCapture)]
    private static partial Regex EscapeRegex();
}
