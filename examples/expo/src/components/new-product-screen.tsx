import { useRouter } from 'expo-router'

import { useCreateProduct } from '@/hooks/use-products'
import { t } from '@/i18n'
import type { ProductInput } from '@/schemas/product'

import { ProductForm } from './product-form'

export const NewProductScreen = () => {
  const router = useRouter()
  const createProduct = useCreateProduct()

  // Navigating after a save is event-driven: it belongs in the handler, not in an effect.
  const onSubmit = (values: ProductInput) => {
    createProduct.mutate(values, {
      onSuccess: product => router.replace({ params: { id: product.id }, pathname: '/products/[id]' }),
    })
  }

  return (
    <ProductForm
      error={createProduct.isError ? t('app.unexpectedError') : undefined}
      onSubmit={onSubmit}
      pending={createProduct.isPending}
    />
  )
}
