import { View } from 'react-native'

import { useSession } from '@/hooks/use-session'
import { t } from '@/i18n'
import { makeStyles } from '@/theme/make-styles'
import { spacing } from '@/theme/tokens'

import { Button } from './button'

// A demo sign-in: a real one gets the token from the API. No navigation here: the layout's guard moves on.
export const SignInScreen = () => {
  const styles = useStyles()
  const { signIn } = useSession()

  return (
    <View style={styles.screen}>
      <Button label={t('signIn.action')} onPress={() => void signIn('demo-token')} />
    </View>
  )
}

const useStyles = makeStyles(colors => ({
  screen: { backgroundColor: colors.background, flex: 1, padding: spacing.lg },
}))
