/*
 * StringTools.cs
 *
 * A second tool class to show that you can split tools across multiple classes.
 * Each class registered with .WithTools<T>() is discovered independently.
 *
 * These tools demonstrate:
 *   • Returning plain strings (the most common return type)
 *   • Using optional parameters with default values
 *   • Basic input validation inside a tool
 */

using System.ComponentModel;
using ModelContextProtocol.Server;

namespace BasicMcpServer.Tools;

[McpServerToolType]
public class StringTools
{
    // ── Reverse ───────────────────────────────────────────────────────────────
    [McpServerTool, Description("Reverses a string and returns the result.")]
    public string Reverse(
        [Description("The text to reverse")] string text)
    {
        // Convert to char array, reverse in-place, convert back to string.
        char[] chars = text.ToCharArray();
        Array.Reverse(chars);
        return new string(chars);
    }

    // ── WordCount ─────────────────────────────────────────────────────────────
    [McpServerTool, Description("Counts the number of words in the provided text.")]
    public int WordCount(
        [Description("The text whose words should be counted")] string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return 0;

        // Split on any whitespace, removing empty entries created by
        // multiple consecutive spaces.
        return text.Split((char[])[], StringSplitOptions.RemoveEmptyEntries).Length;
    }

    // ── ChangeCase ────────────────────────────────────────────────────────────
    // Optional parameters work just like normal C# — the AI can omit them and
    // the default value is used.
    [McpServerTool, Description(
        "Converts the text to the specified case. " +
        "Supported values for 'targetCase': 'upper', 'lower', 'title'.")]
    public string ChangeCase(
        [Description("The text to convert")] string text,
        [Description("Target case: 'upper', 'lower', or 'title'")] string targetCase = "lower")
    {
        return targetCase.ToLowerInvariant() switch
        {
            "upper" => text.ToUpper(),
            "lower" => text.ToLower(),

            // Title case: capitalise the first letter of each word.
            "title" => System.Globalization.CultureInfo.CurrentCulture
                            .TextInfo.ToTitleCase(text.ToLower()),

            // Let the AI know when an unsupported value was passed.
            _ => $"Error: Unknown case '{targetCase}'. Use 'upper', 'lower', or 'title'."
        };
    }

    // ── IsPalindrome ──────────────────────────────────────────────────────────
    [McpServerTool, Description(
        "Checks whether the provided text is a palindrome " +
        "(reads the same forwards and backwards, ignoring spaces and casing).")]
    public bool IsPalindrome(
        [Description("The text to check")] string text)
    {
        // Normalise: lowercase, strip non-alphanumeric characters.
        string normalised = new(text.ToLower().Where(char.IsLetterOrDigit).ToArray());

        // Compare the string with its own reverse.
        string reversed = new(normalised.Reverse().ToArray());
        return normalised == reversed;
    }
}
