# Nuxt example

A product catalogue with search and an infinite list, a product page, a contact form and a signed-in account page: small, but every rule of the `vue-nuxt` skill that applies to a Nuxt app is in it. The catalogue comes from an upstream API that only `server/` calls, with a key from the runtime config.

Run it with the templates: `.github/scripts/test-nuxt.sh` (every gate, then the violations in `tests/nuxt/violations/`); `--fix` formats this folder; `--update-lock` refreshes `pnpm-lock.yaml` after a dependency change.

## Rules → files

| Rule (skill section) | Where |
|---|---|
| Page data with `useFetch`, an explicit key built from every input as a getter; `status`, not `pending` (Nuxt data fetching) | `app/pages/index.vue`, `app/pages/products/[slug].vue` |
| An API client with defaults through `createUseFetch()`, never the global `$fetch` (Nuxt data fetching) | `app/composables/useApiFetch.ts` |
| Bare `$fetch` only in event handlers and submits (Nuxt data fetching) | `app/pages/contact.vue`, `app/stores/session.ts` |
| Infinite list: one request per page keyed on page and criteria, appended locally, page 1 from SSR (Nuxt data fetching) | `app/pages/index.vue` |
| Store init with `callOnce()`; `useRequestFetch` forwards the cookie on the server (Nuxt data fetching) | `app/layouts/default.vue`, `app/stores/session.ts` |
| The browser calls only `/api`; upstream credentials stay in `server/` (Nuxt data fetching) | `server/utils/catalog.ts`, `server/api/products/index.get.ts` |
| Secrets only in top-level `runtimeConfig` with empty defaults; `public` for browser values (Configuration and secrets) | `nuxt.config.ts`, `server/utils/catalog.ts`, `app/pages/contact.vue` |
| `shared/` isomorphic, one schema for client and server; untrusted input and JSON parsed with Zod (SSR, Forms, TypeScript) | `shared/utils/product.ts`, `shared/utils/contact.ts`, `server/api/products/[slug].get.ts`, `server/api/contact.post.ts` |
| No browser APIs at setup; `<ClientOnly>` with a same-size `#fallback`; `<NuxtTime>` (SSR) | `app/components/RecentlyViewed.vue`, `app/pages/products/[slug].vue` |
| Pinia setup store, `storeToRefs()` (State) | `app/stores/session.ts`, `app/components/AppHeader.vue` |
| Shareable view state in the URL query (State) | `app/pages/index.vue` |
| `<UForm :schema :state>` with `<UFormField name>`; the form emits typed values, the page owns the request and the toast; the API's 422 mapped back with `setErrors` (Forms) | `app/components/ContactForm.vue`, `app/pages/contact.vue`, `server/api/contact.post.ts` |
| Pending as a skeleton of the content's size, error, empty, success (Errors and loading) | `app/pages/index.vue`, `app/components/ProductCardSkeleton.vue` |
| `createError({ status, statusText })` for a fatal page error, `error.vue`; `<NuxtErrorBoundary>` for a local one (Errors and loading) | `app/pages/products/[slug].vue`, `app/error.vue`, `server/api/products/[slug].get.ts` |
| Every string an i18n key in every locale file (Errors and loading) | `i18n/locales/en.json`, `i18n/locales/pt.json`, `i18n/i18n.config.ts` |
| `<UApp>`, semantic tokens, theming in `app.config.ts`; complete class strings (Styling) | `app/app.vue`, `app/app.config.ts`, `app/components/ProductCard.vue` |
| `<NuxtRouteAnnouncer>`, a title per page, labels, `aria-label` on an icon-only button, errors in `role="alert"` (Accessibility) | `app/app.vue`, `app/components/AppHeader.vue`, `app/pages/index.vue` |
| Route middleware with `defineNuxtRouteMiddleware` and `navigateTo`; static `definePageMeta`; no open redirect (Routing, SSR) | `app/middleware/auth.ts`, `app/pages/account.vue`, `app/pages/sign-in.vue` |
| `@nuxt/test-utils` projects: `mountSuspended`, `mockNuxtImport`, unit tests in Node (Tests) | `test/nuxt/ProductCard.spec.ts`, `test/nuxt/auth.spec.ts`, `test/unit/contact.spec.ts` |

Not shown: `pick`/`transform`, `getCachedData` and `lazy: true` (Nuxt data fetching).
