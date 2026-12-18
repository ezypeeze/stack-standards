import { type ImageStyle, StyleSheet, type TextStyle, useColorScheme, type ViewStyle } from 'react-native'

import { type Colors, palette } from './tokens'

export const useColors = (): Colors => palette[useColorScheme() === 'dark' ? 'dark' : 'light']

/**
 * Builds a hook that returns styles for the current colour scheme, so dark mode follows the device.
 * @param factory - The styles, from the scheme's colours.
 * @returns A `useStyles` hook for the component.
 */
export const makeStyles = <T extends Record<string, ImageStyle | TextStyle | ViewStyle>>(
  factory: (colors: Colors) => T,
) => {
  const useStyles = () => StyleSheet.create(factory(useColors()))

  return useStyles
}
