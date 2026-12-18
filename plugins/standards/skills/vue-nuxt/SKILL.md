---
name: vue-nuxt
description: Vue 3 and Nuxt 4 conventions the owners' skills and the lint leave open - state split, data fetching, SSR, secrets, forms, styling, tests. Use whenever writing, editing or reviewing .vue files, .ts files in a Vue or Nuxt app, nuxt.config.*, Pinia stores or composables.
---

# Vue and Nuxt conventions

## Precedence

1. The repo's own `AGENTS.md`, its `docs/references/NN-conventions.md` and the shape its code already has win over this skill.
2. This is the recommended standard for new code and new repos, never a reason to restructure, rename or reformat existing code unasked. Propose a migration as its own ticket.
3. When a rule here contradicts the repo, follow the repo and mention the difference once.

## What else is installed

- **vuejs-ai/skills** (`vue-best-practices`, `vue-debug-guides`) covers Vue basics; **nuxt/ui** (`nuxt-ui`) covers Nuxt UI components, theming and forms. Use them for those.
- This skill overrules them where it differs: **`ref()` by default**, not `shallowRef()` (the Vue docs' position); keep reactive props destructure.
- Lint and types already enforce SFC syntax, block and macro order, prop typing, template refs, `v-html`, keys, a11y basics, query keys, Tailwind class errors and formatting (templates in `tooling-sync`). Do not restate them in review; run the tools.

## SFC shape

- One component per file, PascalCase, multi-word; children carry the parent's name (`ProductForm` -> `ProductFormImages`); base widgets a `Base` or `App` prefix.
- A second plain `<script lang="ts">` block above `<script setup>` only for what must be exported: types and the form's Zod schema.
- Template expressions stay a property access or one operator; anything more is a `computed`.
- Destructure props with native defaults; pass a destructured prop to `watch`, `computed` helpers or composables as a getter:

```ts
const { id, pageSize = 20 } = defineProps<{ id: string; pageSize?: number }>()
watch(() => id, reload)            // not watch(id, ...): that is a snapshot
const { data } = useQuery(productQuery(() => id))
```

- `defineModel()` for `v-model`; assign a new object, never mutate the model's object in place (no update is emitted).
- Prefer props and emits to calling child methods; `defineExpose` the minimum when unavoidable.
- `provide`/`inject` with a typed `InjectionKey` for subtree plumbing only, never app state.

## Reactivity

- `ref()` by default. `shallowRef()` only for large data replaced whole; `markRaw()` for SDK, map or editor instances.
- `reactive()` only for a grouped object mutated in place, never reassigned or destructured.
- Derive with `computed`, never a watcher that writes another ref; getters stay pure; copy before `sort()`.
- Watchers only for side effects, with explicit sources (`() => state.x`); `{ immediate: true }` instead of a duplicate `onMounted` call.
- Abort async work in a watcher with `onWatcherCleanup(() => controller.abort())`.
- Composables: `useXxx`, accept `MaybeRefOrGetter<T>` and read it with `toValue()` inside `computed`/`watch`; return a plain object of refs. Check VueUse first.

## State: one owner per kind

| Kind | Owner |
|---|---|
| Server data | Vue SPAs: TanStack Query. Nuxt apps: `useFetch`/`useAsyncData`. Never two caches in one app. |
| Global client state (session, layout) | Pinia setup store |
| Shareable view state (filters, page, tab, search) | URL query |
| Form drafts | Local refs in the form |

- Pinia: `defineStore('id', () => { ... })`, return every piece of state, `storeToRefs()` to destructure state, call `useXxxStore()` inside setup, actions or router guards, never at module top level; never copy server data into a store.

### Vue SPAs: TanStack Query

- Layers: pages -> components -> composables -> services. Components never import services; `composables/data/<resource>.ts` owns keys and invalidation.
- Build each query with `queryOptions()` and put every reactive input in the key as the ref or getter itself, not `.value`:

```ts
export const productsQuery = (filters: MaybeRefOrGetter<ProductFilters>) =>
  queryOptions({
    queryKey: ['products', 'search', filters],
    queryFn: ({ signal }) => searchProducts(toValue(filters), { signal }),
  })
```

- Pass `signal` to the transport; one global `staleTime` on the `QueryClient`.
- Every mutation invalidates the resource's list keys (and any stats keys) in `onSuccess`.
- Imperative fetch or prefetch: `queryClient.query()` / `infiniteQuery()`, not `fetchQuery`/`prefetchQuery`/`ensureQueryData`.
- Never `v-model` query `data`; copy it into the form's initial values.

### Nuxt apps: Nuxt data fetching

- Page data: `await useFetch('/api/x', { key })` or `await useAsyncData('key', (_, { signal }) => $fetch('/api/x', { signal }))`.
- Always an explicit, unique key built from every input, a getter when inputs change (`` () => `product:${slug.value}:${locale.value}` ``); same key, same options.
- Bare `$fetch` only in event handlers and submits; in setup it fetches twice.
- `pick`/`transform` to trim the payload; `getCachedData` for shell data reused across pages.
- `status` (`idle|pending|success|error`), not `pending`; `lazy: true` for below-the-fold data.
- Store init: `callOnce()`, never a Pinia action inside `useAsyncData`.
- An API client with defaults: `createUseFetch()` in `app/composables/`; never configure the global `$fetch`.
- Infinite lists: `useAsyncData` per page keyed on the page and criteria, appended to a local list; page 1 comes from SSR.
- The browser calls only the app's own `/api/` routes; upstream credentials stay in `server/`.

## Nuxt SSR

- `import.meta.client`/`import.meta.server`, never `process.client`.
- No `window`, `localStorage`, `Date.now()`, `Math.random()` or time zone at setup or render; use `useCookie`, `useState`, `<NuxtTime>`, `onMounted`.
- Shared state: `useState('key', init)` or Pinia, never a module-level `ref` (it leaks across requests).
- `<ClientOnly>` with a `#fallback` of the same size and root classes; avoid `.client.vue` for visible UI.
- Never `<Teleport to="body">` under SSR; use a dedicated container.
- `definePageMeta` holds static values only; pages and layouts have one root element.
- `app/` never imports `server/`; `shared/` stays isomorphic, with no Vue or Nitro imports.

## Configuration and secrets

- Nuxt: secrets only in top-level `runtimeConfig`, with empty defaults set by `NUXT_*` env vars at runtime; `runtimeConfig.public` is browser-visible.
- Never read `process.env` into `nuxt.config` defaults (the value is baked into the build) or in `app/`.
- SPA: every `import.meta.env.VITE_*` value is inlined into the public bundle. Never a secret; type each key in `env.d.ts`.

## Forms

- Vue SPAs: TanStack Form (`@tanstack/vue-form`) with a Zod 4 schema as its validator (Standard Schema, no adapter); Nuxt apps with Nuxt UI: `<UForm :schema :state>` with `<UFormField name>`.
- One schema per form, shared with the server through `shared/` when both validate; types from `z.infer`.
- A form component emits `submit` with typed values; the page owns the mutation, toast and navigation.
- Disable submit while pending; map the server's 422 field errors back onto the fields (`setErrors`, or TanStack Form's `setFieldMeta` with `errorMap.onServer`).
- Zod 4 APIs: `z.email()`, `{ error }`, `z.strictObject`, `.extend`, `z.treeifyError`.

