import { useClerk } from '@clerk/nextjs'
import { useQueryClient } from '@tanstack/react-query'

/** Signs out of Clerk, forgets every cached API answer and goes back to /sign-in. */
export function useSignOut() {
  const { signOut } = useClerk()
  const queryClient = useQueryClient()

  return async () => {
    queryClient.clear()
    await signOut({ redirectUrl: '/sign-in' })
  }
}
