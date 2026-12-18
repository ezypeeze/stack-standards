import { z } from 'zod'

// One schema for the form and the API route; messages are i18n keys.
export const contactSchema = z.strictObject({
  email: z.email({ error: 'contact.errors.email' }),
  message: z.string().trim().min(10, { error: 'contact.errors.message' }),
})

export type ContactInput = z.infer<typeof contactSchema>
