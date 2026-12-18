<script setup lang="ts">
const { product } = defineProps<{ product: Product }>()

const { n } = useI18n()
</script>

<template>
  <UCard>
    <div class="flex items-center justify-between gap-4">
      <NuxtLinkLocale :to="`/products/${product.slug}`" class="font-medium text-highlighted">
        {{ product.name }}
      </NuxtLinkLocale>
      <span class="text-muted">{{ n(product.price, 'currency') }}</span>
    </div>
  </UCard>
</template>
