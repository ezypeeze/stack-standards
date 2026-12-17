<script setup lang="ts">
const { data: products, status, error } = await useFetch('/api/products', { key: 'products:list' })

const sending = ref(false)
const toast = useToast()

const onContact = async (values: ContactInput) => {
  sending.value = true
  try {
    await $fetch('/api/contact', { body: values, method: 'POST' })
    toast.add({ title: 'Sent' })
  } finally {
    sending.value = false
  }
}

useSeoMeta({ title: 'Products' })
</script>

<template>
  <UContainer>
    <p v-if="status === 'pending'" class="text-muted">Loading…</p>
    <p v-else-if="error" role="alert" class="text-error">{{ error.message }}</p>
    <p v-else-if="!products?.length" class="text-muted">No products.</p>
    <div v-else class="grid gap-4 sm:grid-cols-2">
      <ProductCard v-for="product in products" :key="product.id" :product="product" />
    </div>
    <ContactForm :pending="sending" @submit="onContact" />
  </UContainer>
</template>
