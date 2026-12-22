# Claude Code plugins and plugin marketplaces

Sources are mainly the official Claude Code docs (code.claude.com/docs/en/plugins/*), read through the claude-code-docs MCP server on 2026-12-20, plus claude.com/docs and the anthropics/claude-plugins-official GitHub repo. Version numbers such as "v2.1.339" come from the docs and show how fast this area changes. Re-check details before relying on them.

## What is a Claude Code plugin, and what components can it bundle?

### Takeaway
A plugin is a directory of components that Claude Code installs, enables and disables as one unit. Most plugins come from a marketplace. A plugin can bundle skills, legacy commands, subagents, hooks, MCP servers, LSP servers, executables (`bin/`), output styles, themes, channels, monitors, workflows and a JavaScript "hooks module" (a "mod"). A plugin is a packaging and distribution unit. An MCP server is one kind of component that a plugin can carry.

### Cited Findings
- Definition: "A Claude Code plugin is a directory of skills, agents, hooks, MCP servers, or other components that Claude Code installs and loads as one unit. Most plugins come from a marketplace, which is a catalog that lists plugins and where to fetch each one." — [Plugins overview](https://code.claude.com/docs/en/plugins/overview)
- When to use one: skills, subagents, hooks and MCP servers "all work on their own, without a plugin". Use a plugin "when you want several skills, subagents, hooks, or MCP servers packaged as one unit", to install someone else's setup "with one command and updates from its marketplace", or to share and version your own. — [Plugins overview](https://code.claude.com/docs/en/plugins/overview)
- Component types and their default locations:
  - Skills: `skills/<name>/SKILL.md`
  - Commands: `commands/`, the legacy format, superseded by skills
  - Agents: `agents/`
  - Hooks: `hooks/hooks.json`
  - MCP servers: `.mcp.json`
  - LSP servers: `.lsp.json`
  - Output styles: `output-styles/`
  - Workflows: `workflows/`
  - Themes: `themes/`
  - Monitors: `monitors/monitors.json`
  - Executables: `bin/`

  — [Plugin manifest reference: Standard layout](https://code.claude.com/docs/en/plugins/manifest-reference)
- Channels: a channel is "one of the MCP servers plus a `channels` entry that binds to it". It lets an outside system such as a chat app send messages into a session. — [Plugin components](https://code.claude.com/docs/en/plugins/components)
- Mods: a plugin with a hooks module (hooks written as JavaScript functions, which can also draw panes and add commands) "is called a mod". — [Plugins overview](https://code.claude.com/docs/en/plugins/overview)
- Namespacing: a skill at `skills/review/SKILL.md` in `my-plugin` runs as `/my-plugin:review`. Agents are named `my-plugin:<name>` and can be invoked with `@agent-my-plugin:<name>`. Output styles appear as `<plugin>:<name>`. — [Plugin components](https://code.claude.com/docs/en/plugins/components)
- Plugin agents ignore the frontmatter fields `permissionMode`, `hooks`, `mcpServers` and `initialPrompt`: "An agent file can't add hooks or MCP servers on its own, so add those as plugin hooks and MCP servers instead". — [Plugin components](https://code.claude.com/docs/en/plugins/components)
- Claude Code does not load a `CLAUDE.md` at the plugin root. Instructions must be written as a skill. — [Plugin components](https://code.claude.com/docs/en/plugins/components)
- Hooks do not wait for one of the plugin's skills to be used. They are registered when the plugin loads and fire on their events from then on. — [Plugin components](https://code.claude.com/docs/en/plugins/components)
- `bin/` executables go on the Bash tool's `PATH` after the user's own entries, so they "can't shadow `git`, `ls`, or another system command". — [Plugin components](https://code.claude.com/docs/en/plugins/components)
- Always-on cost: "An enabled plugin is part of every session, not only the sessions where you use it."
  - For each skill, agent and command that Claude can invoke on its own, the name and description are in context on every turn.
  - The plugin's MCP servers run alongside each session, and its hooks fire.
  - The official marketplace shows a **Context cost** estimate in `/plugin`.

  — [Plugins overview](https://code.claude.com/docs/en/plugins/overview); [Install plugins](https://code.claude.com/docs/en/plugins/install)
- Security: "A Claude Code plugin you install can execute arbitrary code on your machine with your user privileges." Hooks, monitors, MCP servers and LSP servers run outside the sandbox. Calls to a plugin's MCP tools are tool calls, so permission rules apply to them. — [Plugin security and trust](https://code.claude.com/docs/en/plugins/security)
- Naming caveat: the Claude Code VS Code extension and the JetBrains plugin are not Claude Code plugins. — [Plugins overview](https://code.claude.com/docs/en/plugins/overview)

### Inferences
- The short version of "plugin vs MCP server" is container vs one component. An MCP server gives Claude tools from an external system. A plugin is a versioned bundle that can include MCP servers alongside skills, hooks, agents and other components, and it can be installed and updated as a whole from a marketplace.
- A plugin made only of skills and hooks involves no MCP at all. An MCP server can be added to Claude Code directly (`claude mcp add` or `.mcp.json`) with no plugin.

### Gaps
- I did not inspect the docs for every component type in depth, for example the full schemas for monitors, workflows and channels.

## What do the plugin directory structure and the manifest (`.claude-plugin/plugin.json`) look like?

### Takeaway
The manifest at `.claude-plugin/plugin.json` is optional, and `name` (kebab-case) is its only required field. All other plugin files go at the plugin root, not inside `.claude-plugin/`. Manifest keys can move components out of their default folders or define them inline. `claude plugin validate` is the authoritative check.

### Cited Findings
- "The manifest is optional. Without it, Claude Code loads the components it finds in the standard layout." The name then comes from the marketplace entry or the directory name. — [Manifest reference](https://code.claude.com/docs/en/plugins/manifest-reference)
- "Put every other plugin file at the plugin root, not inside `.claude-plugin/`." — [Manifest reference](https://code.claude.com/docs/en/plugins/manifest-reference)
- Example layout from the docs:
  ```
  deploy-tools/
  ├── .claude-plugin/plugin.json
  ├── skills/deploy/SKILL.md
  ├── commands/status.md
  ├── agents/reviewer.md
  ├── hooks/hooks.json
  ├── monitors/monitors.json
  ├── output-styles/terse.md
  ├── themes/dracula.json
  ├── workflows/release-audit.js
  ├── bin/deploy-tool
  ├── scripts/format.sh
  ├── .mcp.json
  └── .lsp.json
  ```
  — [Manifest reference: Standard layout](https://code.claude.com/docs/en/plugins/manifest-reference)
- Manifest fields:
  - Metadata: `name` (required), `displayName`, `version`, `description`, `author` {name, email, url}, `homepage`, `repository`, `license`, `keywords`, `metadata`, and directory-listing fields (`icon`, `documentationUrl`, ...)
  - Behavior: `defaultEnabled` (default true), `engines` {"claude-code": semver range}, `dependencies`, `network.hosts` (informational only), `userConfig`, `channels`
  - Component keys: `skills`, `commands`, `agents`, `hooks`, `mcpServers`, `lspServers`, `outputStyles`, `workflows`
  - `experimental`: {`themes`, `monitors`, `evals`}

  — [Manifest reference: Fields](https://code.claude.com/docs/en/plugins/manifest-reference)
- How manifest keys combine with the default folders:
  - `skills` adds to the default `skills/` scan.
  - `commands`, `agents` and `outputStyles` replace their default scans.
  - `hooks`, `mcpServers` and `lspServers` load together with `hooks/hooks.json`, `.mcp.json` and `.lsp.json`. A same-named server declared in the manifest replaces the file one.

  — [Manifest reference](https://code.claude.com/docs/en/plugins/manifest-reference); [Plugin components](https://code.claude.com/docs/en/plugins/components)
- Abridged example manifest from the docs:
  ```json
  {
    "name": "deploy-tools",
    "version": "1.2.0",
    "description": "Deployment commands, a review agent, and a status monitor",
    "author": { "name": "Example Team" },
    "mcpServers": {
      "deploy-api": {
        "command": "node",
        "args": ["${CLAUDE_PLUGIN_ROOT}/server.js"]
      }
    },
    "userConfig": {
      "api_token": {
        "type": "string",
        "title": "API token",
        "sensitive": true
      }
    }
  }
  ```
  — [Manifest reference](https://code.claude.com/docs/en/plugins/manifest-reference)
- Unknown top-level keys are stripped, with a warning. Unknown keys inside `userConfig`, `channels`, `lspServers` or `monitors` entries are errors, and the plugin does not load. `claude plugin validate ./my-plugin` reports passed, passed with warnings, or failed, and `--strict` turns warnings into failures. — [Manifest reference](https://code.claude.com/docs/en/plugins/manifest-reference)
- Path variables `${CLAUDE_PLUGIN_ROOT}` and `${CLAUDE_PLUGIN_DATA}` are substituted in MCP `command`, `args` and `env`. They are also exported to hook processes, along with `CLAUDE_PLUGIN_OPTION_<KEY>` for user configuration values. — [Plugin components](https://code.claude.com/docs/en/plugins/components)
- The official repo's README shows a simpler layout: `.claude-plugin/plugin.json`, `.mcp.json`, `commands/`, `agents/`, `skills/` and `README.md`. It calls `plugin.json` "required". — [anthropics/claude-plugins-official](https://github.com/anthropics/claude-plugins-official). The docs say the manifest is optional; the README wording is likely a simplification.

### Inferences
- "Optional manifest" and "repo README says required" can both be true: a marketplace may require metadata even though Claude Code can load a plugin without it.

### Gaps
- None significant for this question.

## How do marketplaces work, and how are plugins enabled, disabled and scoped?

### Takeaway
A marketplace is a catalog: a repository, directory or URL that holds `.claude-plugin/marketplace.json`. You add it once with `/plugin marketplace add <source>`, then install with `/plugin install <plugin>@<marketplace>`. Claude Code adds Anthropic's `claude-plugins-official` marketplace automatically. Each install is enabled at user, project or local scope, and is managed in the `/plugin` panel or with `claude plugin ...` shell commands. `/reload-plugins` applies changes in a running session.

### Cited Findings
- "A marketplace is a repository or directory with a `.claude-plugin/marketplace.json` file that lists plugins and where to fetch each one. It's a catalog, not a hosted store." — [Plugins overview](https://code.claude.com/docs/en/plugins/overview)
- The official marketplace is `claude-plugins-official`, in the GitHub repo `anthropics/claude-plugins-official`. Claude Code adds it the first time you start an interactive terminal session, unless a managed policy or `CLAUDE_CODE_DISABLE_OFFICIAL_MARKETPLACE_AUTOINSTALL` blocks it. Example install: `/plugin install commit-commands@claude-plugins-official`. — [Anthropic's marketplaces](https://code.claude.com/docs/en/plugins/anthropic-marketplaces)
- Anthropic maintains some official plugins, such as `commit-commands`, `code-review`, `feature-dev` and the language-server (LSP) plugins. Most other listings come from partners and other authors. The catalog changes often, so browse `/plugin` → **Discover** or claude.com/marketplace/plugins. — [Anthropic's marketplaces](https://code.claude.com/docs/en/plugins/anthropic-marketplaces)
- Repo state (fetched 2026-12-20):
  - The repo "hosts only Anthropic's own plugins". Third-party plugins are now submitted at claude.ai/directory/manage, and `marketplace.json` is "being reduced to Anthropic's own plugins".
  - Folders: `/plugins` holds Anthropic's plugins and `/external_plugins` holds legacy third-party plugins plus the Discord, Telegram, iMessage and fakechat channel plugins.
  - License: Apache-2.0.

  — [anthropics/claude-plugins-official](https://github.com/anthropics/claude-plugins-official)
- Deprecated marketplaces:
  - `claude-community` (anthropics/claude-plugins-community): "plugins you installed from it may stop loading".
  - `claude-code-plugins` (anthropics/claude-code): its plugins now update from `claude-plugins-official`. For example, `ralph-wiggum` became `ralph-loop`.

  — [Anthropic's marketplaces](https://code.claude.com/docs/en/plugins/anthropic-marketplaces)
- Marketplace tiers: Official (reserved names such as `claude-plugins-official`), Community, and Third-party (everything else). "Whatever the tier, a plugin you install can run code with your user privileges." — [Plugins overview](https://code.claude.com/docs/en/plugins/overview)
- `/plugin marketplace add` sources:
  - GitHub `owner/repo`, optionally pinned with `#ref`
  - Any git clone URL
  - A local directory or `marketplace.json` path (start relative paths with `./`)
  - A hosted `https://.../marketplace.json`

  `claude plugin marketplace add` takes the same sources. — [Install plugins](https://code.claude.com/docs/en/plugins/install)
- Shortcuts:
  - Add and install in one step: `/plugin install deploy-helper --marketplace your-org/plugins` (v2.1.275+).
  - Install from a git address: `/plugin install your-org/deploy-helper` (v2.1.337+, no confirmation step).
  - `/plugin install name@marketplace` installs at user scope without confirmation on v2.1.339+.

  — [Install plugins](https://code.claude.com/docs/en/plugins/install)
- Scopes:
  - User: `enabledPlugins` in `~/.claude/settings.json`.
  - Project: committed `.claude/settings.json`. Each collaborator still runs `claude plugin install <name>@<mkt> --scope project` once per clone.
  - Local: `.claude/settings.local.json`.

  Local overrides project, and project overrides user. The terminal, the desktop app's local sessions and VS Code share these settings files. — [Install plugins](https://code.claude.com/docs/en/plugins/install)
- Managing plugins:
  - In a session: the `/plugin` panel has **Discover**, **Installed**, **Marketplaces** and **Errors** tabs, plus a **Stats** tab where `/skill-doctor` is available, and commands such as `/plugin enable|disable|uninstall|configure|validate <plugin>`.
  - From the shell: `claude plugin install|enable|disable|uninstall|update [--scope ...]`, `claude plugin list`, and `claude plugin marketplace list|update|remove`.

  — [Install plugins](https://code.claude.com/docs/en/plugins/install); [Plugin CLI reference](https://code.claude.com/docs/en/plugins/cli-reference)
- `/reload-plugins` loads changes in a running session. Install summaries can say "Run /reload-plugins to apply." If the reload would invalidate the prompt cache, Claude Code warns and leaves the change pending; `/reload-plugins --force` applies it anyway. — [Install plugins](https://code.claude.com/docs/en/plugins/install)
- Auto-update is on by default for official marketplaces and off by default for third-party ones. There is no single "update all" command; use `claude plugin update <plugin>@<mkt>` or **Update marketplace** in `/plugin`. — [Install plugins](https://code.claude.com/docs/en/plugins/install)
- Session-only loading for development: `claude --plugin-dir ./my-plugin` (a directory or `.zip`) or `--plugin-url <zip-url>`. These plugins show as `<name>@inline`. — [Plugin CLI reference](https://code.claude.com/docs/en/plugins/cli-reference)
- Other surfaces:
  - Desktop app Code tab: **+** → **Add plugins**.
  - VS Code: `/plugins`.
  - `claude -p`: `/plugin` doesn't run, but installed plugins load.
  - Cloud sessions: don't load local plugins. Use plugins added to your claude.ai account, which also sync to the terminal as `<name>@synced`.

  — [Install plugins](https://code.claude.com/docs/en/plugins/install)
- Organizations can allowlist or block marketplaces, force-install plugins and turn off session-only loading through managed settings. — [Plugins overview](https://code.claude.com/docs/en/plugins/overview)

### Inferences
- The flow is: add a marketplace (once), install a plugin (choose a scope), and the plugin is enabled in settings and fetched to `~/.claude/plugins/`. It loads at session start or on `/reload-plugins`.

### Gaps
- I did not read the `marketplace.json` schema in depth ([Marketplace reference](https://code.claude.com/docs/en/plugins/marketplace-reference)).
- I could not get a current count of plugins in the official marketplace. The repo page gave none, and the docs decline to list the catalog.

## How does a plugin ship an MCP server, and how does that appear to the user?

### Takeaway
A plugin declares MCP servers in `.mcp.json` at its root, in the same shape as a project `.mcp.json`, or inline in `plugin.json` under `mcpServers`. It can also point to a packaged `.mcpb`/`.dxt` bundle. Claude Code starts the servers automatically while the plugin is enabled. They appear in `/mcp` as `plugin:<plugin>:<server>`, and their tools are named `mcp__plugin_<plugin>_<server>__<tool>`. You add or remove them by installing or uninstalling the plugin, not with `claude mcp`.

### Cited Findings
- Example `.mcp.json`:
  ```json
  {
    "mcpServers": {
      "db": {
        "command": "node",
        "args": ["${CLAUDE_PLUGIN_ROOT}/server.js"]
      }
    }
  }
  ```
  The `mcpServers` wrapper is optional. The `mcpServers` manifest key accepts an inline map, a JSON file path, or an array of these. — [Plugin components](https://code.claude.com/docs/en/plugins/components)
- Names: the server appears in `/mcp` as `plugin:<plugin>:<server>`, for example `plugin:my-plugin:db`. Its tools are named `mcp__plugin_<plugin>_<server>__<tool>`, for example `mcp__plugin_my-plugin_db__query`. Use these names in permission rules and hook matchers. — [Plugin components](https://code.claude.com/docs/en/plugins/components)
- How plugin MCP servers work:
  - "When you enable a plugin, Claude Code starts its MCP servers automatically."
  - Plugin tools are offered "alongside manually configured MCP tools".
  - "You add and remove plugin servers by installing or uninstalling the plugin, not with `/mcp` commands." You can still toggle one off in `/mcp`.

  — [MCP: Plugin-provided MCP servers](https://code.claude.com/docs/en/mcp)
- On `/reload-plugins`, a server whose configuration is unchanged keeps its connection, a changed one reconnects, and a removed one disconnects. — [Plugin components](https://code.claude.com/docs/en/plugins/components)
- Packaged bundles: `"mcpServers": "./servers/db.mcpb"` (or an `https://` URL). The `.mcpb` extension replaces the older `.dxt`. A bundle's `user_config` must be filled in through `/plugin` → **Configure**, or with `claude plugin install --config <server>.<key>=<value>` (v2.1.285+). Otherwise the server doesn't start, and the Errors tab says it "needs configuration". — [Plugin components](https://code.claude.com/docs/en/plugins/components)
- Before install, the `/plugin` details pane's **Will install** section lists the "commands, agents, skills, hooks, and MCP and LSP servers". — [Install plugins](https://code.claude.com/docs/en/plugins/install)
- A local stdio server runs in Claude Code and in local Cowork sessions, but not on claude.ai. To reach claude.ai users, reference a remote `https://` server, which those surfaces offer as a connector. — [Plugin components](https://code.claude.com/docs/en/plugins/components)
- Skills in a plugin vs skills served by an MCP server: "put a skill in the plugin when the skill is the same for every user. Serve a skill from the server when the skill's content depends on the user's account". A skill in both places can appear twice. — [MCP: Choose between plugin skills and MCP skills](https://code.claude.com/docs/en/mcp)

### Inferences
- From the user's side, a plugin-provided MCP server looks like any other MCP server in `/mcp` and in Claude's tools, except for its `plugin:` / `mcp__plugin_` prefix. Its lifecycle follows the plugin's enable state.
- The user's own environment already shows this. Tools named `mcp__plugin_claude-platform_docs__*` come from an MCP server named `docs` inside a plugin named `claude-platform`. The tools from the `claude-code-docs` and `angular-cli` servers have no `plugin_` prefix, which matches servers configured directly. This is inferred from the tool names seen in this session, not from a source.

### Gaps
- I did not look into how OAuth for remote MCP servers inside plugins differs from servers added directly.

## Are plugins specific to Claude Code, and how do they relate to Claude Desktop extensions (.mcpb/DXT)?

### Takeaway
The plugin format is Anthropic's own, not an open cross-vendor standard like MCP. It now works across Anthropic's own apps: Claude Code, claude.ai chat and Cowork. Each surface loads a different subset of components, and Claude Code loads the most. Desktop extensions (MCPB, formerly DXT) are a separate format that packages one local MCP server. A plugin can embed one as an MCP component.

### Cited Findings
- "You can install the same plugin folder everywhere you use Claude, but chat, Cowork, and Claude Code each load a different subset of what the folder can contain." — [Plugin feature support across platforms](https://claude.com/docs/plugins/platform-support)
- Component support by surface (Chat / Cowork / Claude Code):
  - Skills: loads everywhere.
  - Commands: chat loads them as skills; Cowork and Claude Code load them.
  - Agents and hooks: ignored in chat (except with the unified Claude experience), loaded in Cowork and Claude Code.
  - Remote MCP servers: connectors in chat and Cowork, loaded in Claude Code.
  - Local MCP servers, including `.mcpb`: ignored in chat, loaded in Cowork only when it runs on your computer, loaded in Claude Code.
  - `bin/`: the plugin "can't be installed" in chat or Cowork.
  - LSP servers, output styles, themes and `settings`: Claude Code only.

  — [Plugin feature support across platforms](https://claude.com/docs/plugins/platform-support)
- Installs on claude.ai are attached to your account. Installs in Claude Code are attached to the machine. Account plugins sync into Claude Code, but command-line installs don't go back to the account. — [Plugin feature support across platforms](https://claude.com/docs/plugins/platform-support)
- MCPB: the `mcpServers` key "accepts a packaged server as an MCPB file, whose extension is `.mcpb` or the older `.dxt`". The docs link to github.com/modelcontextprotocol/mcpb. — [Plugin components](https://code.claude.com/docs/en/plugins/components)
- The Agent SDK can also load plugins through its plugin option. — [Install plugins](https://code.claude.com/docs/en/plugins/install)
- Publishing an MCP server to Anthropic's directory is a separate path ("Publish to the directory" on claude.com). — [Plugins overview](https://code.claude.com/docs/en/plugins/overview)

### Inferences
- MCP is an open protocol that many clients implement. Plugins are an Anthropic packaging format around Claude features: skills, hooks, agents, and MCP and LSP configuration. The MCPB format sits in the MCP project's GitHub organization (modelcontextprotocol/mcpb), which suggests it is meant to be used beyond Anthropic. I did not verify how many clients other than Claude support it.
- Practical rule: use an MCP server (or an `.mcpb` bundle) to give any MCP client tools. Use a plugin to ship a complete Claude setup (skills, hooks, agents, plus MCP servers) with marketplace installs and updates.

### Gaps
- I found no official statement that the plugin format is or will be an open, multi-vendor standard. Some non-Anthropic tools may read similar structures, but I did not research them.
- I did not fetch the MCPB repo itself to confirm details about it, such as which clients support it.
