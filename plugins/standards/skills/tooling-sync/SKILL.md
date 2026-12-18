---
name: tooling-sync
description: Compare a repo's lint, format, type-check, analyzer, editorconfig and CI config with these templates and offer the update after a yes. Use when the user asks to check or align a repo's tooling, when creating a repo, or before editing .editorconfig, eslint/prettier/tsconfig/knip config, Directory.Build.props, Directory.Packages.props, BannedSymbols.txt or a CI workflow.
---

# Tooling sync

The templates in `templates/<stack>/` next to this file are the standard for tools. Copies drift; this skill finds the drift and closes it only with the user's yes.

## Pick the stack

| Repo has | Templates |
|---|---|
| `*.slnx` or `Directory.Build.props` | `templates/dotnet/` |
| .NET projects in `src/` that publish NuGet packages (`PackageId`, a pack or publish step in CI) | also `templates/dotnet/package/`, in `src/` |
| `nuxt.config.*` | `templates/nuxt/` |
| `vite.config.*` with `vue` | `templates/vue/` |
| `app.json` or `app.config.*` with `expo` | `templates/expo/` |

A repo with several (a Vue web plus a Bun server) is checked per folder.

How a template maps to the repo: `*.fragment.*` files are merged into the repo's file of the same base name (scripts, devDependencies, config keys), never copied over it; `ci.yml` is the order and steps of the repo's existing check workflow under `.github/workflows/`; `templates/dotnet/package/` files go in `src/`; every other file sits at the same path in the repo. Comments at the top of a template say the versions and date it was checked on.

## Check

1. For each template file, find the repo's counterpart (same name, or the config the repo uses for that job) and diff them with `difft`.
2. Classify every difference:
   - **Drift**: the repo is older or differs for no stated reason. Propose the template's version.
   - **Local reason**: a comment, the repo's `AGENTS.md` or `docs/references/` explains it. Keep it and say so.
   - **Template gap**: the repo does something better or something the template lacks. Propose a change to this plugin instead.
3. Show one table: file, difference, class, proposal. Nothing is written yet.

## Apply, after a yes

- Change only what the user approved, in the repo's working branch, never on `main` or `develop` directly.
- A new analyzer or rule lands as a warning in a repo not yet migrated; it becomes an error only when the user asks for that repo.
- .NET: the `Directory.Build.props` template turns warnings into errors whenever `CI=true`, which GitHub Actions sets. Leave that block out of a repo until the user says the repo is migrated, or its CI fails on the first push.
- Run the repo's own lint, format check, type check and tests (its `AGENTS.md` says how) and report what they now flag. Do not fix the flagged code in the same change unless asked.
- Package versions in a template are the floor checked on the template's date; before applying, check each against its registry today (skill `dev-flow:dependencies`).

## Change a template

A template change is a PR to this plugin's repo, with the reason and the repos it affects. Then offer the sync to each affected repo, one at a time.
