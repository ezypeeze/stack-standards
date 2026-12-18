import type { z } from 'zod'

// Client config is EXPO_PUBLIC_*, dot access only; it ships in the bundle, so never a secret.
const baseUrl = process.env.EXPO_PUBLIC_API_URL ?? 'https://api.example.com'

class ApiError extends Error {
  readonly status: number

  constructor(status: number, message: string) {
    super(message)
    this.name = 'ApiError'
    this.status = status
  }
}

/**
 * The one way to call the catalog API: the global fetch, `response.ok` checked, the body parsed.
 * @param path - The path under the API's base URL.
 * @param schema - The schema the response body must match.
 * @param init - Method, body and the query's abort signal.
 * @returns The parsed body.
 */
export const request = async <T>(path: string, schema: z.ZodType<T>, init?: RequestInit): Promise<T> => {
  const response = await fetch(`${baseUrl}${path}`, {
    ...init,
    headers: { 'Content-Type': 'application/json' },
  })

  if (!response.ok) throw new ApiError(response.status, `${init?.method ?? 'GET'} ${path}: ${response.status}`)

  return schema.parse(await response.json())
}
