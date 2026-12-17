import { Text } from 'react-native'

type Item = { id: string; name: string }

export const MutatedProp = ({ items }: { items: readonly Item[] }) => {
  items.push({ id: 'extra', name: 'Extra' })
  return <Text>{items.length}</Text>
}
