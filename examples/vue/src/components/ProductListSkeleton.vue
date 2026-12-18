<script setup lang="ts">
const rows = 3
</script>

<template>
  <ul aria-busy="true" class="flex flex-col gap-2">
    <li v-for="row in rows" :key="row" class="h-10 animate-pulse rounded border bg-gray-100" />
  </ul>
</template>
