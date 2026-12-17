// Shared Prettier options for Vue and Nuxt: create-vue's defaults plus tabWidth. Prettier owns formatting; ESLint only lints.
/** @type {import('prettier').Config} */
export default {
  printWidth: 100,
  semi: false,
  singleQuote: true,
  tabWidth: 2,
  plugins: ['prettier-plugin-tailwindcss'],
  // The CSS file with `@import 'tailwindcss'`; the plugin reads the theme from it to sort classes.
  tailwindStylesheet: './app/assets/css/main.css',
}
