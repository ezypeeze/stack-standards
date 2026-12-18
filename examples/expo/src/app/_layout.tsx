import { QueryClientProvider } from '@tanstack/react-query'
import * as SplashScreen from 'expo-splash-screen'

import { RootNavigator } from '@/components/root-navigator'
import { useAppFocus } from '@/hooks/use-app-focus'
import { SessionProvider } from '@/hooks/use-session'
import { queryClient } from '@/services/query-client'

void SplashScreen.preventAutoHideAsync()

export { RouteError as ErrorBoundary } from '@/components/route-error'

export default function RootLayout() {
  useAppFocus()

  return (
    <QueryClientProvider client={queryClient}>
      <SessionProvider>
        <RootNavigator />
      </SessionProvider>
    </QueryClientProvider>
  )
}
