import { mount } from '@vue/test-utils'
import { describe, expect, it } from 'vitest'

import ProductList from '../ProductList.vue'

describe('ProductList', () => {
  it('emits select with the product id', async () => {
    const wrapper = mount(ProductList, { props: { products: [{ id: 'p1', name: 'Lamp' }] } })

    await wrapper.get('button').trigger('click')

    expect(wrapper.emitted('select')).toEqual([['p1']])
  })
})
