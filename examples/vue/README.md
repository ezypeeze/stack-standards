# Vue SPA example

A product list with search and a create form: small, but every rule of the `vue-nuxt` skill that applies to a Vue SPA is in it. The API is not part of the example; the services call `/api` (or `VITE_API_BASE_URL`).

Run it with the templates: `.github/scripts/test-vue.sh` (every gate, then the violations in `tests/vue/violations/`); `--fix` formats this folder; `--update-lock` refreshes `pnpm-lock.yaml` after a dependency change.

## Rules → files

| Rule (skill section) | Where |
|---|---|
| Layers: pages → components → composables → services; components never import services (State) | `src/pages/ProductsPage.vue`, `src/composables/data/products.ts`, `src/services/products.ts` |
| `queryOptions()` with every reactive input in the key as a ref or getter; `signal` to the transport (TanStack Query) | `src/composables/data/products.ts`, `src/services/products.ts` |
| One global `staleTime`; a mutation invalidates the resource's list keys (TanStack Query) | `src/main.ts`, `src/composables/data/products.ts` |
| Pinia setup store returning all state; `storeToRefs()`; a store in a guard, never at module top level (State) | `src/stores/session.ts`, `src/components/AppHeader.vue`, `src/router/index.ts` |
| Shareable view state in the URL query (State) | `src/pages/ProductsPage.vue` |
| Form drafts local to the form; TanStack Form with a Zod 4 schema; the schema exported from a plain `<script>`; submit emits typed values (Forms, SFC shape) | `src/components/ProductForm.vue` |
| The page owns the mutation and navigation; submit disabled while pending; the API's 422 mapped back to fields (Forms) | `src/pages/ProductNewPage.vue`, `src/components/ProductForm.vue` |
| Zod 4 APIs (`{ error }`, `z.strictObject`); untrusted JSON parsed with Zod at the boundary, not `as` (Forms, TypeScript) | `src/components/ProductForm.vue`, `src/services/products.ts` |
| Destructured props with native defaults; `defineModel()`; a `Base` widget; children named after the parent (SFC shape) | `src/components/ProductForm.vue`, `src/components/BaseSearchInput.vue`, `src/components/ProductListSkeleton.vue` |
| Composable `useXxx` taking `MaybeRefOrGetter` and reading it with `toValue()` in a `computed` (Reactivity) | `src/composables/usePageTitle.ts` |
| Pending as a skeleton of the content's size, error, empty, success; branch on `status` (Errors and loading) | `src/pages/ProductsPage.vue`, `src/components/ProductListSkeleton.vue` |
| One global error funnel: `app.config.errorHandler` and the router (Errors and loading) | `src/main.ts` |
| Every string an i18n key in every locale file (Errors and loading) | `src/i18n/index.ts`, `src/i18n/locales/en.json`, `src/i18n/locales/pt.json` |
| Tailwind 4 CSS-first with `@theme`; complete class strings (Styling) | `src/main.css`, `src/components/ProductList.vue` |
| Real buttons and links; visible labels; `aria-label` on an icon-only button; errors in `role="alert"`; a title per page (Accessibility) | `src/components/AppHeader.vue`, `src/components/ProductForm.vue`, `src/composables/usePageTitle.ts` |
| Lazy, named routes; a guard that returns a value; no open redirect after sign-in (Routing) | `src/router/index.ts`, `src/pages/SignInPage.vue` |
| Every `VITE_*` key typed in `env.d.ts`, never a secret (Configuration and secrets) | `env.d.ts`, `src/services/products.ts` |
| Vitest and Test Utils: real children, rendered output and emitted events; `createTestingPinia()` (Tests) | `src/components/__tests__/ProductForm.spec.ts`, `src/components/__tests__/ProductList.spec.ts`, `src/components/__tests__/AppHeader.spec.ts` |
