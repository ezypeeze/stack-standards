<script setup lang="ts">
import { RouterView } from 'vue-router'

import AppHeader from '@/components/AppHeader.vue'
</script>

<template>
  <div class="mx-auto flex max-w-3xl flex-col gap-6 p-4">
    <AppHeader />
    <main>
      <RouterView />
    </main>
  </div>
</template>
