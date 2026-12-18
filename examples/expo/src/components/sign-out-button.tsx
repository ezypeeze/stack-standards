import { Pressable, Text } from 'react-native'

import { useSession } from '@/hooks/use-session'
import { t } from '@/i18n'
import { makeStyles } from '@/theme/make-styles'
import { fontSize } from '@/theme/tokens'

// Icon-only: the label is for screen readers, hitSlop brings the target to 44 pt.
export const SignOutButton = () => {
  const styles = useStyles()
  const { signOut } = useSession()

  return (
    <Pressable
      accessibilityLabel={t('app.signOut')}
      accessibilityRole="button"
      hitSlop={12}
      onPress={() => void signOut()}
    >
      <Text style={styles.icon}>⎋</Text>
    </Pressable>
  )
}

const useStyles = makeStyles(colors => ({
  icon: { color: colors.primary, fontSize: fontSize.lg },
}))
