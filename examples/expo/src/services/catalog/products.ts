import { z } from 'zod'

import type { ProductInput } from '@/schemas/product'

import { request } from './client'

const productSchema = z.object({ id: z.string(), name: z.string(), price: z.number() })

export type Product = z.infer<typeof productSchema>

export const searchProducts = (search: string, signal: AbortSignal) =>
  request(`/products?q=${encodeURIComponent(search)}`, z.array(productSchema), { signal })

export const getProduct = (id: string, signal: AbortSignal) =>
  request(`/products/${encodeURIComponent(id)}`, productSchema, { signal })

export const createProduct = (input: ProductInput) =>
  request('/products', productSchema, { body: JSON.stringify(input), method: 'POST' })
