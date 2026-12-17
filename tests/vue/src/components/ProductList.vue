<script setup lang="ts">
import type { Product } from '@/features/products/queries'

const { products, loading = false } = defineProps<{ products: Product[]; loading?: boolean }>()

const emit = defineEmits<{ select: [id: string] }>()
</script>

<template>
  <p v-if="loading" class="text-brand">Loading…</p>
  <p v-else-if="products.length === 0">No products.</p>
  <ul v-else class="flex flex-col gap-2">
    <li v-for="product in products" :key="product.id">
      <button type="button" class="text-brand underline" @click="emit('select', product.id)">
        {{ product.name }}
      </button>
    </li>
  </ul>
</template>
