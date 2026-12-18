import { createRouter, createWebHistory } from 'vue-router'

import { useSessionStore } from '@/stores/session'

declare module 'vue-router' {
  interface RouteMeta {
    requiresAuth?: boolean
  }
}

const router = createRouter({
  history: createWebHistory(),
  routes: [
    { component: () => import('@/pages/ProductsPage.vue'), name: 'products', path: '/' },
    {
      component: () => import('@/pages/ProductNewPage.vue'),
      meta: { requiresAuth: true },
      name: 'product-new',
      path: '/products/new',
    },
    { component: () => import('@/pages/SignInPage.vue'), name: 'sign-in', path: '/sign-in' },
  ],
})

// A guard returns where to go, never calls next(). The store is read inside the guard, after
// app.use(pinia), as Pinia's docs allow; never at module top level.
router.beforeEach((to) => {
  if (to.meta.requiresAuth && !useSessionStore().isSignedIn) {
    return { name: 'sign-in', query: { redirect: to.fullPath } }
  }

  return true
})

export default router
