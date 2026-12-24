'use client'

import { useAuth, useClerk } from '@clerk/nextjs'
import { MutationCache, QueryCache, QueryClient, QueryClientProvider } from '@tanstack/react-query'
import { useState, type ReactNode } from 'react'
import { setSessionTokenProvider } from '@/shared/api/httpClient'
import { dashboardQueryKeys } from '@/shared/hooks/dashboardQueryKeys'
import { upcomingQueryKeys } from '@/shared/hooks/upcomingQueryKeys'
import { isUnauthorizedError } from '@/shared/utils/isUnauthorizedError'

interface ApiProviderProps {
  children: ReactNode
}

/**
 * Server state for the whole app: gives `httpClient` the Clerk session token and creates the React Query client.
 * Any 401 from a query or a mutation signs the user out and sends them back to /sign-in (architecture.md, Session).
 */
export function ApiProvider({ children }: ApiProviderProps) {
  const { getToken } = useAuth()
  // The Clerk instance is one object for the whole app, so the callbacks below can keep it.
  const clerk = useClerk()

  const [queryClient] = useState(() => {
    // Set before the first query runs: children fetch in their own effects, which run before this component's.
    setSessionTokenProvider(getToken)

    const signOutOnUnauthorized = (error: unknown) => {
      if (isUnauthorizedError(error)) {
        client.clear()
        void clerk.signOut({ redirectUrl: '/sign-in' })
      }
    }
    const client = new QueryClient({
      queryCache: new QueryCache({ onError: signOutOnUnauthorized }),
      mutationCache: new MutationCache({
        onError: signOutOnUnauthorized,
        // Inicio and Pendientes add up everything, so any saved change refreshes them.
        onSuccess: () => {
          void client.invalidateQueries({ queryKey: upcomingQueryKeys.all })
          void client.invalidateQueries({ queryKey: dashboardQueryKeys.all })
        },
      }),
      defaultOptions: {
        queries: {
          // A failed request shows its error at once (a 401 goes straight to sign-in) instead of retrying three times.
          retry: false,
          refetchOnWindowFocus: false,
        },
      },
    })
    return client
  })

  return <QueryClientProvider client={queryClient}>{children}</QueryClientProvider>
}
