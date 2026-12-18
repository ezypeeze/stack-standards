import { z } from 'zod'

const querySchema = z.object({
  page: z.coerce.number().int().min(1).default(1),
  q: z.string().trim().default(''),
})

export default defineEventHandler(async (event) => {
  const { page, q } = await getValidatedQuery(event, (query) => querySchema.parse(query))

  return productPageSchema.parse(await fetchCatalog(event, { page, q }))
})
