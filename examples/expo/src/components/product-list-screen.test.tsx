import { QueryClient, QueryClientProvider } from '@tanstack/react-query'
import { fireEvent, render, screen } from '@testing-library/react-native'

import { searchProducts } from '@/services/catalog/products'

import { ProductListScreen } from './product-list-screen'

jest.mock('@/services/catalog/products')

const searchProductsMock = jest.mocked(searchProducts)

// A fresh client per test, without retries, so an error shows at once; cleared after, so no timer outlives it.
let queryClient: QueryClient

beforeEach(() => {
  searchProductsMock.mockReset()
  queryClient = new QueryClient({ defaultOptions: { queries: { retry: false } } })
})

afterEach(() => {
  queryClient.clear()
})

const renderScreen = () =>
  render(
    <QueryClientProvider client={queryClient}>
      <ProductListScreen onSearchChange={jest.fn()} search="lamp" />
    </QueryClientProvider>,
  )

test('shows the empty state', async () => {
  searchProductsMock.mockResolvedValue([])
  await renderScreen()

  expect(await screen.findByText('No products match your search.')).toBeOnTheScreen()
})

test('shows the error with a retry that refetches', async () => {
  searchProductsMock.mockRejectedValueOnce(new Error('offline')).mockResolvedValue([])
  await renderScreen()

  await fireEvent.press(await screen.findByRole('button', { name: 'Try again' }))

  expect(await screen.findByText('No products match your search.')).toBeOnTheScreen()
  expect(searchProductsMock).toHaveBeenCalledTimes(2)
})
