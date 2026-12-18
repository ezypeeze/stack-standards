import { queryOptions, useMutation, useQueryClient } from '@tanstack/react-query'

import { createProduct, getProduct, searchProducts } from '@/services/catalog/products'

// Every value a request uses is in its key.
const productKeys = {
  all: ['products'] as const,
  detail: (id: string) => [...productKeys.all, 'detail', id] as const,
  list: (search: string) => [...productKeys.all, 'list', search] as const,
}

export const productsQuery = (search: string) =>
  queryOptions({
    queryFn: ({ signal }) => searchProducts(search, signal),
    queryKey: productKeys.list(search),
  })

export const productQuery = (id: string) =>
  queryOptions({
    queryFn: ({ signal }) => getProduct(id, signal),
    queryKey: productKeys.detail(id),
  })

export const useCreateProduct = () => {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: createProduct,
    onSuccess: () => queryClient.invalidateQueries({ queryKey: productKeys.all }),
  })
}
