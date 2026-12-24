'use client'

import { useRouter } from 'next/navigation'
import { useTranslations } from 'next-intl'
import { useEffect, type ReactNode } from 'react'
import { AppShell } from '@/shared/components/AppShell/AppShell'
import { ErrorState } from '@/shared/components/ErrorState'
import { LoadingState } from '@/shared/components/LoadingState'
import { useApiErrorMessage } from '@/shared/hooks/useApiErrorMessage'
import { useProfile } from '@/shared/hooks/useProfile'
import { useSignOut } from '../hooks/useSignOut'

interface SignedInShellProps {
  /** The global "+" (FE-07), given by the route layout because it belongs to another module. */
  sidebarAction: ReactNode
  bottomBarAction: ReactNode
  children: ReactNode
}

/**
 * Frame of every signed-in page: loads the profile (the first call creates the user in the API),
 * sends an unfinished profile to /onboarding and shows the app shell with the user's name.
 * If the profile cannot load it says so, with a way to retry, instead of showing a page without data.
 */
export function SignedInShell({ sidebarAction, bottomBarAction, children }: SignedInShellProps) {
  const t = useTranslations('nav')
  const router = useRouter()
  const profileQuery = useProfile()
  const signOut = useSignOut()
  const apiErrorMessage = useApiErrorMessage()
  const needsOnboarding = profileQuery.data?.isOnboardingComplete === false

  useEffect(() => {
    if (needsOnboarding) {
      router.replace('/onboarding')
    }
  }, [needsOnboarding, router])

  const userName = profileQuery.data?.fullName ?? t('profile')

  const handleSignOut = () => {
    void signOut()
  }

  const renderContent = () => {
    if (profileQuery.isPending || needsOnboarding) {
      return <LoadingState />
    }
    if (profileQuery.isError) {
      return (
        <ErrorState
          message={apiErrorMessage(profileQuery.error)}
          onRetry={() => {
            void profileQuery.refetch()
          }}
        />
      )
    }
    return children
  }

  return (
    <AppShell
      userName={userName}
      onSignOut={handleSignOut}
      sidebarAction={sidebarAction}
      bottomBarAction={bottomBarAction}
    >
      {renderContent()}
    </AppShell>
  )
}
