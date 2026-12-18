<script setup lang="ts">
import { useI18n } from 'vue-i18n'
import { useRoute, useRouter } from 'vue-router'

import { usePageTitle } from '@/composables/usePageTitle'
import { useSessionStore } from '@/stores/session'

const { t } = useI18n()
const route = useRoute()
const router = useRouter()
const session = useSessionStore()

usePageTitle(() => t('signIn.title'))

// Only a path inside the app: a full URL here would be an open redirect.
const redirectTarget = () => {
  const { redirect } = route.query

  return typeof redirect === 'string' && redirect.startsWith('/') && !redirect.startsWith('//')
    ? redirect
    : { name: 'products' }
}

const onSignIn = async () => {
  session.signIn('Demo')
  await router.replace(redirectTarget())
}
</script>

<template>
  <section class="flex flex-col gap-4">
    <h1 class="text-2xl font-semibold">{{ t('signIn.title') }}</h1>
    <button type="button" class="self-start rounded bg-brand p-2 text-white" @click="onSignIn">
      {{ t('signIn.action') }}
    </button>
  </section>
</template>
