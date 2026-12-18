import { Link } from 'expo-router'
import { Pressable, Text } from 'react-native'

import { formatPrice } from '@/i18n'
import type { Product } from '@/services/catalog/products'
import { makeStyles } from '@/theme/make-styles'
import { fontSize, minTarget, spacing } from '@/theme/tokens'

type ProductRowProps = { product: Product }

export const ProductRow = ({ product }: ProductRowProps) => {
  const styles = useStyles()

  return (
    <Link asChild href={{ params: { id: product.id }, pathname: '/products/[id]' }}>
      <Pressable accessibilityRole="link" style={styles.row}>
        <Text style={styles.name}>{product.name}</Text>
        <Text style={styles.price}>{formatPrice(product.price)}</Text>
      </Pressable>
    </Link>
  )
}

const useStyles = makeStyles(colors => ({
  name: { color: colors.text, flexShrink: 1, fontSize: fontSize.md },
  price: { color: colors.muted, fontSize: fontSize.md },
  row: {
    alignItems: 'center',
    borderBottomColor: colors.border,
    borderBottomWidth: 1,
    flexDirection: 'row',
    gap: spacing.md,
    justifyContent: 'space-between',
    minHeight: minTarget,
    paddingHorizontal: spacing.lg,
    paddingVertical: spacing.md,
  },
}))
