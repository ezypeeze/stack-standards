import { useEffect, useState } from 'react'
import { Text } from 'react-native'

export const SetStateInEffect = ({ items }: { items: readonly string[] }) => {
  const [total, setTotal] = useState(0)
  useEffect(() => {
    setTotal(items.length)
  }, [items])
  return <Text>{total}</Text>
}
