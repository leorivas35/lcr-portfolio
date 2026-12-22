# Claude Code plugins vs MCP servers

Research date: 2026-12-20. Main sources: the official Claude Code docs (code.claude.com, read through the claude-code-docs MCP server), Anthropic blog posts and the `anthropics/claude-plugins-official` GitHub repo. Doc pages change often, so check version-specific details (tool search defaults, marketplace tier names, cloud-session support) against the live docs.

## Q1. Is a plugin a packaging layer that can contain MCP servers? Can each be used without the other?

### Takeaway
Yes. A plugin is a packaging and distribution layer, and an MCP server is one of the things it can package. A plugin can also hold skills, agents, hooks, LSP servers, monitors, mods and `bin/` executables. The two are independent: an MCP server works without a plugin, and a plugin can contain no MCP server at all.

### Cited Findings
- "Plugins are the packaging layer. A plugin bundles skills, hooks, subagents, and MCP servers into a single installable unit. Plugin skills are namespaced (like `/my-plugin:review`) so multiple plugins can coexist. Use plugins when you want to reuse the same setup across multiple repositories or distribute to others via a marketplace." — [Features overview](https://code.claude.com/docs/en/features-overview)
- "A Claude Code plugin is a directory of skills, agents, hooks, MCP servers, or other components that Claude Code installs and loads as one unit. Most plugins come from a marketplace." — [Plugins overview](https://code.claude.com/docs/en/plugins/overview)
- "Skills, subagents, hooks, and MCP servers all work on their own, without a plugin… Use a plugin when you want several skills, subagents, hooks, or MCP servers packaged as one unit." — [Plugins overview](https://code.claude.com/docs/en/plugins/overview)
- A plugin declares its MCP servers in `.mcp.json` at the plugin root or inline in `plugin.json`. When the plugin is enabled, Claude Code starts those servers automatically. You add and remove them by installing or uninstalling the plugin, not with `/mcp` commands, although `/mcp` can still toggle one off. — [MCP docs, "Plugin-provided MCP servers"](https://code.claude.com/docs/en/mcp)
- Tools from a server that a plugin declares are named `mcp__plugin_<plugin>_<server>__<tool>`. — [Plugin components reference](https://code.claude.com/docs/en/plugins/components)
- At launch (Oct 2025, public beta), plugins were described as "custom collections of slash commands, agents, MCP servers, and hooks that install with a single command." — [Anthropic news: Claude Code plugins](https://anthropic.com/news/claude-code-plugins)
- Without a plugin, you add an MCP server with `claude mcp add` or through `.mcp.json` / `~/.claude.json` scopes (local, project, user). Any remote server in the Anthropic Directory can be added this way. — [MCP docs](https://code.claude.com/docs/en/mcp)

### Inferences
- Think "plugin = container, MCP server = one possible component." Comparing "plugin vs MCP server" is a bit of a category error. The real choice is between a bare MCP config and a plugin that wraps it, often together with skills or hooks.
- The user's own environment shows both patterns: `mcp__playwright__*` is a standalone server, while `mcp__plugin_claude-platform_docs__*` comes from a plugin (it matches the documented `mcp__plugin_<plugin>_<server>__<tool>` naming).

### Gaps
- None material.

## Q2. Side-by-side differences

### Takeaway
An MCP server is a separate process or remote service that speaks an open, client-neutral protocol and gives Claude tools. A plugin is a Claude Code (and claude.ai/Cowork) specific folder of files that Claude Code loads, and it may start processes such as MCP servers, hooks and LSP servers. The two differ in portability, runtime, context cost, trust model and distribution.

### Cited Findings

| Dimension | MCP server | Plugin |
| --- | --- | --- |
| Purpose | Connect Claude to external services: "Tools and data access" — [Features overview](https://code.claude.com/docs/en/features-overview) | Package and distribute several extensions as one unit — [Plugins overview](https://code.claude.com/docs/en/plugins/overview) |
| Standard / portability | "An open source standard for AI-tool integrations"; Directory connectors "use the same MCP infrastructure as Claude Code" — [MCP docs](https://code.claude.com/docs/en/mcp) | A Claude Code format (`.claude-plugin/plugin.json`). Works in the terminal, desktop app Code tab, VS Code, cloud sessions (via claude.ai account), the Agent SDK, and claude.ai/Cowork — [Install plugins](https://code.claude.com/docs/en/plugins/install) |
| Runtime | stdio server = a local process Claude Code starts; or a remote HTTP/SSE server — [Plugin security](https://code.claude.com/docs/en/plugins/security) | Skills, agents and commands are files loaded into context; hooks, monitors, MCP and LSP servers run as processes — [Plugin security](https://code.claude.com/docs/en/plugins/security) |
| Context cost | Tool names and server instructions load at session start; full schemas stay deferred with tool search (on by default): "Low until a tool is used" — [Features overview](https://code.claude.com/docs/en/features-overview) | For each model-invocable skill, agent or command, the name and description are in context every turn; full text loads only when used; the plugin's MCP servers follow tool search rules — [Plugins overview](https://code.claude.com/docs/en/plugins/overview) |
| Security / trust | "Verify you trust each server before connecting it. Servers that fetch external content can expose you to prompt injection risk." A cloned repo's `.mcp.json` servers wait for workspace trust and approval — [MCP docs](https://code.claude.com/docs/en/mcp) | "A Claude Code plugin you install can execute arbitrary code on your machine with your user privileges." Hooks, monitors and MCP/LSP processes run outside the sandbox; permission rules apply only to Claude's tool calls. Auto-update can change the files you reviewed — [Plugin security](https://code.claude.com/docs/en/plugins/security) |
| Distribution | `claude mcp add`, project `.mcp.json`, Anthropic Directory, MCPB bundles for local servers — [MCP docs](https://code.claude.com/docs/en/mcp); [mcp-server-dev README](https://github.com/anthropics/claude-plugins-official/tree/main/plugins/mcp-server-dev) | Marketplaces (official `claude-plugins-official`, community, third-party), installed with `/plugin install`, versioned, auto-update — [Plugins overview](https://code.claude.com/docs/en/plugins/overview); [Plugin security](https://code.claude.com/docs/en/plugins/security) |
| Slash commands | MCP prompts appear as `/servername:promptname (MCP)` or `/mcp__server__prompt` — [MCP docs](https://code.claude.com/docs/en/mcp) | Plugin skills appear as `/plugin-name:skill` — [Features overview](https://code.claude.com/docs/en/features-overview) |

- Anthropic's Oct 2025 announcement says plugins "toggle on and off dynamically, reducing system prompt load." — [Anthropic news](https://anthropic.com/news/claude-code-plugins)
- Custom commands (`.claude/commands/`) "have been merged into skills". The old files still work, but new work should use skills. — [Skills docs](https://code.claude.com/docs/en/skills)
- Skills follow the Agent Skills open standard ([agentskills.io](https://agentskills.io)), which "works across multiple AI tools". Some frontmatter fields are Claude Code extensions. — [Skills docs](https://code.claude.com/docs/en/skills)
- Plugins installed locally at user or local scope are not available in cloud sessions. Those plugins have to be added to the claude.ai account instead. — [Install plugins](https://code.claude.com/docs/en/plugins/install)
- In cloud sessions, servers from `.mcp.json` or a plugin get no MCP "tasks"; a remote connector is recommended instead. — [MCP docs](https://code.claude.com/docs/en/mcp)

### Inferences
- MCP is the more portable unit for capabilities: one server works in Claude Code, claude.ai connectors and non-Anthropic MCP clients. Plugins are the more portable unit for a whole Claude Code setup, but they are tied to Anthropic's products. Skills fall in between, since they follow an open standard.
- On context cost, the old claim that "MCP loads all tool definitions upfront" is outdated for Claude Code, because tool search now defers schemas by default (see Q5).

### Gaps
- I found no official per-tool token numbers. The docs point to `/context all` for measuring your own setup.
- I did not verify which other MCP clients support each MCP feature (prompts, apps/UI, tasks).

## Q3. When should a developer build an MCP server vs a plugin vs a skill? What does Anthropic recommend?

### Takeaway
Anthropic's rule of thumb: "If you're explaining how to do something, that's a skill. If you need Claude to access something, that's MCP." Use a hook for anything that must happen every time. Wrap these in a plugin when you need to reuse or distribute them across repos or teams.

### Cited Findings
- "If you're explaining how to do something, that's a skill. If you need Claude to access something, that's MCP." Skills handle "presentation, sequencing, and workflow logic"; MCP handles "connectivity." — [Claude blog: Extending Claude's capabilities with skills and MCP servers](https://claude.com/blog/extending-claude-capabilities-with-skills-mcp-servers) (Dec 2025)
- That post lists skills for multi-step workflows, repeatable processes, domain expertise and institutional knowledge. It lists MCP for real-time data, actions in external systems, file operations and services without native Claude support. It warns against conflicting instructions between a server's built-in prompts and a skill. — [same post](https://claude.com/blog/extending-claude-capabilities-with-skills-mcp-servers)
- Docs decision table: "You keep copying data from a browser tab Claude can't see → Connect that system as an MCP server"; "A second repository needs the same setup → Package it as a plugin." — [Features overview](https://code.claude.com/docs/en/features-overview)
- "MCP connects Claude to external services. Skills extend what Claude knows, including how to use those services effectively." Recommended combination: "MCP provides the connection; a skill teaches Claude how to use it well" (for example, MCP to the database plus a skill that documents the schema). — [Features overview](https://code.claude.com/docs/en/features-overview)
- Hooks vs skills: "Put guardrails in hooks. An instruction like 'never edit .env' in CLAUDE.md or a skill is a request, not a guarantee. A PreToolUse hook that blocks the edit is enforcement." — [Features overview](https://code.claude.com/docs/en/features-overview)
- "Each extension solves a different problem: CLAUDE.md handles always-on context, skills handle on-demand knowledge and workflows, MCP handles external connections, subagents handle isolation, and hooks handle automation." — [Features overview](https://code.claude.com/docs/en/features-overview)
- Plugins: "Install one to get a setup someone else built… Make one to share your own setup, install it in many projects, or publish versioned releases." — [Plugins overview](https://code.claude.com/docs/en/plugins/overview)

### Inferences
- A practical decision order:
  1. Does Claude need to reach a system it can't see? Build or add an MCP server.
  2. Does Claude need know-how or a repeatable procedure? Write a skill.
  3. Must something happen deterministically on an event? Add a hook.
  4. Do you need to share 1-3 across repos or people, with versioning? Wrap them in a plugin.
- For a solo, single-repo setup, a plugin is usually unnecessary. Project `.mcp.json` plus `.claude/skills/` already get checked in and shared with the repo.

### Gaps
- No official guidance says when an MCP server's built-in "prompts" should be preferred over a separate skill, beyond the warning to avoid conflicting instructions.

## Q4. Concrete examples from claude-plugins-official

### Takeaway
`mcp-server-dev` is a plugin made only of skills, and those skills help you build MCP servers; it bundles no server. The Playwright plugin is the opposite: essentially a thin plugin wrapper around a single MCP server config. Many real plugins mix both.

### Cited Findings
- `mcp-server-dev` contains `.claude-plugin/`, `skills/`, `LICENSE` and `README.md`, and no `.mcp.json`. It has three skills:
  - `build-mcp-server` (entry point: picks remote streamable HTTP, MCPB, or local stdio and a tool-design pattern)
  - `build-mcp-app` (interactive UI widgets in chat)
  - `build-mcpb` (packages a local stdio server with its runtime)

  You invoke the entry skill as `/mcp-server-dev:build-mcp-server`. — [GitHub: mcp-server-dev](https://github.com/anthropics/claude-plugins-official/tree/main/plugins/mcp-server-dev)
- The official MCP docs recommend this plugin for scaffolding a server: `/plugin install mcp-server-dev@claude-plugins-official`. — [MCP docs](https://code.claude.com/docs/en/mcp)
- The Playwright plugin (`external_plugins/playwright`) holds `.claude-plugin/` and a `.mcp.json` whose full contents are `{"playwright": {"command": "npx", "args": ["@playwright/mcp@latest"]}}`. — [GitHub raw .mcp.json](https://raw.githubusercontent.com/anthropics/claude-plugins-official/main/external_plugins/playwright/.mcp.json); [directory listing](https://github.com/anthropics/claude-plugins-official/tree/main/external_plugins/playwright)
- The docs' example plugin layout holds a skill, an agent, hooks and an `.mcp.json` together. — [Plugins overview](https://code.claude.com/docs/en/plugins/overview)

### Inferences
- The Playwright plugin is functionally the same as running `claude mcp add playwright -- npx @playwright/mcp@latest`. The plugin adds one-command install from a marketplace, enable/disable, and the namespaced tool prefix (`mcp__plugin_playwright_playwright__*`), but no extra capability.
- `mcp-server-dev` shows that "MCP-related" does not mean "contains an MCP server". It is pure knowledge and workflow, which is exactly what skills are for.

### Gaps
- The GitHub listing for the Playwright plugin was truncated, so I could not fully confirm whether it contains skills besides `.mcp.json`. The visible tree showed only `.claude-plugin/` and `.mcp.json`.
- I did not inspect a docs-type plugin (such as `claude-platform`, which exposes `mcp__plugin_claude-platform_docs__*` tools in this environment) at the source level.

## Q5. Common misconceptions

### Takeaway
The most common mistakes: treating plugins and MCP servers as competing alternatives, assuming a plugin is needed to use MCP, assuming skills replace MCP, believing MCP always floods context, and assuming plugins are sandboxed or "just prompts".

### Cited Findings
- **"Plugin vs MCP is an either/or."** Wrong: a plugin can contain MCP servers, and both work independently. — [Plugins overview](https://code.claude.com/docs/en/plugins/overview)
- **"Skills replace MCP" / "Skills made MCP redundant."** Anthropic frames them as complementary: skills give know-how, MCP gives access. — [Claude blog](https://claude.com/blog/extending-claude-capabilities-with-skills-mcp-servers); [Features overview](https://code.claude.com/docs/en/features-overview). Some third-party authors argue for partial redundancy; this is opinion, not Anthropic's position. Examples: [dev.to: "Claude Code skills just made half your MCP servers redundant"](https://dev.to/stevengonsalvez/claude-code-skills-just-made-half-your-mcp-servers-redundant-41d5); [Simon Willison: "maybe a bigger deal than MCP"](https://simonwillison.net/2025/Oct/16/claude-skills/)
- **"MCP loads every tool definition into context at session start."** Outdated for Claude Code: "Tool search is on by default, so idle MCP tools consume minimal context"; only tool names and server instructions load up front. — [Features overview](https://code.claude.com/docs/en/features-overview). The Dec 2025 Claude blog post still says MCP definitions are "loaded upfront" — [Claude blog](https://claude.com/blog/extending-claude-capabilities-with-skills-mcp-servers). These are different contexts (that post is about Claude generally), so treat the blog's claim as general guidance that is now less true inside Claude Code.
- **"A plugin is free if I don't use it."** Not quite: every model-invocable skill, agent or command description sits in context every turn, and its MCP servers and hooks run in every session where the plugin is enabled. — [Plugins overview](https://code.claude.com/docs/en/plugins/overview)
- **"Plugins are sandboxed" / "my permission rules cover them."** Hooks, monitors, MCP and LSP servers run outside the sandbox with your full user permissions. Permission rules cover only Claude's tool calls. — [Plugin security](https://code.claude.com/docs/en/plugins/security)
- **"An official marketplace name means the plugin is safe."** The docs say to review a plugin "whichever marketplace it comes from." — [Plugin security](https://code.claude.com/docs/en/plugins/security)
- **"I manage plugin MCP servers with `/mcp` / `claude mcp remove`."** You install and uninstall them with the plugin; `/mcp` can only toggle them off. — [MCP docs](https://code.claude.com/docs/en/mcp)
- **"Slash commands are a separate feature."** Custom commands have been merged into skills. MCP prompts also show up as slash commands. — [Skills docs](https://code.claude.com/docs/en/skills); [MCP docs](https://code.claude.com/docs/en/mcp)
- **"A skill/CLAUDE.md rule enforces behavior."** Only hooks enforce; prompt instructions are requests. — [Features overview](https://code.claude.com/docs/en/features-overview)

### Inferences
- Many popular write-ups from Oct–Dec 2025 compare "skills vs MCP" using pre-tool-search context numbers. Developers should re-measure with `/context all` before deciding on token grounds.

### Gaps
- I did not find a systematic survey of developer misconceptions. The list above comes from comparing official docs with the framing common in third-party posts.
