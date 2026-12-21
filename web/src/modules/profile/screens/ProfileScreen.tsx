'use client'

import { LogOut } from 'lucide-react'
import { useTranslations } from 'next-intl'
import { useState } from 'react'
import { toast } from 'sonner'
import { Button } from '@/components/ui/button'
import { ErrorState } from '@/shared/components/ErrorState'
import { LoadingState } from '@/shared/components/LoadingState'
import { PageHeader } from '@/shared/components/PageHeader'
import { useApiErrorMessage } from '@/shared/hooks/useApiErrorMessage'
import { formatDate } from '@/shared/utils/formatDate'
import { toBusinessDate } from '@/shared/utils/toBusinessDate'
import { AccountCard } from '../components/AccountCard'
import { AlertLeadDaysField } from '../components/AlertLeadDaysField'
import { EditNameDialog } from '../components/EditNameDialog'
import { IdCardCard } from '../components/IdCardCard'
import { IdCardDialog } from '../components/IdCardDialog/IdCardDialog'
import { PolicyDialog } from '../components/PolicyDialog'
import { ProfileSummaryCard } from '../components/ProfileSummaryCard'
import { useAccountEmail } from '../hooks/useAccountEmail'
import { useIdCardFlow } from '../hooks/useIdCardFlow'
import { useIdCards } from '../hooks/useIdCards'
import { useProfile } from '../hooks/useProfile'
import { useSaveProfile } from '../hooks/useSaveProfile'
import { useSignOut } from '../hooks/useSignOut'
import type { IdCardReviewValues } from '../schemas/idCardReviewSchema'

/** Perfil (wireframe 09): name, alert lead days saved at once, the cédula, the data policy and sign out. */
export function ProfileScreen() {
  const t = useTranslations()
  const profileQuery = useProfile()
  const idCardsQuery = useIdCards()
  const saveProfileMutation = useSaveProfile()
  const idCardFlow = useIdCardFlow()
  const accountEmail = useAccountEmail()
  const signOut = useSignOut()
  const apiErrorMessage = useApiErrorMessage()
  const [isEditNameOpen, setIsEditNameOpen] = useState(false)
  const [isPolicyOpen, setIsPolicyOpen] = useState(false)
  const [isIdCardOpen, setIsIdCardOpen] = useState(false)

  const header = <PageHeader title={t('pages.profile.title')} subtitle={t('pages.profile.subtitle')} />

  if (profileQuery.isPending) {
    return (
      <>
        {header}
        <LoadingState />
      </>
    )
  }
  if (profileQuery.isError) {
    return (
      <>
        {header}
        <ErrorState
          message={apiErrorMessage(profileQuery.error)}
          onRetry={() => {
            void profileQuery.refetch()
          }}
        />
      </>
    )
  }

  const profile = profileQuery.data
  const fullName = profile.fullName ?? ''

  const handleAlertLeadDaysChange = (alertLeadDays: number) => {
    saveProfileMutation.mutate(
      { fullName, alertLeadDays },
      {
        onSuccess: () => {
          toast.success(t('alertLeadDays.saved', { days: alertLeadDays }))
        },
        onError: (error) => {
          toast.error(apiErrorMessage(error))
        },
      },
    )
  }

  const handleSaveName = (newFullName: string) => {
    saveProfileMutation.mutate(
      { fullName: newFullName, alertLeadDays: profile.alertLeadDays },
      {
        onSuccess: () => {
          setIsEditNameOpen(false)
          toast.success(t('profile.saved'))
        },
        onError: (error) => {
          toast.error(apiErrorMessage(error))
        },
      },
    )
  }

  const handleIdCardOpenChange = (open: boolean) => {
    setIsIdCardOpen(open)
    if (!open) {
      idCardFlow.reset()
    }
  }

  const handleReadIdCard = () => {
    // A failed reading is shown inside the dialog (readError), so the promise is not awaited here.
    idCardFlow.read().catch(() => {})
  }

  const handleConfirmIdCard = async (reviewedFields: IdCardReviewValues) => {
    try {
      await idCardFlow.confirm(reviewedFields)
    } catch {
      return
    }
    handleIdCardOpenChange(false)
    toast.success(t('idCard.confirmed'))
  }

  const consentAcceptedOn = readConsentDate(profile.consentAcceptedAt)

  return (
    <>
      {header}
      <div className="grid items-start gap-6 lg:grid-cols-[minmax(0,1fr)_minmax(0,1.4fr)]">
        <div className="flex flex-col gap-6">
          <ProfileSummaryCard
            fullName={fullName}
            email={accountEmail}
            onEdit={() => {
              setIsEditNameOpen(true)
            }}
          />
          <IdCardCard
            idCardList={idCardsQuery.data}
            isLoading={idCardsQuery.isPending}
            onUpload={() => {
              setIsIdCardOpen(true)
            }}
          />
        </div>
        <div className="flex flex-col gap-6">
          <section className="flex flex-col gap-3 rounded-xl bg-card p-6 shadow-card">
            <h2 className="text-h3">{t('profile.noticesTitle')}</h2>
            <AlertLeadDaysField
              value={profile.alertLeadDays}
              onChange={handleAlertLeadDaysChange}
              disabled={saveProfileMutation.isPending}
            />
          </section>
          <AccountCard
            consentAcceptedOn={consentAcceptedOn}
            onOpenPolicy={() => {
              setIsPolicyOpen(true)
            }}
          />
          <Button
            variant="destructive"
            className="self-start"
            onClick={() => {
              void signOut()
            }}
          >
            <LogOut aria-hidden="true" />
            {t('nav.signOut')}
          </Button>
        </div>
      </div>

      <EditNameDialog
        open={isEditNameOpen}
        onOpenChange={setIsEditNameOpen}
        currentName={fullName}
        isSaving={saveProfileMutation.isPending}
        onSave={handleSaveName}
      />
      <PolicyDialog open={isPolicyOpen} onOpenChange={setIsPolicyOpen} />
      <IdCardDialog
        open={isIdCardOpen}
        onOpenChange={handleIdCardOpenChange}
        front={idCardFlow.front}
        back={idCardFlow.back}
        reading={idCardFlow.reading}
        onFrontChange={idCardFlow.setFront}
        onBackChange={idCardFlow.setBack}
        onRead={handleReadIdCard}
        onConfirm={(reviewedFields) => {
          void handleConfirmIdCard(reviewedFields)
        }}
        onBackToPhotos={idCardFlow.backToPhotos}
        isReading={idCardFlow.isReading}
        isConfirming={idCardFlow.isConfirming}
        readErrorMessage={readErrorText(idCardFlow.readError, apiErrorMessage)}
        confirmErrorMessage={readErrorText(idCardFlow.confirmError, apiErrorMessage)}
      />
    </>
  )
}

function readConsentDate(consentAcceptedAt: string | null): string | undefined {
  if (consentAcceptedAt === null) {
    return undefined
  }
  const businessDate = toBusinessDate(consentAcceptedAt)
  return formatDate(businessDate)
}

function readErrorText(error: Error | null, apiErrorMessage: (error: unknown) => string): string | undefined {
  if (error === null) {
    return undefined
  }
  return apiErrorMessage(error)
}
