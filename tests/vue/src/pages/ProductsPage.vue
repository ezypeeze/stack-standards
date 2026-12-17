<script setup lang="ts">
import { useQuery } from '@tanstack/vue-query'
import { computed } from 'vue'
import { useRoute, useRouter } from 'vue-router'

import ProductList from '@/components/ProductList.vue'
import { productsQuery } from '@/features/products/queries'

const route = useRoute()
const router = useRouter()
const search = computed(() => (typeof route.query.q === 'string' ? route.query.q : ''))

const { data, error, isPending } = useQuery(productsQuery(search))

const onSearch = (event: Event) => {
  const q = (event.target as HTMLInputElement).value
  void router.replace({ query: { ...route.query, q } })
}
</script>

<template>
  <section>
    <label class="flex flex-col gap-1">
      Search
      <input :value="search" type="search" class="rounded border p-2" @input="onSearch" />
    </label>
    <p v-if="error" role="alert">{{ error.message }}</p>
    <ProductList v-else :products="data ?? []" :loading="isPending" />
  </section>
</template>
