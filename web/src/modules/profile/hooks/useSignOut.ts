import { useClerk } from '@clerk/nextjs'
import { useQueryClient } from '@tanstack/react-query'
import { useTranslations } from 'next-intl'
import { toast } from 'sonner'

/** Signs out of Clerk, forgets every cached API answer and goes back to /sign-in. */
export function useSignOut() {
  const { signOut } = useClerk()
  const t = useTranslations('nav')
  const queryClient = useQueryClient()

  return async () => {
    const toastId = toast.loading(t('signingOut'))
    queryClient.clear()
    await signOut({ redirectUrl: '/sign-in' })
    toast.dismiss(toastId)
  }
}
