'use client'

import { ArrowLeft, CircleCheck, IdCard, Save, UserRound, UsersRound } from 'lucide-react'
import { useTranslations } from 'next-intl'
import type { ReactNode } from 'react'
import { Button } from '@/components/ui/button'
import { cn } from '@/lib/utils'
import { WizardActions } from './WizardActions'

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
  /** The "Vista previa" panel on the right. */
  preview: ReactNode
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
  preview,
}: OwnershipStepProps) {
  const t = useTranslations('addVehicle.confirm')
  const options = [
    { isInMyName: true, label: t('yes'), icon: UserRound },
    { isInMyName: false, label: t('no'), icon: UsersRound },
  ]

  return (
    <div className="grid grid-cols-1 items-start gap-6 desktop:grid-cols-[1.7fr_1fr]">
      <section className="flex flex-col rounded-2xl bg-card p-6 shadow-card">
        <p className="flex items-start gap-4 rounded-xl bg-success-soft p-4 text-success-text">
          <CircleCheck className="mt-0.5 size-5 shrink-0" aria-hidden="true" />
          {t('summary', { vehicle: vehicleName, plate })}
        </p>
        <h2 id="vehicle-owner-question" className="mt-6 text-h2">
          {t('question')}
        </h2>
        <p className="text-muted-foreground">{t('questionHint')}</p>
        <div role="radiogroup" aria-labelledby="vehicle-owner-question" className="mt-4 grid gap-4 sm:grid-cols-2">
          {options.map((option) => {
            const isSelected = option.isInMyName === isInMyName
            const Icon = option.icon
            return (
              <button
                key={option.label}
                type="button"
                role="radio"
                aria-checked={isSelected}
                disabled={isSaving}
                onClick={() => {
                  onIsInMyNameChange(option.isInMyName)
                }}
                className={cn(
                  'flex flex-col items-center gap-2 rounded-2xl border-2 p-6 text-center font-semibold transition-colors outline-none focus-visible:ring-3 focus-visible:ring-ring/50',
                  isSelected && 'border-primary bg-primary-soft text-primary',
                  !isSelected && 'bg-card enabled:hover:border-primary',
                )}
              >
                <Icon className="size-7" aria-hidden="true" />
                {option.label}
              </button>
            )
          })}
        </div>
        {isInMyName === true && (
          <p className="mt-4 flex items-start gap-4 rounded-xl bg-info-soft p-4 text-caption text-info-text">
            <IdCard className="mt-0.5 size-5 shrink-0" aria-hidden="true" />
            {t('idCardHint')}
          </p>
        )}
        {errorMessage !== null && (
          <div role="alert" className="mt-4 rounded-xl bg-destructive-soft p-4 text-caption text-destructive-text">
            <p>{errorMessage}</p>
            {isOwnerMismatch && <p className="mt-1 font-semibold">{t('ownerMismatchHint')}</p>}
          </div>
        )}
        <WizardActions
          start={
            <Button type="button" variant="outline" onClick={onBack} disabled={isSaving}>
              <ArrowLeft aria-hidden="true" />
              {t('back')}
            </Button>
          }
          end={
            <Button
              type="button"
              onClick={onSave}
              disabled={isInMyName === null}
              isLoading={isSaving}
              loadingLabel={t('saving')}
            >
              <Save aria-hidden="true" />
              {t('save')}
            </Button>
          }
        />
      </section>
      {preview}
    </div>
  )
}
