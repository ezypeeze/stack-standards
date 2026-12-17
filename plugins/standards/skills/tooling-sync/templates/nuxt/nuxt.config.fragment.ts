// The keys the tooling needs in nuxt.config.ts. Merge them into the repo's config;
// everything else in its nuxt.config stays. Never edit tsconfig.json by hand: extend it
// through `typescript.tsConfig` here.
export default defineNuxtConfig({
  modules: ['@nuxt/eslint', '@nuxt/ui'],

  // Nuxt UI turns on eslint-plugin-better-tailwindcss for the app's classes.
  ui: {
    eslint: {
      rules: {
        'no-unknown-classes': 'error',
        'no-conflicting-classes': 'error',
        'no-palette-colors': 'error',
      },
    },
  },

  eslint: {
    config: {
      // Prettier formats (decision: one formatter everywhere); eslint-config-prettier is last.
      stylistic: false,
      // Type-aware rules (floating promises, deprecated APIs).
      typescript: { tsconfigPath: './tsconfig.json' },
    },
  },

  // Paths are relative to .nuxt/. Nuxt already includes test/nuxt; unit tests and the
  // Vitest config join the node context, or type-aware ESLint cannot find them.
  typescript: {
    tsConfig: {
      compilerOptions: { noFallthroughCasesInSwitch: true },
    },
    nodeTsConfig: {
      include: ['../vitest.config.ts', '../test/unit/**/*'],
    },
  },
})
