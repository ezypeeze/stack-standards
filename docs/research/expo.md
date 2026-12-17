# React Native + Expo conventions research (December 2026)

Target stack: Expo SDK 57 (React Native 0.86.3, React 19.2.3, TypeScript ~6.0.3, Expo Router 57). General React rules are out of scope (covered by another report).

## 0. Read this first: where the stack is today

- **SDK 57 is not the latest SDK.** SDK 58 shipped on 2026-10-15 with RN 0.88 and React 19.3; RN 0.89 shipped on 2026-12-09; npm `expo@latest` is 58.1.3 and `expo@next` is 59. `create-expo-app` now defaults to SDK 58. SDK 57 was a deliberately small, non-breaking release (RN 0.85 to 0.86 only) and gets about one year of fixes. Sources: https://expo.dev/changelog/sdk-57 , https://expo.dev/blog/how-to-upgrade-to-sdk-58 , npm registry dist-tags (checked 2026-12-16).
- **Decision for the user:** write the skill for SDK 57 but flag the SDK 58 changes inline (marked **[58]**), so the skill does not rot on the next upgrade. The rules most likely to change are listed in section 7.
- **Source ranking used here (per the user's criterion):** **L1** = Expo team and React Native team (docs, eslint-config-expo, create-expo-app template, expo/examples, expo/skills). **L2** = owner of the library in use (Software Mansion, Shopify, Callstack for RNTL, TanStack, Maestro, Sentry). **L3** = most widely adopted, with evidence (npm weekly downloads, 2026-12-09 to 2026-12-15).
- **Verification:** I installed the real SDK 57 default template (`expo-template-default@57.0.36`) in a scratch folder. There I ran eslint-config-expo 57.0.2 and the extended ESLint config below, `tsc` with the strict flags, Jest 29 with jest-expo 57, RNTL 13 and `expo-router/testing-library`, and knip. Results are quoted where they matter. Nothing was run on a device.

## 1. What create-expo-app generates today (SDK 57 template, verified from the npm tarball)

- **Folders:** `src/app/` (routes only: `_layout.tsx`, `index.tsx`, `explore.tsx`), `src/components/` (with `ui/` subfolder), `src/constants/theme.ts`, `src/hooks/`, `src/global.css`, `assets/`, `scripts/reset-project.js`. There is no `screens/` or `features/` folder. Routes live under `src/app` (the `src/` layout has been the default since SDK 55).
- **File naming:** kebab-case (`themed-text.tsx`, `use-color-scheme.ts`, `app-tabs.tsx`). Platform files: `app-tabs.web.tsx`, `use-color-scheme.web.ts`, `animated-icon.web.tsx`. Named exports for components (`export function ThemedText`), default export only for routes.
- **Styling:** `StyleSheet.create` at the bottom of each file. Theme tokens (`Colors.light/dark`, `Spacing`, `Fonts`) live in `src/constants/theme.ts` with a `useTheme()` hook. A `*.module.css` file appears only for web. There is no NativeWind or Uniwind.
- **Navigation:** `NativeTabs` from `expo-router/unstable-native-tabs` on native, custom `expo-router/ui` tabs on web. **[58]** The import becomes `expo-router/native-tabs`.
- **app.json:** `experiments.typedRoutes: true`, `experiments.reactCompiler: true`, `scheme` set, `userInterfaceStyle: automatic`, `web.output: "static"` **[58: "server"]**, plugins `expo-router` and `expo-splash-screen`.
- **tsconfig.json:** `extends: "expo/tsconfig.base"`, `strict: true`, paths `@/*` to `./src/*` and `@/assets/*` to `./assets/*`. The base config sets `module: preserve`, `moduleResolution: bundler`, `customConditions: ["react-native"]`, `noEmit`, `skipLibCheck`, `target: ESNext`, `allowJs`, `jsx: react-jsx`.
- **Dependencies (the platform set):** expo, expo-router, `@expo/ui`, expo-image, expo-symbols, expo-glass-effect, expo-font, expo-splash-screen, expo-status-bar, expo-system-ui, expo-web-browser, expo-device, expo-linking, expo-constants, react-native-reanimated 4.5.1, react-native-worklets 0.10.1, react-native-gesture-handler ~2.32, react-native-safe-area-context ~5.7, react-native-screens ~4.26, react-native-web.
- **Lint:** `"lint": "expo lint"` script only. ESLint is **not installed**: the first `expo lint` run installs `eslint@^9` and `eslint-config-expo` and writes `eslint.config.js` (flat config, `expoConfig` plus `ignores: ['dist/*']`). Verified in `@expo/cli` source (`ESlintPrerequisite.ts`, `static/template/eslint.config.js`).
- **Formatter:** none. Prettier is not in the template. `.vscode/settings.json` turns on `source.fixAll`, `source.organizeImports` and `source.sortMembers` on save, and recommends the `expo.vscode-expo-tools` extension.
- **No `.editorconfig`, no tests, no Jest, no pre-commit hook, no CI, no `eas.json`.**
- **Agent files:** `AGENTS.md` (points to the versioned Expo docs) and, when Claude Code is installed, `.claude/settings.json` enabling `expo@claude-plugins-official`. You can skip them with `--no-agents-md`. Source: `packages/create-expo/src/generateAgentFiles.ts`, https://docs.expo.dev/more/create-expo.md.
- **.gitignore:** ignores `/ios`, `/android` (CNG), `.expo/`, `dist/`, `expo-env.d.ts`, `.env*.local`, plus signing files (`*.jks`, `*.p8`, `*.p12`, `*.key`, `*.mobileprovision`, `*.pem`).

## 2. Rules

Format of each entry: **Rule.** Why. *Strength · Level · Enforced by · Source.*

### 2.1 Structure, naming, routes

1. **Put only routes and layouts in `src/app`; put components, hooks, utils and tests elsewhere.** Every file in `app` becomes a route. *Official-required · L1 · Partly by Expo Router (a stray file becomes a route), not by lint · https://docs.expo.dev/router/basics/core-concepts.md , https://docs.expo.dev/router/reference/testing.md*
2. **Use `src/components` for shared UI, `src/hooks`, `src/utils`, `src/constants` (or `src/theme`), and `src/screens/<name>/` for large screen bodies that a thin route file renders.** Keeps routes thin and lets one screen serve several routes. *Official-recommended · L1 (expo/skills `expo-project-structure`, Expo blog by Kadi Kraman, 2025-09, updated 2026-01) · none · https://expo.dev/blog/expo-app-folder-structure-best-practices*
   - The Expo sources do not cover a `features/` folder. See contested point C1.
3. **Name files in kebab-case and use named exports for components; default-export only routes and layouts.** This matches the template, and the Expo skills say "Always use kebab-case". *Official-recommended (the blog says both styles are valid; the default is kebab) · L1 · Lint: `eslint-plugin-check-file` or `unicorn/filename-case` can enforce it (not in eslint-config-expo) · expo/skills `expo-router`, `expo-native-ui`.*
4. **Import through the `@/` alias, not deep relative paths.** The template defines it and the Expo skills prefer aliases for refactors. *Official-recommended · L1 · Lint: `no-restricted-imports` pattern `../../*` (optional).*
5. **Keep the `StyleSheet.create` object at the bottom of the component file, not in a `.styles.ts` file.** *Official-recommended · L1 (template, blog) · none.*
6. **Colocate tests as `name.test.tsx` next to the file, or in `__tests__/`, never inside `src/app`.** *Official-recommended (the blog and skill prefer colocation; the docs show both) · L1 · jest `testMatch` · https://docs.expo.dev/develop/unit-testing.md*
7. **Always have a route that matches `/` (an `index.tsx`, possibly inside a group); never pick the start screen in code.** *Official-required · L1 · Expo Router.*
8. **Use groups `(name)` for layout or auth sections, and `_layout.tsx` for every navigator.** *Official-required · L1.*
9. **Define screens, options and navigators through `expo-router` entry points; never import `@react-navigation/*` in app code (SDK 56+).** Expo Router forked React Navigation in SDK 56. Since SDK 56, Expo CLI blocks `@react-navigation/*` imports in app code in projects that use Expo Router (except with the opt-out env var); SDK 58 removes that check. Map them: `@react-navigation/native` to `expo-router/react-navigation`, bottom-tabs to `expo-router/js-tabs`, stack to `expo-router/js-stack`. *Official-required · L1 · Bundler error (56-57), expo-doctor `ExpoRouterReactNavigationCheck`, lint `no-restricted-imports` (verified) · https://docs.expo.dev/router/migrate/sdk-55-to-56.md*

### 2.2 Navigation, typed routes, auth, deep links

10. **Keep `experiments.typedRoutes: true` and navigate with typed `href`s; use an object `{ pathname: '/user/[id]', params: { id } }` for dynamic routes; no relative paths.** *Official-recommended (still "beta" in the docs, on by default in the template) · L1 · `tsc` · https://docs.expo.dev/router/reference/typed-routes.md*
11. **In CI, generate `expo-env.d.ts` and the `.expo/types` route types before `tsc` (`npx expo customize tsconfig.json`).** Without them `tsc` fails on CSS imports and route types. Verified: plain `tsc` on a fresh template fails on `*.module.css` and `@/global.css` imports. *Official-required · L1 · CI step.*
12. **Navigate with `useRouter()` inside components (or `<Link>`), with full hrefs; never `navigation.navigate('(tabs)', { screen })`.** SDK 58 treats `screen` and `params` as plain params and prefers `useRouter` over the module `router`. *Official-recommended (SDK 58 makes it required) · L1 · none.*
13. **Read params with `useLocalSearchParams<'/route/[id]'>()` (typed), not `useGlobalSearchParams`, unless you need global updates.** The global hook re-renders background screens. *Official-recommended · L1 · none · https://docs.expo.dev/router/reference/url-parameters.md*
14. **Guard routes with `Stack.Protected` / `Tabs.Protected guard={…}` in the layout, not with `useEffect` + `router.replace` or `<Redirect>` in every screen.** Protected routes (SDK 53+) are the current auth pattern. The redirect-based guide is the "previous version". **[58]** adds `redirectTo="login"` (a route name, not a path). *Official-recommended · L1 · none · https://docs.expo.dev/router/advanced/protected.md , https://docs.expo.dev/router/advanced/authentication.md*
15. **Render nothing (keep the splash) until auth and persisted state are hydrated, then decide the guard.** Otherwise the wrong screen flashes and deep links are misrouted. *Official-recommended · L1 (expo/skills `expo-data-fetching`) · none.*
16. **Treat guards as UX only; enforce access on the server.** The docs say so for static web exports. *Official-required · L1.*
17. **Use universal links (iOS `associatedDomains`) and App Links (Android `intentFilters`) for http(s) links; set `scheme` for custom links; rewrite third-party or legacy URLs in `src/app/+native-intent.tsx`.** Custom schemes can be hijacked by other apps. *Official-recommended · L1 · none · https://docs.expo.dev/linking/overview.md , https://reactnative.dev/docs/security*
18. **Never put tokens or personal data in deep link URLs.** *Official-required · L1 (RN security docs) · none.*
19. **Export `ErrorBoundary` from routes that can fail, or set a screen error boundary in the layout; add `+not-found.tsx`.** *Official-recommended · L1 · none · https://docs.expo.dev/router/error-handling.md*
20. **Prefer native navigators: `Stack` (native stack), `NativeTabs`, `presentation: 'modal' | 'formSheet'`, `Link.Preview` / `Link.Menu`; do not hand-build tab bars, sheets or screen transitions in JS.** *Official-recommended · L1 (expo/skills `expo-router`, `expo-animation`), L3 (Vercel skill `navigation-native-navigators`) · none.*
    - NativeTabs is `unstable-native-tabs` in SDK 54-57. On Android, Maestro cannot read a tab's `testID`, so match the tab by `accessibilityLabel` (Expo NativeTabs docs).

### 2.3 Styling and theming

21. **Default to `StyleSheet.create` plus theme tokens from one place (`src/constants/theme.ts` or `src/theme/`), and never hardcode hex colours or spacing in screens.** *Official-recommended · L1 (template, expo/skills `expo-design-system`) · Lint: custom `no-restricted-syntax` for hex literals (optional).*
22. **Respect the existing styling system; never add a second one.** *Official-recommended · L1 (`expo-design-system`: "Never introduce a second system beside an existing one").*
23. **Use `useColorScheme()` + `userInterfaceStyle: "automatic"` for dark mode; for native semantic colours use `Color` from `expo-router` (`Color.ios.label`, `Color.android.dynamic.*`) inside `Platform.select` with a web fallback.** *Official-recommended · L1 (expo/skills) · none.*
    - Caution: the skill text is written for the latest SDK. Check that `Color` exists in Router 57 before relying on it. The docs page `router/reference/color.md` exists, but I did not confirm the minimum SDK.
24. **Use CSS-style props that the New Architecture supports (`boxShadow`, `gap`, `experimental_backgroundImage`) instead of legacy `shadow*`/`elevation` stacks.** *Official-recommended · L1 (expo/skills) · none.*
25. **For Tailwind, use Uniwind or NativeWind (see C2); plain Tailwind is web-only.** *Official-required for native · L1 · https://docs.expo.dev/guides/tailwind.md (modified 2026-12-13).*
26. **Use `@expo/ui` (SwiftUI / Jetpack Compose) for native controls: bottom sheet, picker, switch, slider, menu, date picker, grouped settings rows. Use `@expo/ui` `List` only for short fixed lists, not data feeds.** It is stable since SDK 56, in the default template and in Expo Go. *Official-recommended · L1 · none · https://expo.dev/changelog/sdk-56*
    - In SDK 56-57, `@expo/ui` `List` is not virtualized. SDK 58 adds recycling lists.

### 2.4 Safe areas, edge-to-edge, keyboard

27. **Assume edge-to-edge on Android; never use `StatusBar` `backgroundColor`/`translucent`, `androidStatusBar`, `edgeToEdgeEnabled`, or `expo-navigation-bar` colour setters.** Edge-to-edge is mandatory (SDK 55 removed `edgeToEdgeEnabled`; the setters are no-ops; **[58]** RN 0.88 removes the props). *Official-required · L1 · Lint: `no-restricted-syntax` on JSX attributes (optional) · https://expo.dev/changelog/sdk-55 , https://reactnative.dev/blog/2026/06/11/react-native-0.86*
28. **Handle insets with `react-native-safe-area-context` (`SafeAreaView` or `useSafeAreaInsets`), never React Native's `SafeAreaView`.** RN's version is iOS-only and deprecated. *Official-required · L1 · Lint: `no-restricted-imports` (verified).*
29. **On scroll screens under a native header, use `contentInsetAdjustmentBehavior="automatic"` on the root ScrollView/FlatList instead of wrapping in `SafeAreaView`.** **[58]** iOS 26 headers become transparent Liquid Glass by default, and a `SafeAreaView` then double-insets or hides content. *Official-recommended · L1 · none · https://docs.expo.dev/router/migrate/sdk-57-to-58.md*
30. **Give `KeyboardAvoidingView` an explicit `behavior` (usually `"padding"`) on both platforms, with `keyboardVerticalOffset={useHeaderHeight()}` under a header; for forms and chat, use `react-native-keyboard-controller` (`KeyboardProvider` at the root, `KeyboardAwareScrollView`, `KeyboardToolbar`).** With edge-to-edge, the Android window no longer resizes for the keyboard. *Official-recommended · L1 · none · https://docs.expo.dev/guides/keyboard-handling.md (modified 2026-11-03).*
31. **Set `keyboardShouldPersistTaps="handled"` on scrollable forms and search results.** *Official-recommended · L1 (expo/skills) · none.*

### 2.5 Lists, images, animation, gestures

32. **Render long or unknown-length data with `FlashList` (v2) or `FlatList`, never `ScrollView` + `map`; give a stable `keyExtractor`, use `getItemType` for mixed rows, and add `ListEmptyComponent`.** *Official-recommended · L1 + L2 (Shopify) · none.*
33. **On FlashList v2, do not pass `estimatedItemSize` (and do not flag it missing), remove `key` props inside items, and memoize props passed to the list.** v2 needs the New Architecture and removed size estimates. `MasonryFlashList` becomes the `masonry` prop. *Official-required (L2) · L2 · none · https://shopify.github.io/flash-list/docs/v2-changes/*
    - Expo 57 pins `@shopify/flash-list` 2.0.2; latest is 2.3.3.
34. **Use `expo-image` `Image` for all images (with `contentFit`, `placeholder={{ blurhash }}`, `transition`, `recyclingKey` in recycled lists, and `alt` / `accessibilityLabel`); never RN `Image` or `ImageBackground`.** **[58]** `ImageBackground` is deprecated in RN 0.88. *Official-recommended · L1 · Lint: `no-restricted-imports` (verified) · https://docs.expo.dev/versions/v57.0.0/sdk/image/*
35. **Animate with Reanimated 4 (+ `react-native-worklets`), not core `Animated`, for anything driven by a gesture or scroll; choose CSS transitions or animations for state changes, layout animations for mount and unmount, and shared values with `useAnimatedStyle` for gestures.** Reanimated 4 needs the New Architecture; Reanimated 3 is unmaintained. *Official-recommended · L1 (expo/skills `expo-animation`), L2 (Software Mansion) · none · https://docs.swmansion.com/react-native-reanimated/docs/guides/performance/*
36. **Animate only `transform` and `opacity` (and colours); never `width`, `height`, `margin` or `top` on laid-out nodes.** *Official-recommended · L2 · none.*
37. **Use `sharedValue.get()` / `.set()` rather than `.value`, never read or write shared values during render, and call `scheduleOnRN` (not deprecated `runOnJS`) only in `onEnd` or reactions.** `.get()`/`.set()` is the React Compiler-safe form. *Official-recommended · L2 · none: I verified that the React Compiler lint does **not** flag `.value` writes in an effect.*
38. **Use `react-native-gesture-handler` `Gesture.*` with `GestureDetector`, and `GestureHandlerRootView` at the root; never `PanResponder`.** *Official-recommended · L2 · Lint: `no-restricted-imports` (verified).*
39. **Honour reduced motion (`useReducedMotion`, `ReduceMotion.System`) and judge animation on a release build.** *Official-recommended · L1/L2 · none.*

### 2.6 Platform-specific code, native code, CNG, dependencies

40. **Use `Platform.select` / `process.env.EXPO_OS` for small differences and `.ios.tsx` / `.android.tsx` / `.native.tsx` / `.web.tsx` files for large ones; keep identical props and always ship a default (extensionless) file.** Prefer `process.env.EXPO_OS` (inlined, tree-shaken). *Official-recommended · L1 · eslint-config-expo resolves the platform extensions; no rule.*
41. **Use Continuous Native Generation: keep `/ios` and `/android` git-ignored, change native config only through app config and config plugins, and never edit generated native folders.** SDK 57 `expo prebuild` cleans by default (`--no-clean` to layer). *Official-recommended ("we highly recommend") · L1 · `.gitignore` + expo-doctor `AppConfigFieldsNotSyncedToNativeProjectsCheck` · https://docs.expo.dev/workflow/continuous-native-generation.md*
42. **Write native code as Expo Modules (inline modules in SDK 56+, or `modules/` with `create-expo-module`) plus a typed config plugin; avoid "dangerous mods".** *Official-recommended · L1 · none.*
43. **Install every package with `npx expo install <pkg>` (or `--fix`), never plain `npm/yarn/pnpm add` for anything with native code; exclude deliberate mismatches in `package.json` `expo.install.exclude`.** *Official-required · L1 · `npx expo install --check` (non-zero in CI) and expo-doctor `InstalledDependencyVersionCheck`, `DirectPackageInstallCheck`.*
44. **Run `npx expo-doctor` in CI and before every SDK upgrade; upgrade with `npx expo install expo@^NN --fix` then doctor (or the `expo-upgrade` skill).** Doctor also checks the React Native Directory for New Architecture support and maintenance. *Official-required · L1.*
45. **Check a library in React Native Directory before adding it, and prefer Expo SDK packages: `expo-audio`/`expo-video` (not `expo-av`), `expo-file-system` (not `react-native-fs`), `@react-native-vector-icons/*` or `expo-symbols` (not `@expo/vector-icons`, deprecated SDK 56), `@react-native-masked-view/masked-view`, `@react-native-clipboard/clipboard`.** *Official-required/recommended · L1 · expo-doctor `VectorIconsCheck`, `ReactNativeDirectoryCheck`; lint `no-restricted-imports` for expo-av (verified).*
46. **Do not use Expo Go for production apps; use development builds (`expo-dev-client`).** *Official-recommended · L1 · none.*
    - Expo Go only works while the store version matches the SDK. **[58]** Store Expo Go is SDK 58 only.

### 2.7 Environment, secrets, storage, permissions

47. **Read client config only as `process.env.EXPO_PUBLIC_NAME` (dot access, no destructuring, no dynamic keys).** Anything else is not inlined. *Official-required · L1 · Lint: `expo/no-env-var-destructuring`, `expo/no-dynamic-env-var` (on in eslint-config-expo, error).*
48. **Never put secrets in `EXPO_PUBLIC_*` or anywhere in the app bundle; keep secrets on a server (API route without the prefix, or your backend).** *Official-required · L1 + RN · gitleaks/secret scanning; none in lint.*
49. **Use only the standard `.env`, `.env.local`, `.env.development`, `.env.production`; git-ignore `.env*.local`; per-build values come from EAS environment variables (`eas env:pull`, `--environment`).** **[58]** non-standard files (`.env.staging`) are no longer loaded and `NODE_ENV` is forced by the command. *Official-required · L1 · expo-doctor `EnvLocalFilesCheck` · https://docs.expo.dev/guides/environment-variables.md*
50. **Mark EAS variables `secret` or `sensitive` when they must not leak in logs; remember `secret` does not protect values embedded in the bundle.** *Official · L1 · https://docs.expo.dev/eas/environment-variables.md*
51. **Store tokens and credentials only in `expo-secure-store` (Keychain / Keystore); never AsyncStorage or MMKV unencrypted.** Handle errors on large values, and note that iOS keeps Keychain items after uninstall. *Official-required · L1 + RN security + OWASP MASVS-STORAGE-1 · none.*
52. **Use AsyncStorage, MMKV or SQLite only for non-sensitive data; do not persist whole stores that hold tokens or personal data.** *Official · L1/RN.*
53. **Declare permissions through config plugin options or `ios.infoPlist` with specific purpose strings; remove unwanted ones with `android.blockedPermissions`; request at the moment of use, check `getPermissionsAsync` first, and handle denial.** Vague strings get apps rejected. Do not use the removed `expo-permissions`. *Official-required · L1 · none · https://docs.expo.dev/guides/permissions.md*
54. **Use OAuth with PKCE (`expo-auth-session` / `expo-web-browser`), never embed client secrets.** *Official · RN security + MASVS-AUTH · none.*

### 2.8 Network, offline, push, OTA

55. **Use the global `fetch` (it is `expo/fetch` since SDK 56, WinterTC-compliant) and check `response.ok`; avoid adding axios.** *Official-recommended · L1 (SDK 56 changelog, expo/skills) · none.*
56. **Use TanStack Query for server state, wired to RN: `onlineManager` with NetInfo, `focusManager` with `AppState`, refetch on screen focus, and design loading, error, empty and content states.** *Official-recommended · L2 (TanStack RN guide) + L1 (expo/skills) · none · https://tanstack.com/query/latest/docs/framework/react/react-native*
57. **Detect connectivity with `@react-native-community/netinfo` (Expo-pinned 12.0.1); for offline-first, persist the query cache or use a local-first store (expo-sqlite, Legend-State).** *Official-recommended · L1 · none · https://docs.expo.dev/guides/local-first.md*
58. **Push: use `expo-notifications` with its config plugin; create an Android channel before requesting the token; pass `projectId` to `getExpoPushTokenAsync`; test on a development build (Android push throws in Expo Go since SDK 55).** The old `notification` app.json key was removed in SDK 55. *Official-required · L1 · prebuild error · https://docs.expo.dev/push-notifications/push-notifications-setup.md*
59. **OTA: set `runtimeVersion: { policy: "fingerprint" }` (or `appVersion` if you bump versions on every native change), publish with `eas update --environment <env>` (required since SDK 55), roll out gradually and roll back on errors; never ship native-dependent JS over the air.** **[58]** fingerprint defaults to the `balanced` preset. *Official-recommended · L1 · `eas fingerprint` / Workflows `fingerprint` job · https://docs.expo.dev/eas-update/runtime-versions.md*

### 2.9 Accessibility, performance, errors

60. **Give every touchable an accessible name and role (`accessibilityLabel` + `role` or `accessibilityRole`, one family per codebase), state via `accessibilityState` or `aria-*`, and a 44 pt / 48 dp target (use `hitSlop`).** *Official · L1 (RN docs) · Lint: `eslint-plugin-react-native-a11y` exists but its last release was 2024-11 with ESLint ≤8 peer, so do not adopt it (see C6).*
61. **Never disable font scaling app-wide (`allowFontScaling={false}`); let rows grow with Dynamic Type.** *Official-recommended · L1 (expo/skills) · Lint: `no-restricted-syntax` on the attribute (optional).*
62. **Use `Pressable` (not `Touchable*`) for press handling.** *Community consensus + L1 template · L3 (Vercel skill `ui-pressable`) · Lint: `no-restricted-imports` (verified).*
63. **Keep the React Compiler on (`experiments.reactCompiler: true`, default in the template) and drop new `useMemo`/`useCallback`/`memo` unless profiling shows need; opt out with `'use no memo'`.** Its lint rules are part of eslint-config-expo since SDK 55 (`react-hooks` v7 recommended: `react-hooks/immutability`, `purity`, `refs`, `set-state-in-effect`, `static-components`, and others). Verified: all are on, and two fire on the template itself (see section 3). *Official-recommended · L1 · ESLint (verified) · https://docs.expo.dev/guides/react-compiler.md*
64. **Measure before optimising, on a release build (or Android `debugOptimized`); use React Native DevTools, and remove `console.*` noise.** *Official-recommended · L1/L2 (Callstack) · none.*
65. **Do not use removed or deprecated RN APIs: `InteractionManager` (use `requestIdleCallback`), `react-native/Libraries/*` deep imports, `Touchable` types, `Modal animated`, StatusBar colour props.** **[58]** these are removed or become type errors under the default Strict TypeScript API. *Official-required on 58 · L1 · Lint `no-restricted-imports` (verified) and `tsc`.*
66. **Report crashes with Sentry (`@sentry/react-native` with the `@sentry/react-native/expo` plugin, `getSentryExpoConfig` in Metro, `Sentry.wrap` on the root layout, `SENTRY_AUTH_TOKEN` as an EAS secret, source maps for EAS Update) or Expo Observe; never send tokens or personal data to them.** *Official-recommended · L1 + L2 (Sentry) · none · https://docs.expo.dev/guides/using-sentry.md , https://docs.sentry.io/platforms/react-native/manual-setup/expo/*
    - Expo 57 pins `@sentry/react-native` ~7.11; latest is 8.39.

### 2.10 Testing

67. **Unit and component tests: Jest with the `jest-expo` preset, `@testing-library/react-native`, queries by role, then label, then text, with `testID` last; prefer `userEvent` over `fireEvent`; no snapshot tests for UI.** Expo docs recommend E2E over UI snapshots. `react-test-renderer` is deprecated. *Official-recommended · L1 + L2 (Callstack) · Lint: `eslint-plugin-testing-library` (optional) · https://docs.expo.dev/develop/unit-testing.md*
    - **SDK 57:** Jest 29, RNTL 13, `renderRouter` is synchronous, and RNTL 13 still needs `react-test-renderer` (install 19.2.x to match React). Verified passing.
    - **[58]:** Jest 30, RNTL 14 (async `render`/`fireEvent`/`act`, `test-renderer`, `UNSAFE_*` removed), `await renderRouter`.
68. **Test navigation with `expo-router/testing-library` (`renderRouter` with an inline mock file system, `toHavePathname`).** *Official · L1 · verified.*
69. **E2E with Maestro flows in `.maestro/`, selecting by `testID` (maps to `id`), then accessibility label, then text; run them on EAS Workflows with an `e2e-test` build profile (`withoutCredentials`, iOS simulator, Android apk).** *Official-recommended · L1 + L2 (Maestro) · none · https://docs.expo.dev/eas/workflows/examples/e2e-tests.md*

## 3. Tooling baseline (verified on the SDK 57 template unless noted)

The rule is one tool per job, so no two tools own the same rule.

| Job | Tool (exact) | Default in create-expo-app? | Adoption (weekly npm) | Replaces prose rules |
|---|---|---|---|---|
| Lint | `eslint@^9` + `eslint-config-expo@~57.0.2` flat config (`npx expo lint`) | Script only; installed on first run | config-expo 4.1M | 9, 28, 34, 38, 45, 47, 62, 63, 65 (with additions) |
| React Compiler lint | Included in eslint-config-expo (react-hooks v7 recommended) | yes, once lint runs | — | 63; do **not** add `eslint-plugin-react-compiler` |
| Format | `prettier@^3` + `eslint-config-prettier` (turns off style rules) | no | 210M / 75M | all whitespace and quote rules |
| Types | `typescript@~6.0.3`, `tsc --noEmit` on `expo/tsconfig.base` + strict flags | `strict` yes, flags no | — | 10, typed params |
| SDK versions | `npx expo install --check` | built-in CLI | — | 43 |
| Project health | `npx expo-doctor@latest` | built-in (npx) | — | 9, 41, 44, 45, 49 |
| Dead code / unused deps | `knip@^6` (has an Expo plugin) | no | 38M | "no unused exports/deps" |
| Unit tests | `jest@^29` + `jest-expo@~57.0.6` + `@testing-library/react-native@^13.3` + `react-test-renderer@19.2.3` | no | jest-expo 6.1M, RNTL 7.3M | 67, 68 |
| E2E | Maestro CLI + EAS Workflows `maestro` job | no | — | 69 |
| Secrets | `gitleaks` (pre-commit and CI) | no | — | 48 |
| Pre-commit | `lefthook` (or `husky` + `lint-staged`) | no | lefthook 10.9M, husky 56M | — |
| Editor | `.editorconfig` | no | — | indentation and line endings outside Prettier |

### 3.1 eslint-config-expo 57.0.2: what it contains (read from the package, verified with `--print-config`)

- Flat config entry `eslint-config-expo/flat` (legacy `.eslintrc` still works but warns).
- `eslint-plugin-import` (recommended + errors + typescript; `import/no-unresolved` error, `import/first`, `no-duplicates`; resolver knows `.ios/.android/.native/.web` extensions).
- `@typescript-eslint` parser and a small rule set: `array-type: array`, `consistent-type-assertions: as`, `no-unused-vars`, `no-empty-object-type`, `no-wrapper-object-types`, `no-require-imports`, `no-redeclare`, `no-useless-constructor`. There are **no type-aware rules** (no `no-floating-promises`).
- `eslint-plugin-react` recommended (without `prop-types` or `react-in-jsx-scope`).
- `eslint-plugin-react-hooks@^7` recommended, which includes the React Compiler rules (`immutability`, `purity`, `refs`, `set-state-in-effect`, `set-state-in-render`, `static-components`, `use-memo`, `preserve-manual-memoization`, `incompatible-library`, `error-boundaries`, `globals`, `config`, `gating`, `unsupported-syntax`) plus `rules-of-hooks` and `exhaustive-deps`.
- `eslint-plugin-expo`: `expo/no-env-var-destructuring`, `expo/no-dynamic-env-var`, `expo/use-dom-exports` (all errors).
- 73 rules active in total. No formatting rules, no a11y rules, no RN-specific rules.
- **Finding:** on the untouched template, `react-hooks/set-state-in-effect` already errors in `src/hooks/use-color-scheme.web.ts`. Expect to fix or disable that line once lint is installed.

### 3.2 Recommended `eslint.config.js` (verified: every restricted import fired on a test file; lint exit 1 as expected)

```js
// https://docs.expo.dev/guides/using-eslint/
const { defineConfig, globalIgnores } = require('eslint/config');
const expoConfig = require('eslint-config-expo/flat');
const prettierConfig = require('eslint-config-prettier/flat');

module.exports = defineConfig([
  globalIgnores(['dist/*', '.expo/*', 'ios/*', 'android/*', 'expo-env.d.ts']),
  expoConfig,
  {
    files: ['**/*.{ts,tsx}'],
    rules: {
      'no-restricted-imports': ['error', {
        paths: [
          { name: 'react-native', importNames: ['SafeAreaView'], message: 'Use react-native-safe-area-context.' },
          { name: 'react-native', importNames: ['TouchableOpacity', 'TouchableHighlight', 'TouchableWithoutFeedback'], message: 'Use Pressable.' },
          { name: 'react-native', importNames: ['Image', 'ImageBackground'], message: 'Use expo-image.' },
          { name: 'react-native', importNames: ['PanResponder'], message: 'Use react-native-gesture-handler.' },
          { name: 'react-native', importNames: ['InteractionManager'], message: 'Removed in SDK 58. Use requestIdleCallback.' },
          { name: 'expo-av', message: 'Use expo-audio or expo-video.' },
        ],
        patterns: [
          { group: ['@react-navigation/*'], message: 'Use the matching expo-router entry point.' },
          { group: ['react-native/Libraries/*'], message: 'Import from react-native.' },
        ],
      }],
    },
  },
  prettierConfig, // last: turns off any rule that fights Prettier
]);
```

- Expo's own doc shows `eslint-plugin-prettier/recommended` (Prettier run as a lint rule). I recommend `eslint-config-prettier` + a separate `prettier --check` instead: it is faster and does not let two tools own formatting. Both are Expo-documented options (`eslint-config-prettier` is in the same install command); see C5.
- Optional additions, each owning a job nothing else does:
  - `eslint-plugin-testing-library` for test files.
  - `@tanstack/eslint-plugin-query` if TanStack Query is used.
  - Type-aware `@typescript-eslint/no-floating-promises` with `parserOptions.projectService` if CI time allows. It is slower, so it is a contested addition.
- **Do not add:** `eslint-plugin-react-native` (v5.0.0, last release 2024-12, mostly style rules already covered by the compiler and Prettier), `eslint-plugin-react-native-a11y` (2024-11, ESLint ≤8), `eslint-plugin-react-compiler` (superseded since SDK 55), or `eslint-config-universe` (Expo's older internal config; it still documents Prettier options, but eslint-config-expo is the app config).

### 3.3 Prettier and .editorconfig

- Expo ships no Prettier config. The Expo repo's own style (shown in the `eslint-config-universe` README as its example) is:
```json
{ "printWidth": 100, "tabWidth": 2, "singleQuote": true, "bracketSameLine": true }
```
  The template code matches this style (single quotes, 2 spaces, `bracketSameLine`: `>` on the same line in `explore.tsx`). Recommend exactly this `.prettierrc`, so formatting the template causes almost no churn.
- `.editorconfig` (not in the template; Prettier reads it for indent and line endings):
```ini
root = true
[*]
charset = utf-8
end_of_line = lf
indent_style = space
indent_size = 2
insert_final_newline = true
trim_trailing_whitespace = true
[*.md]
trim_trailing_whitespace = false
```
- Do not use Biome/oxlint/oxfmt in an Expo app. They are popular (Biome 33M/week, oxlint 61M), but they cannot run eslint-plugin-expo or the React Compiler rules, so you would need ESLint anyway and two linters would own overlapping rules.

### 3.4 tsconfig.json

```json
{
  "extends": "expo/tsconfig.base",
  "compilerOptions": {
    "strict": true,
    "noUncheckedIndexedAccess": true,
    "noImplicitOverride": true,
    "noFallthroughCasesInSwitch": true,
    "noImplicitReturns": true,
    "types": ["jest"],
    "paths": { "@/*": ["./src/*"], "@/assets/*": ["./assets/*"] }
  },
  "include": ["**/*.ts", "**/*.tsx", ".expo/types/**/*.ts", "expo-env.d.ts"]
}
```
- Verified: these flags add no errors to the template once `expo-env.d.ts` exists. `exactOptionalPropertyTypes` was also clean on the template, but it is noisy with RN props, so leave it off (contested).
- **RN Strict TypeScript API** (`"customConditions": ["react-native-strict-api", "react-native"]`) is opt-in in 0.86 and the default in **[58]**. Verified: turning it on in the SDK 57 template produces errors in the template's own `app-tabs.tsx` and `app-tabs.web.tsx` (ref types, index types). Recommendation: leave it off on 57 and adopt it at the 58 upgrade (the `migrate-to-strict-api` skill from react-native-community exists).
- `metro.config.ts` is supported since SDK 57. `app.config.ts` works without setup.

### 3.5 package.json scripts and config

```json
{
  "scripts": {
    "start": "expo start",
    "android": "expo run:android",
    "ios": "expo run:ios",
    "web": "expo start --web",
    "lint": "expo lint",
    "format": "prettier --write .",
    "format:check": "prettier --check .",
    "typecheck": "expo customize tsconfig.json && tsc --noEmit",
    "test": "jest",
    "test:watch": "jest --watch",
    "doctor": "expo-doctor",
    "deps:check": "expo install --check",
    "knip": "knip",
    "check": "npm run format:check && npm run lint && npm run typecheck && npm run deps:check && npm run test"
  },
  "jest": { "preset": "jest-expo" }
}
```
- The names `start/android/ios/web/lint/test` are the Expo-documented ones. The rest are proposals.
- With CNG, Expo's templates use `expo start --android`. The `with-maestro` example uses `expo run:*`, which needs a dev build; pick one.
- `expo customize tsconfig.json` regenerates typed-route types for CI (Expo docs). It can prompt, so in CI run `npx expo customize tsconfig.json` once before `tsc`; I did not verify that it runs non-interactively.
- Knip on the template: works with zero config (the Expo plugin is auto-enabled) and reported `@expo/ui`, `expo-glass-effect`, `expo-status-bar` as unused deps. Expect to add `ignoreDependencies` for config-plugin-only packages.

### 3.6 Pre-commit and CI order

- **Pre-commit** (fast, staged files): `prettier --check` (or `--write` + restage), `eslint` on staged files, `gitleaks protect --staged`. Keep `tsc` and Jest for CI. Neither lefthook nor husky is Expo-documented; lefthook needs no npm runtime dependency.
- **CI order** (cheapest first; GitHub Actions or EAS Workflows):
  1. `npm ci`
  2. `npx expo install --check` (fails fast on SDK drift)
  3. `npx expo-doctor`
  4. `prettier --check`
  5. `expo lint`
  6. `typecheck`
  7. `jest --ci`
  8. `knip`
  9. EAS Workflows: `fingerprint` job, then `get-build` (reuse a build when the fingerprint matches), else `build` (e2e profile), then `maestro`; on merge, `update` (`eas update --environment …`) or `build` + `submit`
- EAS Workflows custom jobs use `steps: - uses: eas/checkout - uses: eas/install_node_modules - run: npm run check`. These step names are from the syntax docs; I did not run a lint job on EAS.
- Workflows on `pull_request` do not run for fork PRs.

## 4. Contested points (both sides, recommendation, and the rule used to choose)

- **C1. Feature folders vs Expo's routes/screens/components.**
  - **Expo (L1):** `src/app` routes, `src/screens`, `src/components`, `src/hooks`, `src/utils`, with no `features/`.
  - **Community (Bulletproof-React style, Infinite Red Ignite):** `features/<x>/{components,hooks,api}`.
  - **Recommend:** Expo's layout (the owner's position). Allow `src/screens/<name>/` to colocate a screen's private parts, which gives most of the feature-folder benefit. Revisit only for large multi-team apps.
- **C2. Styling engine.**
  - **Expo default (L1):** StyleSheet + tokens. Expo docs name NativeWind or Uniwind for Tailwind and have an official `with-router-uniwind` example. Their `with-tailwindcss` example uses `nativewind@5.0.0-preview.2`, but NativeWind's own site says v5 "is not intended for production use" (RC).
  - **Adoption:** NativeWind 2.8M/week (v4 stable on Tailwind 3), Uniwind 1.67M/week (Tailwind 4, stable 1.14, from the Unistyles team; vendor benchmarks show it much faster than NativeWind), Unistyles 447k, Tamagui 378k.
  - **Recommend:** StyleSheet + theme tokens (owner default) unless the user wants Tailwind. If Tailwind, pick **Uniwind** (stable, Tailwind 4, has an official Expo example) over NativeWind v4 (Tailwind 3, v5 not production-ready). The user must choose StyleSheet or Tailwind.
- **C3. Inline styles vs StyleSheet.create.**
  - **Template and blog (L1):** StyleSheet at the bottom of the file.
  - **expo/skills `expo-native-ui`:** "Inline styles not StyleSheet.create unless reusing styles". Expo contradicts itself here.
  - **Recommend:** follow the template (`StyleSheet.create`), since it is what Expo ships and the React Compiler removes the old performance argument.
- **C4. Kebab-case vs PascalCase file names.**
  - **Expo:** both valid, kebab is the default since 2026-01.
  - **Recommend:** kebab (owner default).
- **C5. Prettier inside ESLint (`eslint-plugin-prettier`, in Expo's docs) vs Prettier separate + `eslint-config-prettier` (Prettier's own advice).**
  - **Recommend:** separate, because then one tool owns formatting. Both are Expo-documented options.
- **C6. Accessibility linting.**
  - The only RN a11y plugin is stale (ESLint ≤8).
  - **Recommend:** no lint; enforce via RNTL role and label queries (a test that cannot find `getByRole('button', { name })` fails) and code review.
- **C7. List library.**
  - **Expo pins FlashList 2.0.2 (L1); Shopify owns it (L2).** Legend List 2.0M/week vs FlashList 4.1M/week. Callstack mentions both.
  - **Recommend:** FlashList (owner and Expo default), FlatList for small lists.
- **C8. Runtime version policy.**
  - `fingerprint` (safest, more builds) vs `appVersion` (simpler, relies on discipline).
  - **Recommend:** `fingerprint` (the docs call it the way to make incompatible updates "extremely unlikely"; **[58]** the balanced preset cuts rebuilds).
- **C9. Test location.**
  - Colocated `*.test.tsx` (blog/skill preference) vs `__tests__/` (docs example, with `-test.tsx` naming).
  - **Recommend:** colocated `*.test.tsx`.
- **C10. `@expo/ui` vs community UI libraries.**
  - Expo skills say to default to `@expo/ui` for sheets, pickers and switches. Community still uses `@gorhom/bottom-sheet` etc.
  - **Recommend:** `@expo/ui` (owner, stable since SDK 56, in the template). Expo also ships drop-in replacements.
- **C11. Strictness extras.**
  - `noUncheckedIndexedAccess` (on, verified clean), `exactOptionalPropertyTypes` (off), type-aware lint (off by default, optional in CI).
  - These go beyond the owner, which only sets `strict`. Recommend: the flags in 3.4.
- **C12. Pre-commit runner.**
  - husky (56M) is more popular than lefthook (11M); neither is owner-backed.
  - **Recommend:** husky + lint-staged by the popularity rule, or lefthook if the user wants no npm hook dependency.

## 5. Existing agent skills (prefer installing over writing)

- **expo/skills (official, Expo): BEST, install it.**
  - **Repo:** https://github.com/expo/skills, MIT, ~4.4k stars, pushed 2026-12-12.
  - **Install:** `claude plugin install expo@claude-plugins-official`. create-expo-app already enables it in `.claude/settings.json`. It also registers the Expo MCP server.
  - **Skills:** `expo-overview` (router), `expo-project-structure`, `expo-router`, `expo-native-ui`, `expo-ui`, `expo-animation` (with Emil Kowalski), `expo-design-system`, `expo-data-fetching`, `expo-dom`, `expo-module`, `expo-upgrade`, `expo-dev-client`, `eas-update`, `eas-workflows`, `eas-app-stores`, `eas-hosting`, `eas-observe`, `eas-simulator`, and others.
  - **Quality:** high, current, version-aware ("read the docs for that SDK, not latest").
  - **Caveats:** it tracks the newest SDK, so some APIs (`Color`, `native-tabs` path, `redirectTo`) may not exist on 57. It pushes `@expo/agent-cli` (experimental). It has the inline-vs-StyleSheet contradiction (C3). It does not cover lint/format/tooling or testing in depth.
- **callstackincubator/agent-skills (Callstack): install selectively.**
  - **Repo:** https://github.com/callstackincubator/agent-skills, MIT, ~1.7k stars, pushed 2026-10-08.
  - **`react-native-best-practices`:** performance (FPS, TTI, bundle, memory), based on Callstack's optimization guide. Good, measure-first.
  - **`react-native-testing`:** vendored RNTL skill, version-aware v13/v14, query priority. **Worth installing** since Expo's skills do not cover tests.
  - **Also:** `upgrading-react-native`, `github-actions`, `react-navigation`.
- **software-mansion-labs/skills (Software Mansion): optional.**
  - **Repo:** https://github.com/software-mansion-labs/skills, MIT per README (no LICENSE file), ~300 stars, pushed 2026-11-24.
  - **`react-native-best-practices`:** a router to sub-skills: animations, gestures, multithreading, worklets bundle mode, SVG, rich text, on-device AI.
  - Thin for general use. Useful when deep in Reanimated or Gesture Handler. The owner's voice for those libraries.
- **vercel-labs/agent-skills `react-native-skills` (Vercel): medium value.**
  - **Repo:** https://github.com/vercel-labs/agent-skills, MIT, ~36k stars (whole repo), pushed 2026-12-11.
  - About 35 short rules on lists, animation, native navigators, expo-image, Pressable, safe-area scroll and React Compiler + Reanimated.
  - Overlaps heavily with expo/skills; it is a secondary (L3) source. Skip if expo/skills is installed.
- **Also seen:** react-native-community `migrate-to-strict-api` (useful at the SDK 58 upgrade).
- **Recommendation:** install expo/skills + Callstack `react-native-testing`. Write only a **short own skill** that pins the choices expo/skills leaves open or contradicts: the SDK 57 version notes, StyleSheet vs Tailwind choice, folder layout, the tooling baseline (section 3), the testing stack, and secrets and storage. Do not restate what the Expo skills already say.

## 6. Common LLM mistakes from old training data

1. Writing `expo eject`, "managed vs bare workflow", or a global `expo-cli` (the Expo llms.txt explicitly calls these outdated).
2. Using `newArchEnabled`, or supporting the old architecture (removed in SDK 55 / RN 0.82).
3. Importing `@react-navigation/*` directly in an Expo Router app (blocked since SDK 56).
4. Root `app/` instead of `src/app/`; putting components or tests inside `app/`.
5. Auth with `useEffect` + `router.replace` or `<Redirect>` in every screen instead of `Stack.Protected`; `initialRouteName` (removed **[58]**; use `unstable_settings.anchor`).
6. RN `SafeAreaView`, `StatusBar backgroundColor/translucent`, `androidStatusBar`, `edgeToEdgeEnabled`, `KeyboardAvoidingView` with `behavior` only on iOS.
7. `expo-av` (use expo-audio and expo-video), `@expo/vector-icons` (deprecated), `expo-permissions`, `react-native-fs`, AsyncStorage from `react-native`.
8. RN `Image` instead of `expo-image`; `TouchableOpacity` instead of `Pressable`; `PanResponder`; core `Animated` for gestures.
9. Reanimated 2/3 APIs: `runOnJS` (now `scheduleOnRN`), `useAnimatedGestureHandler`, the manual Babel plugin (`babel-preset-expo` adds the worklets plugin), `.value` instead of `.get()`/`.set()`.
10. FlashList v1 props: `estimatedItemSize`, `MasonryFlashList`.
11. Adding `useMemo`/`useCallback` everywhere, or installing `babel-plugin-react-compiler` / `eslint-plugin-react-compiler` (the compiler is configured by Expo since SDK 54 and its lint is in eslint-config-expo since SDK 55).
12. `.eslintrc.js` legacy config, or adding `eslint-plugin-react-native`.
13. `react-native-dotenv` / `react-native-config`, `Constants.manifest.extra` for env, `process.env['X']` or destructuring, `.env.staging`.
14. `react-test-renderer` snapshots; on SDK 58, synchronous RNTL `render` and `renderRouter`.
15. `npm install` instead of `npx expo install` for native packages; editing `ios/`/`android/` under CNG.
16. `eas update` without `--environment` (required since SDK 55); `runtimeVersion` as `sdkVersion`.
17. Push via the app.json `notification` key (removed) or testing push in Expo Go on Android.
18. axios by default; old `expo-file-system` legacy API; `InteractionManager` (removed **[58]**).
19. `unstable-native-tabs` vs `native-tabs`: the wrong import for the SDK in either direction.
20. NativeWind v2/v4 setup (babel plugin, `tailwind.config.js`) presented as the only Tailwind option.

## 7. Changes at SDK 58 that the skill should flag (RN 0.87 + 0.88)

- Strict TypeScript API is the default: deep imports are type errors, and refs use `ViewInstance`/`TextInputInstance`.
- Removed: `InteractionManager`, the `Touchable` export, `NativeMethods` types, `Modal animated`, StatusBar colour props. `ImageBackground` is deprecated.
- Router:
  - Import is `expo-router/native-tabs`.
  - `initialRouteName` is removed (use `unstable_settings.anchor`); `redirect` and `initialParams` on `Screen` are removed.
  - Tabs and drawers show only declared screens.
  - `redirectTo` takes a route name.
  - `useRouter` is preferred over `useNavigation().navigate`.
  - iOS 26 headers are transparent by default.
  - `web.output` defaults to `server`; async routes are on for web.
  - `freezeOnBlur` is replaced by `activityEnabled`.
  - `expo-symbols` and `@expo/ui` become optional peers.
- `NODE_ENV` is forced by the command, and non-standard `.env` files are ignored.
- R8 is on in Android release builds (reflection libraries need keep rules).
- The iOS scene lifecycle is required for the Xcode 27 SDK. On 57, enable it with `expo-build-properties` `ios.enableSceneSupport` (from `expo@57.0.23`).
- Jest 30, RNTL 14 async, `await renderRouter`.
- Fingerprint `balanced` preset.

## 8. Could not verify

- Behaviour on a device or simulator: nothing was run on iOS or Android, and EAS Workflows jobs were not executed.
- Whether `npx expo customize tsconfig.json` runs non-interactively in CI.
- The minimum SDK for `Color` from `expo-router` and other APIs used by expo/skills (written for the latest SDK).
- The full OWASP MASVS version (the page did not state one; the control groups STORAGE/CRYPTO/AUTH/NETWORK/PLATFORM/CODE were confirmed).
- Uniwind's supported Expo SDK range and its free vs Pro differences (the docs landing page did not say). NativeWind v5's supported SDKs.
- Whether FlashList v2 strictly needs the New Architecture on its current docs pages (moot: Expo SDK 55+ is New-Architecture only).
- npm download figures are one week (2026-12-09 to 2026-12-15) and include CI installs.

## 9. Primary sources

- **Expo docs** (all fetched as `.md`, dates from page metadata):
  - Using ESLint and Prettier (2026-09-25)
  - TypeScript (2026-11-17)
  - React Compiler (2026-06-03)
  - Environment variables (2026-11-24)
  - Keyboard handling (2026-11-03)
  - Unit testing (2026-11-30)
  - Protected routes (2026-12-11)
  - Authentication (2026-12-10)
  - Typed routes (2026-02-28)
  - Core concepts (2026-07-28)
  - Error handling (2026-09-18)
  - URL parameters
  - Router testing
  - Router migration 55-56 and 57-58
  - Safe areas
  - New Architecture
  - CNG
  - Using libraries
  - Permissions
  - Push setup
  - Linking
  - Native intent
  - Runtime versions
  - SecureStore, Image, Updates (v57)
  - E2E tests with Maestro
  - Workflows syntax
  - Expo CLI (install --check, lint)
  - Tools (expo-doctor)
  - create-expo
  - Agents and Claude
  - Skills
  - Tailwind (2026-12-13)
- **Expo changelogs:**
  - https://expo.dev/changelog/sdk-55
  - https://expo.dev/changelog/sdk-56
  - https://expo.dev/changelog/sdk-57
  - https://expo.dev/changelog/sdk-58
  - https://expo.dev/blog/how-to-upgrade-to-sdk-58
  - https://expo.dev/blog/expo-app-folder-structure-best-practices
- **npm packages inspected:** `expo-template-default` 57.0.36 and 58.0.39; `eslint-config-expo` 57.0.2; `@expo/cli` source (`ESlintPrerequisite.ts`); `create-expo` source (`generateAgentFiles.ts`); `expo/tsconfig.base` (57.0.34); `bundledNativeModules.json` (57.0.34).
- **React Native:**
  - https://reactnative.dev/blog/2026/06/11/react-native-0.86
  - https://reactnative.dev/docs/0.86/strict-typescript-api
  - https://reactnative.dev/docs/security
  - https://reactnative.dev/docs/0.86/accessibility
- **Library owners:**
  - Software Mansion Reanimated compatibility and performance (docs.swmansion.com)
  - Shopify FlashList usage and v2 changes
  - TanStack Query React Native guide
  - Callstack RNTL v14 migration (oss.callstack.com)
  - Maestro React Native docs and core selectors
  - Sentry Expo setup
  - NativeWind v5 page
  - Uniwind docs
  - Knip Expo plugin
- **Skills repos:** expo/skills, callstackincubator/agent-skills, software-mansion-labs/skills, vercel-labs/agent-skills (cloned 2026-12-16).
