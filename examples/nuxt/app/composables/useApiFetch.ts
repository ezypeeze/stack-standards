// The app's API client: defaults for every call to /api, without touching the global $fetch.
export const useApiFetch = createUseFetch({ retry: 1, timeout: 10_000 })
