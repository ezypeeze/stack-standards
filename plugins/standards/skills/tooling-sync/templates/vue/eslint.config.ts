// ESLint config for Vue SPAs: create-vue's shape with eslint-plugin-vue flat/recommended,
// type-aware typescript-eslint, a11y, TanStack Query and Tailwind correctness.
// Prettier formats; eslint-config-prettier stays last so no rule fights it.
import pluginQuery from '@tanstack/eslint-plugin-query'
import pluginVitest from '@vitest/eslint-plugin'
import { defineConfigWithVueTs, vueTsConfigs } from '@vue/eslint-config-typescript'
import skipFormatting from 'eslint-config-prettier/flat'
import pluginTailwind from 'eslint-plugin-better-tailwindcss'
import pluginPerfectionist from 'eslint-plugin-perfectionist'
import pluginVue from 'eslint-plugin-vue'
import pluginVueA11y from 'eslint-plugin-vuejs-accessibility'
import { globalIgnores } from 'eslint/config'

export default defineConfigWithVueTs(
  { name: 'app/files-to-lint', files: ['**/*.{vue,ts,mts,tsx}'] },
  globalIgnores(['**/dist/**', '**/dist-ssr/**', '**/coverage/**']),

  ...pluginVue.configs['flat/recommended'],
  vueTsConfigs.recommendedTypeChecked,
  ...pluginVueA11y.configs['flat/recommended'],
  ...pluginQuery.configs['flat/recommended-strict'],
  {
    ...pluginTailwind.configs.correctness,
    files: ['src/**/*.vue'],
    // Same file as prettier.config.mjs `tailwindStylesheet`.
    settings: { 'better-tailwindcss': { entryPoint: 'src/main.css' } },
  },

  {
    name: 'standards/vue',
    files: ['**/*.vue'],
    rules: {
      'vue/block-lang': ['error', { script: { lang: 'ts' } }],
      'vue/block-order': ['error', { order: ['script', 'template', 'style'] }],
      'vue/component-api-style': ['error', ['script-setup']],
      'vue/component-name-in-template-casing': ['error', 'PascalCase'],
      'vue/define-emits-declaration': ['error', 'type-literal'],
      'vue/define-macros-order': [
        'error',
        {
          order: ['defineOptions', 'defineModel', 'defineProps', 'defineEmits', 'defineSlots'],
          defineExposeLast: true,
        },
      ],
      'vue/define-props-declaration': ['error', 'type-based'],
      'vue/define-props-destructuring': 'error',
      'vue/html-button-has-type': 'error',
      'vue/no-import-compiler-macros': 'error',
      'vue/no-ref-object-reactivity-loss': 'error',
      'vue/no-setup-props-reactivity-loss': 'error',
      'vue/no-template-target-blank': 'error',
      'vue/no-unused-emit-declarations': 'error',
      'vue/no-unused-refs': 'error',
      'vue/no-v-html': 'error',
      'vue/prefer-use-template-ref': 'error',
      'vue/require-default-prop': 'off',
      'vue/require-explicit-slots': 'error',
      // A label may wrap its control or point at it with for/id; the default demands both.
      'vuejs-accessibility/label-has-for': ['error', { required: { some: ['nesting', 'id'] } }],
    },
  },

  {
    name: 'standards/style',
    rules: {
      'func-style': ['error', 'expression'],
      'perfectionist/sort-imports': [
        'error',
        {
          groups: [
            'type-import',
            ['value-builtin', 'value-external'],
            'type-internal',
            'value-internal',
            ['type-parent', 'type-sibling', 'type-index'],
            ['value-parent', 'value-sibling', 'value-index'],
            'side-effect',
            'style',
            'unknown',
          ],
          // Add the repo's own aliases (for example '^@components') here.
          internalPattern: ['^@/.*'],
          newlinesBetween: 1,
          order: 'asc',
          type: 'natural',
        },
      ],
    },
    plugins: { perfectionist: pluginPerfectionist },
  },

  {
    ...pluginVitest.configs.recommended,
    files: ['src/**/__tests__/*', '**/*.{spec,test}.ts', 'tests/**'],
  },

  skipFormatting,
)
