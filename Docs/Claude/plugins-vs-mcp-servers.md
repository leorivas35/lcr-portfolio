# Claude Code: Plugins vs. MCP Servers

*Based on the official Claude Code documentation, checked on 2026-12-21. Sources are listed at the end.*

> **TL;DR**
> - An **MCP server connects** Claude to an outside system, such as a database, an issue tracker or the Angular CLI. It gives Claude **tools to call**.
> - A **plugin packages** Claude Code extensions so they install as one unit. It can hold skills, agents, hooks **and MCP servers**.
> - They are not alternatives: a plugin can contain an MCP server, but an MCP server cannot contain a plugin.
> - Start with a standalone MCP server when you need one connection. Build a plugin when you want to reuse or share a whole setup.

---

## 1. What each one is

**MCP server.** MCP (Model Context Protocol) is an open standard for connecting AI tools to other systems.
A server is a program that offers tools through that standard. It runs either on your machine (*stdio*)
or at a URL (usually *HTTP*). You need one when you keep copying data into the chat from another system.

**Plugin.** A plugin is a folder that Claude Code installs and loads as one unit. It can contain:

| Component | What it adds |
| --- | --- |
| Skills | Instructions Claude loads when relevant, or that you run as a command |
| Agents | Subagents that Claude can hand work to |
| Hooks | Commands that run at set moments, such as after every edit |
| MCP servers | Tool servers that connect while the plugin is enabled |

This table shows the main types. Every component is optional, and most also work on their own without a plugin.

```
Plugin (package)
├── Skills        how to do a task
├── Agents        who can do it
├── Hooks         what always happens automatically
└── MCP servers   which outside systems Claude can reach
```

## 2. Side-by-side comparison

| Aspect | MCP server | Plugin |
| --- | --- | --- |
| **Purpose** | Connect to an outside system | Package and distribute a setup |
| **Gives Claude** | Mainly tools and data | Any mix of skills, agents, hooks and MCP servers |
| **What it is made of** | A running program or remote service, plus a config entry | A folder of files, usually with `.claude-plugin/plugin.json` |
| **Works outside Claude Code** | Yes, in any app that supports MCP | Partly: claude.ai and Cowork support a subset of components |
| **Add it with** | `claude mcp add` or `.mcp.json` | `/plugin install <name>@<marketplace>` |
| **Manage it with** | `/mcp` | `/plugin` |
| **Share with a team** | Commit `.mcp.json` | Publish it in a marketplace, or send the folder or a `.zip` |
| **Updates** | Remote: the service owner updates it. Local: depends on the command that starts it | Through its marketplace |
| **Tool name** | `mcp__<server>__<tool>` | `mcp__plugin_<plugin>_<server>__<tool>` for a bundled server |
| **Context cost** | Tool names and server instructions; full definitions normally load on demand | Name and description of each skill and agent Claude can invoke, plus the cost of any bundled servers |
| **Main risk** | Outside content can carry prompt injection | It can run any code on your machine with your permissions |

### Where the settings are saved

| Scope | MCP server | Plugin |
| --- | --- | --- |
| **User** (all your projects) | `~/.claude.json` | `~/.claude/settings.json` |
| **Project** (shared through Git) | `.mcp.json` | `.claude/settings.json` |
| **Local** (you, this project only) | `~/.claude.json` | `.claude/settings.local.json` |

The defaults differ: `claude mcp add` uses **local** scope, while `claude plugin install` uses **user** scope.

## 3. Example: an MCP server

**Goal:** let Claude use the Angular CLI to search the documentation and read best practices.

Run this in **PowerShell** from the project root:

```powershell
claude mcp add angular-cli --scope project -- cmd /c npx -y @angular/cli mcp
```

It creates or updates `.mcp.json`:

```json
{
  "mcpServers": {
    "angular-cli": {
      "command": "cmd",
      "args": ["/c", "npx", "-y", "@angular/cli", "mcp"]
    }
  }
}
```

