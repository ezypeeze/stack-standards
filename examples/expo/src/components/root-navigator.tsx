import { Stack } from 'expo-router'
import * as SplashScreen from 'expo-splash-screen'
import { useEffect } from 'react'

import { useSession } from '@/hooks/use-session'
import { t } from '@/i18n'

export const RootNavigator = () => {
  const { session } = useSession()

  // The splash stays until the session is read from secure storage.
  useEffect(() => {
    if (session.status !== 'loading') SplashScreen.hide()
  }, [session.status])

  if (session.status === 'loading') return null

  const signedIn = session.status === 'signed-in'

  // Guards are UX only: the API enforces access.
  return (
    <Stack>
      <Stack.Protected guard={signedIn}>
        <Stack.Screen name="(app)" options={{ headerShown: false }} />
      </Stack.Protected>
      <Stack.Protected guard={!signedIn}>
        <Stack.Screen name="sign-in" options={{ title: t('signIn.title') }} />
      </Stack.Protected>
    </Stack>
  )
}
