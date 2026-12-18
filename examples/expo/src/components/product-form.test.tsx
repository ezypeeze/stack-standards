import { fireEvent, render, screen } from '@testing-library/react-native'

import { ProductForm } from './product-form'

test('submits the parsed values', async () => {
  const onSubmit = jest.fn()
  await render(<ProductForm onSubmit={onSubmit} pending={false} />)

  await fireEvent.changeText(screen.getByLabelText('Name'), 'Lamp')
  await fireEvent.changeText(screen.getByLabelText('Price'), '12.50')
  await fireEvent.press(screen.getByRole('button', { name: 'Save' }))

  expect(onSubmit).toHaveBeenCalledWith({ name: 'Lamp', price: 12.5 }, undefined)
})

test('shows the translated error and does not submit', async () => {
  const onSubmit = jest.fn()
  await render(<ProductForm onSubmit={onSubmit} pending={false} />)

  await fireEvent.changeText(screen.getByLabelText('Name'), 'L')
  await fireEvent.press(screen.getByRole('button', { name: 'Save' }))

  expect(await screen.findByText('Use 2 to 60 characters.')).toBeOnTheScreen()
  expect(onSubmit).not.toHaveBeenCalled()
})
