import type { H3Event } from 'h3'

/**
 * Calls the upstream catalog API with the server-only key; the browser only ever calls /api.
 * @param event - The request, for its runtime config.
 * @param query - The query string to send.
 * @returns The upstream's JSON, to parse with Zod.
 */
export const fetchCatalog = (event: H3Event, query: Record<string, number | string>) => {
  const { catalog } = useRuntimeConfig(event)

  return $fetch<unknown>('/products', {
    baseURL: catalog.baseUrl,
    headers: { Authorization: `Bearer ${catalog.apiKey}` },
    query,
  })
}
