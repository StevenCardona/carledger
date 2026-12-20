'use client'

import { useTranslations } from 'next-intl'
import type { ReactNode } from 'react'
import { AppShell } from '@/shared/components/AppShell/AppShell'
import { useProfile } from '../hooks/useProfile'
import { useSignOut } from '../hooks/useSignOut'

interface SignedInShellProps {
  children: ReactNode
}

/**
 * Frame of every signed-in page: loads the profile (the first call creates the user in the API)
 * and shows the app shell with the user's name. The onboarding redirect arrives with FE-02.
 */
export function SignedInShell({ children }: SignedInShellProps) {
  const t = useTranslations('nav')
  const profileQuery = useProfile()
  const signOut = useSignOut()
  const userName = profileQuery.data?.fullName ?? profileQuery.data?.email ?? t('profile')

  const handleSignOut = () => {
    void signOut()
  }

  return (
    <AppShell userName={userName} onSignOut={handleSignOut}>
      {children}
    </AppShell>
  )
}
