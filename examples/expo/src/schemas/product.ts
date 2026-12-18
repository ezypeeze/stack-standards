import { z } from 'zod'

// The form's schema: what the user types (strings) in, what the API takes out. Messages are i18n keys.
export const productInputSchema = z.object({
  name: z.string().trim().min(2, { error: 'products.errors.name' }).max(60, { error: 'products.errors.name' }),
  price: z
    .string()
    .trim()
    .regex(/^\d+(\.\d{1,2})?$/, { error: 'products.errors.price' })
    .transform(Number),
})

export type ProductInput = z.output<typeof productInputSchema>
