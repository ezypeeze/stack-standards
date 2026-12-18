import { mockNuxtImport } from '@nuxt/test-utils/runtime'
import { beforeEach, describe, expect, it, vi } from 'vitest'

import auth from '~/middleware/auth'

const { navigateToMock } = vi.hoisted(() => ({ navigateToMock: vi.fn() }))

mockNuxtImport('navigateTo', () => navigateToMock)

// A middleware receives a normalized route, whose name is never null.
const routeTo = (path: string) => {
  const route = useRouter().resolve(path)

  return { ...route, name: route.name ?? path }
}

describe('auth middleware', () => {
  beforeEach(() => {
    navigateToMock.mockClear()
  })

  it('sends a signed-out visitor to sign in, with the way back', async () => {
    useSessionStore().userName = null

    await auth(routeTo('/account'), routeTo('/'))

    expect(navigateToMock).toHaveBeenCalledWith({
      path: '/sign-in',
      query: { redirect: '/account' },
    })
  })

  it('lets a signed-in visitor through', async () => {
    useSessionStore().userName = 'Ana'

    await auth(routeTo('/account'), routeTo('/'))

    expect(navigateToMock).not.toHaveBeenCalled()
  })
})
