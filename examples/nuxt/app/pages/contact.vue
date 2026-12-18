<script setup lang="ts">
import type { FormError } from '@nuxt/ui'

import { z } from 'zod'

const { t } = useI18n()
const toast = useToast()
const { supportEmail } = useRuntimeConfig().public

useSeoMeta({ title: () => `${t('contact.title')} · ${t('app.name')}` })

// The API's 422 body, parsed rather than cast.
const invalidSchema = z.object({
  data: z.object({ data: z.record(z.string(), z.array(z.string())) }),
  statusCode: z.literal(422),
})

const sending = ref(false)
const serverErrors = ref<FormError[]>()

// The page owns the request, the toast and the 422 mapping; bare $fetch only in a handler.
const onContact = async (values: ContactInput) => {
  sending.value = true
  serverErrors.value = undefined

  try {
    await $fetch('/api/contact', { body: values, method: 'POST' })
    toast.add({ color: 'success', title: t('contact.sent') })
  } catch (error) {
    const invalid = invalidSchema.safeParse(error)

    if (invalid.success) {
      serverErrors.value = Object.entries(invalid.data.data.data).map(([name, [message = '']]) => ({
        message,
        name,
      }))
    } else {
      toast.add({ color: 'error', title: t('app.unexpectedError') })
    }
  } finally {
    sending.value = false
  }
}
</script>

<template>
  <UContainer class="flex flex-col gap-4">
    <h1 class="text-2xl font-semibold">{{ t('contact.title') }}</h1>
    <ContactForm :pending="sending" :server-errors="serverErrors" @submit="onContact" />
    <p v-if="supportEmail" class="text-muted">
      {{ t('contact.support', { email: supportEmail }) }}
    </p>
  </UContainer>
</template>
