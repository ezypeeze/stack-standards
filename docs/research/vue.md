# Vue 3.5 + TypeScript + Nuxt 4: coding and tooling standard (research, 2026-12-16)

Research only. Sources were read from the owners' own repos (cloned at their HEAD on 2026-12-11..16), the npm registry and generated starters. Nothing here comes from memory without a source.

## 0. Method, source ranking and what was verified

**Ranking, applied to every rule (the user's criterion):**
- **L1 = stack owner**: Vue team (vuejs/docs style guide and guide, create-vue, @vue/tsconfig, @vue/eslint-config-typescript, eslint-plugin-vue), Nuxt team (nuxt/nuxt 4.x docs, nuxt/starter, @nuxt/eslint), Pinia, Vue Router, Vite/Vitest/Oxc (VoidZero).
- **L2 = owner of a library in use**: TanStack (Vue Query and its ESLint plugin), Tailwind Labs, Nuxt UI, Zod.
- **L3 = most widely adopted**, backed by downloads, stars or default templates.

On a contested point the recommendation is the L1 position when there is one, otherwise the most popular, and the report says which.

**Strength labels:** `req` = official, required (style guide priority A, or the docs say must/never). `rec` = official, recommended (priority B/C, or "recommended"). `cons` = community consensus. `contested` = sources disagree.

**Verified by running it (not only by reading):**
- `create-vue@3.20261210.1 --ts --router --pinia --vitest --eslint --prettier`, and the `--oxfmt` variant, were generated.
- The proposed SPA ESLint config (section 6.4) was run against a deliberately bad SFC; every rule named below fired.
- The `nuxt-ui-templates/starter` template (the `ui` template of `create-nuxt`) was cloned. `@nuxt/eslint` was run with and without Prettier, with type-aware rules, a11y and the TanStack plugin.
- `vue-tsc --build`, `vitest run`, `oxlint` and `knip` were run on the SPA.

**Versions on npm on 2026-12-16 (latest dist-tag):** vue 3.5.47 (3.6 still RC, rc.19), nuxt 4.7.1 (Nuxt 5 in alpha on `main`), vue-router 5.7.1, pinia 4.1.0, @pinia/nuxt 1.0.3, @tanstack/vue-query 5.108.7, tailwindcss 4.3.5, zod 4.6.7, eslint 10.17.0, eslint-plugin-vue 10.13.0, @vue/eslint-config-typescript 14.9.0, typescript-eslint 8.76.0 (peer `typescript <6.1`), @nuxt/eslint 1.17.0, @nuxt/ui 4.13.3, vite 8.4.4, vitest 5.1.2, vue-tsc 3.4.2, typescript 7.0.2 (but see below), prettier 3.10.3, oxlint 1.98.0, oxfmt 0.83.0, @biomejs/biome 2.6.11, knip 6.56.2, @vue/test-utils 2.6.0, @nuxt/test-utils 4.5.0, @testing-library/vue 8.1.0 (last published 2024-05), eslint-plugin-vuejs-accessibility 2.6.3, eslint-plugin-better-tailwindcss 4.12.0, prettier-plugin-tailwindcss 0.8.1, @vueuse/core 15.1.0.

**Version facts that change the advice:**
- **TypeScript: pin `~6.0`, not 7.** vue-tsc patches the JS compiler, and TS 7 is the Go compiler. The Nuxt 4.x docs say "`vue-tsc` is not yet compatible with TypeScript 7, so make sure you install TypeScript 6". create-vue pins `typescript ~6.0.0`, and the typescript-eslint peer is `<6.1`. TS 7.1 "content mappers" with `@vue/content-mapper` (Vue Language Tools v4) are alpha. Sources: https://nuxt.com/docs/4.x/guide/concepts/typescript and https://github.com/vuejs/language-tools/discussions/6121
- **"Nuxt 4.6" in the brief:** the current line is 4.7.1, with `compatibilityDate` and `future.compatibilityVersion: 5` as the opt-in to Nuxt 5 behaviour. The docs on nuxt/nuxt `main` already describe Nuxt 5 (`nuxt/server` imports, typed routes). Use the `4.x` branch / `nuxt.com/docs/4.x`.
- **Pinia 4 (2026-07-14)** only breaks ESM-only and makes `@vue/devtools-api` a peer you must install. No API change from Pinia 3.
- **Vue Router 5** merges unplugin-vue-router (file-based routing, `vue-router/vite`, typed routes). It has no breaking change for v4 users. `next()` in guards is deprecated since 5.0.3 and will be removed in v6.
- **TanStack Query v5:** `fetchQuery`, `prefetchQuery` and `ensureQueryData` are deprecated in favour of `queryClient.query()` (with `staleTime: 'static'` for the "ensure" case), and they are removed in v6. `isInitialLoading` is deprecated.
- **Vitest 5:** `clearMocks` defaults to `true`; `vi.mock` inside a function or block now throws; `describe.sequential` is removed; artifacts move to `.vitest/`; `bench` is a fixture. It needs Node 22.12+ and Vite 6.4+.
- **Zod 4:** use `z.email()`, `z.url()`, `z.uuid()`, `{ error }` instead of `{ message }`, `z.strictObject` / `z.looseObject`, `A.extend(B.shape)` instead of `.merge`, and `z.treeifyError` instead of `.format()` / `.flatten()`.
- **Nuxt error API:** `createError({ status, statusText })`. `statusCode` / `statusMessage` are the Nitro v2 legacy names.

## 1. What the owners' starters generate today

### create-vue (L1, the Vue team's `npm create vue`), with ts + router + pinia + vitest + eslint + prettier
- **Structure:** `src/{App.vue, main.ts, assets/, components/, components/__tests__/X.spec.ts, router/index.ts, stores/counter.ts, views/HomeView.vue}`. Routes are hand-written, with the second route lazy (`() => import(...)`). The store is a setup store.
- **tsconfig:** a solution file referencing `tsconfig.app.json`, `tsconfig.node.json` and `tsconfig.vitest.json`.
  - `app` extends `@vue/tsconfig/tsconfig.dom.json` and adds `noUncheckedIndexedAccess: true` and `paths {"@/*": ["./src/*"]}`.
  - `@vue/tsconfig` 0.9.1 sets: `strict`, `noImplicitThis`, `verbatimModuleSyntax`, `moduleDetection: force`, `module: ESNext`, `moduleResolution: bundler`, `allowImportingTsExtensions`, `noEmit`, `skipLibCheck`, `jsx: preserve` with `jsxImportSource: vue`, `lib` ES2022 + DOM, `types: []`. `exactOptionalPropertyTypes` is deliberately commented out ("hard to land in the current ecosystem").
- **ESLint** (`eslint.config.ts`, flat), in this order:
  1. `defineConfigWithVueTs`
  2. `pluginVue.configs['flat/essential']`
  3. `vueTsConfigs.recommended`
  4. `@vitest/eslint-plugin` recommended (on `__tests__`)
  5. `eslint-plugin-oxlint` `buildFromOxlintConfigFile('.oxlintrc.json')`
  6. `eslint-config-prettier/flat`

  **Oxlint is always added when ESLint is selected** (the `--oxlint` flag is deprecated for that reason), with plugins eslint, typescript, unicorn, oxc, vue, vitest and `correctness: error`.
- **Formatter:** Prettier (`{semi:false, singleQuote:true, printWidth:100}`) is the stable choice. **Oxfmt is offered under "experimental features"** (`{semi:false, singleQuote:true}`).
- **.editorconfig:** applies to js/ts/vue/css files: utf-8, 2 spaces, lf, final newline, trim trailing whitespace, `max_line_length = 100`. A `.gitattributes` file sets `* text=auto eol=lf`.
- **Scripts:**
  - `dev`
  - `build` = `run-p type-check "build-only {@}" --`
  - `preview`
  - `test:unit` = `vitest`
  - `build-only`
  - `type-check` = `vue-tsc --build`
  - `lint` = `run-s lint:*` (which runs `lint:oxlint` = `oxlint . --fix`, then `lint:eslint` = `eslint . --fix --cache`)
  - `format` = `prettier --write --experimental-cli src/`
- **Not generated:** Tailwind, Vue Query, a11y lint, knip, git hooks, CI. (It does add `vite-plugin-vue-devtools`.)
- **.vscode** recommends: Vue.volar, vitest.explorer, dbaeumer.vscode-eslint, EditorConfig, oxc.oxc-vscode, esbenp.prettier-vscode. It sets format on save and fixAll on save.

### Nuxt (L1)
- **`create-nuxt`'s default `minimal` template** (nuxt/starter `v4`, 2026-12-02) contains only `app/app.vue` (`<NuxtRouteAnnouncer/><NuxtWelcome/>`), a `nuxt.config.ts` with `compatibilityDate` and `devtools`, and a `tsconfig.json` of four project references (`.nuxt/tsconfig.{app,server,shared,node}.json`). Its scripts are `build`, `dev`, `generate`, `preview` and `postinstall: nuxt prepare`. It has no lint, formatter, tests or editorconfig.
- **Nuxt UI's official `ui` template** (`nuxt-ui-templates/starter`, pushed 2026-12-14) is the most complete owner baseline for this stack. **This is the template to copy for Nuxt.**
  - Modules: `@nuxt/eslint` + `@nuxt/ui`.
  - `eslint.config.mjs` = `withNuxt()`, with `eslint.config.stylistic: { commaDangle: 'never', braceStyle: '1tbs' }`. That means **ESLint Stylistic, not Prettier**, is the formatter.
  - `ui.eslint` turns on `eslint-plugin-better-tailwindcss` with `no-unknown-classes`, `no-conflicting-classes` and `no-palette-colors` all at `error`.
  - Pins: typescript ^6.0.3, vue-tsc ^3.4.1.
  - Scripts: `postinstall: nuxt prepare`, `lint: eslint .`, `typecheck: nuxt typecheck`.
  - `.editorconfig`: 2 spaces, lf, utf-8, trim, final newline; md keeps trailing whitespace.
  - CI is GitHub Actions on Node 24: pnpm install, then `lint`, then `typecheck`.
- **Nuxt's generated tsconfig** (packages/kit `template.ts`, 4.x) sets `strict`, `noUncheckedIndexedAccess`, `noImplicitOverride`, `verbatimModuleSyntax`, `isolatedModules`, `allowImportingTsExtensions` and `noUncheckedSideEffectImports`, plus `erasableSyntaxOnly` for the server context. So Nuxt is already stricter than create-vue. Do not edit `tsconfig.json` by hand; extend it via `nuxt.config` `typescript.tsConfig`.

## 2. The rules

Format of each line: **Rule** · Why · Strength · Level · Enforced by · Source.

Source shorthands:
- SG = https://vuejs.org/style-guide/
- EPV = https://eslint.vuejs.org/rules/
- NX = https://nuxt.com/docs/4.x/

### 2.1 Files, folders, naming

1. **Put one component in each `.vue` file and name the file in PascalCase** (`UserProfileCard.vue`). Why: findability, editor autocomplete, matches the tag. `rec` (SG B: PascalCase or kebab-case, but consistently). L1. Enforced by `vue/one-component-per-file`; filename casing is not linted. Source: SG rules-strongly-recommended.
2. **Make component names multi-word**, except the root `App` and Nuxt pages and layouts. Why: avoids clashes with current and future HTML elements. `req` (priority A). L1. Enforced by `vue/multi-word-component-names` (in essential; @nuxt/eslint relaxes it for pages and layouts). Source: SG rules-essential.
3. **Prefix base presentational components with `Base`, `App` or `V`.** Give tightly coupled children the parent's name as a prefix (`TodoList` → `TodoListItem`). Order words general to specific (`SearchButtonClear`). Use full words. Why: they sort together and their role is visible. `rec`. L1. Not lintable. Source: SG rules-strongly-recommended.
4. **Write component tags in PascalCase and self-close empty components in SFC templates.** Why: tells components apart from native elements. `rec`. L1. Enforced by `vue/component-name-in-template-casing` and `vue/html-self-closing`. The formatter owns self-closing; see the conflict in 6.4.
5. **Declare props in camelCase and pass them and listen to events in kebab-case in templates.** Why: each language keeps its own convention. `rec`. L1. Enforced by `vue/prop-name-casing`, `vue/attribute-hyphenation` and `vue/v-on-event-hyphenation`. Sources: SG; https://vuejs.org/guide/components/props#prop-name-casing; https://vuejs.org/guide/components/events
6. **Name composables `useXxx`, one per file in `composables/`, and stores `useXxxStore` in `stores/xxx.ts` with one store per file.** Why: convention and code splitting; Pinia says "you should define each store in a different file" for inference and splitting. `rec`. L1 (Vue composables guide; Pinia core-concepts). Not lintable.
7. **Nuxt: keep the Nuxt 4 layout.** The app goes in `app/` (`components/`, `composables/`, `pages/`, `layouts/`, `middleware/`, `plugins/`, `utils/`, `app.vue`, `error.vue`), the server in `server/`, and code for both in `shared/` (only `shared/utils` and `shared/types` are auto-imported, and they must not import Vue or Nitro code). Why: auto-import scanning and separate type contexts. `req` (structure). L1. Enforced by the Nuxt build and the type contexts. Sources: NX directory-structure, NX directory-structure/shared.
8. **Nuxt: name the component file after its full auto-import name** (`components/base/foo/Button.vue` becomes `<BaseFooButton>`, so name the file `BaseFooButton.vue`). Why: one name to grep. `rec`. L1. Not lintable. Source: NX directory-structure/app/components.
9. **Nuxt: put types used by both app and server in `shared/types/`, app-only types in `app/types/`, and server-only types in `server/types/`.** Why: type contexts and the bundle boundary. `rec`. L1. Source: NX directory-structure/shared.

### 2.2 SFC shape and macros

10. **Use `<script setup lang="ts">` and the Composition API only.** Why: best typing and the official default; Options API exists for familiarity. `rec`. L1. Enforced by `vue/component-api-style: ['error', ['script-setup']]` and `vue/block-lang: {script: {lang: 'ts'}}`. Sources: https://vuejs.org/guide/typescript/composition-api; EPV.
11. **Order the blocks `<script>`, `<template>`, `<style>`.** Why: `<style>` always goes last; the guide allows script or template first, and create-vue, the vuejs-ai skill and Nuxt UI all put script first. `rec` (SG C). L1. Enforced by `vue/block-order: {order: ['script','template','style']}` (verified). Source: SG rules-recommended.
12. **Put macros first, after imports and types, in this order: `defineOptions`, `defineModel`, `defineProps`, `defineEmits`, `defineSlots`, with `defineExpose` last.** Why: the public interface sits at the top. `cons` (the order is a choice; the rule's default is only props then emits). L1 tool. Enforced by `vue/define-macros-order` (verified). Source: EPV define-macros-order.
13. **Do not import compiler macros** (`defineProps` etc. are global). `rec`. L1. Enforced by `vue/no-import-compiler-macros`.
14. **Keep template expressions simple**: move anything beyond a property access or one operator into a `computed`. Why: declarative, cached, testable. `rec` (SG B). L1. Mostly not lintable.
15. **Never put `v-if` and `v-for` on the same element.** Filter in a `computed`, or put the `v-if` on a wrapper. Why: the precedence is implicit. `req` (A). L1. Enforced by `vue/no-use-v-if-with-v-for`. Source: https://vuejs.org/guide/essentials/list
16. **Always give `v-for` a stable primitive `:key`** (an id, never the index when items can move). `req` (A). L1. Enforced by `vue/require-v-for-key` and `vue/valid-v-for`. The index case is not lintable.
17. **Order element attributes**: `is`, `v-for`, `v-if`/`v-show`, `id`, `ref`/`key`, `v-model`, other attributes, events, `v-html`/`v-text`. `rec` (SG C). L1. Enforced by `vue/attributes-order` (in recommended; verified).
18. **Give every `<button>` an explicit `type`.** Why: the default `submit` causes accidental form submits. `cons`. L1 tool. Enforced by `vue/html-button-has-type` (verified).

### 2.3 Props, emits, model, slots, refs

19. **Declare props with type-based `defineProps<{...}>()`** and emits with `defineEmits<{ save: [id: string] }>()` (named-tuple syntax). Why: full inference, and no runtime/type mixing. `rec`. L1. Enforced by `vue/define-props-declaration: 'type-based'`, `vue/define-emits-declaration: 'type-literal'`, `vue/require-explicit-emits` and `vue/no-unused-emit-declarations`. Sources: https://vuejs.org/guide/typescript/composition-api; EPV.
20. **Use reactive props destructure with native defaults** (`const { size = 'md', items = [] } = defineProps<...>()`) instead of `withDefaults`. Why: this is the official Vue 3.5 API, and mutable defaults need no factory. `rec` (L1 docs) but **contested** (see 7.1). Enforced by `vue/define-props-destructuring` (default mode requires destructure and forbids `withDefaults`; verified). Source: https://vuejs.org/guide/components/props#reactive-props-destructure
21. **Pass a destructured prop to `watch` or a composable as a getter** (`watch(() => id, …)`, `useThing(() => id)`), never the bare value. Why: the bare value is a snapshot; the compiler warns. `req`. L1. Enforced by `vue/no-setup-props-reactivity-loss` and a compiler warning. Source: https://vuejs.org/guide/components/props#passing-destructured-props-into-functions
22. **Never mutate a prop.** Emit an event, use `defineModel`, or make a local copy. Why: one-way data flow. `req` (A). L1. Enforced by `vue/no-mutating-props`.
23. **Use `defineModel()` for `v-model`**, never a hand-written `modelValue` + `update:modelValue` pair. Do not mutate the model's object in place (no emit happens); assign a new value. Why: official since 3.4. `rec`. L1. Enforced by `vue/prefer-v-model` (call side); in-place mutation is not lintable. Source: https://vuejs.org/guide/components/v-model
24. **Type slots with `defineSlots<{ default(props: { item: T }): any }>()`** and declare the slots you use. `rec`. L1. Enforced by `vue/require-explicit-slots`.
25. **Use `useTemplateRef<HTMLInputElement>('input')` for template refs** (3.5+), not `ref(null)` plus a matching name. Why: a typed, explicit link. `rec`. L1. Enforced by `vue/prefer-use-template-ref` (verified). Source: https://vuejs.org/guide/essentials/template-refs
26. **Prefer props and emits over calling child methods through refs.** When needed, expose a minimal API with `defineExpose`. `rec`. L1. Enforced by `vue/require-expose` (optional).
27. **Use typed `InjectionKey<T>` symbols kept in a dedicated file for provide/inject, and keep mutations in the provider** (provide a function). `rec`. L1. Not lintable. Source: https://vuejs.org/guide/components/provide-inject

### 2.4 Reactivity

28. **Use `ref()` as the primary state API**; use `reactive()` only for a grouped object you mutate in place and never reassign or destructure. Why: `reactive` loses reactivity on reassignment or destructure, and it cannot hold primitives. `rec` ("we recommend using `ref()` as the primary API"). L1. Enforced by `vue/no-ref-object-reactivity-loss`; reactive destructure is partly lintable. Source: https://vuejs.org/guide/essentials/reactivity-fundamentals
29. **Use `shallowRef()` for large or immutable data replaced as a whole, and for external class instances or SDK objects; use `markRaw()` for objects that must never be proxied.** Why: deep proxies cost time and break foreign objects. `rec`. L1 (performance guide). The **"`shallowRef` for every primitive" rule is contested** (see 7.2). Source: https://vuejs.org/guide/best-practices/performance#reduce-reactivity-overhead-for-large-immutable-structures
30. **Derive with `computed`, never a watcher that writes to another ref.** Keep getters pure (no mutation, async or DOM), never mutate a computed value, and copy before `sort`/`reverse`. `req` ("don't mutate other state, make async requests, or mutate the DOM inside a computed getter"). L1. Enforced by `vue/no-side-effects-in-computed-properties`, `vue/no-async-in-computed-properties` and `vue/return-in-computed-property`. Source: https://vuejs.org/guide/essentials/computed
31. **Use `watch` for side effects, with explicit sources** (a ref, a getter, or an array of these). Never watch `state.prop` directly; use `() => state.prop`. Prefer `{ immediate: true }` to a duplicate `onMounted` call. `rec`. L1. Partly enforced by the TS types and `vue/no-ref-as-operand`. Source: https://vuejs.org/guide/essentials/watchers
32. **Clean up async work in watchers with `onWatcherCleanup()` (3.5+) or the `onCleanup` argument**, for example to abort a fetch with `AbortController`. Why: prevents races and leaks. `rec`. L1. Not lintable. Source: https://vuejs.org/api/reactivity-core#onwatchercleanup
33. **Create watchers, lifecycle hooks and composable calls synchronously in setup.** After an `await` this is only allowed inside `<script setup>`, which restores the instance. Why: they bind to the owner and are stopped with it. `req`. L1. Enforced by `vue/no-watch-after-await`, `vue/no-lifecycle-after-await` and `vue/no-expose-after-await`. Source: https://vuejs.org/guide/essentials/watchers#stopping-a-watcher

### 2.5 Composables

34. **Accept `MaybeRefOrGetter<T>` inputs and read them with `toValue()` inside the watcher or computed.** Why: callers can pass a value, a ref or a getter. `rec`. L1 (Vue composables guide) and L2 (TanStack reactivity guide). Not lintable. Source: https://vuejs.org/guide/reusability/composables#input-arguments
35. **Return a plain object of refs, not a `reactive()`.** Why: the caller can destructure without losing reactivity. `rec`. L1. Not lintable. Source: https://vuejs.org/guide/reusability/composables#return-values
36. **Put DOM side effects in `onMounted` and clean up in `onUnmounted` (or `onScopeDispose`)**; under SSR, never touch `window` or `document` at setup. `rec`. L1. Not lintable. Source: composables guide, "Side Effects".
37. **Reuse VueUse before writing a composable** (useEventListener, useDebounceFn, useStorage, useIntersectionObserver…). `cons` (L3: VueUse has 22k stars and is used by Nuxt UI templates). Its author, Anthony Fu, is on the Vue and Nuxt core teams.

### 2.6 State split

38. **Keep server state (anything fetched from an API) in TanStack Vue Query; keep only client-owned global UI state in Pinia; keep shareable view state (filters, page, tab, search) in the URL query.** Why: caching, dedupe and invalidation belong to the query cache; a URL survives reloads and can be shared. `cons`. L2 (TanStack "Does this replace client state?"; vuejs-ai pinia skill "state-url-for-ephemeral-filters"). Not lintable. Source: https://tanstack.com/query/v5/docs/framework/vue/guides/does-this-replace-client-state
39. **Pinia: prefer setup stores (`defineStore('id', () => {...})`) and return every piece of state** (no private or readonly state). Use `storeToRefs()` to destructure state and getters; destructure actions directly. Why: SSR, devtools and plugins break otherwise; plain destructure loses reactivity. `req` ("you must return all state properties"). L1. Not lintable. Source: https://pinia.vuejs.org/core-concepts/
40. **Call `useXxxStore()` inside setup, getters or actions, never at module top level.** Why: there is no active Pinia yet, and with SSR state leaks across requests. `req`. L1. Source: https://pinia.vuejs.org/ssr/
41. **Do not keep shared state in a module-level `ref` in SSR apps.** In Nuxt use `useState('key', () => init)` (JSON-serialisable only) or Pinia. Why: cross-request pollution and memory leaks. `req` ("Never define `const state = ref()` outside of `<script setup>` or `setup()`"). L1. Not lintable. Source: NX getting-started/state-management

### 2.7 Data fetching

42. **SPA: build each query with `queryOptions({ queryKey, queryFn })` in a feature module and put every reactive input in the key** as a ref or getter. Why: one source for key and function, plus reactivity. `rec`. L2. Enforced by `@tanstack/query/prefer-query-options` and `@tanstack/query/exhaustive-deps` (verified). Source: https://tanstack.com/query/v5/docs/eslint/eslint-plugin-query
43. **Never rest-destructure a query result, and never `v-model` its `data`** (results are immutable; copy into a form model). `rec`. L2. Enforced by `@tanstack/query/no-rest-destructuring` (verified); `v-model` on query data is not lintable. Source: https://tanstack.com/query/v5/docs/framework/vue/reactivity
44. **Set a global `staleTime` on the `QueryClient`, pass `signal` from the `queryFn` context to `fetch`, and invalidate related keys in a mutation's `onSuccess`.** Why: avoids refetch storms, makes cancellation work and keeps data correct. `rec`. L2. Enforced by `@tanstack/query/stable-query-client`; the rest is not lintable. Source: https://tanstack.com/query/v5/docs/framework/vue/guides/important-defaults
45. **Use `queryClient.query()` / `infiniteQuery()` for imperative fetching and prefetching**, not the deprecated `fetchQuery` / `prefetchQuery` / `ensureQueryData`. `rec`. L2. Shown by `@typescript-eslint/no-deprecated` (type-aware). Source: TanStack QueryClient reference; Vue Router docs data-loaders/prefetching.
46. **Nuxt: load page data with `await useFetch(url, opts)` or `await useAsyncData(key, (_, { signal }) => $fetch(url, { signal }))`; use bare `$fetch` only in event handlers and mutations.** Why: bare `$fetch` in setup fetches twice (server and hydration) and causes mismatches. `req`. L1. Not lintable. Source: NX getting-started/data-fetching
47. **Nuxt: give `useAsyncData` an explicit unique key** (especially inside a custom composable), keep `handler`, `transform`, `pick`, `default`, `deep` and `getCachedData` identical for the same key, and use `pick`/`transform` to trim the payload. Why: auto keys are per call site; shared keys share refs; the payload is serialised into the HTML. `rec`. L1. Dev warnings only. Source: same.
48. **Nuxt: never trigger side effects (Pinia actions) from `useAsyncData`; use `callOnce()`.** `req` ("you can't do this"). L1. Source: NX data-fetching; NX state-management.
49. **Nuxt: wrap an API with defaults in `createUseFetch({ baseURL, onRequest, onResponseError })` exported from `app/composables/`** (4.4+), or `$fetch.create` in a plugin plus `useAsyncData`. Never configure the global `$fetch`. `rec`. L1. Sources: NX guide/recipes/custom-usefetch; NX api/composables/create-use-fetch
50. **Nuxt: show non-blocking loading with `lazy: true` / `useLazyFetch` and the `status` ref** (`'idle'|'pending'|'success'|'error'`), not the old `pending` boolean. `rec`. L1. Source: NX data-fetching.
51. **Nuxt + TanStack Query: if you keep Vue Query in Nuxt, create the `QueryClient` per request in a plugin, `dehydrate` on `app:rendered` into `useState`, `hydrate` on the client, and `await suspense()` in `onServerPrefetch`.** Why: without this, SSR runs no queries or leaks across requests. `rec`. L2. Source: https://tanstack.com/query/v5/docs/framework/vue/guides/ssr (its "Nuxt 3" recipe; there is no first-party Nuxt 4 module). **Contested**, see 7.3.

### 2.8 SSR pitfalls (Nuxt)

52. **Use `import.meta.client` / `import.meta.server`, never `process.client` / `process.server`.** `req`. L1. Enforced by `nuxt/prefer-import-meta` (verified) and a type error under `nuxt typecheck` (verified).
53. **Do not read `localStorage`, `window`, `Date.now()`, `Math.random()` or the time zone during render.** Use `useCookie`, `useState`, `<NuxtTime>`, `<ClientOnly>` or `onMounted`. Why: hydration mismatches force a re-render and break listeners. `req` ("Don't ignore those warnings"). L1. Not lintable. Source: NX guide/best-practices/hydration
54. **Never teleport to `body` under SSR**; use a dedicated container. `rec`. L1. Source: https://vuejs.org/guide/scaling-up/ssr#teleports
55. **Keep pages, layouts and `.server.vue` components to a single root element** (comments count). `req`. L1. Enforced by `vue/no-multiple-template-root` with `disallowComments`, which @nuxt/eslint configures.
56. **Keep `definePageMeta` free of runtime values** (it is hoisted). `req`. L1. Enforced by `nuxt/no-page-meta-runtime-values`.

### 2.9 Forms and validation

57. **Validate with Zod 4 schemas through a Standard Schema consumer**: Nuxt UI `<UForm :schema :state>` with `<UFormField name>`, and the same schema on the server (`readValidatedBody(event, schema.parse)`). Infer form types with `z.infer`. Why: one schema for client, server and types. `rec`. L2 (Nuxt UI, Zod). Not lintable. Source: https://ui.nuxt.com/docs/components/form
58. **Use Zod 4 top-level formats and APIs** (`z.email()`, `{ error }`, `z.strictObject`, `.extend`, `z.treeifyError`). `rec`. L2. Shown by `@typescript-eslint/no-deprecated`. Source: https://zod.dev/v4/changelog
57a. **Vue SPA forms: TanStack Form with Zod 4** (checked 2026-12-18). `vee-validate` 4.15.1 (last stable 2025-06-07) has no Standard Schema support and `@vee-validate/zod` 4.15.1 peers `zod ^3`; 5.0.0-beta.0 has not moved since 2025-08-02. `@tanstack/vue-form` 1.33.6 (2026-12-13) takes a Zod 4 schema as a Standard Schema validator. Weekly downloads: vee-validate 1.88M, @tanstack/vue-form 138k. Chosen for a supported Zod 4 path and active releases over popularity (decision 23).
59. **Submit mutations with `useMutation`** (SPA) or `$fetch` in the submit handler (Nuxt). Disable the button while pending, and map server 422 errors back to fields. `cons`. L2.

### 2.10 Errors and loading

60. **Render every async state** (pending, error, empty, success), branching on `status` and `error`, not on `data == null` alone. `cons`. L1/L2.
61. **Nuxt: `throw createError({ status: 404, statusText: 'Not Found' })` for fatal page errors** (handled by `app/error.vue`, cleared with `clearError({ redirect })`). Use `<NuxtErrorBoundary>` for local errors, and report errors in a plugin through `vueApp.config.errorHandler` or the `vue:error` hook. `rec`. L1. Source: NX getting-started/error-handling
62. **SPA: install one `app.config.errorHandler`; handle errors locally with `onErrorCaptured` or the query `error` ref.** `rec`. L1. Source: https://vuejs.org/api/application#app-config-errorhandler

### 2.11 Routing

63. **Lazy-load route components** (`component: () => import('./views/X.vue')`). Why: route-level code splitting. `rec` ("strongly recommended"). L1. Not lintable. Source: https://vuejs.org/guide/best-practices/performance
64. **Return from navigation guards (`return '/login'`, `return false`), never call `next`.** `req` (deprecated since Router 5.0.3, removed in v6). L1. Dev warning. Source: https://router.vuejs.org/guide/advanced/navigation-guards
65. **Navigate with named or typed routes** (Vue Router 5 file-based routing generates `src/route-map.d.ts`; commit it). Prefer `<RouterLink>` / `<NuxtLink>` to `<a>`. `rec`. L1. Type-checked with typed routes. Source: https://router.vuejs.org/guide/advanced/typed-routes
66. **React to param changes with `watch(() => route.params.id, …)`**, not `onMounted` (the component is reused). `rec`. L1. Source: vuejs-ai router skill, Router docs dynamic-matching.
67. **Nuxt: use `app/middleware/*.ts` with `defineNuxtRouteMiddleware` and `navigateTo`; name the global ones `*.global.ts`.** `rec`. L1. Source: NX directory-structure/app/middleware

### 2.12 Styling (Tailwind 4, Nuxt UI)

68. **Style with utility classes in the template and avoid `<style>` blocks.** If you must use `@apply` in an SFC style, add `@reference "../assets/css/main.css";`. Why: each SFC style is a separate Tailwind run and has no theme without `@reference`. `rec` ("we recommend avoiding `<style>` blocks in your components"). L2. Not lintable. Source: https://tailwindcss.com/docs/compatibility#vue-svelte-and-astro
69. **Never build class names dynamically** (`` `bg-${color}-500` ``); map props to complete class strings. Why: Tailwind scans text. `req`. L2. Enforced by `better-tailwindcss/no-unknown-classes`, partly. Source: https://tailwindcss.com/docs/detecting-classes-in-source-files#dynamic-class-names
70. **Configure the theme in CSS (`@import "tailwindcss"; @theme { … }`), not `tailwind.config.js`.** `req` for v4. L2. Source: https://tailwindcss.com/docs/upgrade-guide
71. **With Nuxt UI, use semantic color tokens** (`text-muted`, `bg-elevated`, `text-primary`), never raw palette classes. Wrap the app in `<UApp>`. Customise through the `ui` prop or `app.config.ts`. `rec`. L2. Enforced by `better-tailwindcss/no-palette-colors` through Nuxt UI `ui.eslint` (verified: `text-gray-500` gets "Use `text-muted` instead"). Sources: Nuxt UI skill; https://ui.nuxt.com/docs/getting-started/integrations/eslint/nuxt
72. **Never repeat or contradict a utility** (`p-2 p-4`). L2. Enforced by `better-tailwindcss/no-conflicting-classes` (verified).
73. **Sort classes with the formatter** (`prettier-plugin-tailwindcss` or Oxfmt's built-in sorter), not by hand. L2. Formatter (verified).
74. **Without Tailwind, use `<style scoped>` with class selectors (not element selectors) and `:deep()` sparingly.** `rec` (SG D). L1.

### 2.13 Accessibility

75. **Give every `img` an `alt`, every form control a label, and every interactive element real semantics** (`<button>`, not `<div @click>`). Why: WCAG. `rec`. L1 (Vue accessibility guide). Enforced by `eslint-plugin-vuejs-accessibility` `flat/recommended` (verified: alt-text, click-events-have-key-events, no-static-element-interactions). Source: https://vuejs.org/guide/best-practices/accessibility
76. **Nuxt: keep `<NuxtRouteAnnouncer>` in `app.vue`, set a title per page with `useHead` / `useSeoMeta`, and manage focus after navigation.** `rec`. L1. Source: NX guide/best-practices/accessibility
77. **Do not use placeholders as labels; add a skip link; keep the heading order.** `rec`. L1. Not lintable.

### 2.14 Performance

78. **Keep props stable in lists** (compute `active` in the parent and pass a boolean). Use `v-memo`/`v-once` only for measured hot spots. Virtualise long lists. `rec`. L1. Source: https://vuejs.org/guide/best-practices/performance
79. **Nuxt: use `Lazy*` components for below-the-fold UI and `hydrate-on-visible`/`hydrate-on-idle` for heavy non-critical UI** (not above the fold). Use `@nuxt/image`, `@nuxt/fonts`, `@nuxt/scripts`, and `routeRules` (`prerender`, `swr`, `isr`). `rec`. L1. Source: NX guide/best-practices/performance; NX directory-structure/app/components
80. **Do not make async Nuxt plugins blocking; set `parallel: true`, and prefer composables to plugins.** `rec`. L1. Source: NX guide/best-practices/plugins

### 2.15 Security

81. **Never pass untrusted content to `v-html`.** Sanitise with DOMPurify in a `computed` when HTML is unavoidable, and allow it per line with a disable comment and a reason. Never bind user input to `on*` attributes, `:style` strings or `<script>`. Validate URLs on the server. `req`. L1. Enforced by `vue/no-v-html` (verified). Source: https://vuejs.org/guide/best-practices/security
82. **Add `rel="noopener noreferrer"` to `target="_blank"`** (`<NuxtLink external>` does this). `rec`. L1 tool. Enforced by `vue/no-template-target-blank` (verified; it fired 19 times on create-vue's own demo code).
83. **Nuxt: put secrets only in top-level `runtimeConfig` (server-only), with empty defaults overridden by `NUXT_*` environment variables.** Only non-secret values go under `runtimeConfig.public`. Never read `process.env` into `nuxt.config` defaults (the docs warn the values are written into the build output). Validate with a Zod schema (4.x accepts Standard Schema values). `req`. L1. Not lintable (gitleaks catches literal secrets). Source: NX guide/going-further/runtime-config
84. **SPA: anything in `import.meta.env.VITE_*` is public.** Never put secrets there. `req`. L1. Source: https://vite.dev/guide/env-and-mode
85. **When you serialise state into HTML yourself, escape it** (devalue). Nuxt does this already. `req`. L1. Source: https://pinia.vuejs.org/ssr/

### 2.16 Testing

86. **Use Vitest + `@vue/test-utils` for component tests; mount with the real children and assert on rendered output, emitted events and slots** ("test what a component does, not how it does it"). Avoid snapshot-only tests. `rec`. L1. Test hygiene is enforced by `@vitest/eslint-plugin` recommended. Source: https://vuejs.org/guide/scaling-up/testing
87. **Prefer VTU over `@testing-library/vue`.** The Vue docs say Testing Library "has issues with testing asynchronous component with Suspense, so it should be used with caution", and it has had no release since 2024-05. `rec`. L1.
88. **Nuxt: use `@nuxt/test-utils` with Vitest projects** (`unit` = node; `nuxt` = `defineVitestProject` with `environment: 'nuxt'` for `mountSuspended`/`mockNuxtImport`; `e2e` = node). One environment per file. `rec`. L1. Source: NX getting-started/testing
89. **Test stores with `createTestingPinia()`** (actions are stubbed; set state per test with `$patch`). Test composables inside a host component when they use lifecycle hooks or inject. `rec`. L1. Source: https://pinia.vuejs.org/cookbook/testing.html
90. **Use Playwright for E2E.** `cons`. The Vue docs list Cypress and create-vue offers both, but Nuxt's own repo and nuxt.com use Playwright (L1 practice), and L3 adoption favours it.
91. **On Vitest 5, call `vi.mock` only at module top level, do not rely on mocks leaking between tests (`clearMocks` defaults to true), and await `resolves`/`rejects`.** `req`. L1. Source: https://vitest.dev/guide/migration.html

## 3. Common LLM mistakes in this stack (old training data)

1. Using the Options API, `defineComponent({ setup() { return {...} } })`, or mixins, instead of `<script setup>` and composables.
2. Using `withDefaults(defineProps<…>(), { items: () => [] })` instead of 3.5 destructure defaults, or destructuring `defineProps` while believing it is not reactive and wrapping it in `toRefs(props)`.
3. Writing `const el = ref<HTMLElement | null>(null)` plus a matching `ref="el"` instead of `useTemplateRef`.
4. Writing a hand-written `modelValue` + `emit('update:modelValue')` instead of `defineModel()`.
5. Runtime `defineEmits(['save'])`, or the old call-signature form `(e: 'save', id: string): void`, instead of named tuples.
6. Vuex, `mapState`, Pinia option stores with `this` everywhere; destructuring a store without `storeToRefs`.
7. Vue Router guards calling `next()`; installing `unplugin-vue-router` separately (it is now `vue-router/vite`).
8. TanStack v4 API: `useQuery(['key'], fn)` positional arguments, `cacheTime` (now `gcTime`), `keepPreviousData` (now `placeholderData: keepPreviousData`), `onSuccess` on `useQuery` (removed), `isLoading` vs `isPending` confusion, `fetchQuery`/`prefetchQuery`/`ensureQueryData` (deprecated in favour of `query()`), and passing `props.id` (not reactive) into the key.
9. Nuxt 3 layout (`components/` at the root) instead of `app/`; `process.client`; `useFetch` inside click handlers; bare `$fetch` in setup; `useAsyncData` without a key inside composables; `pending` instead of `status`; `createError({ statusCode, statusMessage })`; editing `tsconfig.json`; `.eslintrc` with `@nuxtjs/eslint-config` / `@nuxtjs/eslint-module` (replaced by `@nuxt/eslint`).
10. Tailwind 3: a `tailwind.config.js` with `content`; `@tailwind base/components/utilities`; old scale names (`shadow-sm`, `rounded-sm`, `outline-none` are renamed in v4); `bg-opacity-*`; `@apply` in an SFC without `@reference`; dynamic class strings.
11. Zod 3: `z.string().email()`, `{ message }`, `required_error`, `.merge`, `.strict()`, `err.flatten()`.
12. ESLint: legacy `.eslintrc.cjs`, `plugin:vue/vue3-recommended` (flat configs are `flat/recommended`), `eslint-plugin-prettier` (running Prettier inside ESLint) instead of `eslint-config-prettier`.
13. Testing: Jest + `vue-jest`; VTU v1 APIs (`propsData`, `createLocalVue`); `shallowMount` everywhere; `vi.mock` inside `beforeEach` (throws on Vitest 5); `vitest.workspace` files (now `projects`).
14. TypeScript: installing `typescript@latest` (7.x), which breaks vue-tsc. Pin `~6.0`.
15. Vue CLI, webpack, `Vue.set`, `$listeners`, `.sync`, filters, `beforeDestroy`. eslint-plugin-vue essential flags most of these.
16. Using `reactive()` for everything and then reassigning or destructuring it.

## 4. Existing agent skills (we prefer installing over writing)

| Skill | Repo | Licence | Last update | Owner level | Covers | Quality / verdict |
|---|---|---|---|---|---|---|
| **nuxt-ui** | `nuxt/ui` → `skills/nuxt-ui` | MIT | repo pushed 2026-12-16 | **L2 first-party** (Nuxt UI team; documented at ui.nuxt.com/docs/getting-started/ai/skills; `npx skills add nuxt/ui`) | Install for Nuxt/Vue, semantic colors, theming, component choice, forms (Standard Schema), layouts (dashboard, docs, chat, editor), recipes. Routes to its MCP server for component APIs | High: a short core plus references loaded on demand. **Install.** |
| **vue-best-practices** (+ vue-debug-guides, vue-router-, vue-pinia-, vue-testing-best-practices, create-adaptable-composable) | `vuejs-ai/skills` | MIT | 2026-10-23 | L3 community: a separate `vuejs-ai` org, not `vuejs`, contributors not core team; 3.4k stars | A workflow (plan boundaries, then foundations, optional features, perf), reactivity, SFC, data flow, composables; about 140 short "gotcha" references | Good and current for 3.5 (useTemplateRef, destructure, defineModel). One rule clashes with the official docs: "Always use `shallowRef()` instead of `ref()` for primitive values". It says nothing about Nuxt, TanStack or Tailwind. The pinia, router and testing sub-skills are thin indexes. **Install vue-best-practices and vue-debug-guides**, and override the shallowRef rule in our own skill. |
| **vue, nuxt, pinia, vite, vitest** (+ `antfu`) | `antfu/skills` | MIT | 2026-12-15 | L1-adjacent (Anthony Fu, Vue/Nuxt/Vite/Vitest core team); 6.1k stars | Generated from the official docs (vue: from vuejs/docs at 2026-09-25); API reference cards. The `antfu` skill is his personal tooling (antfu eslint-config, no auto-imports, no path aliases, simple-git-hooks + nano-staged, knip) | Accurate API digests, but **his opinions conflict with the owners' defaults**: "Discourage using Reactive Props Destructure", "prefer shallowRef", "turn off auto-imports", "no path aliases", `@antfu/eslint-config` instead of `@nuxt/eslint`. **Do not install the `antfu` skill.** `vue`/`nuxt`/`vitest` are optional, and would duplicate vuejs-ai. |
| **vueuse-functions** | `vueuse/skills` | MIT | 2026-12-13 | L1-adjacent (VueUse org); 411 stars | Picking the right VueUse function | Useful, narrow. **Install** if VueUse is used. |
| nuxt, nuxt-ui, pinia, vue copies | `onmax/nuxt-skills` | **none** | 2026-11-26 | L3, a single author; 728 stars | Many Nuxt-ecosystem skills | **No licence: do not install or copy.** |
| — | vuejs/core, nuxt/nuxt, vuejs/pinia, vuejs/router, TanStack/query, tailwindlabs, vitejs/vite | — | — | — | Only repo-internal contributor skills (vitest and vite-plus have `.claude/skills` for their own maintenance) | **No first-party usage skill** from the Vue core, Nuxt core, Pinia, Router, TanStack or Tailwind teams. Nuxt ships an MCP server and `llms.txt` instead (NX guide/ai). |

**Recommendation:** install `nuxt/ui` (nuxt-ui) and `vuejs-ai/skills` (vue-best-practices, vue-debug-guides), plus vueuse-functions if VueUse is used. Write one short **own conventions skill** that holds only what they lack or get wrong: the state split (Query / Pinia / URL), Nuxt data fetching and SSR, runtimeConfig secrets, the tooling baseline, version pins, the LLM-mistake list, and the two overrides (`ref` by default; keep props destructure).

## 5. Twelve rules that matter most

1. Use `<script setup lang="ts">`, type-based `defineProps`/`defineEmits`, `defineModel`, `useTemplateRef`. Lint: component-api-style, define-props-declaration, prefer-use-template-ref.
2. Never mutate props. Pass destructured props to `watch` or composables as getters. Lint: no-mutating-props, no-setup-props-reactivity-loss.
3. Derive with pure `computed`; use watchers only for side effects, with cleanup (`onWatcherCleanup` / AbortController).
4. Use `ref` by default, `shallowRef`/`markRaw` for large or foreign data, and never reassign or destructure `reactive`.
5. Server state lives in TanStack Query via `queryOptions`, with every reactive input in the key; Pinia holds client state only; filters live in the URL. Lint: @tanstack/query recommended-strict.
6. Nuxt: page data through awaited `useFetch`/`useAsyncData` with explicit keys; `$fetch` only in handlers; `createUseFetch` for API clients; `callOnce` for store init.
7. SSR: no browser APIs, time or randomness at setup; `import.meta.client`; `useState`/Pinia, never a module-level `ref`. Lint: nuxt/prefer-import-meta.
8. Secrets only in private `runtimeConfig` with `NUXT_*` env and empty defaults; `public` and `VITE_*` are public; no unsanitised `v-html`. Lint: vue/no-v-html.
9. Tailwind 4: CSS-first `@theme`, utilities in the template, complete class strings, Nuxt UI semantic tokens. Lint: better-tailwindcss no-unknown, no-conflicting, no-palette-colors.
10. Accessibility: real buttons and links, labels, alt text, `<NuxtRouteAnnouncer>`, page titles. Lint: vuejs-accessibility flat/recommended.
11. Lazy route components; guards return values (no `next`); typed or named routes.
12. Tests: Vitest + VTU (Nuxt: @nuxt/test-utils projects) asserting behaviour; Playwright for E2E; the CI gate is lint, then typecheck, then test, then build, with TypeScript pinned at `~6.0`.

## 6. Tooling baseline

### 6.1 One owner per job (no two tools on one rule)

| Job | Vue SPA | Nuxt | Default in owner template? / adoption |
|---|---|---|---|
| Format (JS/TS/Vue/CSS/JSON/MD) | **Prettier 3.10** + `prettier-plugin-tailwindcss` | **ESLint Stylistic via `@nuxt/eslint`** (as the Nuxt UI starter does), or Prettier: see 7.4 | Prettier is the create-vue default (210M/week); Stylistic is the Nuxt UI template default (10M/week) |
| Lint core + Vue | **ESLint 10** + `eslint-plugin-vue` 10 (`flat/recommended`) + `@vue/eslint-config-typescript` 14 | **`@nuxt/eslint` 1.17** (vue essential + strongly-recommended + recommended, typescript-eslint strict, import-x, nuxt rules) | Both are owner defaults |
| Fast pre-lint | **Oxlint** + `eslint-plugin-oxlint` (turns off the overlapping ESLint rules) | optional (Oxlint has no Vue template linting yet, so ESLint still runs) | create-vue default; 61M/week |
| Type-aware lint | `vueTsConfigs.recommendedTypeChecked` | `eslint.config.typescript.tsconfigPath: './tsconfig.json'` (strict type-checked) | Not default; documented by both owners |
| Type check | `vue-tsc --build` | `nuxt typecheck` (vue-tsc) | Both defaults |
| Tailwind class order | formatter plugin | formatter (with Stylistic, use `better-tailwindcss/enforce-consistent-class-order` instead) | L2 |
| Tailwind class correctness | `eslint-plugin-better-tailwindcss` (`correctness`) | Nuxt UI `ui.eslint` (same plugin plus `no-palette-colors`) | Nuxt UI template default |
| Accessibility lint | `eslint-plugin-vuejs-accessibility` `flat/recommended` | same, appended to `withNuxt()` | Not in any owner template; 976k/week |
| Query lint | `@tanstack/eslint-plugin-query` `flat/recommended-strict` | same | L2 owner; 6M/week |
| Test lint | `@vitest/eslint-plugin` recommended | same | create-vue default |
| Unused files, exports, deps | **knip 6** (Vue/Vite/Vitest plugins auto-enabled) | knip (its Nuxt plugin knows pages, layouts, plugins, server) | Not in templates; nuxt/nuxt runs `lint:knip`; 38M/week |
| Secrets | gitleaks (already in the kit) | same | — |
| Git hooks | **simple-git-hooks + lint-staged** | same | Used by vuejs/core, pinia, router, vite and nuxt; not in templates |
| Editor | `.editorconfig` + `.vscode` recommendations (Vue.volar, eslint, prettier or oxc, Tailwind IntelliSense, vitest.explorer) | same | create-vue default |

### 6.2 Exact packages (devDependencies)

**SPA:**
- `eslint@^10.17`, `eslint-plugin-vue@~10.13`, `vue-eslint-parser@^10.5`, `@vue/eslint-config-typescript@^14.9`, `jiti@^2`
- `oxlint@~1.98`, `eslint-plugin-oxlint@~1.98`
- `eslint-config-prettier@^10.2`, `prettier@^3.10`, `prettier-plugin-tailwindcss@^0.8`
- `eslint-plugin-vuejs-accessibility@^2.6`, `@tanstack/eslint-plugin-query@^5.108`, `eslint-plugin-better-tailwindcss@^4.12`, `@vitest/eslint-plugin@^1.6`
- `typescript@~6.0`, `vue-tsc@^3.4`, `@vue/tsconfig@^0.9`, `@tsconfig/node26`
- `vitest@^5.1`, `@vue/test-utils@^2.6`, `jsdom` (or `happy-dom`), `@playwright/test`
- `knip@^6`, `simple-git-hooks@^2.14`, `lint-staged@^17`, `npm-run-all2`

**Nuxt:**
- `@nuxt/eslint@^1.17`, `eslint@^10.17`, `eslint-plugin-better-tailwindcss@^4.12` (needed by `ui.eslint`), `eslint-plugin-vuejs-accessibility@^2.6`, `@tanstack/eslint-plugin-query@^5.108`
- `typescript@~6.0`, `vue-tsc@^3.4`
- `@nuxt/test-utils@^4.5`, `vitest@^5.1`, `@vue/test-utils@^2.6`, `happy-dom`, `@playwright/test`
- `knip@^6`, `simple-git-hooks`, `lint-staged`
- Add `prettier` + `eslint-config-prettier` only if 7.4 goes to Prettier.

### 6.3 What the tools make unnecessary in prose

The following need no prose rule in the skill. They become "the linter enforces this":
- **Formatting and syntax:** formatting (quotes, semicolons, indentation, attribute wrapping, self-closing), block order, macro order, attribute order, component-name casing in templates.
- **Template mistakes:** `v-if` with `v-for`, missing keys, explicit emits, `v-html`, `target=_blank`, button type, template refs.
- **Props and lifecycle:** props destructure style, props mutation, props reactivity loss, hooks or watchers after `await`.
- **TypeScript:** unused variables, floating promises, deprecated API use (type-aware `no-deprecated` covers TanStack, Zod and Nuxt deprecations).
- **Query and Tailwind:** query key deps, query-result rest destructure, `queryOptions`, Tailwind unknown/conflicting/palette classes, class order.
- **Accessibility and Nuxt:** a11y basics, `process.client`, page-meta runtime values, single root in pages.
- **Unused code:** unused files, exports and dependencies (knip).

Keep prose for: the state split, SSR data fetching and hydration, runtimeConfig secrets, composable design, naming, the test strategy and anything about intent.

### 6.4 Config snippets (run locally, or copied from the owners' templates)

**`.editorconfig`** (create-vue and Nuxt UI starter merged):
```ini
root = true

[*]
charset = utf-8
indent_style = space
indent_size = 2
end_of_line = lf
insert_final_newline = true
trim_trailing_whitespace = true

[*.md]
trim_trailing_whitespace = false
```
Also add `.gitattributes`: `* text=auto eol=lf` (create-vue).

**SPA `tsconfig.app.json`** (create-vue output; keep it):
```jsonc
{
  "extends": "@vue/tsconfig/tsconfig.dom.json",
  "include": ["env.d.ts", "src/**/*", "src/**/*.vue"],
  "exclude": ["src/**/__tests__/*"],
  "compilerOptions": {
    "noUncheckedIndexedAccess": true,
    "paths": { "@/*": ["./src/*"] },
    "tsBuildInfoFile": "./node_modules/.tmp/tsconfig.app.tsbuildinfo"
  }
}
```
`@vue/tsconfig` already sets `strict`, `verbatimModuleSyntax`, `moduleDetection: force` and `noImplicitThis`. Optionally add `noImplicitOverride` and `noFallthroughCasesInSwitch` to match Nuxt. Skip `exactOptionalPropertyTypes` (the Vue team leaves it off).

**SPA `eslint.config.ts`** (run on 2026-12-16 against a bad SFC; every listed rule fired):
```ts
import { globalIgnores } from 'eslint/config'
import { defineConfigWithVueTs, vueTsConfigs } from '@vue/eslint-config-typescript'
import pluginVue from 'eslint-plugin-vue'
import pluginVueA11y from 'eslint-plugin-vuejs-accessibility'
import pluginQuery from '@tanstack/eslint-plugin-query'
import pluginTailwind from 'eslint-plugin-better-tailwindcss'
import pluginVitest from '@vitest/eslint-plugin'
import pluginOxlint from 'eslint-plugin-oxlint'
import skipFormatting from 'eslint-config-prettier/flat'

export default defineConfigWithVueTs(
  { name: 'app/files-to-lint', files: ['**/*.{vue,ts,mts,tsx}'] },
  globalIgnores(['**/dist/**', '**/coverage/**']),
  ...pluginVue.configs['flat/recommended'],
  vueTsConfigs.recommendedTypeChecked,
  ...pluginVueA11y.configs['flat/recommended'],
  ...pluginQuery.configs['flat/recommended-strict'],
  {
    ...pluginTailwind.configs['correctness'],
    files: ['src/**/*.vue'],
    settings: { 'better-tailwindcss': { entryPoint: 'src/assets/main.css' } },
  },
  {
    name: 'app/vue-rules',
    files: ['**/*.vue'],
    rules: {
      'vue/component-api-style': ['error', ['script-setup']],
      'vue/block-lang': ['error', { script: { lang: 'ts' } }],
      'vue/block-order': ['error', { order: ['script', 'template', 'style'] }],
      'vue/component-name-in-template-casing': ['error', 'PascalCase'],
      'vue/define-props-declaration': ['error', 'type-based'],
      'vue/define-emits-declaration': ['error', 'type-literal'],
      'vue/define-props-destructuring': 'error',
      'vue/define-macros-order': ['error', {
        order: ['defineOptions', 'defineModel', 'defineProps', 'defineEmits', 'defineSlots'],
        defineExposeLast: true,
      }],
      'vue/prefer-use-template-ref': 'error',
      'vue/no-ref-object-reactivity-loss': 'error',
      'vue/no-setup-props-reactivity-loss': 'error',
      'vue/no-v-html': 'error',
      'vue/no-template-target-blank': 'error',
      'vue/html-button-has-type': 'error',
      'vue/no-unused-refs': 'error',
      'vue/no-unused-emit-declarations': 'error',
      'vue/require-default-prop': 'off',
    },
  },
  { ...pluginVitest.configs.recommended, files: ['src/**/__tests__/*'] },
  ...pluginOxlint.buildFromOxlintConfigFile('.oxlintrc.json'),
  skipFormatting, // must stay last
)
```
Findings from the run: `better-tailwindcss/no-unknown-classes` also flags plain CSS classes defined in `<style>` blocks (create-vue's demo code had about 10). Either follow rule 68 (no `<style>`) or set its `ignore` list.

**`.oxlintrc.json`** (create-vue output):
```json
{ "$schema": "./node_modules/oxlint/configuration_schema.json",
  "plugins": ["eslint", "typescript", "unicorn", "oxc", "vue", "vitest"],
  "env": { "browser": true }, "categories": { "correctness": "error" } }
```

**`.prettierrc.json`** (create-vue output plus the Tailwind plugin; sorting verified):
```json
{ "$schema": "https://json.schemastore.org/prettierrc", "semi": false, "singleQuote": true, "printWidth": 100,
  "plugins": ["prettier-plugin-tailwindcss"], "tailwindStylesheet": "./src/assets/main.css" }
```

**Nuxt `nuxt.config.ts`** (Nuxt UI starter plus type-aware rules; verified):
```ts
export default defineNuxtConfig({
  modules: ['@nuxt/eslint', '@nuxt/ui'],
  css: ['~/assets/css/main.css'],
  ui: { eslint: { rules: { 'no-unknown-classes': 'error', 'no-conflicting-classes': 'error', 'no-palette-colors': 'error' } } },
  compatibilityDate: '2026-06-30',
  eslint: {
    config: {
      stylistic: { commaDangle: 'never', braceStyle: '1tbs' }, // owner default; `false` if Prettier formats
      typescript: { tsconfigPath: './tsconfig.json' }          // type-aware, strict preset
    }
  }
})
```

**Nuxt `eslint.config.mjs`:**
```js
// @ts-check
import pluginVueA11y from 'eslint-plugin-vuejs-accessibility'
import pluginQuery from '@tanstack/eslint-plugin-query'
// import prettier from 'eslint-config-prettier/flat'   // only if Prettier formats (then stylistic: false)
import withNuxt from './.nuxt/eslint.config.mjs'

export default withNuxt(
  ...pluginVueA11y.configs['flat/recommended'],
  ...pluginQuery.configs['flat/recommended-strict'],
  // prettier, // last
)
```
**Verified conflict:** with `stylistic: false` and Prettier formatting, `@nuxt/eslint` still enables `vue/html-self-closing` from `flat/strongly-recommended`. That rule reports Prettier's `<br />` and `<img />`. Appending `eslint-config-prettier/flat` last removes it. So for Prettier on Nuxt you need `stylistic: false` **and** `eslint-config-prettier` appended.

**package.json scripts** (owner names: `lint`, `type-check`/`typecheck`, `test:unit`, `format`; add a `ci` gate):
```jsonc
// SPA (create-vue names)
"lint": "run-s lint:*",
"lint:oxlint": "oxlint . --fix",
"lint:eslint": "eslint . --fix --cache",
"format": "prettier --write --experimental-cli src/",
"type-check": "vue-tsc --build",
"test:unit": "vitest",
"knip": "knip",
"ci": "oxlint . && eslint . --cache && prettier --check --experimental-cli src/ && vue-tsc --build && knip && vitest run && vite build"
// Nuxt (Nuxt UI starter + Nuxt docs names)
"postinstall": "nuxt prepare",
"lint": "eslint . --cache",
"lint:fix": "eslint . --cache --fix",
"typecheck": "nuxt typecheck",
"test": "vitest",
"knip": "knip",
"ci": "nuxt prepare && eslint . --cache && nuxt typecheck && knip && vitest run && nuxt build"
```
Run `nuxt prepare` before ESLint in CI: the config imports `.nuxt/eslint.config.mjs` (warning in the @nuxt/eslint recipes).

**Git hooks** (the pattern in vuejs/core, pinia, router and vite):
```jsonc
"scripts": { "prepare": "simple-git-hooks" },   // Nuxt: keep postinstall nuxt prepare too
"simple-git-hooks": { "pre-commit": "pnpm exec lint-staged" },
"lint-staged": {
  "*.{vue,ts,mts,js}": ["eslint --fix --cache"],
  "*": ["prettier --write --ignore-unknown"]           // omit when ESLint Stylistic formats
}
```
Keep the pre-commit fast. vuejs/core also runs `tsc` there; leave type-check and tests to CI and `ci`. Never let ESLint and Prettier both format the same files.

**CI order** (cheap and likely-to-fail first; Nuxt UI starter order plus tests):
1. install with a frozen lockfile (Nuxt: `postinstall` runs `nuxt prepare`)
2. gitleaks
3. format check (Prettier/Oxfmt) or ESLint Stylistic inside lint
4. oxlint (SPA)
5. eslint
6. typecheck
7. knip
8. `vitest run`
9. build
10. Playwright E2E against the build

Node 24 (Nuxt UI template); Vitest 5 needs 22.12+.

### 6.5 Maturity of the alternatives (December 2026)
- **Oxlint 1.98** (61M/week): mature for JS/TS. Type-aware linting with tsgolint/tsrs covers 60 of 62 typescript-eslint type-aware rules. **No Vue template linting yet** (oxc.rs compatibility table), so it cannot replace eslint-plugin-vue. JS plugins are alpha. Use it as create-vue does, as a fast first pass with `eslint-plugin-oxlint`.
- **Oxfmt 0.83** (38M/week, pre-1.0): about 99% Prettier-identical on Oxc's own Vue conformance suite, with built-in Tailwind and import sorting, about 30x faster. **vuejs/pinia, vuejs/router and vitejs/vite already format with Oxfmt**, but create-vue still labels it experimental. XML/SVG is planned for 1.0. A credible near-term swap for Prettier.
- **Biome 2.6:** Vue support is **experimental** (opt-in, with false positives across embedded languages). No owner uses it for Vue. Do not adopt.
- **ESLint Stylistic** (`@stylistic/eslint-plugin` 6): the Nuxt (and antfu) choice. One tool for lint and format, but it does not format CSS/JSON/MD without `eslint-plugin-format`, and it is slower.
- **Vite+ (vite-plus 1.11):** VoidZero's unified toolchain (Oxlint + Oxfmt + Vitest). Oxc's docs recommend it, but no Vue or Nuxt owner template uses it. Watch it; do not adopt yet.

## 7. Contested points (need the user's choice)

1. **Reactive props destructure vs `props.x`.**
   - For destructure: the Vue docs (L1) document it as the 3.5 way with native defaults; eslint-plugin-vue's `define-props-destructuring` requires it by default; vuejs-ai agrees.
   - Against: Anthony Fu's skill says "Discourage using Reactive Props Destructure" (it reads like a constant, and needs a getter when passed on).
   - **Recommendation: destructure (owner docs + owner lint default)**, plus `no-setup-props-reactivity-loss` and the IDE inlay hint the docs mention.
2. **`ref` vs `shallowRef` by default.**
   - For `ref`: the Vue docs (L1) say "we recommend using `ref()` as the primary API" and keep `shallowRef` for large or external data.
   - For `shallowRef`: VueUse guidelines, antfu and vuejs-ai say prefer `shallowRef` (vuejs-ai: "always for primitives").
   - **Recommendation: `ref` by default; `shallowRef` for large, immutable or foreign values (owner).**
3. **Data layer in Nuxt: TanStack Vue Query vs Nuxt `useFetch` vs Pinia Colada.**
   - The Nuxt docs (L1) teach `useFetch`/`useAsyncData`.
   - Vue Router's docs (L1, data-loaders/prefetching) recommend **Pinia Colada** over TanStack ("made for Vue, lighter and faster"). It needs no `await` for SSR, has a Nuxt module and a TanStack migration guide.
   - TanStack's (L2) Nuxt guidance is a hand-written Nuxt 3 plugin; there is no first-party Nuxt 4 module.
   - **Recommendation:** in Nuxt, use `useFetch`/`useAsyncData`/`createUseFetch` (owner). Keep TanStack in Nuxt only if a shared query layer with the SPA matters, using the SSR plugin in rule 51. Never run two query caches in one app. Pinia Colada is the owner-ecosystem option to revisit if the SPA ever moves off TanStack.
4. **Formatter: ESLint Stylistic vs Prettier (vs Oxfmt).**
   - The Nuxt UI starter (owner template for this stack) uses Stylistic.
   - create-vue (L1) uses Prettier, with Oxfmt experimental.
   - The Vue core repos (pinia, router, vite) moved to Oxfmt.
   - **Recommendation:** following each stack's owner, use **Stylistic for Nuxt and Prettier for the SPA**. If one formatter across repos matters more, use **Prettier everywhere** (`stylistic: false` + `eslint-config-prettier`, verified) and plan the move to Oxfmt at its 1.0.
5. **SFC block order.** The style guide allows script-first or template-first. create-vue, Nuxt UI and vuejs-ai put script first. **Recommendation: script, template, style** (owner templates + most popular).
6. **Nuxt auto-imports.** On by default (L1); antfu says turn them off. **Recommendation: keep them (owner default).**
7. **eslint-plugin-vue level for the SPA.** create-vue uses `flat/essential`; @nuxt/eslint and the Nuxt UI Vue starter use the recommended tiers. **Recommendation: `flat/recommended`** (the plugin's own user-guide example, and it matches the Nuxt side). create-vue's essential level is the minimum, not the recommendation.
8. **Component tests: VTU vs Testing Library.** The Vue docs recommend VTU and warn about Testing Library; Testing Library Vue has had no release since 2024-05. **Recommendation: VTU** (Nuxt: `mountSuspended`).
9. **E2E: Playwright vs Cypress.** The Vue docs list Cypress first and create-vue offers both; Nuxt and nuxt.com use Playwright, which has more adoption. **Recommendation: Playwright.**
10. **Pinia option vs setup stores.** Pinia says "pick the one that you feel the most comfortable with"; create-vue generates setup stores; the Nuxt docs example uses options. **Recommendation: setup stores** (create-vue default and composable reuse), with the "return all state" rule.

## 8. Could not verify
- The official flat-config page of `eslint-plugin-vuejs-accessibility`. The `flat/recommended` preset exists and ran under ESLint 10.17 (peer range includes `^10.0.0`).
- Vue 3.6 stable date (rc.19 on 2026-12-11) and whether Vapor mode or alien-signals changes any rule; the Vue Language Tools v4 / TS 7 stable date.
- A first-party Nuxt 4 integration for TanStack Vue Query (only the Nuxt 3 recipe and community modules exist).
- The last-commit date of `nuxt/ui` `skills/` itself (only the repo push date).
- knip on a Nuxt project (it ran only on the SPA).
- Oxfmt's about 99% Vue conformance figure (it comes from Oxc's own site).
- The full list of Tailwind v4 renames (only the upgrade-guide headings were read).

## 9. Main sources
- Vue: https://vuejs.org/style-guide/ · https://vuejs.org/guide/components/props · /v-model · /typescript/composition-api · /essentials/{reactivity-fundamentals,computed,watchers,template-refs,list} · /reusability/composables · /scaling-up/{state-management,testing,tooling,ssr} · /best-practices/{performance,security,accessibility} (vuejs/docs at 2026-11-16)
- create-vue (generated 3.20261210.1): https://github.com/vuejs/create-vue · https://github.com/vuejs/tsconfig · https://github.com/vuejs/eslint-config-typescript · https://eslint.vuejs.org/user-guide/ and /rules/
- Nuxt 4.x: https://nuxt.com/docs/4.x/getting-started/{data-fetching,state-management,error-handling,testing,upgrade} · /guide/concepts/{typescript,code-style,auto-imports} · /guide/best-practices/{hydration,performance,accessibility,plugins} · /guide/going-further/runtime-config · /guide/recipes/custom-usefetch · /api/composables/create-use-fetch · /directory-structure/{shared,app/components}
- Nuxt starters: https://github.com/nuxt/starter (v4, templates) · https://github.com/nuxt-ui-templates/starter · https://github.com/nuxt-ui-templates/starter-vue
- @nuxt/eslint: https://eslint.nuxt.com (nuxt/eslint docs and packages/eslint-config/src/configs)
- Pinia: https://pinia.vuejs.org/core-concepts/ · /ssr/ · /cookbook/testing.html · CHANGELOG 4.0.0
- Vue Router 5: https://router.vuejs.org/guide/migration/v4-to-v5 · /guide/advanced/navigation-guards · /data-loaders/prefetching
- TanStack Query Vue: https://tanstack.com/query/v5/docs/framework/vue/reactivity · /guides/ssr · /guides/important-defaults · https://tanstack.com/query/v5/docs/eslint/eslint-plugin-query
- Tailwind: https://tailwindcss.com/docs/compatibility · /detecting-classes-in-source-files · /functions-and-directives · /upgrade-guide
- Nuxt UI: https://ui.nuxt.com/docs/components/form · /getting-started/integrations/eslint/nuxt · /getting-started/ai/skills
- Zod 4: https://zod.dev/v4/changelog · Vitest 5: https://vitest.dev/guide/migration.html
- Oxc: https://oxc.rs/docs/guide/usage/formatter.html · /linter/type-aware.html · /linter/plugins.html · https://oxc.rs/compatibility.html · Biome: https://biomejs.dev/internals/language-support/ · Knip: https://knip.dev/reference/plugins/nuxt
- VueUse guidelines: https://vueuse.org/guidelines · Pinia Colada vs Nuxt: https://pinia-colada.esm.dev/nuxt.html
- TS 7 / vue-tsc: https://github.com/vuejs/language-tools/discussions/6121 · https://alexop.dev/posts/goodbye-vue-tsc-typescript-7-content-mappers/
- Skills: https://github.com/vuejs-ai/skills · https://github.com/antfu/skills · https://github.com/nuxt/ui/tree/v4/skills/nuxt-ui · https://github.com/vueuse/skills · https://github.com/onmax/nuxt-skills
- Owner repo tooling (package.json read 2026-12-16): vuejs/core, vuejs/pinia, vuejs/router, vitejs/vite, nuxt/nuxt, nuxt/ui, nuxt/nuxt.com
