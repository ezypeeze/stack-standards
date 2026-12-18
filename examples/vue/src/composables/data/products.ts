import type { MaybeRefOrGetter } from 'vue'

import { queryOptions, useMutation, useQueryClient } from '@tanstack/vue-query'
import { toValue } from 'vue'

import { createProduct, searchProducts } from '@/services/products'

export type { Product } from '@/services/products'
export { ValidationError } from '@/services/products'

// One root key: every list query starts with it, every mutation invalidates it.
const productKeys = { all: ['products'] as const }

/**
 * Query options for the product search; the search is part of the key as a ref or getter.
 * @param search - The search term, as a value, ref or getter.
 * @returns The options to pass to useQuery.
 */
export const productsQuery = (search: MaybeRefOrGetter<string>) =>
  queryOptions({
    queryFn: ({ signal }) => searchProducts(toValue(search), { signal }),
    queryKey: [...productKeys.all, 'search', search],
  })

/**
 * Creates a product and invalidates every product list.
 * @returns The mutation.
 */
export const useCreateProduct = () => {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: createProduct,
    onSuccess: () => queryClient.invalidateQueries({ queryKey: productKeys.all }),
  })
}
