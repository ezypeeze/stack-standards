import { z } from 'zod'

const paramsSchema = z.strictObject({ slug: z.string().regex(/^[a-z0-9-]+$/) })

export default defineEventHandler(async (event) => {
  const { slug } = await getValidatedRouterParams(event, (params) => paramsSchema.parse(params))

  const [product] = productPageSchema.parse(await fetchCatalog(event, { slug })).items

  if (!product) throw createError({ status: 404, statusText: 'Product not found' })

  return product
})
