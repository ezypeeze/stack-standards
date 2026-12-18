import { Text, TextInput, View } from 'react-native'

import { makeStyles, useColors } from '@/theme/make-styles'
import { fontSize, minTarget, spacing } from '@/theme/tokens'

type TextFieldProps = {
  error?: string
  hint?: string
  keyboardType?: 'decimal-pad' | 'default'
  label: string
  onBlur?: () => void
  onChangeText: (text: string) => void
  value: string
}

// A visible label above every input; a placeholder is not a label.
export const TextField = ({
  error,
  hint,
  keyboardType = 'default',
  label,
  onBlur,
  onChangeText,
  value,
}: TextFieldProps) => {
  const styles = useStyles()
  const colors = useColors()

  return (
    <View style={styles.field}>
      <Text style={styles.label}>{label}</Text>
      <TextInput
        accessibilityHint={error ?? hint}
        accessibilityLabel={label}
        keyboardType={keyboardType}
        onBlur={onBlur}
        onChangeText={onChangeText}
        placeholderTextColor={colors.muted}
        style={[styles.input, error !== undefined && styles.invalid]}
        value={value}
      />
      {error !== undefined ? (
        <Text accessibilityLiveRegion="polite" accessibilityRole="alert" style={styles.error}>
          {error}
        </Text>
      ) : (
        hint !== undefined && <Text style={styles.hint}>{hint}</Text>
      )}
    </View>
  )
}

const useStyles = makeStyles(colors => ({
  error: { color: colors.danger, fontSize: fontSize.sm },
  field: { gap: spacing.xs },
  hint: { color: colors.muted, fontSize: fontSize.sm },
  input: {
    borderColor: colors.border,
    borderRadius: spacing.sm,
    borderWidth: 1,
    color: colors.text,
    fontSize: fontSize.md,
    minHeight: minTarget,
    paddingHorizontal: spacing.md,
  },
  invalid: { borderColor: colors.danger },
  label: { color: colors.text, fontSize: fontSize.md, fontWeight: '600' },
}))
