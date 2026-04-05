/*
 * BasicMcpServer — entry point
 *
 * HOW MCP WORKS (quick overview)
 * ────────────────────────────────────────────────────────────────────────────
 * Model Context Protocol (MCP) is a standard that lets AI models (like Claude)
 * call external "tools" at runtime. The flow is:
 *
 *   AI model  ──(JSON-RPC request)──►  MCP Server  ──►  executes tool
 *   AI model  ◄──(JSON-RPC response)──  MCP Server  ◄──  returns result
 *
 * Transport options:
 *   • stdio  — the host process spawns the server as a child process and
 *              communicates via standard input/output (most common for local tools).
 *   • SSE    — HTTP-based transport for remote servers.
 *
 * This project uses stdio, which means:
 *   1. Claude (or another MCP client) starts this executable.
 *   2. It sends JSON-RPC messages on stdin.
 *   3. We respond on stdout.
 *   4. Never write anything else to stdout — it would corrupt the protocol.
 * ────────────────────────────────────────────────────────────────────────────
 */

using BasicMcpServer.Tools;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

// ── Build the host ────────────────────────────────────────────────────────────
var builder = Host.CreateApplicationBuilder(args);

// Silence all framework-level log output to stderr so it doesn't interfere
// with the MCP stdio protocol on stdout.
builder.Logging.AddFilter("Microsoft", LogLevel.Warning);
builder.Logging.AddFilter("System", LogLevel.Warning);

// ── Register the MCP server ───────────────────────────────────────────────────
builder.Services
    .AddMcpServer()                   // adds the core MCP server infrastructure
    .WithStdioServerTransport()       // use stdin/stdout as the transport layer
    .WithTools<CalculatorTools>()     // register our calculator tool class
    .WithTools<StringTools>();        // register our string tool class

// ── Start and block until the host is stopped ────────────────────────────────
await builder.Build().RunAsync();
