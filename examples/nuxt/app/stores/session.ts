export const useSessionStore = defineStore('session', () => {
  const userName = ref<null | string>(null)

  const isSignedIn = computed(() => userName.value !== null)

  // useRequestFetch forwards the visitor's cookie when this runs on the server.
  const requestFetch = useRequestFetch()

  const load = async () => {
    userName.value = (await requestFetch('/api/session')).userName
  }

  const signIn = async () => {
    userName.value = (await $fetch('/api/session', { method: 'POST' })).userName
  }

  const signOut = async () => {
    userName.value = (await $fetch('/api/session', { method: 'DELETE' })).userName
  }

  return { isSignedIn, load, signIn, signOut, userName }
})
