import { createI18n } from 'vue-i18n'

import en from './locales/en.json'
import pt from './locales/pt.json'

// Every user-facing string is a key here, in every locale file.
export const i18n = createI18n<[typeof en], 'en' | 'pt'>({
  fallbackLocale: 'en',
  legacy: false,
  locale: 'en',
  messages: { en, pt },
  numberFormats: {
    en: { currency: { currency: 'EUR', style: 'currency' } },
    pt: { currency: { currency: 'EUR', style: 'currency' } },
  },
})
