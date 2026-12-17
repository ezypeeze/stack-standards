import type { MaybeRefOrGetter } from 'vue'

import { queryOptions } from '@tanstack/vue-query'
import { toValue } from 'vue'

export type Product = { id: string; name: string }

const fetchProducts = async (search: string, signal: AbortSignal): Promise<Product[]> => {
  const response = await fetch(`/api/products?search=${encodeURIComponent(search)}`, { signal })
  if (!response.ok) throw new Error(`Products failed: ${response.status}`)
  return (await response.json()) as Product[]
}

/**
 * Query options for the product list.
 * @param search - The search term, as a value, ref or getter.
 * @returns The options to pass to useQuery.
 */
export const productsQuery = (search: MaybeRefOrGetter<string>) =>
  queryOptions({
    queryFn: ({ signal }) => fetchProducts(toValue(search), signal),
    queryKey: ['products', 'list', search],
  })