On macOS or Linux, use `"command": "npx"` and remove `"/c"` and `"npx"` from `args`.

**Use it:**

1. Start `claude` in the project and approve the server when asked.
2. Run `/mcp` to check that it is connected.
3. Ask: *"Search the Angular docs for signal forms."*

Claude calls a tool such as `mcp__angular-cli__search_documentation`.

**What you get:** new tools. The server does not know how *your team* builds features.

## 4. Example: a plugin

**Goal:** package this repo's "add an endpoint" workflow together with the same Angular tools,
so that one install provides both.

```
lcr-toolkit/
├── .claude-plugin/
│   └── plugin.json
├── skills/
│   └── add-endpoint/
│       └── SKILL.md
└── .mcp.json
```

Only `plugin.json` goes inside `.claude-plugin/`. Components placed there do not load.

**`.claude-plugin/plugin.json`**: the name and version

```json
{
  "name": "lcr-toolkit",
  "description": "Endpoint workflow and Angular tools for LCR Portfolio",
  "version": "1.0.0",
  "author": { "name": "LCR Team" }
}
```

**`skills/add-endpoint/SKILL.md`**: the workflow

```markdown
---
name: add-endpoint
description: Add an API endpoint to LCR Portfolio with its use case and both test suites. Use when asked to create or expose an endpoint.
---

1. Add the use case (Command or Query, Validator, Handler) in LCR_Application/Features.
2. Add the controller action in LCR_API/Features and inject the handler with [FromServices].
3. Add the unit suite and the integration suite.
4. Run `dotnet test --solution LCRPortfolio.sln` and report the result.
```

**`.mcp.json`**: the same content as in section 3.

**Use it:**

```powershell
claude plugin validate ./lcr-toolkit      # check the files
claude --plugin-dir ./lcr-toolkit         # load it for one session, without installing
```

Then run `/lcr-toolkit:add-endpoint`, or ask Claude to add an endpoint.

**What you get:** the tools *and* the workflow. The bundled server's tools have a longer name, such as
`mcp__plugin_lcr-toolkit_angular-cli__search_documentation`. Use that full name in permission rules.

If the same server is also configured outside the plugin, Claude Code connects to it once and uses
your own configuration instead of the plugin's.

## 5. Which one should you use?

| Your situation | Use |
| --- | --- |
| Claude needs live data or actions from another system | MCP server |
| The integration must work in other AI apps too | MCP server |
| You repeat the same instructions in one project | A standalone skill; neither is needed |
| A second repository needs the same setup | Plugin |
| You want to share skills, agents or hooks with versions and updates | Plugin |
| A connection **and** the team's way of using it | Plugin that bundles an MCP server |

**For LCR Portfolio today:** a standalone MCP server is enough for the Angular tools. A plugin like
`lcr-toolkit` becomes worthwhile when another repository needs the same workflow.

## 6. Safety checklist

- Install plugins and connect servers only from sources you trust.
- Before installing a plugin, review its hooks, MCP servers and scripts. Hooks and local server processes
  run **outside** Claude Code's sandbox, and permission rules do not cover what they do by themselves.
- Permission rules do cover Claude's calls to MCP tools, including tools from a plugin.
- Never commit secrets in `.mcp.json`. Use a `${VAR}` reference to an environment variable.
- Turn off what you do not use: `/mcp` for servers, `/plugin` for plugins.

## 7. Sources

- [Plugins overview](https://code.claude.com/docs/en/plugins/overview)
- [Create a plugin](https://code.claude.com/docs/en/plugins/create)
- [Install and manage plugins](https://code.claude.com/docs/en/plugins/install)
- [Plugin security and trust](https://code.claude.com/docs/en/plugins/security)
- [Connect Claude Code to tools via MCP](https://code.claude.com/docs/en/mcp)
- [Extend Claude Code: features overview](https://code.claude.com/docs/en/features-overview)
