import { zodResolver } from '@hookform/resolvers/zod'
import { Controller, useForm, useWatch } from 'react-hook-form'
import { Text, View } from 'react-native'

import { t } from '@/i18n'
import { type ProductInput, productInputSchema } from '@/schemas/product'
import { makeStyles } from '@/theme/make-styles'
import { fontSize, spacing } from '@/theme/tokens'

import { Button } from './button'
import { TextField } from './text-field'

type ProductFormProps = { error?: string; onSubmit: (values: ProductInput) => void; pending: boolean }

// The form owns its draft and validation; the screen owns the request.
export const ProductForm = ({ error, onSubmit, pending }: ProductFormProps) => {
  const styles = useStyles()
  const { control, handleSubmit } = useForm({
    defaultValues: { name: '', price: '' },
    resolver: zodResolver(productInputSchema),
  })

  // useWatch, not watch(): the compiler can memoise it.
  const name = useWatch({ control, name: 'name' })

  return (
    <View style={styles.form}>
      <Controller
        control={control}
        name="name"
        render={({ field, fieldState }) => (
          <TextField
            error={fieldState.error?.message && t(fieldState.error.message)}
            hint={t('products.form.nameHint', { count: name.length })}
            label={t('products.form.name')}
            onBlur={field.onBlur}
            onChangeText={field.onChange}
            value={field.value}
          />
        )}
      />
      <Controller
        control={control}
        name="price"
        render={({ field, fieldState }) => (
          <TextField
            error={fieldState.error?.message && t(fieldState.error.message)}
            keyboardType="decimal-pad"
            label={t('products.form.price')}
            onBlur={field.onBlur}
            onChangeText={field.onChange}
            value={field.value}
          />
        )}
      />
      {error !== undefined && (
        <Text accessibilityRole="alert" style={styles.error}>
          {error}
        </Text>
      )}
      <Button disabled={pending} label={t('products.form.save')} onPress={() => void handleSubmit(onSubmit)()} />
    </View>
  )
}

const useStyles = makeStyles(colors => ({
  error: { color: colors.danger, fontSize: fontSize.md },
  form: { gap: spacing.lg, padding: spacing.lg },
}))
