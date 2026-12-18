<script setup lang="ts">
const { locale, n, t } = useI18n()
const route = useRoute()

const slug = computed(() => String(route.params.slug))

const { data: product, error } = await useApiFetch(() => `/api/products/${slug.value}`, {
  key: () => `product:${slug.value}`,
})

// A missing product is a fatal page error, rendered by error.vue.
if (error.value?.status === 404) {
  throw createError({ fatal: true, status: 404, statusText: 'Not Found' })
}

useSeoMeta({ title: () => `${product.value?.name ?? t('products.title')} · ${t('app.name')}` })
</script>

<template>
  <UContainer class="flex flex-col gap-4">
    <p v-if="error" role="alert" class="text-error">{{ t('products.error') }}</p>
    <article v-else-if="product" class="flex flex-col gap-2">
      <h1 class="text-2xl font-semibold">{{ product.name }}</h1>
      <p>{{ n(product.price, 'currency') }}</p>
      <p class="text-muted">
        {{ t('products.updated') }}
        <NuxtTime
          :datetime="product.updatedAt"
          :locale="locale"
          year="numeric"
          month="long"
          day="numeric"
        />
      </p>
      <!-- A local error stays here; the fallback keeps the size, so nothing shifts on hydration. -->
      <NuxtErrorBoundary>
        <ClientOnly>
          <RecentlyViewed :slug="product.slug" />
          <template #fallback>
            <div class="flex h-16 flex-col gap-1" />
          </template>
        </ClientOnly>
        <template #error>
          <p role="alert" class="text-error">{{ t('app.unexpectedError') }}</p>
        </template>
      </NuxtErrorBoundary>
    </article>
  </UContainer>
</template>
