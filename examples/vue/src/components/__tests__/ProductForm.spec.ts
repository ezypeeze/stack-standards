import { flushPromises, mount } from '@vue/test-utils'
import { describe, expect, it } from 'vitest'

import { i18n } from '@/i18n'

import ProductForm from '../ProductForm.vue'

const mountForm = () => mount(ProductForm, { global: { plugins: [i18n] } })

describe('ProductForm', () => {
  it('emits submit with the typed values', async () => {
    const wrapper = mountForm()

    await wrapper.get('input[name="name"]').setValue('  Lamp ')
    await wrapper.get('input[name="price"]').setValue('12.5')
    await wrapper.get('form').trigger('submit')
    await flushPromises()

    expect(wrapper.emitted('submit')).toEqual([[{ name: 'Lamp', price: 12.5 }]])
  })

  it('shows the error and emits nothing when the name is empty', async () => {
    const wrapper = mountForm()

    await wrapper.get('input[name="price"]').setValue('3')
    await wrapper.get('form').trigger('submit')
    await flushPromises()

    expect(wrapper.get('[role="alert"]').text()).toBe('Enter a name.')
    expect(wrapper.emitted('submit')).toBeUndefined()
  })

  it('shows the API errors the page passes in', async () => {
    const wrapper = mountForm()

    await wrapper.setProps({ serverErrors: { name: 'That name is taken.' } })

    expect(wrapper.get('[role="alert"]').text()).toBe('That name is taken.')
  })
})
