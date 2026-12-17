// @nuxt/test-utils projects: `unit` runs plain TS in Node, `nuxt` mounts components in the
// Nuxt runtime (mountSuspended, mockNuxtImport). One environment per test file.
import { defineVitestProject } from '@nuxt/test-utils/config'
import { defineConfig } from 'vitest/config'

export default defineConfig({
  test: {
    projects: [
      {
        test: {
          name: 'unit',
          include: ['test/unit/**/*.{test,spec}.ts', 'shared/**/*.{test,spec}.ts'],
          environment: 'node',
        },
      },
      await defineVitestProject({
        test: {
          name: 'nuxt',
          include: ['test/nuxt/**/*.{test,spec}.ts', 'app/**/*.{test,spec}.ts'],
          environment: 'nuxt',
          // Booting the Nuxt runtime can take longer than the 10 s default on a busy runner.
          hookTimeout: 60_000,
        },
      }),
    ],
  },
})
