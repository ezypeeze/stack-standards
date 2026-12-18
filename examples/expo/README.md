# Expo example

A product catalogue behind a sign-in: a searchable list, a product page with a quantity stepper and a form to add a product. It is small, but it shows every rule of the `expo-react` skill that a template cannot enforce. The catalogue API is `EXPO_PUBLIC_API_URL` (a public address, never a secret).

Run it with the templates using `.github/scripts/test-expo.sh`. It runs every gate, then the violations in `tests/expo/violations/`. Two options:

- `--fix` formats this folder.
- `--update-lock` refreshes `pnpm-lock.yaml` after a dependency change.

## Rules → files

| Rule (skill section) | Where |
|---|---|
| `src/app/` holds only routes and layouts; a route reads params and renders one screen (Structure) | `src/app/(app)/index.tsx`, `src/app/(app)/products/[id].tsx`, `src/app/(app)/products/new.tsx` |
| Named arrow components with a `Props` type above; default exports only for routes; kebab-case files; `@/` imports (Structure) | `src/components/product-row.tsx`, `src/components/button.tsx` |
| Tests next to the file, never in `src/app/` (Structure) | `src/components/product-form.test.tsx`, `src/components/product-list-screen.test.tsx`, `src/schemas/product.test.ts` |
| `StyleSheet` at the bottom with theme tokens; colours that follow the scheme through `makeStyles` (Styling) | `src/theme/tokens.ts`, `src/theme/make-styles.ts`, `src/components/product-row.tsx` |
| Derive during render; `key={id}` resets state; updater functions, no mutation (React rules) | `src/components/product-screen.tsx`, `src/app/(app)/products/[id].tsx` |
| An effect only to sync with the outside, with its cleanup (React rules) | `src/hooks/use-app-focus.ts`, `src/hooks/use-session.tsx`, `src/components/root-navigator.tsx` |
| Event-driven navigation in the handler, not an effect (React rules) | `src/components/new-product-screen.tsx` |
| Keys from the data; `count > 0 &&`, never a number left of `&&` (React rules) | `src/components/product-list-screen.tsx` |
| Async state as a discriminated union; `<Context value>`, `use()` (React rules) | `src/hooks/use-session.tsx` |
| No `useMemo`/`useCallback`/`memo` with the React Compiler on (React rules) | `app.json` |
| Error boundaries: `ErrorBoundary` exported from the root and from a route that can fail (React rules) | `src/app/_layout.tsx`, `src/app/(app)/products/[id].tsx`, `src/components/route-error.tsx` |
| TanStack Query for REST: every input in the key, one client in one file, calls through the service folder, `fetch` with `response.ok` and a Zod parse (Server state) | `src/hooks/use-products.ts`, `src/services/query-client.ts`, `src/services/catalog/client.ts`, `src/services/catalog/products.ts` |
| Four states, error with retry; pull-to-refresh and focus refetch through the library (Server state) | `src/components/product-list-screen.tsx`, `src/hooks/use-app-focus.ts` |
| `react-hook-form` with `zodResolver`, the schema in `src/schemas/`, `useWatch`, a visible label on every input (Forms) | `src/components/product-form.tsx`, `src/schemas/product.ts`, `src/components/text-field.tsx` |
| Typed hrefs and `useLocalSearchParams<'/products/[id]'>`; `Stack.Protected` with the splash kept until auth is hydrated; `+not-found.tsx` (Navigation) | `src/components/product-row.tsx`, `src/components/root-navigator.tsx`, `src/app/+not-found.tsx` |
| `EXPO_PUBLIC_*` with dot access; tokens only in `expo-secure-store`; `runtimeVersion` with the fingerprint policy (Expo rules) | `src/services/catalog/client.ts`, `src/hooks/use-session.tsx`, `app.json` |
| `accessibilityRole` on every `Pressable`, a label when there is no text, a 44 pt target (Accessibility) | `src/components/button.tsx`, `src/components/sign-out-button.tsx`, `src/theme/tokens.ts` |
| Every string in i18n (`expo-localization` with `i18n-js`, as Expo's guide does), every locale; `Intl` for prices (Accessibility) | `src/i18n/index.ts`, `src/i18n/locales/en.json`, `src/i18n/locales/pt.json` |
| Async RNTL `render`, queries by role and label, no snapshots (Tests) | `src/components/product-form.test.tsx`, `src/components/product-list-screen.test.tsx` |

Not shown: Sentry, permissions, EAS builds and updates, Reanimated.
