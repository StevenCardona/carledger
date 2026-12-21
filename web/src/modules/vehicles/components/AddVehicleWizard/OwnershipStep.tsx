'use client'

import { ArrowLeft, CircleCheck, IdCard, LoaderCircle } from 'lucide-react'
import { useTranslations } from 'next-intl'
import { Button } from '@/components/ui/button'
import { ChoiceChips } from '@/shared/components/ChoiceChips'

interface OwnershipStepProps {
  vehicleName: string
  plate: string
  isInMyName: boolean | null
  onIsInMyNameChange: (isInMyName: boolean) => void
  isSaving: boolean
  /** The API's message when saving failed; null when there is nothing to show. */
  errorMessage: string | null
  /** The card is in someone else's name: suggest answering "No". */
  isOwnerMismatch: boolean
  onSave: () => void
  onBack: () => void
}

/** Step 3 (wireframe 05d): "¿Este vehículo está a tu nombre?" and Guardar vehículo. */
export function OwnershipStep({
  vehicleName,
  plate,
  isInMyName,
  onIsInMyNameChange,
  isSaving,
  errorMessage,
  isOwnerMismatch,
  onSave,
  onBack,
}: OwnershipStepProps) {
  const t = useTranslations('addVehicle.confirm')
  const answer = toAnswer(isInMyName)

  return (
    <section className="flex flex-col gap-5 rounded-xl bg-card p-4 shadow-card sm:p-6">
      <div className="flex items-start gap-3">
        <CircleCheck className="size-8 shrink-0 text-success" aria-hidden="true" />
        <div>
          <h2 className="text-h2">{t('title')}</h2>
          <p className="mt-1 text-muted-foreground">{t('summary', { vehicle: vehicleName, plate })}</p>
        </div>
      </div>
      <div className="flex flex-col gap-2">
        <h3 id="vehicle-owner-question" className="font-semibold">
          {t('question')}
        </h3>
        <p className="text-caption text-muted-foreground">{t('questionHint')}</p>
        <ChoiceChips
          labelledBy="vehicle-owner-question"
          value={answer}
          options={[
            { value: 'yes', label: t('yes') },
            { value: 'no', label: t('no') },
          ]}
          onChange={(nextAnswer) => {
            onIsInMyNameChange(nextAnswer === 'yes')
          }}
          disabled={isSaving}
        />
        {isInMyName === true && (
          <p className="flex items-start gap-2 text-caption text-muted-foreground">
            <IdCard className="mt-0.5 size-4 shrink-0" aria-hidden="true" />
            {t('idCardHint')}
          </p>
        )}
      </div>
      {errorMessage !== null && (
        <div role="alert" className="rounded-lg bg-destructive-soft p-3 text-caption text-destructive-text">
          <p>{errorMessage}</p>
          {isOwnerMismatch && <p className="mt-1 font-semibold">{t('ownerMismatchHint')}</p>}
        </div>
      )}
      <div className="flex flex-col-reverse gap-2 sm:flex-row sm:justify-end">
        <Button type="button" variant="outline" onClick={onBack} disabled={isSaving}>
          <ArrowLeft aria-hidden="true" />
          {t('back')}
        </Button>
        <Button type="button" onClick={onSave} disabled={isInMyName === null} aria-busy={isSaving}>
          {isSaving && <LoaderCircle className="animate-spin" aria-hidden="true" />}
          {isSaving ? t('saving') : t('save')}
        </Button>
      </div>
    </section>
  )
}

function toAnswer(isInMyName: boolean | null): 'yes' | 'no' | null {
  if (isInMyName === null) {
    return null
  }
  return isInMyName ? 'yes' : 'no'
}
