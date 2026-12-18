# Examples

One small app or package per stack that shows the standard in code. Each is also the clean fixture of its stack's template test, so CI proves it still passes the templates; a PR that changes a skill or a template updates its example (decision 24).

| Example | Stack | Shows | Test |
|---|---|---|---|
| [`vue/`](vue/) | Vue 3 SPA | State split, TanStack Query and Form, Pinia, URL state, i18n, the four states, a11y, routing, tests | `.github/scripts/test-vue.sh` |
| [`nuxt/`](nuxt/) | Nuxt 4 app | `useFetch` keys, an infinite list, `server/` with secrets, `shared/` schemas, SSR safety, Nuxt UI forms, errors, i18n, middleware, tests | `.github/scripts/test-nuxt.sh` |
| [`expo/`](expo/) | Expo app | Thin routes, theme tokens, React rules, TanStack Query, react-hook-form, `Stack.Protected`, secure storage, i18n, a11y, tests | `.github/scripts/test-expo.sh` |
| [`dotnet-app/`](dotnet-app/) | ASP.NET Core API | Hybrid Clean Architecture, a gateway and a module, contracts, validation, ProblemDetails, options, resilience, OpenAPI, unit, integration and architecture tests | `.github/scripts/test-dotnet.sh` |
| [`dotnet-package/`](dotnet-package/) | NuGet package | Package validation, symbols, an overload instead of a parameter, `[Obsolete]`, `ConfigureAwait(false)`, a documented public surface | `.github/scripts/test-dotnet-package.sh` |

The templates (lint, format, tsconfig, analyzers) are not copied here: the tests add them from `plugins/standards/skills/tooling-sync/templates/<stack>/`, as `tooling-sync` would in a real repo. To run an example with them, use its test script; `--fix` formats the example in place.
