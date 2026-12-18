<script lang="ts">
import { z } from 'zod'

// Exported for the page and the tests; messages are i18n keys.
export const productFormSchema = z.strictObject({
  name: z.string().trim().min(1, { error: 'productForm.errors.nameRequired' }),
  price: z.number().positive({ error: 'productForm.errors.pricePositive' }),
})

export type ProductFormValues = z.infer<typeof productFormSchema>
</script>

<script setup lang="ts">
import { useForm } from '@tanstack/vue-form'
import { watch } from 'vue'
import { useI18n } from 'vue-i18n'

const { pending = false, serverErrors } = defineProps<{
  pending?: boolean
  serverErrors?: Partial<Record<keyof ProductFormValues, string>>
}>()

const emit = defineEmits<{ submit: [values: ProductFormValues] }>()

const { t } = useI18n()

const defaultValues: ProductFormValues = { name: '', price: 0 }

const form = useForm({
  defaultValues,
  onSubmit: ({ value }) => {
    emit('submit', productFormSchema.parse(value))
  },
  validators: { onChange: productFormSchema },
})

const fieldNames = ['name', 'price'] as const satisfies readonly (keyof ProductFormValues)[]

// The page maps the API's 422 here and clears it on the next submit.
watch(
  () => serverErrors,
  (errors) => {
    for (const name of fieldNames) {
      form.setFieldMeta(name, (meta) => ({
        ...meta,
        errorMap: { ...meta.errorMap, onServer: errors?.[name] },
      }))
    }
  },
)

const inputValue = (event: Event) => (event.target as HTMLInputElement).value

const inputNumber = (event: Event) => (event.target as HTMLInputElement).valueAsNumber

// Schema errors carry an i18n key; the API's messages come translated.
const errorText = (errors: readonly unknown[]) => {
  const [error] = errors

  if (typeof error === 'string') return error

  return error instanceof Object && 'message' in error ? t(String(error.message)) : ''
}
</script>

<template>
  <form class="flex flex-col gap-4" novalidate @submit.prevent="form.handleSubmit()">
    <form.Field name="name">
      <template #default="{ field }">
        <div class="flex flex-col gap-1">
          <label :for="field.name">{{ t('productForm.name') }}</label>
          <input
            :id="field.name"
            :name="field.name"
            :value="field.state.value"
            class="rounded border p-2"
            @blur="field.handleBlur"
            @input="field.handleChange(inputValue($event))"
          />
          <p v-if="field.state.meta.errors.length > 0" role="alert" class="text-red-700">
            {{ errorText(field.state.meta.errors) }}
          </p>
        </div>
      </template>
    </form.Field>
    <form.Field name="price">
      <template #default="{ field }">
        <div class="flex flex-col gap-1">
          <label :for="field.name">{{ t('productForm.price') }}</label>
          <input
            :id="field.name"
            :name="field.name"
            :value="field.state.value"
            type="number"
            step="0.01"
            class="rounded border p-2"
            @blur="field.handleBlur"
            @input="field.handleChange(inputNumber($event))"
          />
          <p v-if="field.state.meta.errors.length > 0" role="alert" class="text-red-700">
            {{ errorText(field.state.meta.errors) }}
          </p>
        </div>
      </template>
    </form.Field>
    <button type="submit" :disabled="pending" class="rounded bg-brand p-2 text-white">
      {{ pending ? t('productForm.saving') : t('productForm.save') }}
    </button>
  </form>
</template>
