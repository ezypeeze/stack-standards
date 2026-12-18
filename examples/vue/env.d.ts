/// <reference types="vite/client" />

interface ImportMetaEnv {
  /** The API's base URL. Public: every VITE_ value is inlined into the bundle, so never a secret. */
  readonly VITE_API_BASE_URL?: string
}

interface ImportMeta {
  readonly env: ImportMetaEnv
}
