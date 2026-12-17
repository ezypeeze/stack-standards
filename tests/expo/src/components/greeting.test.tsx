import { fireEvent, render, screen } from '@testing-library/react-native'

import { Greeting } from './greeting'

test('calls onPress when the button is pressed', async () => {
  const onPress = jest.fn()
  await render(<Greeting name="Ana" onPress={onPress} />)
  await fireEvent.press(screen.getByRole('button', { name: 'Hello Ana' }))
  expect(onPress).toHaveBeenCalledTimes(1)
})
