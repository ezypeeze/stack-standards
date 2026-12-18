import { focusManager } from '@tanstack/react-query'
import { useEffect } from 'react'
import { AppState } from 'react-native'

/** Refetches stale queries when the app comes back to the foreground. */
export const useAppFocus = () => {
  // Syncs with something outside React, so an effect, with its cleanup.
  useEffect(() => {
    const subscription = AppState.addEventListener('change', status => {
      focusManager.setFocused(status === 'active')
    })

    return () => subscription.remove()
  }, [])
}
