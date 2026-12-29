'use client'

import { zodResolver } from '@hookform/resolvers/zod'
import { CalendarDays, IdCard as IdCardIcon, UserRound } from 'lucide-react'
import { useTranslations } from 'next-intl'
import { useForm } from 'react-hook-form'
import { Button } from '@/components/ui/button'
import { DialogFooter } from '@/components/ui/dialog'
import { RequiredNote } from '@/shared/components/RequiredNote'
import { TextField } from '@/shared/components/TextField'
import { useValidationMessage } from '@/shared/hooks/useValidationMessage'
import type { IdCard } from '@/shared/models/idCard'
import {
  idCardReviewSchema,
  type IdCardReviewFormValues,
  type IdCardReviewValues,
} from '@/shared/schemas/idCardReviewSchema'

interface IdCardReviewStepProps {
  reading: IdCard
  isConfirming: boolean
  errorMessage: string | undefined
  onConfirm: (reviewedFields: IdCardReviewValues) => void
  onBack: () => void
}

// Two per row on a computer: number and birth date, then last names and first names.
const reviewFields = [
  { name: 'documentNumber', labelKey: 'numberLabel', inputMode: 'numeric', icon: IdCardIcon },
  { name: 'birthDate', labelKey: 'birthDateLabel', inputMode: 'text', icon: CalendarDays },
  { name: 'lastNames', labelKey: 'lastNamesLabel', inputMode: 'text', icon: UserRound },
  { name: 'firstNames', labelKey: 'firstNamesLabel', inputMode: 'text', icon: UserRound },
] as const

/** Step 2: what the AI read, as editable text, so the user fixes anything before confirming. */
export function IdCardReviewStep({ reading, isConfirming, errorMessage, onConfirm, onBack }: IdCardReviewStepProps) {
  const t = useTranslations()
  const validationMessage = useValidationMessage()
  const form = useForm<IdCardReviewFormValues, unknown, IdCardReviewValues>({
    resolver: zodResolver(idCardReviewSchema),
    defaultValues: {
      documentNumber: reading.documentNumber ?? '',
      lastNames: reading.lastNames ?? '',
      firstNames: reading.firstNames ?? '',
      birthDate: reading.birthDate ?? '',
    },
  })

  const handleSubmit = form.handleSubmit((reviewedFields) => {
    onConfirm(reviewedFields)
  })

  return (
    <form onSubmit={handleSubmit} className="flex flex-col gap-6" noValidate>
      <p className="text-muted-foreground">{t('idCard.reviewIntro')}</p>
      <RequiredNote />
      <div className="grid gap-6 sm:grid-cols-2">
        {reviewFields.map((reviewField) => {
          const fieldError = form.formState.errors[reviewField.name]?.message
          return (
            <TextField
              key={reviewField.name}
              id={`id-card-${reviewField.name}`}
              label={t(`idCard.${reviewField.labelKey}`)}
              requirement={reviewField.name === 'documentNumber' ? 'required' : 'optional'}
              icon={reviewField.icon}
              inputMode={reviewField.inputMode}
              errorMessage={validationMessage(fieldError)}
              {...form.register(reviewField.name)}
            />
          )
        })}
      </div>
      {errorMessage !== undefined && (
        <p role="alert" className="rounded-lg bg-destructive-soft p-3 text-caption text-destructive-text">
          {errorMessage}
        </p>
      )}
      <DialogFooter>
        <Button type="button" variant="outline" onClick={onBack} disabled={isConfirming}>
          {t('common.back')}
        </Button>
        <Button type="submit" isLoading={isConfirming} loadingLabel={t('common.saving')}>
          {t('idCard.confirm')}
        </Button>
      </DialogFooter>
    </form>
  )
}