## Errors and loading

- Render all four states: pending (a skeleton the size of the content), error, empty, success. Branch on `status`/`error`, not on `data == null`.
- Nuxt: `throw createError({ status: 404, statusText: 'Not Found' })` for fatal page errors (`error.vue`); `<NuxtErrorBoundary>` for local ones.
- SPA: one global error funnel (`app.config.errorHandler` plus the router); local handling through the query's `error`.
- No user-facing literal: every string is an i18n key, added to every locale file.

## Styling

- Tailwind 4 CSS-first: `@import 'tailwindcss'` and `@theme` in the main CSS file; no `tailwind.config.js`.
- Utilities in the template; `@apply` only in the main CSS file (in an SFC it needs `@reference`).
- Complete class strings only: map a prop to full classes, never `` `bg-${color}-500` ``.
- Nuxt UI: semantic tokens (`text-muted`, `bg-elevated`, `text-primary`), customise with the `ui` prop or `app.config.ts`, wrap the app in `<UApp>`.

## Accessibility

- Real `<button>` and `<a>`/`<RouterLink>`/`<NuxtLink>`; never `<div @click>`.
- Every control has a visible label (not a placeholder); icon-only buttons get `aria-label`.
- A title per page (`useHead`/the repo's SEO composable); keep `<NuxtRouteAnnouncer>`; focus into dialogs and back; errors in `role="alert"`.

## Routing

- Lazy route components (`() => import(...)`); named or typed routes, never hand-built paths.
- Guards return a value (`return { name: 'login' }`, `return false`); never call `next()`.
- React to param changes with `watch(() => route.params.id, ...)`; the component is reused.
- Nuxt: `app/middleware/*.ts` with `defineNuxtRouteMiddleware` and `navigateTo`.

## Tests

- Vitest and `@vue/test-utils`: mount with real children, assert on rendered output and emitted events, not internals. No snapshot-only tests.
- Pinia: `createTestingPinia()`; Nuxt: `@nuxt/test-utils` projects (`mountSuspended`, `mockNuxtImport`); E2E: Playwright.
- Vitest 5: `vi.mock` only at module top level; mocks are cleared between tests.
- A repo whose `AGENTS.md` says it has no test framework gets one only when asked.

## TypeScript

- `typescript` stays pinned `~6.0`: vue-tsc patches the JS compiler and TS 7 is the Go compiler, and typescript-eslint needs `<6.1`. Move only when Vue Language Tools supports TS 7 stable.
- Type check with `vue-tsc --build` (SPA) or `nuxt typecheck`. `vue-tsc --noEmit` on a solution `tsconfig.json` (`"files": []`) checks nothing.
- No `any`; parse untrusted JSON with Zod at the boundary instead of `as`.

## Before saying done

Run the repo's `lint`, `format:check`, `typecheck`, `knip` and `test` (or what its `AGENTS.md` names); a clean `build` for config changes.

## Common LLM mistakes

1. Options API, `defineComponent`, mixins, Vuex, option stores with `this`.
2. `withDefaults(...)` with factory defaults, or `toRefs(props)` around a destructure.
3. `ref<HTMLElement | null>(null)` for template refs; a hand-written `modelValue` + `update:modelValue` pair.
4. `shallowRef` for every primitive (copied from VueUse or vuejs-ai style).
5. `watch(props.id, ...)` or `useQuery({ queryKey: ['x', id.value] })`: a snapshot, not reactive.
6. TanStack v4: `useQuery(['key'], fn)`, `cacheTime`, `keepPreviousData`, `onSuccess` on a query, `isLoading` for first load.
7. Nuxt: bare `$fetch` in setup, `useFetch` in a click handler, `useAsyncData` without a key, `pending`, `process.client`, `createError({ statusCode })`, Nuxt 3 root-level folders.
8. TanStack Query and `useAsyncData` side by side in one Nuxt app.
9. A secret under `runtimeConfig.public` or in a `VITE_*` variable.
10. Tailwind 3: `tailwind.config.js`, `@tailwind base`, `bg-opacity-*`, dynamic class strings, raw palette colours with Nuxt UI.
11. Zod 3: `z.string().email()`, `{ message }`, `.merge`, `.flatten()`.
12. Router guards calling `next()`; `onMounted` to react to a param change.
13. `.eslintrc`, `eslint-plugin-prettier`, `plugin:vue/vue3-recommended`; installing `typescript@latest`.
14. Jest, `shallowMount` everywhere, `vi.mock` inside `beforeEach`.
