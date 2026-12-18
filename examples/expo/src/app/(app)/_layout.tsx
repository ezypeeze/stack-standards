import { Stack } from 'expo-router'

import { SignOutButton } from '@/components/sign-out-button'
import { t } from '@/i18n'

export default function AppLayout() {
  return (
    <Stack>
      <Stack.Screen name="index" options={{ headerRight: () => <SignOutButton />, title: t('products.title') }} />
      <Stack.Screen name="products/[id]" options={{ title: t('products.detail') }} />
      <Stack.Screen name="products/new" options={{ presentation: 'modal', title: t('products.new') }} />
    </Stack>
  )
}
