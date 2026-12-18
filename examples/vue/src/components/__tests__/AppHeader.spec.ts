import { createTestingPinia } from '@pinia/testing'
import { mount } from '@vue/test-utils'
import { describe, expect, it, vi } from 'vitest'
import { createMemoryHistory, createRouter } from 'vue-router'

import { i18n } from '@/i18n'
import { useSessionStore } from '@/stores/session'

import AppHeader from '../AppHeader.vue'

const router = createRouter({
  history: createMemoryHistory(),
  routes: [{ component: { render: () => null }, name: 'products', path: '/' }],
})

describe('AppHeader', () => {
  it('signs out from the labelled button', async () => {
    const pinia = createTestingPinia({
      createSpy: vi.fn,
      initialState: { session: { userName: 'Ana' } },
    })
    const wrapper = mount(AppHeader, { global: { plugins: [pinia, router, i18n] } })

    await wrapper.get('button[aria-label="Sign out"]').trigger('click')

    expect(useSessionStore().signOut).toHaveBeenCalledOnce()
  })
})
