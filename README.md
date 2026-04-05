# Basic MCP Server (C# / .NET)

A minimal [Model Context Protocol](https://modelcontextprotocol.io) server written in C# to illustrate the core concepts.

## What is MCP?

MCP lets AI models (like Claude) call external **tools** at runtime. This server exposes a small set of calculator and string-manipulation tools over the stdio transport.

```
AI model  ──(JSON-RPC)──►  MCP Server process  ──►  tool method executes
AI model  ◄──(JSON-RPC)──  MCP Server process  ◄──  return value serialised
```

## Project layout

```
BasicMcpServer/
├── Program.cs              # Host setup and MCP wiring
└── Tools/
    ├── CalculatorTools.cs  # Add, Subtract, Multiply, Divide
    └── StringTools.cs      # Reverse, WordCount, ChangeCase, IsPalindrome
```

## Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download)

## Build & run

```bash
cd BasicMcpServer
dotnet run
```

The server now waits on **stdin** for JSON-RPC messages from an MCP client.

## Connect to Claude Desktop

Add the server to `claude_desktop_config.json`:

```json
{
  "mcpServers": {
    "basic-mcp": {
      "command": "dotnet",
      "args": ["run", "--project", "/absolute/path/to/BasicMcpServer"]
    }
  }
}
```

Or, for a published binary:

```json
{
  "mcpServers": {
    "basic-mcp": {
      "command": "/absolute/path/to/BasicMcpServer"
    }
  }
}
```

## Available tools

| Tool | Description |
|------|-------------|
| `Add` | Adds two numbers |
| `Subtract` | Subtracts two numbers |
| `Multiply` | Multiplies two numbers |
| `Divide` | Divides two numbers (handles division by zero) |
| `Reverse` | Reverses a string |
| `WordCount` | Counts words in text |
| `ChangeCase` | Converts to upper / lower / title case |
| `IsPalindrome` | Checks if text is a palindrome |
