import { useLocalSearchParams, useRouter } from 'expo-router'

import { ProductListScreen } from '@/components/product-list-screen'

// A thin route: read params, render one screen. The search lives in the route's params.
export default function ProductsRoute() {
  const router = useRouter()
  const { q = '' } = useLocalSearchParams<{ q?: string }>()

  return <ProductListScreen onSearchChange={search => router.setParams({ q: search })} search={q} />
}
