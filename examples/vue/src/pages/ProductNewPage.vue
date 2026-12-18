<script setup lang="ts">
import { computed, ref } from 'vue'
import { useI18n } from 'vue-i18n'
import { useRouter } from 'vue-router'

import ProductForm, { type ProductFormValues } from '@/components/ProductForm.vue'
import { useCreateProduct, ValidationError } from '@/composables/data/products'
import { usePageTitle } from '@/composables/usePageTitle'

const { t } = useI18n()
const router = useRouter()

usePageTitle(() => t('productNew.title'))

// The page owns the mutation and the navigation; the form only emits typed values.
const { error, isPending, mutate } = useCreateProduct()

const serverErrors = ref<Partial<Record<keyof ProductFormValues, string>>>()

const failed = computed(() => error.value !== null && !(error.value instanceof ValidationError))

const onSubmit = (values: ProductFormValues) => {
  serverErrors.value = undefined
  mutate(values, {
    onError: (cause) => {
      if (cause instanceof ValidationError) serverErrors.value = cause.fields
    },
    onSuccess: () => {
      void router.push({ name: 'products' })
    },
  })
}
</script>

<template>
  <section class="flex flex-col gap-4">
    <h1 class="text-2xl font-semibold">{{ t('productNew.title') }}</h1>
    <p v-if="failed" role="alert">{{ t('app.unexpectedError') }}</p>
    <ProductForm :pending="isPending" :server-errors="serverErrors" @submit="onSubmit" />
  </section>
</template>
