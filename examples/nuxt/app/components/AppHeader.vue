<script setup lang="ts">
const { t } = useI18n()
const session = useSessionStore()
const { userName } = storeToRefs(session)
</script>

<template>
  <header class="border-b border-default">
    <UContainer class="flex items-center justify-between gap-4 py-3">
      <nav :aria-label="t('app.nav')" class="flex items-center gap-4">
        <NuxtLinkLocale to="/" class="font-semibold text-primary">{{
          t('app.name')
        }}</NuxtLinkLocale>
        <NuxtLinkLocale to="/contact" class="text-muted">{{ t('app.contact') }}</NuxtLinkLocale>
        <NuxtLinkLocale to="/account" class="text-muted">{{ t('app.account') }}</NuxtLinkLocale>
      </nav>
      <div v-if="userName" class="flex items-center gap-2">
        <span class="text-muted">{{ userName }}</span>
        <UButton
          color="neutral"
          variant="ghost"
          :aria-label="t('app.signOut')"
          @click="session.signOut()"
        >
          <svg aria-hidden="true" viewBox="0 0 24 24" class="size-5">
            <path
              d="M15 12H3m12 0-4-4m4 4-4 4m6-12h3v16h-3"
              fill="none"
              stroke="currentColor"
              stroke-width="2"
            />
          </svg>
        </UButton>
      </div>
    </UContainer>
  </header>
</template>
