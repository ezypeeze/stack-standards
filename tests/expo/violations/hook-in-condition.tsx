import { useState } from 'react'
import { Image, Text } from 'react-native'

export const HookInCondition = ({ show }: { show: boolean }) => {
  if (show) {
    const [count] = useState(0)
    return <Text>{count}</Text>
  }
  return <Image source={{ uri: 'https://example.com/a.png' }} />
}
