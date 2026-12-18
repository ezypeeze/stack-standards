import { useQuery } from '@tanstack/react-query'
import { Link } from 'expo-router'
import { ActivityIndicator, FlatList, Text, View } from 'react-native'

import { productsQuery } from '@/hooks/use-products'
import { t } from '@/i18n'
import { makeStyles, useColors } from '@/theme/make-styles'
import { fontSize, minTarget, spacing } from '@/theme/tokens'

import { Button } from './button'
import { ProductRow } from './product-row'
import { TextField } from './text-field'

type ProductListScreenProps = { onSearchChange: (search: string) => void; search: string }

export const ProductListScreen = ({ onSearchChange, search }: ProductListScreenProps) => {
  const styles = useStyles()
  const colors = useColors()
  const { data: products, error, isPending, isRefetching, refetch } = useQuery(productsQuery(search))

  // Four states: loading, error with retry, empty, content.
  const renderBody = () => {
    if (isPending) {
      return (
        <ActivityIndicator accessibilityLabel={t('products.loading')} color={colors.primary} style={styles.state} />
      )
    }

    if (error) {
      return (
        <View style={styles.state}>
          <Text accessibilityRole="alert" style={styles.message}>
            {t('products.error')}
          </Text>
          <Button label={t('app.retry')} onPress={() => void refetch()} />
        </View>
      )
    }

    if (products.length === 0) return <Text style={[styles.state, styles.message]}>{t('products.empty')}</Text>

    return (
      <FlatList
        data={products}
        keyExtractor={product => product.id}
        onRefresh={() => void refetch()}
        refreshing={isRefetching}
        renderItem={({ item }) => <ProductRow product={item} />}
      />
    )
  }

  const count = products?.length ?? 0

  return (
    <View style={styles.screen}>
      <View style={styles.header}>
        <TextField label={t('products.search')} onChangeText={onSearchChange} value={search} />
        {/* A number left of && renders a bare 0, which crashes React Native. */}
        {count > 0 && <Text style={styles.count}>{t('products.count', { count })}</Text>}
        <Link href="/products/new" style={styles.add}>
          {t('products.add')}
        </Link>
      </View>
      {renderBody()}
    </View>
  )
}

const useStyles = makeStyles(colors => ({
  add: {
    color: colors.primary,
    fontSize: fontSize.md,
    fontWeight: '600',
    minHeight: minTarget,
    paddingVertical: spacing.md,
  },
  count: { color: colors.muted, fontSize: fontSize.sm },
  header: { gap: spacing.sm, padding: spacing.lg },
  message: { color: colors.text, fontSize: fontSize.md, textAlign: 'center' },
  screen: { backgroundColor: colors.background, flex: 1 },
  state: { alignItems: 'center', gap: spacing.md, padding: spacing.xl },
}))
