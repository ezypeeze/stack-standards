# stack-standards

Coding standards and tooling templates per stack (.NET, Vue/Nuxt, Expo/React), as one plugin for Claude Code and Codex. Each rule follows the stack's owner first, then the library's owner, then the most used option; `docs/decisions.md` records the choices and `docs/research/` the sources. `examples/` shows the standard in a small app or package per stack. See `AGENTS.md`.

## Install

```sh
# Claude Code
claude plugin marketplace add ezypeeze/stack-standards
/plugin install standards@stack-standards

# Codex
codex plugin marketplace add ezypeeze/stack-standards
codex plugin add standards@stack-standards
```

To use it in some projects only, install it and enable it per project: `"enabledPlugins": { "standards@stack-standards": true }` in that project's `.claude/settings.json`.

Try a change without installing: `claude --plugin-dir plugins/standards`.

## Maintaining

- CI (`pr-checker.yml`) runs on every PR; releases use release-please on `main` with `GITHUB_TOKEN`.
- `renovate.yml` needs a `RENOVATE_TOKEN` repository secret (a fine-grained token with contents, pull requests, issues and workflows write on this repo); without it the weekly Renovate run fails and nothing else is affected.
