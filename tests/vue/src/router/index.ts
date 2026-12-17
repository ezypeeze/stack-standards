import { createRouter, createWebHistory } from 'vue-router'

const router = createRouter({
  history: createWebHistory(),
  routes: [{ component: () => import('@/pages/ProductsPage.vue'), name: 'products', path: '/' }],
})

export default router
