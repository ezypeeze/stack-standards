<script setup lang="ts">
import { storeToRefs } from 'pinia'
import { useI18n } from 'vue-i18n'
import { RouterLink } from 'vue-router'

import { useSessionStore } from '@/stores/session'

const { t } = useI18n()
const session = useSessionStore()
const { userName } = storeToRefs(session)
</script>

<template>
  <header class="flex items-center justify-between gap-4">
    <nav :aria-label="t('app.nav')">
      <RouterLink :to="{ name: 'products' }" class="font-semibold text-brand">
        {{ t('app.name') }}
      </RouterLink>
    </nav>
    <div v-if="userName" class="flex items-center gap-2">
      <span>{{ userName }}</span>
      <button
        type="button"
        :aria-label="t('app.signOut')"
        class="rounded p-1"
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
      </button>
    </div>
  </header>
</template>
