import { QueryClient, VueQueryPlugin } from '@tanstack/vue-query'
import { createHead } from '@unhead/vue/client'
import { createPinia } from 'pinia'
import { createApp } from 'vue'

import App from './App.vue'
import { i18n } from './i18n'
import router from './router'

import './main.css'

const queryClient = new QueryClient({ defaultOptions: { queries: { staleTime: 60_000 } } })

const app = createApp(App)

// The one global error funnel: whatever a query's error, a form or the router did not handle.
app.config.errorHandler = (error, _instance, info) => {
  console.error(`Unhandled error in ${info}`, error)
}
router.onError((error) => {
  console.error('Navigation failed', error)
})

app.use(createPinia()).use(router).use(i18n).use(createHead()).use(VueQueryPlugin, { queryClient })
app.mount('#app')
