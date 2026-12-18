<script setup lang="ts">
const { slug } = defineProps<{ slug: string }>()

const { t } = useI18n()

// localStorage exists only in the browser: read it after mount, never at setup.
const count = ref(0)

onMounted(() => {
  const key = `viewed:${slug}`
  count.value = Number(localStorage.getItem(key) ?? '0') + 1
  localStorage.setItem(key, String(count.value))
})
</script>

<template>
  <section class="flex h-16 flex-col gap-1">
    <h2 class="font-medium">{{ t('recentlyViewed.title') }}</h2>
    <p class="text-muted">{{ t('recentlyViewed.count', { count }) }}</p>
  </section>
</template>
