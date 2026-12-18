<script setup lang="ts">
definePageMeta({ middleware: 'auth' })

const { t } = useI18n()
const { userName } = storeToRefs(useSessionStore())

useSeoMeta({ title: () => `${t('account.title')} · ${t('app.name')}` })
</script>

<template>
  <UContainer class="flex flex-col gap-4">
    <h1 class="text-2xl font-semibold">{{ t('account.title') }}</h1>
    <p>{{ t('account.greeting', { name: userName }) }}</p>
  </UContainer>
</template>
