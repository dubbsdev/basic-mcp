/*
 * CalculatorTools.cs
 *
 * A tool class is a plain C# class decorated with [McpServerToolType].
 * Each public method decorated with [McpServerTool] becomes a callable tool.
 *
 * The MCP SDK automatically:
 *   • Reads the [Description] attribute to tell the AI what the tool does.
 *   • Inspects method parameters and builds the JSON Schema the AI uses to
 *     know what arguments to pass.
 *   • Deserializes the incoming JSON arguments into the correct C# types.
 *   • Serializes the return value back to JSON for the AI.
 */

using System.ComponentModel;
using ModelContextProtocol.Server;

namespace BasicMcpServer.Tools;

// Mark this class as a container of MCP tools.
[McpServerToolType]
public class CalculatorTools
{
    // ── Add ───────────────────────────────────────────────────────────────────
    // [McpServerTool]  — exposes this method as a callable MCP tool.
    // [Description]    — the description the AI sees when deciding which tool
    //                    to call. Write these as clearly as possible.
    [McpServerTool, Description("Adds two numbers together and returns the sum.")]
    public double Add(
        [Description("The first number")] double a,
        [Description("The second number")] double b)
    {
        return a + b;
    }

    // ── Subtract ──────────────────────────────────────────────────────────────
    [McpServerTool, Description("Subtracts the second number from the first and returns the difference.")]
    public double Subtract(
        [Description("The number to subtract from")] double a,
        [Description("The number to subtract")] double b)
    {
        return a - b;
    }

    // ── Multiply ──────────────────────────────────────────────────────────────
    [McpServerTool, Description("Multiplies two numbers and returns the product.")]
    public double Multiply(
        [Description("The first number")] double a,
        [Description("The second number")] double b)
    {
        return a * b;
    }

    // ── Divide ────────────────────────────────────────────────────────────────
    // Tools can return meaningful error strings — the AI will read and relay them.
    [McpServerTool, Description("Divides the first number by the second and returns the quotient.")]
    public string Divide(
        [Description("The dividend (number to be divided)")] double a,
        [Description("The divisor (number to divide by)")] double b)
    {
        if (b == 0)
        {
            // Returning a descriptive error string is a simple way to signal
            // failure without throwing an exception.
            return "Error: Cannot divide by zero.";
        }

        return (a / b).ToString();
    }
}
