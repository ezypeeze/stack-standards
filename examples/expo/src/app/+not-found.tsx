import { Link, Stack } from 'expo-router'
import { Text, View } from 'react-native'

import { t } from '@/i18n'
import { makeStyles } from '@/theme/make-styles'
import { fontSize, minTarget, spacing } from '@/theme/tokens'

export default function NotFoundRoute() {
  const styles = useStyles()

  return (
    <View style={styles.screen}>
      <Stack.Screen options={{ title: t('app.notFound') }} />
      <Text style={styles.text}>{t('app.notFound')}</Text>
      <Link href="/" style={styles.link}>
        {t('app.home')}
      </Link>
    </View>
  )
}

const useStyles = makeStyles(colors => ({
  link: { color: colors.primary, fontSize: fontSize.md, minHeight: minTarget, paddingVertical: spacing.md },
  screen: { backgroundColor: colors.background, flex: 1, gap: spacing.md, padding: spacing.lg },
  text: { color: colors.text, fontSize: fontSize.md },
}))
