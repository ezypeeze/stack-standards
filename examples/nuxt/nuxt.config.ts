// The standard's settings come from the template, copied to layers/standards/nuxt.config.ts by the
// test script; Nuxt registers layers/* on its own.
export default defineNuxtConfig({
  modules: ['@nuxtjs/i18n', '@pinia/nuxt'],
  css: ['~/assets/css/main.css'],
  compatibilityDate: '2026-06-30',

  // Secrets only at the top level, empty here: NUXT_CATALOG_API_KEY and NUXT_CATALOG_BASE_URL set
  // them at runtime. runtimeConfig.public reaches the browser.
  runtimeConfig: {
    catalog: { apiKey: '', baseUrl: '' },
    public: { supportEmail: '' },
  },

  i18n: {
    defaultLocale: 'en',
    locales: [
      { code: 'en', file: 'en.json', language: 'en-GB' },
      { code: 'pt', file: 'pt.json', language: 'pt-PT' },
    ],
    strategy: 'prefix_except_default',
  },
})
