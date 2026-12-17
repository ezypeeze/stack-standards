// @ts-check
// ESLint config for Nuxt apps: @nuxt/eslint (see nuxt.config.fragment.ts: stylistic off,
// type-aware rules on), a11y, the standard's Vue rules and Prettier last.
// `nuxt prepare` (postinstall) must run before ESLint: it writes .nuxt/eslint.config.mjs.
// The ESLint cache does not see tsconfig changes: delete .eslintcache after changing them.
import skipFormatting from 'eslint-config-prettier/flat'
import pluginPerfectionist from 'eslint-plugin-perfectionist'
import pluginVueA11y from 'eslint-plugin-vuejs-accessibility'

import withNuxt from './.nuxt/eslint.config.mjs'

export default withNuxt(
  ...pluginVueA11y.configs['flat/recommended'],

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
      'vue/require-explicit-slots': 'error',
      // A label may wrap its control or point at it with for/id; the default demands both.
      'vuejs-accessibility/label-has-for': ['error', { required: { some: ['nesting', 'id'] } }],
    },
  },

  {
    name: 'standards/app-boundary',
    files: ['app/**', 'src/app/**'],
    rules: {
      'no-restricted-imports': [
        'error',
        {
          paths: [
            {
              name: '@tanstack/vue-query',
              message: 'Nuxt apps fetch with useFetch/useAsyncData only: one cache per app.',
            },
          ],
          patterns: [
            {
              group: ['**/server/**', '~~/server/**', '#server/**'],
              message: 'Server code holds secrets; call it through a /api route instead.',
            },
          ],
        },
      ],
      'no-restricted-syntax': [
        'error',
        {
          selector: "MemberExpression[object.name='process'][property.name='env']",
          message: 'Read configuration with useRuntimeConfig(), never process.env in the app.',
        },
      ],
    },
  },

  {
    name: 'standards/style',
    plugins: { perfectionist: pluginPerfectionist },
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
          internalPattern: ['^~/.*', '^~~/.*', '^#.*'],
          newlinesBetween: 1,
          order: 'asc',
          type: 'natural',
        },
      ],
    },
  },

  skipFormatting,
)
