<script setup lang="ts">
defineSlots<{ default: () => unknown }>()

const session = useSessionStore()

// Store init once per request, its state carried to the client in the payload.
await callOnce('session', () => session.load())
</script>

<template>
  <div class="flex min-h-screen flex-col gap-6">
    <AppHeader />
    <main>
      <slot />
    </main>
  </div>
</template>
