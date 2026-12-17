# React 19 + TypeScript conventions: research report (December 2026)

Scope: what web and React Native share. Expo and React Native specifics are covered elsewhere.
Method: React docs read from the `reactjs/react.dev` source (last commit 2026-12-07). Starter templates read from their repos today. Versions taken from the npm registry on 2026-12-16. Linters run on a deliberately bad component in a throwaway project (lab results are marked **[lab]**).

## 0. Versions today (npm `latest`, 2026-12-16)

| Package | Version | Note |
|---|---|---|
| react / react-dom | **19.3.1** (19.3.0 on 2026-09-09) | 19.3 made `<ViewTransition>`, `addTransitionType` and Fragment refs stable, and added `browser()` and Trusted Types for `dangerouslySetInnerHTML` |
| @types/react | 19.3.4 | |
| typescript | **7.0.2** (Go-native compiler, 2026-07-08); 7.1 is at RC | ships **no programmatic API**. Tools that need one (typescript-eslint, Volar/Vue) stay on 6.0 through `@typescript/typescript6` |
| babel-plugin-react-compiler | **1.0.0** (stable since 2025-10-07) | the Rust port (`oxc-transform-react`, `@vitejs/plugin-react` `compiler: true`) is marked **experimental** |
| eslint-plugin-react-hooks | 7.1.1 | its presets include the compiler rules |
| eslint | 10.17.0 | |
| typescript-eslint | 8.76.0 | peer `typescript >=4.8.4 <6.1.0`: **no TS 7 support yet** (issue #10940 is open; TS 7.1 support is in progress) |
| eslint-plugin-jsx-a11y | 6.10.2 (last release 2024-10) | peer is ESLint `^9`: it **does not declare ESLint 10** and installs only with `--legacy-peer-deps` [lab] |
| oxlint / oxfmt | 1.98.0 / 0.83.0 | Oxlint ships React, hooks, compiler-backed, jsx-a11y and type-aware rules natively |
| vite / @vitejs/plugin-react | 8.4.4 / 6.3.1 | |
| next | 16.5.2 | |
| react-router | 8.5.4 | |
| @tanstack/react-query / router / start / form | 5.108.7 / 1.171.0 / 1.170.1 / 1.33.6 | |
| vitest / @testing-library/react / user-event | 5.1.2 / 16.3.3 / 14.6.15 | |
| zustand / jotai / react-hook-form / zod | 5.1.0 / 3.1.0 / 7.93.0 / 4.6.7 | |
| knip | 6.56.2 | |

Weekly downloads, used as adoption evidence: vite 320M, typescript 493M, eslint 228M, prettier 210M, vitest 210M, typescript-eslint 130M, eslint-plugin-react-hooks 126M, @testing-library/react 109M, zustand 104M, @tanstack/react-query 100M, next 96M, react-router 86M, eslint-plugin-jsx-a11y 67M, react-hook-form 71M, jest 66M, oxlint 61M, husky 56M, @reduxjs/toolkit 56M, lint-staged 46M, knip 38M, oxfmt 38M, @tanstack/react-router 35M, babel-plugin-react-compiler 33M, biome 33M, swr 28M, jotai 12M, lefthook 11M, @tanstack/react-form 7.4M.

Survey evidence (State of React 2025, published early 2026, 3,760 respondents): TanStack Query is used by 68% and React Hook Form by 74%. 34% use no state library.

## 1. What the owner recommends for a new app (react.dev "Creating a React App")

- **Start with a framework.** The full-stack frameworks are **Next.js (App Router)**, **React Router v7 (framework mode)** and **Expo** for native. "Other, up-and-coming" frameworks: **TanStack Start**, still labelled "Beta" on react.dev although `@tanstack/react-start` is 1.170, and RedwoodSDK.
- **From scratch:** Vite (`npm create vite@latest my-app -- --template react-ts`), Parcel or Rsbuild. For routing, use React Router or TanStack Router. For data, use TanStack Query, SWR or RTK Query, or Apollo or Relay for GraphQL. Prefetch in router loaders to avoid waterfalls.
- **Editor setup (`learn/editor-setup`):** ESLint with **all** `eslint-plugin-react-hooks` rules enabled, Prettier with format on save, `eslint-config-prettier` so ESLint only catches logic, and `prettier --check` in CI. The page also still links the dead `eslint-config-react-app` (CRA). That advice is stale and should be ignored.
- **Rules of React:** react.dev "strongly recommend[s]" Strict Mode together with the ESLint plugin.

### What the recommended starters generate today (read from their source)

| Starter | Lint | Format | TypeScript | Compiler | Notes |
|---|---|---|---|---|---|
| `create-vite` `react-ts` (default) | **Oxlint** (`.oxlintrc.json`: plugins react, typescript, oxc; `react/rules-of-hooks` error, `react/only-export-components` warn) | none | **TS ~7.0.2**, `tsc -b && vite build` | off ("impact on dev & build performances"). A separate `react-compiler-ts` template exists | Prompts "Oxlint or ESLint". The ESLint choice writes `js.recommended + tseslint.recommended + reactHooks.flat.recommended + reactRefresh.vite` and **pins TS ~6.0.3** "until typescript-eslint supports TypeScript 7" |
| `create-next-app` 16.5 | ESLint (`eslint-config-next/core-web-vitals` + `/typescript`, which bundle react, react-hooks ^7.1, jsx-a11y, import and typescript-eslint) or Biome 2.4 (react and next domains) | none with ESLint; Biome formats | `typescript ^5`, `strict: true`, `@/*` alias | `reactCompiler: false` by default, opt-in prompt | Writes `AGENTS.md` by default. Tailwind by default |
| `create-react-router` (default template) | **none** | none | TS ^5.9, `strict`, `verbatimModuleSyntax`, `~/*` alias | not set | Tailwind 4. `typecheck` script = `react-router typegen && tsc` |
| TanStack CLI (Start/Router) | toolchain choice: ESLint (`@tanstack/eslint-config`) + Prettier, or Biome | Prettier/Biome | `strict`, `noUnusedLocals/Parameters`, `noUncheckedSideEffectImports`, `#/*` and `@/*` aliases | compiler add-on | |

What the owners use in their own repos: react uses ESLint + Prettier + `.editorconfig`. Next.js uses ESLint + **oxfmt** + husky + lint-staged. TanStack Query uses **oxlint + oxfmt + knip**. Vite uses oxlint + oxfmt. Vitest uses oxlint + oxfmt + knip. React Router and Zustand use ESLint + Prettier.

**Reading:** Since 2026 the toolchain has split. The default template of the most-used build tool (Vite) ships Oxlint and TS 7. Next.js, the React docs and typescript-eslint still describe ESLint + Prettier. ESLint is pinned to TS 6 until typescript-eslint ships TS 7.1 support.

## 2. Rules

Legend. **Level**: O1 = React team or TypeScript team; O2 = the library owner; O3 = most adopted (with evidence). **Strength**: OR = official-required (a Rule of React; breaking it is a bug), ORec = official-recommended, CC = community consensus, CT = contested. **Enforce**: the exact rule that checks it. `react-hooks/*` names have identical Oxlint `react/*` ports [lab].

### 2.1 Components, naming, structure

| # | Rule | Why | Level / strength | Enforce | Source |
|---|---|---|---|---|---|
| 1 | Write function components only. Classes are allowed only for an error boundary, or use `react-error-boundary` | hooks, compiler and Server Components assume function components | O1 ORec | oxlint `react/prefer-function-component` (restriction, opt-in) | react.dev/reference/react/Component |
| 2 | Name components in PascalCase, hooks `useXxx`, handlers `handleXxx`, and handler props `onXxx` | JSX treats lowercase names as DOM tags; the hook lints detect hooks by the `use` prefix | O1 OR for the case and `use` prefix; ORec ("by convention") for handle/on | `react-hooks/rules-of-hooks` (needs the `use` prefix); oxlint `react/jsx-handler-names` (opt-in) | learn/responding-to-events, learn/reusing-logic-with-custom-hooks |
| 3 | Define components at module level, never inside another component | a nested definition is a new type each render, which resets its state and DOM | O1 OR | `react-hooks/static-components` [lab] | reference/eslint-plugin-react-hooks/lints/static-components |
| 4 | Never call a component as a function. Render it in JSX | React must own the call to keep hooks and state | O1 OR | none directly | reference/rules/react-calls-components-and-hooks |
| 5 | Export components as named exports and keep one component file exporting only components (Fast Refresh) | Fast Refresh needs it; named imports cannot drift. React itself allows either form | O1 ORec (Fast Refresh) / O3 CC (named) | `react-refresh/only-export-components` or oxlint `react/only-export-components` (Vite default) | learn/importing-and-exporting-components; Vite template |
| 6 | Group code by feature (`src/features/<x>/{api,components,hooks}`) with shared `components/`, `hooks/`, `lib/`, `utils/`. Dependencies flow shared → features → app, never across features | keeps features independent and deletable | **React has no opinion. Next.js says it is "unopinionated"**. O3 CC: Bulletproof React (36k stars), the most-cited layout | `import/no-restricted-paths` (ESLint) / oxlint `import/no-restricted-paths` if available; otherwise review | github.com/alan2207/bulletproof-react/docs/project-structure.md; nextjs.org/docs/app/getting-started/project-structure |
| 7 | Import directly instead of through barrel `index.ts` files | barrels defeat tree-shaking and slow dev servers and tests | O3 CC (Bulletproof React, TkDodo, Vercel skill `bundle-barrel-imports`) | none standard | bulletproof-react; tkdodo.eu/blog/please-stop-using-barrel-files |
| 8 | Use one path alias, `@/*` → `src/*` | moving files does not break imports | O3 CC (Next.js and TanStack defaults; React Router uses `~/*`) | tsconfig `paths` | starters |
| 9 | Name files kebab-case (`user-card.tsx`) or after their component (`UserCard.tsx`), one convention per repo | consistency | CT. React has no rule. Bulletproof uses kebab, many apps use PascalCase. See §3 | `check-file` ESLint plugin, `unicorn/filename-case` (oxlint) | bulletproof-react project-standards |

### 2.2 Props and TypeScript

| # | Rule | Why | Level / strength | Enforce | Source |
|---|---|---|---|---|---|
| 10 | Type props with an `interface`/`type` on a plain function (`function Button({ label }: ButtonProps)`). Do not use `React.FC` | the docs use this form; `FC` adds nothing in React 19 | O1 ORec (docs examples) / O3 CC | none by default; oxlint `react/function-component-definition` (style) | learn/typescript |
| 11 | Type `children` as `React.ReactNode`. For DOM wrappers extend `React.ComponentProps<'button'>` | the full JSX union is accepted | O1 ORec | tsc | learn/typescript |
| 12 | **Take `ref` as a normal prop. Do not write `forwardRef`** (deprecated in the docs: "no longer necessary… will be deprecated") | React 19 passes `ref` to function components | O1 OR (for new code) | **no lint in eslint-plugin-react-hooks or Oxlint** [lab]; `@eslint-react/no-forward-ref` does exist | reference/react/forwardRef |
| 13 | Model state with discriminated unions (`{status:'loading'} \| {status:'success', data}`) | makes impossible states unrepresentable | O1 ORec | tsc | learn/typescript, learn/choosing-the-state-structure |
| 14 | Turn `strict` on; it is the default in TS 6/7. Also enable `noUncheckedIndexedAccess`, `verbatimModuleSyntax`, `erasableSyntaxOnly`, `noUnusedLocals/Parameters`, `noFallthroughCasesInSwitch`, `noUncheckedSideEffectImports` | catches whole bug classes at compile time | O1 (TS team: `tsc --init` in 7.0 emits strict, `noUncheckedIndexedAccess`, `exactOptionalPropertyTypes`, `verbatimModuleSyntax`, `noUncheckedSideEffectImports`, `moduleDetection: force`) [lab] | tsc | devblogs.microsoft.com/typescript/announcing-typescript-7-0 |
| 15 | Do not use `any`; use `unknown` and narrow, validating external data with a schema (Zod) | type holes spread | O1/O3 CC | `@typescript-eslint/no-explicit-any` (recommended) / `typescript/no-explicit-any` | typescript-eslint shared configs |
| 16 | Do not use `enum`, `namespace` or parameter properties | `erasableSyntaxOnly` (Vite template default) keeps TS strippable for Node and bundlers | O1/O3 | tsc `erasableSyntaxOnly` | Vite template tsconfig |

### 2.3 Rules of React and hooks

| # | Rule | Why | Level / strength | Enforce | Source |
|---|---|---|---|---|---|
| 17 | Keep components and hooks pure and idempotent. No side effects, `Math.random()`, `Date.now()` or reading or writing refs during render | React may render many times, and the compiler relies on purity | O1 OR | `react-hooks/purity`, `react-hooks/refs`, `react-hooks/globals` [lab] | reference/rules |
| 18 | Never mutate props, state, hook arguments or values already passed to JSX. Copy instead (`toSorted`, spread) | React compares by reference | O1 OR | `react-hooks/immutability`. **[lab] neither linter flagged `props.items.push()`**, so the rule is not fully covered by tooling | reference/rules/components-and-hooks-must-be-pure |
| 19 | Call hooks only at the top level of components or hooks. Never in conditions, loops, after an early return, or in try/catch (`use` is the exception, but not inside try/catch) | hook order identifies state | O1 OR | `react-hooks/rules-of-hooks` [lab] | reference/rules/rules-of-hooks |
| 20 | Dependencies must match the code. Never suppress `exhaustive-deps`: change the code (updater function, move objects inside the effect, Effect Event) | stale closures | O1 OR | `react-hooks/exhaustive-deps` (warn in preset; recommend error) | learn/removing-effect-dependencies |
| 21 | Do not write generic lifecycle hooks (`useMount`, `useUpdateEffect`). Keep custom hooks purpose-specific (`useOnlineStatus`) | lifecycle hooks hide missing dependencies | O1 ORec | none | learn/reusing-logic-with-custom-hooks |
| 22 | Use `use(Context)` or `useContext`; both work. `use` may be called conditionally | `use` is the newer API | O1 (both valid; contested which to prefer, §3) | - | reference/react/use |

### 2.4 Effects, derived state, memoisation

| # | Rule | Why | Level / strength | Enforce | Source |
|---|---|---|---|---|---|
| 23 | **Use an Effect only to sync with an external system** (subscriptions, non-React widgets, browser APIs). Handle user-caused logic in event handlers | Effects are an escape hatch; misuse causes extra renders and bugs | O1 ORec | partly `react-hooks/set-state-in-effect` | learn/you-might-not-need-an-effect |
| 24 | **Derive values during render. Do not store them in state synced by an effect** | single source of truth, one render | O1 ORec | `react-hooks/set-state-in-effect` (error in preset) [lab caught both cases] | lints/set-state-in-effect |
| 25 | Reset state on identity change with `key`, not an effect | | O1 ORec | - | learn/you-might-not-need-an-effect |
| 26 | Every subscribing effect returns a cleanup. Fetch-in-effect needs an `ignore` flag, but prefer a data library | Strict Mode double-mount, race conditions | O1 OR | none | learn/synchronizing-with-effects |
| 27 | Use `useEffectEvent` for non-reactive logic fired from an Effect (stable since 19.2). Never use it to dodge dependencies, never pass it down, never list it as a dependency | | O1 OR | `react-hooks/rules-of-hooks` checks the call sites | reference/react/useEffectEvent |
| 28 | **Enable React Compiler and write no `useMemo`, `useCallback` or `memo` in new code**, except as an escape hatch (for example a value used as an effect dependency). Leave existing memoisation alone unless tested | the compiler memoises more precisely; manual memoisation is noise | O1 ORec ("we encourage everyone", "for new code rely on the compiler") | `react-hooks/preserve-manual-memoization`, `use-memo`, `incompatible-library` | learn/react-compiler/introduction |
| 29 | Without the compiler, memoise only measured hot spots. `useMemo` is an optimisation, never a correctness guarantee | | O1 ORec | - | reference/react/useMemo |
| 30 | Opt a component out with `"use no memo"` only temporarily, with a reason | | O1 ORec | - | learn/react-compiler/installation |
| 31 | Use `useWatch` in react-hook-form, not `watch()`. TanStack Table instances are not memoisable | interior mutability breaks memoisation | O1 + O2 | `react-hooks/incompatible-library` | lints/incompatible-library |

### 2.5 State split

| # | Rule | Level | Source |
|---|---|---|---|
| 32 | Server state belongs in a data library (TanStack Query in a SPA) or the framework (RSC/loaders), never in `useState` plus an effect, nor copied into a global store | O1 (react.dev names TanStack Query, SWR, RTK Query) + O2 | build-a-react-app-from-scratch |
| 33 | URL state (filters, tabs, pagination) belongs in the router's search params (TanStack Router validated search, React Router `useSearchParams`, `nuqs` with Next.js) | O2/O3 CC | router docs |
| 34 | Keep local UI state in `useState`/`useReducer`, as low as possible, lifting it only when shared. Avoid redundant or duplicate state and store IDs, not objects | O1 ORec | learn/choosing-the-state-structure |
| 35 | Use context for low-frequency, tree-wide values (theme, auth, DI). Try props or `children` first. Provide with `<Ctx value>` (React 19; `.Provider` is legacy). Throw in a `useXxx` hook when there is no provider | O1 ORec | learn/passing-data-deeply-with-context, learn/typescript |
| 36 | Use a global client store only for real cross-cutting client state: Zustand (O3, 104M/wk), with atomic selectors and `useShallow` for multi-pick. For SSR, create the store per request via the context pattern | O2 (Zustand README) | github.com/pmndrs/zustand |
| 37 | Form state: see 2.7 | | |

### 2.6 Data fetching, Suspense, errors

| # | Rule | Why | Level | Enforce | Source |
|---|---|---|---|---|---|
| 38 | Fetch in route loaders or on the server first, then in components. Avoid waterfalls by starting requests in parallel | performance | O1 ORec | - | build-a-react-app-from-scratch |
| 39 | Define queries with `queryOptions({ queryKey, queryFn })` factories shared by hooks, loaders and prefetch, rather than wrapping `useQuery` in custom hooks | type inference plus reuse outside React | O2 (TanStack docs, TkDodo 2026) | - | tanstack.com/query docs/query-options; tkdodo.eu/blog/creating-query-abstractions |
| 40 | Put every variable the `queryFn` uses in the `queryKey`, and set `staleTime` deliberately (the default is 0) | correct caching | O2 | `@tanstack/query/exhaustive-deps` [lab: also works as an Oxlint jsPlugin] | eslint-plugin-query |
| 41 | Pass `use(promise)` only a cached or loader-created promise, never one created in render | a new promise each render loops the Suspense fallback | O1 OR | none | reference/react/use |
| 42 | Wrap suspending subtrees in `<Suspense>` with a meaningful fallback, placed where a loading state makes UX sense. Use `useSuspenseQuery` when data must be defined. Use `startTransition` to keep old UI during key changes | | O1/O2 | - | reference/react/Suspense; TanStack suspense guide |
| 43 | Place error boundaries at route and widget granularity, using `react-error-boundary` (React has no function-component boundary). Boundaries do not catch event-handler or async errors: use `showBoundary` or a try/catch there. Pair with `QueryErrorResetBoundary` | | O1 ORec + O2 | `react-hooks/error-boundaries` (flags try/catch around children) | reference/react/Component#catching-rendering-errors |

### 2.7 Forms and Actions

| # | Rule | Level | Source |
|---|---|---|---|
| 44 | For simple mutations, use `<form action={fn}>` with `useActionState` (pending, errors), `useFormStatus` and `useOptimistic`. Actions run in a Transition | O1 ORec | reference/react-dom/components/form |
| 45 | A successful action **resets uncontrolled fields**, including when you return a validation error. Keep values via `defaultValue` from state, or use `onSubmit` + `startTransition` | O1 (pitfall) | form.md troubleshooting |
| 46 | For complex client forms, use React Hook Form (74% usage) with a Zod resolver, or TanStack Form. Share the schema with the server | O3 | State of React 2025 |
| 47 | Label every input (`<label htmlFor>` / `useId`); never use a placeholder as the label | WAI-ARIA / O1 `useId` | reference/react/useId |

### 2.8 Lists and keys

| # | Rule | Enforce | Source |
|---|---|---|---|
| 48 | Give every list item a stable key from the data (an id). Never use `Math.random()` or `useId()`. Use the index only for static lists that never reorder | `react/jsx-key` (oxlint correctness), `react/no-array-index-key` (opt-in) | learn/rendering-lists (O1 OR) |
| 49 | Do not put a number on the left of `&&` (`count > 0 && …`) | none in either default set [lab] | learn/conditional-rendering (O1) |

### 2.9 Styling

React has **no styling opinion** beyond `className` and a `style` object. Most popular: **Tailwind CSS v4** (203M/wk; default in the Next.js, React Router and TanStack starters), sorted by `prettier-plugin-tailwindcss` or oxfmt `sortTailwindcss`, with `clsx`/`tailwind-merge` (`cn`) and shadcn/ui components. Runtime CSS-in-JS (styled-components, Emotion) conflicts with RSC and the compiler (Emotion's babel plugin must not run before the compiler), so it is not chosen for new code (O3 CC). CSS Modules are a valid zero-runtime alternative.

### 2.10 Accessibility (WAI-ARIA)

| # | Rule | Enforce |
|---|---|---|
| 50 | Use semantic elements first (`button`, `a href`, `nav`, `label`). ARIA only when no native element exists ("no ARIA is better than bad ARIA") | `jsx-a11y/prefer-tag-over-role`, `no-static-element-interactions`, `click-events-have-key-events` [lab] |
| 51 | Give images `alt` (empty for decorative ones). Every control needs an accessible name. No positive `tabIndex`. Do not use `autoFocus` casually | `jsx-a11y/alt-text`, `control-has-associated-label`, `tabindex-no-positive`, `no-autofocus` |
| 52 | Manage focus on route change and in dialogs (refs plus native `<dialog>`, or a vetted headless library: Radix, Base UI, React Aria) | review |
| 53 | Test through roles (`getByRole`), which doubles as an a11y check | testing-library/prefer-* |

Source: w3.org/WAI/ARIA/apg; jsx-a11y; Oxlint ships all jsx-a11y rules natively (category correctness).

### 2.11 Performance

Rely on the compiler (rule 28). Split code by route (framework or `lazy` + Suspense). Use `useTransition`/`useDeferredValue` for non-urgent updates. Use `<Activity mode="hidden">` (19.2) to keep hidden UI state instead of unmount/remount. Virtualise long lists (TanStack Virtual). Measure with the React DevTools Profiler and Performance tracks before optimising. Source: react.dev 19.2 post, reference/react/Activity. Vercel's `react-best-practices` skill lists 70 performance rules by impact (waterfalls and bundle size first).

### 2.12 Security

| # | Rule | Level | Enforce | Source |
|---|---|---|---|---|
| 54 | Do not use `dangerouslySetInnerHTML` except with sanitised (DOMPurify) or `TrustedHTML` input (19.3 supports Trusted Types) | O1 OR | `react/no-danger` (opt-in; enable it) [lab] | reference/react-dom/components/common |
| 55 | Validate untrusted `href`/`src` (no `javascript:` URLs) and give `iframe`s `sandbox` | O1/CC | `react/jsx-no-script-url`, `react/iframe-missing-sandbox` | |
| 56 | **Treat Server Function / Server Action arguments as untrusted.** Validate (Zod) and **authorize inside every action**, because they are reachable by direct POST. Return minimal data | O1 OR + O2 (Next.js "Data security") | none | reference/rsc/use-server; nextjs.org/docs/app/guides/data-security |
| 57 | Keep secrets server-only: mark modules with `import 'server-only'`, use a Data Access Layer returning DTOs, and remember that public env prefixes (`NEXT_PUBLIC_`, `VITE_`) are shipped to the browser. Never put tokens in client bundles or `localStorage` | O2 | build error from `server-only` | Next.js data-security; Vite env docs |
| 58 | **Keep react / react-dom / framework patched.** RSC has had 10 advisories since Dec 2025, including two critical RCEs (CVE-2025-55182, CVE-2026-126187 fixed in 19.0.9/19.1.10/19.2.9/19.3.1 on 2026-10-14) | O1 | Dependabot/Renovate, `npm audit` | github.com/react/react security advisories |

### 2.13 Testing

| # | Rule | Level | Enforce | Source |
|---|---|---|---|---|
| 59 | Test behaviour as a user sees it with Testing Library. Use the query priority `getByRole` (with `name`) > `getByLabelText` > `getByText` > … > `getByTestId` as a last resort | O2 | `eslint-plugin-testing-library` (`prefer-screen-queries`, `prefer-user-event`, …) | testing-library.com/docs/queries/about |
| 60 | Use `userEvent.setup()` before render and `await user.click()`; avoid `fireEvent` | O2 | `testing-library/prefer-user-event` | user-event intro |
| 61 | Use `screen`; use `findBy*` for async; do not wrap in `act` manually | O2 / Kent C. Dodds | testing-library plugin | kentcdodds.com common mistakes |
| 62 | Run tests with **Vitest** (210M/wk vs jest 66M). Vitest recommends **Browser Mode** (Playwright) for component tests; jsdom or happy-dom remain the common, faster default | O2 (Vitest) / O3 | - | vitest.dev/guide/browser/component-testing |
| 63 | Mock the network with MSW, not modules. Give each test a fresh `QueryClient` with `retry: false` | O2 / CC | - | TanStack testing guide; MSW |
| 64 | Cover flows with Playwright end-to-end tests | O3 CC | - | |

## 3. Contested points

| Topic | Side A | Side B | Recommendation (and basis) |
|---|---|---|---|
| **Linter: Oxlint vs ESLint** | Oxlint: the **Vite default template**, used by Vite, Vitest and TanStack Query. Native ports of rules-of-hooks, exhaustive-deps, **all React-Compiler rules**, jsx-a11y and react-refresh, plus type-aware rules (via `tsgolint`/`tsrs`) **that work with TS 7**. ESLint plugins (`@tanstack/eslint-plugin-query`) run as jsPlugins (alpha) [lab ok] | ESLint: what react.dev and Next.js document, the official `eslint-plugin-react-hooks`, typescript-eslint presets, the largest ecosystem. **Forces TS 6** until typescript-eslint ships TS 7.1 support; jsx-a11y lacks an ESLint 10 peer | **Oxlint** for Vite / TanStack / React Router apps: it is the owner's (Vite's) default and runs the same React rules [lab: identical findings]. **ESLint via `eslint-config-next`** in Next.js apps (the owner's default). Re-check when typescript-eslint supports TS 7 |
| **Formatter: Prettier vs Oxfmt vs Biome** | Prettier: what react.dev, typescript-eslint and React Router name; 210M/wk | Oxfmt (Next.js, Vite, TanStack and Vitest repos; 38M/wk; about 99% Prettier-identical output, built-in import and Tailwind sorting, reads `.editorconfig`). Biome: a Next.js and TanStack starter option | **Oxfmt** when on Oxlint (one toolchain, owner-repo practice). **Prettier** when on ESLint/Next. Never run two formatters |
| **React Compiler on by default** | React team: "We encourage everyone to start using React Compiler". It is stable at 1.0 | Vite template off for build speed; Next `reactCompiler: false` default; the Rust path is experimental | **On** (owner position), via Babel: `@rolldown/plugin-babel` + `reactCompilerPreset()` in Vite, `reactCompiler: true` in Next. Keep the compiler lint rules either way |
| TS 7 vs TS 6 | TS 7 is stable, about 10x faster, the Vite default | ESLint/typescript-eslint, Vue/Volar and some tools need the 6.0 API | TS 7 for `tsc` with Oxlint. With ESLint, alias `typescript` to `@typescript/typescript6` per the TS team's announcement |
| Folder structure | feature folders (Bulletproof) | route colocation (Next `app/`, TanStack file routes) | Routes stay thin in the router's folder and import from `src/features/*`. React and Next are explicitly unopinionated, so this is the most popular option, not the owner's |
| File naming | kebab-case (Bulletproof, shadcn, Next `app/` files are lowercase) | PascalCase.tsx (React docs examples, React Native) | kebab-case for web (matches shadcn and framework route files); state that it is popularity-based |
| Named vs default exports | named (lint-friendly, refactor-safe) | default required by Next `page.tsx`/`layout.tsx`, route modules and `lazy()` | Named everywhere except where the framework requires default |
| `use(Context)` vs `useContext` | `use` is newer and conditional | `useContext` is still fully supported and documented | Either works. Prefer `use` in new code only for consistency with `use(promise)`; low stakes |
| Type vs interface for props | `interface` (react.dev examples) | `type` (unions, consistency) | Follow typescript-eslint `consistent-type-definitions` default = **interface** (stylistic preset); `type` for unions |
| Jest vs Vitest | - | - | Vitest (O3 plus the Vite owner). Jest only for React Native |
| jsdom vs Vitest Browser Mode | jsdom/happy-dom: fast, ubiquitous | Browser Mode: Vitest's recommendation | jsdom for unit-level tests, Browser Mode or Playwright for components that depend on layout or focus |
| Husky + lint-staged vs lefthook | husky 56M/wk | lefthook 11M | husky + lint-staged (most adopted; Next.js repo) |

## 4. Tooling baseline (one owner per job)

### 4.1 Choice per job

| Job | Default choice | Package@version | Default in a starter? | Makes these prose rules unnecessary |
|---|---|---|---|---|
| Type check | `tsc` (TS 7) — `tsc -b` / `tsc --noEmit` | typescript@7.0.2 (`~6.0.3` aliased only if ESLint is used) | Vite (TS 7), Next/RR (TS 5) | props typing, null checks, unused locals |
| Lint (Vite/TanStack/RR app) | **Oxlint** with plugins `react`, `typescript`, `jsx-a11y`, `import`, `oxc`; type-aware via `tsrs`/`oxlint-tsgolint` | oxlint@1.98.0, tsrs (7.1.0-rc.5) or oxlint-tsgolint | Vite default | rules 3, 5, 17–20, 24, 28, 48, 50–51, 54–55 |
| Lint (Next.js app) | ESLint flat config: `eslint-config-next` (bundles react-hooks 7, jsx-a11y, typescript-eslint) | eslint@10, eslint-config-next@16.5.2 | Next default | same |
| Library rules | `@tanstack/eslint-plugin-query` (as an Oxlint jsPlugin or in ESLint), `eslint-plugin-testing-library` | 5.108.7, 7.16.3 | - | rules 40, 59–61 |
| Format | Oxfmt (with Oxlint) / Prettier (with ESLint) | oxfmt@0.83.0 / prettier@3.10.3 | none (Biome is a Next option) | all whitespace, quotes, import order, Tailwind class order |
| Editor | `.editorconfig` | - | used by the react, Vite and TanStack repos | indentation, EOL |
| Dead code / deps | **knip** | knip@6.56.2 | used by TanStack and Vitest | unused exports, files, dependencies |
| Hooks | husky + lint-staged (format + lint staged files only) | husky@9.1.7, lint-staged@17.7.0 | Next.js repo | "format before commit" |
| Tests | Vitest + Testing Library + user-event + MSW | vitest@5.1.2, @testing-library/react@16.3.3 | none | - |
| Compiler | babel-plugin-react-compiler via `@rolldown/plugin-babel` | 1.0.0 | off in all starters | rule 28 memo prose |
| Deps / security | Renovate or Dependabot + `npm audit` in CI | - | - | rule 58 |

### 4.2 Snippets (checked against the docs or run in the lab)

`.oxlintrc.json` (extends the Vite template; ran clean in the lab and caught 12 of 13 seeded mistakes):
```json
{
  "$schema": "./node_modules/oxlint/configuration_schema.json",
  "plugins": ["react", "typescript", "jsx-a11y", "import", "oxc"],
  "jsPlugins": ["@tanstack/eslint-plugin-query"],
  "categories": { "correctness": "error" },
  "options": { "typeAware": true },
  "rules": {
    "react/rules-of-hooks": "error",
    "react/exhaustive-deps": "error",
    "react/only-export-components": ["warn", { "allowConstantExport": true }],
    "react/no-danger": "error",
    "react/no-array-index-key": "warn",
    "typescript/no-explicit-any": "error",
    "typescript/no-floating-promises": "error",
    "typescript/no-misused-promises": "error",
    "@tanstack/query/exhaustive-deps": "error"
  }
}
```
Note: the compiler rules (`react/purity`, `refs`, `set-state-in-effect`, `static-components`, `immutability`, `globals`, `use-memo`, `incompatible-library`, `preserve-manual-memoization`, `error-boundaries`) are on through the `react` plugin plus the correctness category [lab: they fired as warnings with the bare Vite config and as errors with the config above].

ESLint flat config (create-vite's `--eslint` output plus a11y and type-checked rules; requires TS 6.0 and `--legacy-peer-deps` for jsx-a11y on ESLint 10) [lab ran]:
```js
import js from '@eslint/js'
import globals from 'globals'
import jsxA11y from 'eslint-plugin-jsx-a11y'
import reactHooks from 'eslint-plugin-react-hooks'
import reactRefresh from 'eslint-plugin-react-refresh'
import tseslint from 'typescript-eslint'
import { defineConfig, globalIgnores } from 'eslint/config'

export default defineConfig([
  globalIgnores(['dist']),
  {
    files: ['**/*.{ts,tsx}'],
    extends: [
      js.configs.recommended,
      tseslint.configs.recommendedTypeChecked, // strictTypeChecked when the team is fluent
      reactHooks.configs.flat.recommended,     // includes compiler rules since 7.0
      reactRefresh.configs.vite,
      jsxA11y.flatConfigs.recommended,
    ],
    languageOptions: { globals: globals.browser, parserOptions: { projectService: true } },
  },
])
```
Add `eslint-config-prettier` last when Prettier is used (react.dev, typescript-eslint).

`tsconfig.app.json` (Vite template plus TS-team `--init` strictness):
```jsonc
{
  "compilerOptions": {
    "target": "es2023", "lib": ["ES2023", "DOM"], "module": "esnext",
    "moduleResolution": "bundler", "types": ["vite/client"], "jsx": "react-jsx",
    "noEmit": true, "skipLibCheck": true, "allowImportingTsExtensions": true,
    "verbatimModuleSyntax": true, "moduleDetection": "force", "erasableSyntaxOnly": true,
    "strict": true, "noUncheckedIndexedAccess": true, "noUncheckedSideEffectImports": true,
    "noUnusedLocals": true, "noUnusedParameters": true, "noFallthroughCasesInSwitch": true,
    "paths": { "@/*": ["./src/*"] }
  },
  "include": ["src"]
}
```
`exactOptionalPropertyTypes` (in the TS 7 `--init`) clashes with many React typings. It is optional, so leave it off (contested). In TS 7, `types` defaults to `[]`, so list `vite/client`/`node` explicitly.

`.editorconfig` (Vite repo):
```ini
root = true
[*]
charset = utf-8
indent_style = space
indent_size = 2
end_of_line = lf
insert_final_newline = true
trim_trailing_whitespace = true
```
Oxfmt reads `indent_*`, `end_of_line`, `max_line_length` and `insert_final_newline` from it. Oxfmt defaults: printWidth 100, double quotes, semicolons, trailing commas "all". `.oxfmtrc.json`: `{ "$schema": "./node_modules/oxfmt/configuration_schema.json", "sortImports": {}, "sortTailwindcss": {} }`.

Vite + React Compiler (react.dev installation page):
```js
import { defineConfig } from 'vite'
import react, { reactCompilerPreset } from '@vitejs/plugin-react'
import babel from '@rolldown/plugin-babel'
export default defineConfig({ plugins: [react(), babel({ presets: [reactCompilerPreset()] })] })
```

`package.json` scripts (names from the starters and the oxfmt docs):
```json
{
  "dev": "vite", "build": "tsc -b && vite build", "preview": "vite preview",
  "typecheck": "tsc -b", "lint": "oxlint", "lint:fix": "oxlint --fix",
  "format": "oxfmt", "format:check": "oxfmt --check",
  "test": "vitest", "test:run": "vitest run", "knip": "knip",
  "prepare": "husky"
}
```
Pre-commit (`.husky/pre-commit`: `npx lint-staged`; lint-staged: `{"*": "oxfmt --no-error-on-unmatched-pattern", "*.{ts,tsx}": "oxlint --fix"}`). Keep `tsc` and tests out of the hook: they are whole-project checks and too slow, so they belong in CI.

**CI order:** install (frozen lockfile) → `format:check` → `lint` → `typecheck` → `knip` → `test:run` (with coverage) → `build` → e2e (Playwright) → `npm audit --omit=dev` / Renovate. Cheapest first; each tool owns one concern.

## 5. Mistakes LLMs make from old training data

1. They write `forwardRef` (deprecated; `ref` is a prop in 19) and `<Ctx.Provider>` (use `<Ctx value>`).
2. They add `useMemo`/`useCallback`/`memo` everywhere, ignoring the compiler.
3. They sync derived state with `useEffect(() => setX(f(y)), [y])`, which `set-state-in-effect` now errors on.
4. They fetch in `useEffect` with `useState` loading flags instead of TanStack Query, loaders or RSC, and without cleanup.
5. They suggest Create React App, `react-scripts`, `eslint-config-react-app`, `.eslintrc` (legacy) or `ReactDOM.render`. All are removed or legacy.
6. They use `React.FC`, `defaultProps` on function components (removed in 19), `propTypes` (ignored in 19), or `import React` just for JSX.
7. They use the `useFormState` name (it is `useActionState`) and miss that successful actions reset uncontrolled fields.
8. They call `use(fetch(...))` with a promise created in render.
9. They use React Query v4 syntax (`useQuery(['key'], fn)`, `cacheTime`, `isLoading` for first load, `onSuccess` on queries). v5 uses an object form, `gcTime`, `isPending`, and has no query callbacks.
10. They write a "useMount"/"useUpdateEffect" style lifecycle hook, or disable `exhaustive-deps`.
11. They use react-hook-form's `watch()` inside memo or compiled code (use `useWatch`).
12. They use Jest + `@testing-library/jest-dom` setups and `fireEvent`/`getByTestId` first, or wrap in `act()` manually.
13. They omit the Rules of React for Server Actions (no auth check inside the action) or leak secrets through `NEXT_PUBLIC_`/`VITE_` variables.
14. They assume ESLint + Prettier is the only setup, or tell users that typescript-eslint works with TS 7 (it does not yet).
15. They treat `useEffectEvent`, `<Activity>`, `<ViewTransition>` and Fragment refs as experimental (stable in 19.2/19.3), or invent `useEvent`.
16. They key lists by index or `Math.random()`, and put a number on the left of `&&`.

## 6. Existing agent skills

| Skill | Repo | Licence | Last update | Covers | Quality / verdict |
|---|---|---|---|---|---|
| `vercel-react-best-practices` | vercel-labs/agent-skills (36k stars) | MIT | 2026-12-11 | 70 performance rules in 8 impact-ranked categories (waterfalls, bundle, server, client fetch, re-render, rendering, JS, advanced), one file per rule with bad/good code; React 19 + Next.js | High quality, active. **Performance-only** and Next-leaning (recommends SWR, `next/dynamic`). Does not cover typing, testing, a11y or structure. **Install as a complement** |
| `vercel-composition-patterns` | same | MIT | 2026-12-11 | compound components, avoiding boolean props, `react19-no-forwardref`, context interface | Good, narrow. Optional |
| `react-view-transitions`, `web-design-guidelines` (UI/a11y review) | same | MIT | 2026-12 / 2026-11 | ViewTransition API; UI review against Vercel's Web Interface Guidelines | Useful for UI review; optional |
| TanStack Router/Start skills (17 SKILL.md: data-loading, search-params, type-safety, SSR, server-functions…) | TanStack/router `packages/*/skills` (shipped with the npm packages through TanStack Intent) | MIT | 2026-12 | owner-written, versioned with the library | **Install if TanStack Router/Start is used** (O2) |
| TanStack Query skills | none in TanStack/query yet | - | - | - | gap; use rules 39–40 |
| `react-doctor` | millionco/react-doctor (15k stars) | **Modified MIT: forbids use as AI training/eval data or as "input to any automated pipeline for training or improving any machine learning model" without permission** | 2026-12-14 | CLI scan (state/effects, perf, a11y, security), CI gate, agent skill that fetches a remote playbook at run time | Useful as a scanner. The licence and remote-fetched instructions make it a poor fit to vendor; at most use it as an optional CLI |
| React team | react/react and reactjs/react.dev only have **internal** contributor skills (`react-expert`, docs-writer, compiler-*) | - | - | none for app authors | no official app-author skill exists |
| Next.js | vercel/next.js `skills/` (next-performance, cache-components, bundle-optimizer…) + `create-next-app` writes `AGENTS.md` | MIT | 2026-12 | Next-specific | install only for Next apps |

**Verdict:** No owner-written, general "React + TS conventions" skill exists. Write a short own skill (rules in §2 plus the tooling baseline), and install `vercel-react-best-practices` (performance) and, when relevant, the TanStack Router/Start skills alongside it.

## 7. Could not verify

- TanStack Start's status: react.dev still says "Beta" but the package is 1.170. Not verified whether TanStack declared it stable.
- Whether `create-vite` with `react-compiler-ts` generates a Babel or a Rust compiler setup (the template is generated at run time; folder not found).
- Next.js's preselected linter: `create-next-app` defaults are `eslint: false, linter: 'eslint'`; the prompt preselects ESLint, but behaviour with `--yes` was not run.
- `eslint-plugin-jsx-a11y` ESLint 10 support beyond the peer range (it ran in the lab with `--legacy-peer-deps`).
- typescript-eslint's TS 7.1 release date (work in progress, PR #12803).
- tsrs stability: Oxc calls it a path "to a more stable release" with no alpha/beta label. `oxlint-tsgolint` is the conservative choice.
- State of React 2026 results were not found (only the 2025 survey). TkDodo's 2026 post was read only partially.
- Neither linter catches prop mutation (`props.items.push`), `forwardRef` use or `number && <jsx>` [lab]. These need prose rules or `@eslint-react`, which **failed to load under TS 7** (ts-api-utils needs the TS API) [lab].
