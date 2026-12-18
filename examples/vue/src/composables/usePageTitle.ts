import type { MaybeRefOrGetter } from 'vue'

import { useHead } from '@unhead/vue'
import { computed, toValue } from 'vue'
import { useI18n } from 'vue-i18n'

/**
 * Sets the document title to the page's title followed by the app's name.
 * @param title - The page's title, as a value, ref or getter.
 */
export const usePageTitle = (title: MaybeRefOrGetter<string>) => {
  const { t } = useI18n()

  useHead({ title: computed(() => `${toValue(title)} · ${t('app.name')}`) })
}
