<script setup lang="ts">
import { useQuery } from '@tanstack/vue-query'
import { computed } from 'vue'
import { useI18n } from 'vue-i18n'
import { RouterLink, useRoute, useRouter } from 'vue-router'

import BaseSearchInput from '@/components/BaseSearchInput.vue'
import ProductList from '@/components/ProductList.vue'
import ProductListSkeleton from '@/components/ProductListSkeleton.vue'
import { productsQuery } from '@/composables/data/products'
import { usePageTitle } from '@/composables/usePageTitle'

const { t } = useI18n()
const route = useRoute()
const router = useRouter()

usePageTitle(() => t('products.title'))

// Shareable view state lives in the URL: the search survives a reload and a shared link.
const search = computed({
  get: () => (typeof route.query.q === 'string' ? route.query.q : ''),
  set: (q) => void router.replace({ query: { ...route.query, q: q || undefined } }),
})

const { data, status } = useQuery(productsQuery(search))

const isEmpty = computed(() => data.value?.length === 0)
</script>

<template>
  <section class="flex flex-col gap-4">
    <div class="flex items-end justify-between gap-4">
      <h1 class="text-2xl font-semibold">{{ t('products.title') }}</h1>
      <RouterLink :to="{ name: 'product-new' }" class="text-brand underline">
        {{ t('products.new') }}
      </RouterLink>
    </div>
    <BaseSearchInput v-model="search" :label="t('products.search')" />
    <ProductListSkeleton v-if="status === 'pending'" />
    <p v-else-if="status === 'error'" role="alert">{{ t('products.error') }}</p>
    <p v-else-if="isEmpty">{{ t('products.empty') }}</p>
    <ProductList v-else-if="data" :products="data" />
  </section>
</template>
