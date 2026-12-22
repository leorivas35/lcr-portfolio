# MCP (Model Context Protocol) servers in Claude Code

Sources checked December 20, 2026: the Claude Code docs page `/en/mcp` (https://code.claude.com/docs/en/mcp), `/en/features-overview`, the MCP specification at modelcontextprotocol.io (revisions 2025-11-25 and 2026-07-28), and the Linux Foundation and Anthropic announcements. Claude Code version numbers in these notes (v2.1.xxx) come from the docs and will change quickly.

## What is the Model Context Protocol, and what can an MCP server expose?

### Takeaway
MCP is an open, JSON-RPC 2.0 based protocol that connects LLM applications (hosts) to external services (servers). It is modelled on the Language Server Protocol. A server can expose **tools** (functions the model calls), **resources** (data and context) and **prompts** (templated messages for users). Claude Code also supports newer additions: skills served over MCP, channels (pushed messages), long-running tasks and MCP Apps UI resources.

### Cited Findings
- MCP is "an open protocol that enables seamless integration between LLM applications and external data sources and tools". It uses JSON-RPC 2.0 messages between **Hosts** ("LLM applications that initiate connections"), **Clients** ("Connectors within the host application") and **Servers** ("Services that provide context and capabilities"). It takes inspiration from the Language Server Protocol. — [MCP Specification 2025-11-25](https://modelcontextprotocol.io/specification/2025-11-25)
- Server features: **Resources** ("Context and data, for the user or the AI model to use"), **Prompts** ("Templated messages and workflows for users") and **Tools** ("Functions for the AI model to execute"). Client features: **Sampling**, **Roots** and **Elicitation**. Other utilities: configuration, progress tracking, cancellation, error reporting and logging. — [MCP Specification 2025-11-25](https://modelcontextprotocol.io/specification/2025-11-25)
- Security principles in the spec: tools "represent arbitrary code execution"; hosts "must obtain explicit user consent before invoking any tool"; tool annotations should be treated as untrusted unless they come from a trusted server. — [MCP Specification 2025-11-25](https://modelcontextprotocol.io/specification/2025-11-25)
- Claude Code calls MCP "an open source standard for AI-tool integrations" that gives Claude Code "access to your tools, databases, and APIs". Example uses: implementing features from JIRA issues, querying PostgreSQL, reading Sentry or Statsig data, using Figma designs, drafting Gmail messages. — [Claude Code docs: MCP](https://code.claude.com/docs/en/mcp)
- **How tools surface in Claude Code:** with tool search on (the default), "only tool names and server instructions load at session start", and full schemas load on demand. Claude Code sets no fixed cap on tools per server. Default length limits: 4,096 characters for server instructions and for upfront tool descriptions; 16,384 characters for deferred tool descriptions. — [Claude Code docs: MCP, Scale with MCP tool search](https://code.claude.com/docs/en/mcp)
- **How resources surface:** you reference them with `@` mentions, for example `@github:issue://123` or `@postgres:schema://users`. They are fetched and attached to the prompt. Claude Code also gives Claude tools to list and read resources. — [Claude Code docs: MCP, Use MCP resources](https://code.claude.com/docs/en/mcp)
- **How prompts surface:** MCP prompts "become available as commands". They are listed as `/servername:promptname (MCP)` and can be run as `/mcp__servername__promptname [args]`, for example `/mcp__github__pr_review 456`. — [Claude Code docs: MCP, Use MCP prompts as commands](https://code.claude.com/docs/en/mcp)
- **Skills over MCP:** a server can provide skills through the MCP [Skills extension](https://modelcontextprotocol.io/extensions/skills/overview). A skill is named `<server>:<skill>`, so it is invoked like `/docs:pdf report.pdf`. This needs Claude Code v2.1.331 or later (v2.1.347 or later for claude.ai connectors). MCP skills turn on by default for Team and Enterprise plans on January 21, 2027. MCP skills cannot use `allowed-tools` or `!` commands; plugin skills can. — [Claude Code docs: MCP, Use skills from MCP servers](https://code.claude.com/docs/en/mcp)
- **Other capabilities:** an MCP server can act as a **channel** that pushes messages into a session (Telegram, Discord, webhooks). Servers can run **MCP tasks** (long-running server-side work), send **elicitation** requests, and send `list_changed` notifications to update their tools while connected. — [Claude Code docs: MCP](https://code.claude.com/docs/en/mcp)
- **Claude Code can be an MCP server too:** `claude mcp serve` starts Claude Code as a stdio MCP server for other clients such as Claude Desktop. — [Claude Code docs: MCP, Use Claude Code as an MCP server](https://code.claude.com/docs/en/mcp)
- **Anthropic's framing of MCP versus skills:** "MCP connects Claude to external services. Skills extend what Claude knows, including how to use those services effectively." MCP provides "Tools and data access", with "the connection and authentication handled by the server". — [Claude Code docs: Features overview](https://code.claude.com/docs/en/features-overview)

### Inferences
- In one sentence: an MCP server is an external process or web service that gives Claude new **capabilities** (tools and data), and it works with any MCP client. It does not configure Claude Code itself.

### Gaps
- I did not read the full 2026-07-28 server-features page, so I have not confirmed whether that revision added or changed any server primitive beyond what Claude Code documents.

## What transports exist, and what is the difference between local and remote servers?

### Takeaway
The current spec (2026-07-28) defines two standard transports: **stdio**, for a local subprocess, and **Streamable HTTP**, for a remote endpoint. Claude Code supports stdio, HTTP (alias `streamable-http`), SSE (deprecated) and WebSocket (`ws`). HTTP is the recommended transport for remote servers.

### Cited Findings
- Spec revision 2026-07-28 lists two standard transport bindings. **stdio** sends "newline-delimited messages over the standard streams of a client-launched subprocess". **Streamable HTTP** sends "each message [as] an HTTP POST to a single MCP endpoint; replies arrive as a JSON object or a request-scoped SSE stream". Custom transports are allowed. — [MCP Spec 2026-07-28: Transports](https://modelcontextprotocol.io/specification/latest/basic/transports)
- That revision also changes the session model. "Earlier protocol revisions established a connection-scoped session with an `initialize` handshake and allowed servers to initiate JSON-RPC requests." Now "servers do not initiate JSON-RPC requests", and all protocol metadata travels in each request's `_meta`. Implementations fall back for older peers. — [MCP Spec 2026-07-28: Transports](https://modelcontextprotocol.io/specification/latest/basic/transports)
- Claude Code has two MCP client runtimes. v1 is built on MCP TypeScript SDK 1.x; v2 is built on SDK 2.0, which adds protocol revision 2026-07-28. v2 is the default on v2.1.232+ (sessions that fetch feature flags) or v2.1.274+ (sessions that don't). `MCP_SDK_GENERATION=v1|v2` forces one. Channel servers are not registered on the new revision, "because that revision can't carry channel messages". — [Claude Code docs: MCP, MCP client runtimes](https://code.claude.com/docs/en/mcp)
- **HTTP (remote):** "the recommended option for connecting to remote MCP servers". Example: `claude mcp add --transport http notion https://mcp.notion.com/mcp`, with an optional `--header "Authorization: Bearer ..."`. In JSON, `type: "streamable-http"` is accepted as an alias for `http`. — [Claude Code docs: MCP](https://code.claude.com/docs/en/mcp)
- **SSE (remote):** "The SSE (Server-Sent Events) transport is deprecated." `--transport http` falls back to SSE automatically on v2.1.265+. `--transport sse` is still accepted. — [Claude Code docs: MCP](https://code.claude.com/docs/en/mcp)
- **stdio (local):** "Stdio servers run as local processes on your machine. They're ideal for tools that need direct system access or custom scripts." Syntax: `claude mcp add [options] <name> -- <command> [args...]`, for example `claude mcp add --env AIRTABLE_API_KEY=YOUR_KEY --transport stdio airtable -- npx -y airtable-mcp-server`. The `--` separates Claude's own flags from the server command. Claude Code sets `CLAUDE_PROJECT_DIR` in the server's environment. On Windows, Claude Code closes stdin and ends the process tree after 300 ms (v2.1.296+). — [Claude Code docs: MCP](https://code.claude.com/docs/en/mcp)
- **WebSocket (remote):** configured only through JSON (`"type":"ws"`) or `claude mcp add-json`. Authentication is header-only: no OAuth, no `--transport ws`. — [Claude Code docs: MCP](https://code.claude.com/docs/en/mcp)
- A JSON entry that has a `url` but no `type` is an error, because Claude Code reads an entry with no `type` as stdio. A `"type":"sdk"` (in-process) server can only be registered by an SDK host, such as an Agent SDK app or the desktop app. — [Claude Code docs: MCP](https://code.claude.com/docs/en/mcp)

### Inferences
- In practice, local means stdio: Claude Code launches the process, it has local file and system access, and secrets go in `env`. Remote means HTTP: a hosted service, usually with OAuth.
- Material from 2024 to early 2025 that presents SSE as the remote transport is outdated.

### Gaps
- I did not confirm when HTTP+SSE was formally deprecated in the spec (I believe the 2025-03-26 revision introduced Streamable HTTP), because I did not fetch the older revisions.

## How is an MCP server added to Claude Code, and how is it authenticated?

### Takeaway
You add a server with `claude mcp add` / `add-json` / `add-from-claude-desktop`, or by editing `.mcp.json`. It goes into one of three scopes: **local** (default; `~/.claude.json`, this project only), **project** (`.mcp.json`, committed and shared) or **user** (`~/.claude.json`, all projects). Remote servers authenticate with OAuth 2.0 through `/mcp` or `claude mcp login`, or with static or dynamic headers.

### Cited Findings
- **Scopes table:** Local = current project only, not shared, stored in `~/.claude.json`. Project = current project only, shared through version control, stored in `.mcp.json` at the project root. User = all your projects, not shared, stored in `~/.claude.json`. — [Claude Code docs: MCP installation scopes](https://code.claude.com/docs/en/mcp)
- Example commands: `claude mcp add --transport http stripe https://mcp.stripe.com` (local, the default); `... --scope project https://example.com/mcp`; `claude mcp add --transport http hubspot --scope user https://mcp.hubspot.com/anthropic`. — [Claude Code docs: MCP](https://code.claude.com/docs/en/mcp)
- Format of `.mcp.json`:
  ```json
  { "mcpServers": { "shared-server": { "type": "http", "url": "https://example.com/mcp" } } }
  ```
  A local-scope entry is stored under `projects["/path/to/project"].mcpServers` in `~/.claude.json`. — [Claude Code docs: MCP](https://code.claude.com/docs/en/mcp)
- **Precedence** (whole entry wins, no field merging): Local > Project > User > plugin-provided servers > claude.ai connectors. Organization `managedMcpServers` rank above all of them (v2.1.259+). Scope duplicates are matched by name; plugin and connector duplicates are matched by endpoint. — [Claude Code docs: Scope hierarchy and precedence](https://code.claude.com/docs/en/mcp)
- **Project approval:** Claude Code asks for approval before it uses servers from `.mcp.json`. `claude mcp reset-project-choices` resets those answers. A cloned repository "can't approve its own servers": `enableAllProjectMcpServers` in a committed `.claude/settings.json` is ignored until the workspace is trusted. In `claude -p`, Agent SDK and cloud sessions, project servers load without asking. `disabledMcpjsonServers` or `--strict-mcp-config` keep them out. — [Claude Code docs: MCP, Project scope](https://code.claude.com/docs/en/mcp)
- **Environment variable expansion** in `.mcp.json`: `${VAR}` and `${VAR:-default}` work in `command`, `args`, `env`, `url` and `headers`. — [Claude Code docs: MCP](https://code.claude.com/docs/en/mcp)
- **Management commands:** `claude mcp list` / `get <name>` / `remove <name>`, and `/mcp` inside a session. Statuses include `✔ Connected`, `! Needs authentication`, `✘ Failed to connect` and `⏸ Pending approval`. You can turn a server off in `/mcp` without removing it; the choice is saved per project in `~/.claude.json` (`disabledMcpServers`). — [Claude Code docs: MCP](https://code.claude.com/docs/en/mcp)
- **Importing:** `claude mcp add-json <name> '<json>'` takes an entry copied from another client. You pass the object inside `mcpServers`, not the wrapper. `claude mcp add-from-claude-desktop` imports Claude Desktop servers; it works only on macOS and WSL. — [Claude Code docs: MCP](https://code.claude.com/docs/en/mcp)
- **OAuth:** "Claude Code supports OAuth 2.0 for secure connections." A remote server is flagged as needing authentication on a `401` or `403`. The flow: `claude mcp add --transport http sentry https://mcp.sentry.dev/mcp`, then `/mcp`, then sign in in the browser. "Authentication tokens are stored securely and refreshed automatically." "Clear authentication" in `/mcp` revokes access. Discovery works through `WWW-Authenticate`. — [Claude Code docs: Authenticate with remote MCP servers](https://code.claude.com/docs/en/mcp)
- `claude -p` and Agent SDK runs cannot run the OAuth flow, so you sign in first, interactively or with `claude mcp login <name>`. Other options: pre-configured OAuth client credentials, a fixed callback port, scope restriction, metadata override, and `headersHelper` for dynamic custom headers. — [Claude Code docs: MCP](https://code.claude.com/docs/en/mcp)
- **claude.ai connectors:** if you sign in with a claude.ai account, connectors added at claude.ai/customize/connectors are "automatically available in Claude Code". — [Claude Code docs: Use MCP servers from claude.ai](https://code.claude.com/docs/en/mcp)
- **MCP servers can also arrive inside a plugin:** they are defined in `.mcp.json` at the plugin root or inline in `plugin.json` (`mcpServers`), using `${CLAUDE_PLUGIN_ROOT}`. They "start automatically" when the plugin is enabled and are added or removed by installing or uninstalling the plugin, not with `claude mcp`. Their tools are named `mcp__plugin_<plugin>_<server>__<tool>`. — [Claude Code docs: Plugin-provided MCP servers](https://code.claude.com/docs/en/mcp)

### Inferences
- For a team repo like this one, a committed `.mcp.json` (project scope) with `${VAR}` placeholders is the shareable option. Each developer still has to approve it once.
- Observation from this repo (not a cited source): it currently has `.vscode/mcp.json`, which registers the `angular-cli` stdio server (`npx -y @angular/cli mcp`) under a top-level `servers` key. Claude Code does not read that file. The same server in Claude Code would need `claude mcp add angular-cli -- npx -y @angular/cli mcp` or a `.mcp.json` entry under `mcpServers`.

### Gaps
- I did not check whether Claude Code reads VS Code's `.vscode/mcp.json` in any way. The docs list only `.mcp.json`, `~/.claude.json`, settings and managed files as sources.

## Is MCP specific to Claude Code, or a cross-client open standard?

### Takeaway
MCP is a cross-client open standard. Anthropic created it and donated it in December 2025 to the Agentic AI Foundation, a directed fund under the Linux Foundation. Claude Desktop, claude.ai connectors, Cursor, VS Code, Microsoft Copilot, Gemini and ChatGPT all use it, so the same server works across clients.

### Cited Findings
- "MCP servers aren't specific to Claude Code, so a server's setup instructions may be written for Claude Desktop, Cursor, or another MCP client." Claude Code accepts their `mcpServers` JSON blocks with minor fixes. — [Claude Code docs: MCP](https://code.claude.com/docs/en/mcp)
- "Directory connectors use the same MCP infrastructure as Claude Code, so you can add any remote server listed there with `claude mcp add`." — [Claude Code docs: MCP](https://code.claude.com/docs/en/mcp)
- Anthropic donated MCP to the Agentic AI Foundation (AAIF), a Linux Foundation directed fund announced on December 9, 2025. It was co-founded by Anthropic, Block and OpenAI, with support from Google, Microsoft, AWS, Cloudflare and Bloomberg. The other founding projects are goose and AGENTS.md. — [Linux Foundation press release](https://www.linuxfoundation.org/press/linux-foundation-announces-the-formation-of-the-agentic-ai-foundation); [Anthropic announcement](https://www.anthropic.com/news/donating-the-model-context-protocol-and-establishing-of-the-agentic-ai-foundation); [MCP blog](https://blog.modelcontextprotocol.io/posts/2025-12-09-mcp-joins-agentic-ai-foundation/)
- At the time of the donation, the Linux Foundation reported more than 10,000 published MCP servers and adoption by Claude, Cursor, Microsoft Copilot, Gemini, VS Code and ChatGPT. Technical governance stays with MCP's existing maintainers. — [Linux Foundation press release](https://www.linuxfoundation.org/press/linux-foundation-announces-the-formation-of-the-agentic-ai-foundation) (figures as of December 2025; likely higher now)
- Claude Desktop config (`claude_desktop_config.json`) uses the same `mcpServers` shape, and Claude Code can itself be added there as a server. — [Claude Code docs: MCP](https://code.claude.com/docs/en/mcp)

### Inferences
- This is the key contrast with plugins: an MCP server is portable across vendors and clients, while a Claude Code plugin is a Claude Code packaging format.

### Gaps
- I found no source with adoption figures after December 2025.

## What can an MCP server NOT do in Claude Code?

### Takeaway
An MCP server only exposes capabilities over the protocol: tools, resources, prompts, and (newer) skills, channel messages, tasks and elicitations. It cannot install **hooks**, **subagents**, settings, permission rules, CLAUDE.md content or output styles, and it cannot change Claude Code's behavior outside its own tools. Those come from local configuration or from **plugins**, which can bundle MCP servers as one component. Some of the older "MCP can't add slash commands" claims are now only partly true: MCP prompts and MCP skills do show up as `/` commands, under the server's namespace.

### Cited Findings
- Plugins are "the packaging layer. A plugin bundles skills, hooks, subagents, and MCP servers into a single installable unit." — [Claude Code docs: Features overview](https://code.claude.com/docs/en/features-overview)
- The features overview lists hooks as a separate mechanism: a "Script, HTTP request, MCP tool call, prompt, or subagent triggered by events". The direction is hook → MCP: a hook can call an MCP tool (pattern "Hook + MCP: a hook triggers external actions through MCP"), but an MCP server does not register hooks. — [Claude Code docs: Features overview](https://code.claude.com/docs/en/features-overview)
- MCP prompts *do* appear as commands (`/servername:promptname (MCP)`), and MCP skills appear as `/<server>:<skill>`. — [Claude Code docs: MCP](https://code.claude.com/docs/en/mcp)
- MCP skills are more limited than plugin skills: "you can use the `allowed-tools` field and `!` commands in a plugin skill, but not in an MCP skill." Anthropic's guidance: put a skill in a plugin when it is the same for every user, and serve it from MCP when its content depends on the user's account. — [Claude Code docs: MCP, Choose between plugin skills and MCP skills](https://code.claude.com/docs/en/mcp)
- The user and admin stay in control of server tools: permission rules, `/mcp` toggles, `disabledMcpjsonServers`, managed allowlists and denylists, and project approval prompts all govern MCP servers. A repository cannot approve its own servers. — [Claude Code docs: MCP](https://code.claude.com/docs/en/mcp)
- Claude Code skips servers that use reserved names (`workspace`, `claude-in-chrome`, `computer-use`, `Claude Preview`, `Claude Browser`). Prompts from a server named `anthropic-skills` are hidden. — [Claude Code docs: MCP](https://code.claude.com/docs/en/mcp)
- Size limits: server instructions and upfront tool descriptions are cut at 4,096 characters, and deferred descriptions at 16,384. Tool names longer than 128 characters are unusable in some contexts. — [Claude Code docs: MCP](https://code.claude.com/docs/en/mcp)
- Security caveat: "Servers that fetch external content can expose you to prompt injection risk." — [Claude Code docs: MCP](https://code.claude.com/docs/en/mcp)

### Inferences
- A server's instructions and tool descriptions can influence the model only through context, as text Claude reads. Claude Code does not treat them as configuration, so a server cannot change the permission mode, model, hooks or subagent definitions.
- Practical rule: if you need event automation (hooks), custom subagents, or a bundle of several components installed in one step, you need a plugin (or local config). If you need to reach an external system from any MCP-capable client, you need an MCP server. A plugin can ship an MCP server, so the two complement each other.

### Gaps
- I found no single doc passage that lists everything an MCP server cannot do. The list above comes from comparing the features-overview and MCP pages, and should be checked against the plugins reference (`/en/plugins/components`).
