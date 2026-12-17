import { Text, View } from 'react-native'

export const IndexKey = ({ names }: { names: readonly string[] }) => (
  <View>
    {names.map((name, index) => (
      <Text key={index}>{name}</Text>
    ))}
  </View>
)
