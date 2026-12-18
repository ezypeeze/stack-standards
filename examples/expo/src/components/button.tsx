import { Pressable, Text } from 'react-native'

import { makeStyles } from '@/theme/make-styles'
import { fontSize, minTarget, spacing } from '@/theme/tokens'

// accessibilityLabel when the visible label is a symbol.
type ButtonProps = { accessibilityLabel?: string; disabled?: boolean; label: string; onPress: () => void }

export const Button = ({ accessibilityLabel, disabled = false, label, onPress }: ButtonProps) => {
  const styles = useStyles()

  return (
    <Pressable
      accessibilityLabel={accessibilityLabel}
      accessibilityRole="button"
      accessibilityState={{ disabled }}
      disabled={disabled}
      onPress={onPress}
      style={({ pressed }) => [styles.button, (pressed || disabled) && styles.dimmed]}
    >
      <Text style={styles.label}>{label}</Text>
    </Pressable>
  )
}

const useStyles = makeStyles(colors => ({
  button: {
    alignItems: 'center',
    backgroundColor: colors.primary,
    borderRadius: spacing.sm,
    justifyContent: 'center',
    minHeight: minTarget,
    paddingHorizontal: spacing.lg,
  },
  dimmed: { opacity: 0.6 },
  label: { color: colors.onPrimary, fontSize: fontSize.md, fontWeight: '600' },
}))
