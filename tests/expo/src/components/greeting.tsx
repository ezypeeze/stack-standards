import { Pressable, StyleSheet, Text } from 'react-native'

type GreetingProps = { name: string; onPress: () => void }

export const Greeting = ({ name, onPress }: GreetingProps) => (
  <Pressable accessibilityRole="button" hitSlop={8} onPress={onPress} style={styles.button}>
    <Text>Hello {name}</Text>
  </Pressable>
)

const styles = StyleSheet.create({
  button: { padding: 12 },
})
