import { useQuery } from '@tanstack/react-query'
import { useState } from 'react'
import { ActivityIndicator, Text, View } from 'react-native'

import { productQuery } from '@/hooks/use-products'
import { formatPrice, t } from '@/i18n'
import { makeStyles, useColors } from '@/theme/make-styles'
import { fontSize, minTarget, spacing } from '@/theme/tokens'

import { Button } from './button'

type ProductScreenProps = { id: string }

// The route renders this with key={id}, so the quantity resets for another product without an effect.
export const ProductScreen = ({ id }: ProductScreenProps) => {
  const styles = useStyles()
  const colors = useColors()
  const { data: product, error, isPending, refetch } = useQuery(productQuery(id))
  const [quantity, setQuantity] = useState(1)

  if (isPending) return <ActivityIndicator accessibilityLabel={t('products.loading')} color={colors.primary} />

  if (error) {
    return (
      <View style={styles.screen}>
        <Text accessibilityRole="alert" style={styles.text}>
          {t('products.error')}
        </Text>
        <Button label={t('app.retry')} onPress={() => void refetch()} />
      </View>
    )
  }

  // Derived during render, never mirrored into state.
  const total = product.price * quantity

  return (
    <View style={styles.screen}>
      <Text accessibilityRole="header" style={styles.title}>
        {product.name}
      </Text>
      <Text style={styles.text}>{formatPrice(product.price)}</Text>
      <View style={styles.stepper}>
        <Button
          accessibilityLabel={t('products.decrease')}
          disabled={quantity === 1}
          label="−"
          onPress={() => setQuantity(current => current - 1)}
        />
        <Text accessibilityLabel={`${t('products.quantity')}: ${quantity}`} style={styles.quantity}>
          {quantity}
        </Text>
        <Button
          accessibilityLabel={t('products.increase')}
          label="+"
          onPress={() => setQuantity(current => current + 1)}
        />
      </View>
      <Text style={styles.text}>{t('products.total', { total: formatPrice(total) })}</Text>
    </View>
  )
}

const useStyles = makeStyles(colors => ({
  quantity: { color: colors.text, fontSize: fontSize.lg, minWidth: minTarget, textAlign: 'center' },
  screen: { backgroundColor: colors.background, flex: 1, gap: spacing.md, padding: spacing.lg },
  stepper: { alignItems: 'center', flexDirection: 'row', gap: spacing.md },
  text: { color: colors.text, fontSize: fontSize.md },
  title: { color: colors.text, fontSize: fontSize.xl, fontWeight: '700' },
}))
