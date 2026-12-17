// Template for Expo apps (checked on Expo SDK 58, eslint-config-expo 58.0.4, 2026-12-16).
// eslint-config-expo brings import, typescript-eslint, react, react-hooks 7 (React Compiler rules) and expo rules.
// Prettier formats on its own (`format:check`); eslint-config-prettier, last, turns off rules that fight it.
// https://docs.expo.dev/guides/using-eslint/
const { defineConfig, globalIgnores } = require('eslint/config')
const expoConfig = require('eslint-config-expo/flat')
const prettierConfig = require('eslint-config-prettier/flat')

module.exports = defineConfig([
  globalIgnores(['dist/*', '.expo/*', 'ios/*', 'android/*', 'expo-env.d.ts', 'coverage/*']),
  expoConfig,
  {
    files: ['**/*.{ts,tsx}'],
    rules: {
      'react-hooks/exhaustive-deps': 'error',
      'react/no-array-index-key': 'warn',
      '@typescript-eslint/no-explicit-any': 'error',
      'no-restricted-imports': [
        'error',
        {
          paths: [
            { name: 'react-native', importNames: ['SafeAreaView'], message: 'Use react-native-safe-area-context.' },
            {
              name: 'react-native',
              importNames: ['TouchableOpacity', 'TouchableHighlight', 'TouchableWithoutFeedback'],
              message: 'Use Pressable.',
            },
            { name: 'react-native', importNames: ['Image', 'ImageBackground'], message: 'Use expo-image.' },
            { name: 'react-native', importNames: ['PanResponder'], message: 'Use react-native-gesture-handler.' },
            {
              name: 'react-native',
              importNames: ['InteractionManager'],
              message: 'Removed in SDK 58. Use requestIdleCallback.',
            },
            { name: 'expo-av', message: 'Use expo-audio or expo-video.' },
          ],
          patterns: [
            { group: ['@react-navigation/*'], message: 'Use the matching expo-router entry point.' },
            { group: ['react-native/Libraries/*'], message: 'Import from react-native.' },
          ],
        },
      ],
    },
  },
  prettierConfig,
])
