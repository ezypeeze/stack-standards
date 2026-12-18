import { mountSuspended } from '@nuxt/test-utils/runtime'
import { describe, expect, it } from 'vitest'

import ProductCard from '~/components/ProductCard.vue'

describe('ProductCard', () => {
  it('links to the product page and shows the price', async () => {
    const wrapper = await mountSuspended(ProductCard, {
      props: {
        product: {
          id: 'p1',
          name: 'Lamp',
          price: 12.5,
          slug: 'lamp',
          updatedAt: '2026-12-01T10:00:00Z',
        },
      },
    })

    expect(wrapper.get('a').attributes('href')).toBe('/products/lamp')
    expect(wrapper.text()).toContain('€12.50')
  })
})
