import * as SecureStore from 'expo-secure-store'
import { createContext, type ReactNode, use, useEffect, useState } from 'react'

// A discriminated union, not loose booleans.
type Session = { status: 'loading' } | { status: 'signed-in'; token: string } | { status: 'signed-out' }

type SessionValue = {
  session: Session
  signIn: (token: string) => Promise<void>
  signOut: () => Promise<void>
}

const SessionContext = createContext<SessionValue | null>(null)

// Tokens only in expo-secure-store, never AsyncStorage.
const tokenKey = 'session-token'

type SessionProviderProps = { children: ReactNode }

export const SessionProvider = ({ children }: SessionProviderProps) => {
  const [session, setSession] = useState<Session>({ status: 'loading' })

  useEffect(() => {
    let active = true

    void SecureStore.getItemAsync(tokenKey).then(token => {
      if (active) setSession(token ? { status: 'signed-in', token } : { status: 'signed-out' })
    })

    return () => {
      active = false
    }
  }, [])

  const signIn = async (token: string) => {
    await SecureStore.setItemAsync(tokenKey, token)
    setSession({ status: 'signed-in', token })
  }

  const signOut = async () => {
    await SecureStore.deleteItemAsync(tokenKey)
    setSession({ status: 'signed-out' })
  }

  return <SessionContext value={{ session, signIn, signOut }}>{children}</SessionContext>
}

export const useSession = () => {
  const value = use(SessionContext)

  if (!value) throw new Error('useSession needs a SessionProvider above it')

  return value
}
