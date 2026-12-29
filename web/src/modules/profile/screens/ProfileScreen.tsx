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
import { IdCardDialog } from '@/shared/components/IdCardDialog/IdCardDialog'
import { PolicyDialog } from '../components/PolicyDialog'
import { ProfileSummaryCard } from '../components/ProfileSummaryCard'
import { useAccountEmail } from '../hooks/useAccountEmail'
import { useIdCardFlow } from '@/shared/hooks/idCard/useIdCardFlow'
import { useIdCards } from '@/shared/hooks/idCard/useIdCards'
import { useProfile } from '@/shared/hooks/useProfile'
import { useSaveProfile } from '../hooks/useSaveProfile'
import { useSignOut } from '../hooks/useSignOut'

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

  const consentAcceptedOn = readConsentDate(profile.consentAcceptedAt)

  return (
    <>
      {header}
      <div className="grid grid-cols-1 items-start gap-6 lg:grid-cols-[minmax(0,1fr)_minmax(0,1.4fr)]">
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
              hint={saveProfileMutation.isPending ? t('common.saving') : undefined}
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
        onOpenChange={setIsIdCardOpen}
        flow={idCardFlow}
        onConfirmed={() => {
          toast.success(t('idCard.confirmed'))
        }}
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
