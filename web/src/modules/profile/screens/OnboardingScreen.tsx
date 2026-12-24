'use client'

import { useUser } from '@clerk/nextjs'
import { useRouter } from 'next/navigation'
import { useEffect, useState } from 'react'
import { toast } from 'sonner'
import { ErrorState } from '@/shared/components/ErrorState'
import { LoadingState } from '@/shared/components/LoadingState'
import { useApiErrorMessage } from '@/shared/hooks/useApiErrorMessage'
import { OnboardingBenefits } from '../components/OnboardingBenefits'
import { OnboardingForm } from '../components/OnboardingForm'
import { PolicyDialog } from '../components/PolicyDialog'
import { useAcceptConsent } from '../hooks/useAcceptConsent'
import { useAccountEmail } from '../hooks/useAccountEmail'
import { useProfile } from '@/shared/hooks/useProfile'
import { useSaveProfile } from '../hooks/useSaveProfile'
import type { OnboardingValues } from '../schemas/onboardingSchema'

/**
 * Bienvenida (wireframe 02): name, alert lead days and the data policy, then the first vehicle.
 * A profile that is already complete goes straight to Inicio.
 */
export function OnboardingScreen() {
  const router = useRouter()
  const { user } = useUser()
  const profileQuery = useProfile()
  const saveProfileMutation = useSaveProfile()
  const acceptConsentMutation = useAcceptConsent()
  const accountEmail = useAccountEmail()
  const apiErrorMessage = useApiErrorMessage()
  const [isPolicyOpen, setIsPolicyOpen] = useState(false)
  const [isFinishing, setIsFinishing] = useState(false)
  const isAlreadyComplete = profileQuery.data?.isOnboardingComplete === true

  useEffect(() => {
    // Not while finishing: the profile turns complete just before going to the first vehicle.
    if (isAlreadyComplete && !isFinishing) {
      router.replace('/')
    }
  }, [isAlreadyComplete, isFinishing, router])

  const handleSubmit = async (values: OnboardingValues) => {
    setIsFinishing(true)
    try {
      await saveProfileMutation.mutateAsync({ fullName: values.fullName, alertLeadDays: values.alertLeadDays })
      await acceptConsentMutation.mutateAsync()
    } catch (error) {
      setIsFinishing(false)
      toast.error(apiErrorMessage(error))
      return
    }
    router.push('/vehicles/new')
  }

  const renderForm = () => {
    if (profileQuery.isPending || (isAlreadyComplete && !isFinishing)) {
      return <LoadingState cardCount={4} />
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
    const defaultFullName = profileQuery.data.fullName ?? user?.fullName ?? ''
    return (
      <OnboardingForm
        defaultFullName={defaultFullName}
        email={accountEmail}
        isSubmitting={isFinishing}
        onSubmit={(values) => {
          void handleSubmit(values)
        }}
        onReadPolicy={() => {
          setIsPolicyOpen(true)
        }}
      />
    )
  }

  return (
    <div className="flex min-h-dvh">
      <OnboardingBenefits />
      <main className="flex flex-1 items-center justify-center bg-card px-6 py-8 desktop:px-10">{renderForm()}</main>
      <PolicyDialog open={isPolicyOpen} onOpenChange={setIsPolicyOpen} />
    </div>
  )
}
