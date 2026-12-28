// PreToolUse hook: Claude must get Leo's confirmation before it commits, pushes or opens/merges a PR,
// so that every change can be reviewed in VS Code first.
// It only covers commands that Claude runs. Git commands typed by a person are not affected.
import { execFileSync } from 'node:child_process';
import { readFileSync } from 'node:fs';

const MAX_FILES = 30;

const value = String.raw`(?:"[^"]*"|'[^']*'|[^\s"'])+`;
// Options may sit between the program and the subcommand: git -C "some folder" commit
const options = String.raw`(?:\s+(?:(?:-C|-c|-R|--repo|--git-dir|--work-tree)\s+${value}|-${value}))*`;
const guarded = [
  new RegExp(String.raw`\bgit(?:\.exe)?["']?${options}\s+(commit|commit-tree|push)(?![\w-])`),
  new RegExp(String.raw`\bgh(?:\.exe)?["']?${options}\s+(pr)${options}\s+(create|new|merge)(?![\w-])`),
];

function ask(reason) {
  console.log(JSON.stringify({
    hookSpecificOutput: {
      hookEventName: 'PreToolUse',
      permissionDecision: 'ask',
      permissionDecisionReason: reason,
    },
  }));
}

function git(cwd, ...args) {
  try {
    return execFileSync('git', args, { cwd, encoding: 'utf8', timeout: 5000, stdio: ['ignore', 'pipe', 'ignore'] }).trimEnd();
  } catch {
    return '';
  }
}

try {
  const input = JSON.parse(readFileSync(0, 'utf8'));
  // Join lines continued with \ (Bash) or ` (PowerShell).
  const command = (input.tool_input?.command ?? '').replace(/[\\`]\r?\n/g, ' ');
  const match = guarded.map((pattern) => command.match(pattern)).find(Boolean);

  if (match) {
    const action = match.slice(1).join(' ');
    const files = git(input.cwd, 'status', '--short').split('\n').filter(Boolean);
    const lines = [
      `Claude wants to run "${action}". Have you reviewed the changes in VS Code?`,
      `Folder: ${git(input.cwd, 'rev-parse', '--show-toplevel') || input.cwd}`,
      `Branch: ${git(input.cwd, 'branch', '--show-current') || '(unknown)'}`,
      files.length ? 'Uncommitted files:' : 'Uncommitted files: none',
      ...files.slice(0, MAX_FILES),
    ];
    if (files.length > MAX_FILES) {
      lines.push(`... and ${files.length - MAX_FILES} more`);
    }
    ask(lines.join('\n'));
  }
} catch (error) {
  ask(`The review-before-commit hook could not check this command (${error.message}). Approve it only if it does not commit or push.`);
}
