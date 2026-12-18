import { productInputSchema } from './product'

test('turns the typed price into a number', () => {
  expect(productInputSchema.parse({ name: ' Lamp ', price: '12.50' })).toEqual({ name: 'Lamp', price: 12.5 })
})

test('rejects a price with three decimals, with its i18n key', () => {
  const result = productInputSchema.safeParse({ name: 'Lamp', price: '1.234' })

  expect(result.error?.issues[0]?.message).toBe('products.errors.price')
})
