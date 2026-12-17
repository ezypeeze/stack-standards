<script setup lang="ts">
import type { FormSubmitEvent } from '@nuxt/ui'

const { pending } = defineProps<{ pending?: boolean }>()

const emit = defineEmits<{ submit: [values: ContactInput] }>()

const state = reactive<Partial<ContactInput>>({ email: '', message: '' })

const onSubmit = (event: FormSubmitEvent<ContactInput>) => {
  emit('submit', event.data)
}
</script>

<template>
  <UForm :schema="contactSchema" :state="state" class="flex flex-col gap-4" @submit="onSubmit">
    <UFormField label="Email" name="email">
      <UInput v-model="state.email" type="email" />
    </UFormField>
    <UFormField label="Message" name="message">
      <UTextarea v-model="state.message" />
    </UFormField>
    <UButton type="submit" :loading="pending">Send</UButton>
  </UForm>
</template>
