<script setup lang="ts">
const { t } = useI18n()
const route = useRoute()
const localePath = useLocalePath()
const session = useSessionStore()

useSeoMeta({ title: () => `${t('signIn.title')} · ${t('app.name')}` })

// Only a path inside the app: a full URL here would be an open redirect.
const redirectTarget = () => {
  const { redirect } = route.query

  return typeof redirect === 'string' && redirect.startsWith('/') && !redirect.startsWith('//')
    ? redirect
    : localePath('/')
}

const onSignIn = async () => {
  await session.signIn()
  await navigateTo(redirectTarget())
}
</script>

<template>
  <UContainer class="flex flex-col gap-4">
    <h1 class="text-2xl font-semibold">{{ t('signIn.title') }}</h1>
    <UButton class="self-start" @click="onSignIn">{{ t('signIn.action') }}</UButton>
  </UContainer>
</template>
