import { z } from 'zod'

// Shared by app/ and server/: isomorphic, no Vue or Nitro imports.
export const productSchema = z.strictObject({
  id: z.string(),
  name: z.string(),
  price: z.number(),
  slug: z.string(),
  updatedAt: z.iso.datetime(),
})

export const productPageSchema = z.strictObject({
  hasMore: z.boolean(),
  items: z.array(productSchema),
})

export type Product = z.infer<typeof productSchema>
