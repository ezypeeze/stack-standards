<script setup lang="ts">
const { product } = defineProps<{ product: Product }>()
</script>

<template>
  <UCard>
    <NuxtLink :to="`/products/${product.slug}`" class="font-medium text-highlighted">
      {{ product.name }}
    </NuxtLink>
  </UCard>
</template>
