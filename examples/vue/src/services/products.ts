import { z } from 'zod'

const baseUrl = import.meta.env.VITE_API_BASE_URL ?? '/api'

const productSchema = z.strictObject({ id: z.string(), name: z.string(), price: z.number() })

const validationErrorSchema = z.strictObject({ errors: z.record(z.string(), z.string()) })

export type NewProduct = Omit<Product, 'id'>

export type Product = z.infer<typeof productSchema>

/** The API refused the input (422): one message per field name. */
export class ValidationError extends Error {
  constructor(readonly fields: Record<string, string>) {
    super('The API refused the input.')
  }
}

export const searchProducts = async (search: string, { signal }: { signal: AbortSignal }) => {
  const response = await fetch(`${baseUrl}/products?search=${encodeURIComponent(search)}`, {
    signal,
  })

  if (!response.ok) throw new Error(`Searching products failed: ${response.status}`)

  return z.array(productSchema).parse(await response.json())
}

export const createProduct = async (product: NewProduct) => {
  const response = await fetch(`${baseUrl}/products`, {
    body: JSON.stringify(product),
    headers: { 'Content-Type': 'application/json' },
    method: 'POST',
  })

  if (response.status === 422) {
    throw new ValidationError(validationErrorSchema.parse(await response.json()).errors)
  }

  if (!response.ok) throw new Error(`Creating a product failed: ${response.status}`)

  return productSchema.parse(await response.json())
}
