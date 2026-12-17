---
name: expo-react
description: Expo, React Native and React conventions the official skills and the lint leave open. Use whenever writing, editing or reviewing .tsx or .ts files in an Expo or React Native app, or its app.json, app.config.*, eas.json, metro.config.* or babel.config.*.
---

# Expo and React conventions

## Precedence

1. The repo's own `AGENTS.md`, its `docs/references/NN-conventions.md` and the shape its code already has win over this skill.
2. This skill is the recommended standard for new code and new repos. It is never a reason to restructure, rename or reformat existing code unasked; propose a migration as its own ticket.
3. When a rule here contradicts the repo, follow the repo and mention the difference once.

## What else is installed, and what this skill adds

- **expo/skills** (`expo@claude-plugins-official`, by the Expo team) covers routing, native UI, animation, data fetching, design systems, upgrades and EAS. Use it for those.
- **Callstack `react-native-testing`** covers Jest and React Native Testing Library. Use it for tests.
- This skill adds only what they leave open or where this standard differs:
  - **Styling:** `StyleSheet` with theme tokens, as the create-expo-app template does. Where expo/skills says "inline styles, not StyleSheet.create", follow the template, not the skill.
  - **SDK:** stay on the latest stable SDK (`npm view expo dist-tags`, the `latest` tag). An SDK upgrade is its own ticket (`npx expo install expo@^NN --fix`, then `npx expo-doctor`). expo/skills is written for the newest SDK: check an API exists in the repo's SDK docs before using it.
  - **Tooling:** lint, format, types, dead code and CI come from `tooling-sync/templates/expo/`. Lint already blocks RN `SafeAreaView`, `Image`, `Touchable*`, `PanResponder`, `InteractionManager`, `expo-av`, `@react-navigation/*` and deep `react-native/Libraries/*` imports, so this skill does not repeat them.

## Gates before you say done

Run the repo's own scripts (its `AGENTS.md` names them). In a repo on the templates: `lint`, `format:check`, `typecheck`, `test`, `deadcode` (knip), and `pnpm run doctor` (plain `pnpm doctor` is pnpm's own command). `typecheck` must run locally, not only in CI.

## Structure and naming

- `src/app/` holds only routes and layouts. A route stays thin: read params, guard, render one screen component.
- Default-export only routes and layouts; everything else is a named export.
- Components are named arrow functions: `export const UserCard = ({ user }: UserCardProps) => …`. Props are a `type UserCardProps` declared right above.
- Never define a component inside another component, and never call a component as a function.
- Shared UI in `src/components/`, hooks in `src/hooks/`, tokens in `src/theme/` (or `src/constants/theme.ts`), form schemas in `src/schemas/`, data access in one `src/services/<api>/` folder.
- File names: kebab-case in a new repo (the Expo template); an existing repo keeps its own case.
- Import through the repo's path aliases, never `../../`.
- Tests sit next to the file as `name.test.tsx`, never inside `src/app/`.

## Styling

- `StyleSheet.create` at the bottom of the file, values from theme tokens. No hex colours, raw spacing or font sizes in a component.
- When colours depend on the scheme, use the repo's theme hook (for example `const useStyles = makeStyles(colors => ({ … }))`), never a static palette import that stays light in dark mode.
- Never add a second styling system (NativeWind, Tamagui, styled-components) beside the existing one.
- Animate only `transform` and `opacity`.

## React rules that lint and the compiler do not catch

- Render is pure: no side effects, `Date.now()`, `Math.random()`, logging or ref reads during render.
- Never mutate props, state or anything passed to JSX. `props.items.push(x)` and `list.sort()` pass lint; copy instead. Type array props as `readonly Item[]` so `tsc` rejects the mutation.

```tsx
const sorted = items.toSorted((a, b) => a.name.localeCompare(b.name)) // not items.sort(...)
setFilters(current => ({ ...current, status })) // not filters.status = status
```

- Derive values during render; never mirror props or other state into state with an effect.

```tsx
const total = lines.reduce((sum, line) => sum + line.price, 0) // not useEffect(() => setTotal(...), [lines])
```

- Use an effect only to sync with something outside React (subscription, timer, native module), and always return the cleanup.
- Reset a subtree's state on identity change with `key={id}`, not an effect.
- Never write generic lifecycle hooks (`useMount`, `useUpdateEffect`); write purpose-named hooks.
- Never suppress `react-hooks/exhaustive-deps`; change the code (updater function, move the object inside, `useEffectEvent`).
- Event-driven logic (submit, press, navigate after save) belongs in the handler, not in an effect watching state.
- List keys come from the data (`item.id`). Never the index for data that can reorder, filter or grow, never `Math.random()` or `useId()`.
- Never put a number left of `&&` in JSX: `{count && <Badge />}` renders `0` as bare text and crashes React Native. Use `count > 0 &&`.
- Model async state as a discriminated union or take it from the query library; never three loose booleans.
- `ref` is a normal prop (no `forwardRef`); provide context with `<ThemeContext value={…}>`, not `.Provider`; no `React.FC`, `defaultProps` or `propTypes`.
- No `any`: use `unknown` and narrow, or parse external data with a zod schema.
- With the React Compiler on (`experiments.reactCompiler: true`, the template default), write no new `useMemo`, `useCallback` or `memo`. Leave existing ones alone unless the change is tested.
- Error boundaries: export `ErrorBoundary` from any route that can fail, keep one at the root (`Sentry.wrap` or `Sentry.ErrorBoundary` when Sentry is used), and catch errors in event handlers and async code yourself; boundaries do not see them.

