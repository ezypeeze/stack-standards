import { mount } from '@vue/test-utils'
import { describe, expect, it } from 'vitest'

import { i18n } from '@/i18n'

import ProductList from '../ProductList.vue'

describe('ProductList', () => {
  it('shows each product with its price', () => {
    const wrapper = mount(ProductList, {
      global: { plugins: [i18n] },
      props: { products: [{ id: 'p1', name: 'Lamp', price: 12.5 }] },
    })

    expect(wrapper.text()).toContain('Lamp')
    expect(wrapper.text()).toContain('€12.50')
  })
})
