<script setup lang="ts">
const { t } = useI18n()
const route = useRoute()
const router = useRouter()

useSeoMeta({ title: () => `${t('products.title')} · ${t('app.name')}` })

// Shareable view state lives in the URL query.
const search = computed({
  get: () => (typeof route.query.q === 'string' ? route.query.q : ''),
  set: (q) => void router.replace({ query: { ...route.query, q: q || undefined } }),
})

// An infinite list: one request per page, keyed on every input; page 1 comes from SSR and later
// pages are appended to a local list.
const page = ref(1)
const products = ref<Product[]>([])

const { data, status } = await useApiFetch('/api/products', {
  key: () => `products:${search.value}:${String(page.value)}`,
  query: { page, q: search },
})

watch(
  data,
  (result) => {
    if (!result) return

    products.value = page.value === 1 ? result.items : [...products.value, ...result.items]
  },
  { immediate: true },
)

watch(search, () => {
  page.value = 1
})

const isFirstLoad = computed(() => status.value === 'pending' && products.value.length === 0)

const loadMore = () => {
  page.value++
}
</script>

<template>
  <UContainer class="flex flex-col gap-4">
    <h1 class="text-2xl font-semibold">{{ t('products.title') }}</h1>
    <UFormField :label="t('products.search')" name="q">
      <UInput v-model="search" type="search" class="w-full" />
    </UFormField>
    <div v-if="isFirstLoad" class="grid gap-4 sm:grid-cols-2">
      <ProductCardSkeleton v-for="row in 4" :key="row" />
    </div>
    <p v-else-if="status === 'error'" role="alert" class="text-error">{{ t('products.error') }}</p>
    <p v-else-if="products.length === 0" class="text-muted">{{ t('products.empty') }}</p>
    <div v-else class="flex flex-col gap-4">
      <div class="grid gap-4 sm:grid-cols-2">
        <ProductCard v-for="product in products" :key="product.id" :product="product" />
      </div>
      <UButton
        v-if="data?.hasMore"
        :loading="status === 'pending'"
        class="self-start"
        @click="loadMore"
      >
        {{ t('products.loadMore') }}
      </UButton>
    </div>
  </UContainer>
</template>
