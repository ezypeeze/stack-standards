import { z } from 'zod'

export const contactSchema = z.strictObject({
  email: z.email({ error: 'Enter a valid email' }),
  message: z.string().min(10, { error: 'Write at least 10 characters' }),
})

export type ContactInput = z.infer<typeof contactSchema>
