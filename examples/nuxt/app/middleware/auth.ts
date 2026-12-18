// Pages opt in with definePageMeta({ middleware: 'auth' }).
export default defineNuxtRouteMiddleware((to) => {
  if (useSessionStore().isSignedIn) return

  return navigateTo({ path: useLocalePath()('/sign-in'), query: { redirect: to.fullPath } })
})
