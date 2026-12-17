export default defineEventHandler(async (event) => {
  const input = await readValidatedBody(event, (body) => contactSchema.parse(body))

  return { received: input.email }
})
