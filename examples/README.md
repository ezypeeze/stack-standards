# Examples

One small app or package per stack that shows the standard in code. Each is also the clean fixture of its stack's template test, so CI proves it still passes the templates; a PR that changes a skill or a template updates its example (decision 24).

| Example | Stack | Shows | Test |
|---|---|---|---|
| [`vue/`](vue/) | Vue 3 SPA | State split, TanStack Query and Form, Pinia, URL state, i18n, the four states, a11y, routing, tests | `.github/scripts/test-vue.sh` |
| [`nuxt/`](nuxt/) | Nuxt 4 app | `useFetch` keys, an infinite list, `server/` with secrets, `shared/` schemas, SSR safety, Nuxt UI forms, errors, i18n, middleware, tests | `.github/scripts/test-nuxt.sh` |
| [`expo/`](expo/) | Expo app | Thin routes, theme tokens, React rules, TanStack Query, react-hook-form, `Stack.Protected`, secure storage, i18n, a11y, tests | `.github/scripts/test-expo.sh` |

Still to come: `dotnet-app/`, `dotnet-package/`.

The templates (lint, format, tsconfig, analyzers) are not copied here: the tests add them from `plugins/standards/skills/tooling-sync/templates/<stack>/`, as `tooling-sync` would in a real repo. To run an example with them, use its test script; `--fix` formats the example in place.
