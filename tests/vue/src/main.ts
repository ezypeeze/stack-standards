import { QueryClient, VueQueryPlugin } from '@tanstack/vue-query'
import { createApp } from 'vue'

import App from './App.vue'
import router from './router'

import './main.css'

const queryClient = new QueryClient({ defaultOptions: { queries: { staleTime: 60_000 } } })

createApp(App).use(router).use(VueQueryPlugin, { queryClient }).mount('#app')
