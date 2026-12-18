import type { ErrorBoundaryProps } from 'expo-router'
import { Text, View } from 'react-native'

import { t } from '@/i18n'
import { makeStyles } from '@/theme/make-styles'
import { fontSize, spacing } from '@/theme/tokens'

import { Button } from './button'

// A route's ErrorBoundary: render errors only. Handlers and async code catch their own.
export const RouteError = ({ retry }: ErrorBoundaryProps) => {
  const styles = useStyles()

  return (
    <View style={styles.screen}>
      <Text accessibilityRole="alert" style={styles.message}>
        {t('app.unexpectedError')}
      </Text>
      <Button label={t('app.retry')} onPress={() => void retry()} />
    </View>
  )
}

const useStyles = makeStyles(colors => ({
  message: { color: colors.text, fontSize: fontSize.md },
  screen: { backgroundColor: colors.background, flex: 1, gap: spacing.md, padding: spacing.lg },
}))
