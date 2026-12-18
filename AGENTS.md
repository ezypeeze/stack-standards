# AGENTS.md

Coding standards per stack, shipped as a plugin for Claude Code and Codex: one short skill per stack and the templates for tools. Generic: never name an org, a client, a product or a person.

- `plugins/standards/skills/dotnet`, `vue-nuxt`, `expo-react`: what tools cannot enforce. The owners' own skills cover the basics and are installed from their source, never copied: `expo/skills`, `dotnet/skills`, `vuejs-ai/skills`, the `nuxt/ui` skill.
- `plugins/standards/skills/tooling-sync`: the templates (`templates/<stack>/`) and how to sync a repo with them.
- `examples/<kind>/` (`vue`, `nuxt` and `expo` so far; `dotnet-app` and `dotnet-package` to come): a small app or package that shows the standard, with a README mapping each rule to its files. It is also the clean fixture of the stack's template test; `tests/<stack>/` holds the violations.
- `docs/decisions.md`: why each choice was made. `docs/research/`: the research behind it, with sources.

## Rules

- The standard is a recommendation: in a repo, its own `AGENTS.md`, conventions reference and existing shape win. Never restructure code to match it unasked.
- Source order for a rule: the stack's owner (Microsoft, Vue/Nuxt, React, Expo teams), then the library's owner, then the most used option, with evidence. Record contested choices in `docs/decisions.md`.
- What a tool can enforce lives in a template, not in a skill. A skill stays under 170 lines.
- Check versions in the registry before changing a template; record the date checked.
- No secrets, hostnames, IPs, personal data, or anything about a private codebase (names, audits, findings).
- Conventional commits; the PR title becomes the squash commit, so it is one too. Work branches start from `develop` and their PRs target `develop`.
- Never edit a `version`, `.github/version.txt` or `CHANGELOG.md` by hand: release-please writes them in its release PR on `main`. A release is a PR from `develop` to `main`, opened only when the user asks; it is squashed, so its body carries `BEGIN_COMMIT_OVERRIDE` ... `END_COMMIT_OVERRIDE` with one conventional commit per line, and `Release-As: <version>` as the block's last line when the user names a version. After the release, `release.yml` brings the version files and `CHANGELOG.md` back into `develop` in a squashed PR, which keeps `develop` linear. Workflows run on `GITHUB_TOKEN`; no personal token is needed.
- A change to a stack's skill or templates updates its example in the same PR: the rule shown in code and in the README table. `examples-checker.yml` fails otherwise; the `example-unchanged` label is for changes with nothing to show (wording, a typo).
- `scripts/check.sh` runs before every commit; CI also runs the Codex load test and one template test per stack (`.github/scripts/test-*.sh`). A template change keeps its stack's test green, and a new rule worth guarding gets an expectation there.

## Adding a stack

1. `plugins/standards/skills/<stack>/SKILL.md`: the rules tools cannot enforce, sourced as above, under 170 lines.
2. `plugins/standards/skills/tooling-sync/templates/<stack>/`: the configs (lint, format, editorconfig, analyzers, CI); list them in `tooling-sync/SKILL.md`.
3. `examples/<kind>/`: a small app or package that passes on clean code and shows the skill's rules, with a README mapping each rule to its files; `tests/<stack>/violations/` with one case per rule worth guarding.
4. `.github/scripts/test-<stack>.sh`: clean run, then every expected violation; under 150 lines.
5. `.github/workflows/pr-checker.yml`: a job or a matrix entry that runs the test.
6. `renovate.json`: the template and fixture paths of the stack, so their versions stay current.
7. `docs/decisions.md` and `docs/research/<stack>.md`: the contested choices and the sources.
