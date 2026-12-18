<script setup lang="ts">
const model = defineModel<string>({ required: true })

const { label } = defineProps<{ label: string }>()
</script>

<template>
  <label class="flex flex-col gap-1">
    {{ label }}
    <input v-model="model" type="search" class="rounded border p-2" />
  </label>
</template>
