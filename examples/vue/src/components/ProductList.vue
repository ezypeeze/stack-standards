<script setup lang="ts">
import { useI18n } from 'vue-i18n'

import type { Product } from '@/composables/data/products'

const { products } = defineProps<{ products: Product[] }>()

const { n } = useI18n()
</script>

<template>
  <ul class="flex flex-col gap-2">
    <li
      v-for="product in products"
      :key="product.id"
      class="flex justify-between rounded border p-2"
    >
      <span>{{ product.name }}</span>
      <span>{{ n(product.price, 'currency') }}</span>
    </li>
  </ul>
</template>
