import { getLocales } from 'expo-localization'
import { I18n } from 'i18n-js'

import en from './locales/en.json'
import pt from './locales/pt.json'

// expo-localization with i18n-js, as in Expo's localization guide; every locale has every key.
const i18n = new I18n({ en, pt })

i18n.defaultLocale = 'en'
i18n.enableFallback = true
i18n.locale = getLocales()[0]?.languageCode ?? 'en'

export const t: I18n['t'] = (scope, options) => i18n.t(scope, options)

export const formatPrice = (value: number) =>
  new Intl.NumberFormat(i18n.locale, { currency: 'EUR', style: 'currency' }).format(value)
