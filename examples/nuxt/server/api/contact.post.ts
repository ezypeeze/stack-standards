import { z } from 'zod'

export default defineEventHandler(async (event) => {
  const result = await readValidatedBody(event, (body) => contactSchema.safeParse(body))

  // 422 with one message key per field, which the form maps back onto its fields.
  if (!result.success) {
    throw createError({
      data: z.flattenError(result.error).fieldErrors,
      status: 422,
      statusText: 'Invalid input',
    })
  }

  return { received: true }
})
