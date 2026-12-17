import { mountSuspended } from '@nuxt/test-utils/runtime'
import { describe, expect, it } from 'vitest'

import ProductCard from '~/components/ProductCard.vue'

describe('ProductCard', () => {
  it('links to the product page', async () => {
    const wrapper = await mountSuspended(ProductCard, {
      props: { product: { id: 'p1', name: 'Lamp', slug: 'lamp' } },
    })

    expect(wrapper.get('a').attributes('href')).toBe('/products/lamp')
  })
})
