<script setup lang="ts">
import type { Form, FormError, FormSubmitEvent } from '@nuxt/ui'

const { pending, serverErrors = [] } = defineProps<{
  pending?: boolean
  serverErrors?: FormError[]
}>()

const emit = defineEmits<{ submit: [values: ContactInput] }>()

const { t } = useI18n()

// The draft is local to the form; the page owns the request.
const state = reactive<Partial<ContactInput>>({ email: '', message: '' })

const form = useTemplateRef<Form<typeof contactSchema>>('form')

// The page maps the API's 422 here.
watch(
  () => serverErrors,
  (errors) => form.value?.setErrors(errors),
)

const onSubmit = (event: FormSubmitEvent<ContactInput>) => {
  emit('submit', event.data)
}
</script>

<template>
  <UForm
    ref="form"
    :schema="contactSchema"
    :state="state"
    class="flex flex-col gap-4"
    @submit="onSubmit"
  >
    <UFormField :label="t('contact.email')" name="email">
      <template #error="{ error }">{{ error ? t(String(error)) : '' }}</template>
      <UInput v-model="state.email" type="email" class="w-full" />
    </UFormField>
    <UFormField :label="t('contact.message')" name="message">
      <template #error="{ error }">{{ error ? t(String(error)) : '' }}</template>
      <UTextarea v-model="state.message" class="w-full" />
    </UFormField>
    <UButton type="submit" :loading="pending" class="self-start">{{ t('contact.send') }}</UButton>
  </UForm>
</template>
