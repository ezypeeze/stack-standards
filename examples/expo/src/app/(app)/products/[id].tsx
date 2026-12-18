import { useLocalSearchParams } from 'expo-router'

import { ProductScreen } from '@/components/product-screen'

export { RouteError as ErrorBoundary } from '@/components/route-error'

export default function ProductRoute() {
  const { id } = useLocalSearchParams<'/products/[id]'>()

  return <ProductScreen id={id} key={id} />
}
