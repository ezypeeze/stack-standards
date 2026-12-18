import { defineStore } from 'pinia'
import { computed, ref } from 'vue'

export const useSessionStore = defineStore('session', () => {
  const userName = ref<null | string>(null)

  const isSignedIn = computed(() => userName.value !== null)

  const signIn = (name: string) => {
    userName.value = name
  }

  const signOut = () => {
    userName.value = null
  }

  return { isSignedIn, signIn, signOut, userName }
})
