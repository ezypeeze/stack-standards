<script setup lang="ts">
import type { NuxtError } from '#app'

const { error } = defineProps<{ error: NuxtError }>()

const { t } = useI18n()
const localePath = useLocalePath()

useSeoMeta({ title: () => `${String(error.status ?? 500)} · ${t('app.name')}` })
</script>

<template>
  <UApp>
    <UContainer class="flex flex-col items-start gap-4 py-16">
      <h1 class="text-2xl font-semibold">{{ error.status }}</h1>
      <p class="text-muted">{{ error.statusText }}</p>
      <UButton @click="clearError({ redirect: localePath('/') })">{{ t('app.backHome') }}</UButton>
    </UContainer>
  </UApp>
</template>
