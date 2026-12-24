import { useUser } from '@clerk/nextjs'

/** The email of the Clerk account; the API does not keep it (FE-02 decisions). */
export function useAccountEmail(): string | undefined {
  const { user } = useUser()
  return user?.primaryEmailAddress?.emailAddress
}
