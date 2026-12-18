import { QueryClient } from '@tanstack/react-query'

// One client for the app, built here.
export const queryClient = new QueryClient({
  defaultOptions: { queries: { staleTime: 30_000 } },
})