## Server state

- Server data lives in one query library per app: urql (or Apollo) for a GraphQL API, TanStack Query for REST. Never `useState` plus a fetch in an effect, never a copy in a global store, never two caches in one app.
- Every value the request uses is in the query key (TanStack) or the `variables` (urql). A missing one serves stale data for the wrong input.
- One client, built in one file; API calls go through the service folder, never inline `fetch` in a component.
- Design every screen's four states: loading, error (with retry), empty, content.
- Pull-to-refresh and focus refetch go through the library (`refetch`, `requestPolicy: 'network-only'`, `focusManager`), not a manual reload flag.
- Use the global `fetch` and check `response.ok`; do not add axios.

## Forms

- `react-hook-form` with `zodResolver` and the schema in `src/schemas/`; infer the form type with `z.infer`.
- Read live values with `useWatch`, not `watch()` (the compiler cannot memoise `watch`).
- Every input has a visible label; a placeholder is not a label.

## Navigation and routes

- Navigate with `useRouter()` or `<Link>` and typed hrefs; dynamic routes as `{ pathname: '/user/[id]', params: { id } }`.
- Read params with typed `useLocalSearchParams<'/user/[id]'>()`; `useGlobalSearchParams` only when a background screen must update.
- Guard sections with `Stack.Protected guard={…}` in the layout; keep the splash until auth is hydrated. A `<Redirect>` in each screen is the old pattern. Guards are UX only: the server enforces access.
- Keep a `+not-found.tsx`. Never put tokens or personal data in a deep link.

## Expo rules the owners leave open

- Native folders are generated (CNG): never edit `ios/` or `android/`; change native config in `app.config.ts` or a config plugin in `plugins/`.
- Add packages with `npx expo install <pkg>` (or the repo's `pnpm expo install`); record a deliberate mismatch in `expo.install.exclude`, never by hand-editing versions.
- Before adding a library, check React Native Directory and prefer an Expo SDK package (skill `dev-flow:dependencies`).
- Client config is `process.env.EXPO_PUBLIC_NAME`, dot access only. Anything under `EXPO_PUBLIC_` ships in the bundle: no secrets there, ever.
- Use only `.env`, `.env.local`, `.env.development`, `.env.production`; per-build values come from EAS environment variables. From SDK 58, files such as `.env.staging` are no longer loaded.
- Tokens and credentials only in `expo-secure-store`; AsyncStorage and MMKV only for non-sensitive data.
- Permissions: declare them through the config plugin with a specific purpose string, request at the moment of use, handle denial.
- OTA: `runtimeVersion: { policy: 'fingerprint' }`, and `eas update --environment <env>`. Never ship JS that needs a new native build over the air.
- Production work uses development builds, not Expo Go.
- Never log or send tokens or personal data to Sentry or the console.

## Accessibility

- Every `Pressable` has `accessibilityRole` (or `role`), an `accessibilityLabel` when it has no text, and a 44 pt target (`hitSlop` when smaller).
- Never set `allowFontScaling={false}`; layouts grow with the font size.
- All user-facing text goes through the repo's i18n, in every locale it ships.

## Common LLM mistakes

1. `expo eject`, "managed vs bare", global `expo-cli`, `newArchEnabled`.
2. Root `app/` instead of `src/app/`; components or tests inside `app/`.
3. `useEffect(() => setX(f(y)), [y])` to sync derived state.
4. Fetching in `useEffect` with loading flags instead of the app's query library.
5. A query key or urql `variables` missing a value the request uses.
6. `key={index}` on data lists; `count && <X />` with a number.
7. `props.items.push(…)`, `state.sort()`, assigning to a state object.
8. `useMemo`/`useCallback` everywhere, or installing `babel-plugin-react-compiler` or `eslint-plugin-react-compiler` (Expo configures both).
9. `forwardRef`, `<Ctx.Provider>`, `React.FC`, `defaultProps`.
10. Inline style objects or hex colours instead of `StyleSheet` with tokens; adding NativeWind to a StyleSheet app.
11. Auth with `useEffect` + `router.replace` in every screen instead of `Stack.Protected`.
12. `npm install` for a native package instead of `npx expo install`; editing `ios/` or `android/`.
13. `react-native-dotenv`, `Constants.manifest.extra`, `process.env['X']`, destructured env, `.env.staging`.
14. Tokens in AsyncStorage; secrets in `EXPO_PUBLIC_*`.
15. Reanimated 2/3 APIs (`runOnJS`, `useAnimatedGestureHandler`, `.value` instead of `.get()`/`.set()`); FlashList v1 props (`estimatedItemSize`).
16. `eas update` without `--environment`; push via the removed `notification` app.json key.
17. `.eslintrc.js`, `eslint-plugin-react-native`, or Prettier run inside ESLint (`eslint-plugin-prettier`).
18. Snapshot tests or `react-test-renderer`; synchronous RNTL `render` on SDK 58 (it is async there).
