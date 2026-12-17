// Template for Expo apps (checked on Expo SDK 58, lint-staged 17.7.0, 2026-12-16).
// Staged files only: format, then lint. Type check, tests, knip and doctor run in CI.
/** @type {import('lint-staged').Configuration} */
export default {
  '*': 'prettier --write --ignore-unknown',
  '*.{js,jsx,ts,tsx}': 'eslint --fix --max-warnings=0',
}
