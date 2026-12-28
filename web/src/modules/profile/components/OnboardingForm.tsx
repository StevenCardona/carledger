'use client'

import { zodResolver } from '@hookform/resolvers/zod'
import { ArrowRight, Info, Mail, UserRound } from 'lucide-react'
import Image from 'next/image'
import { useTranslations } from 'next-intl'
import { Controller, useForm, useWatch } from 'react-hook-form'
import { Button } from '@/components/ui/button'
import { RequiredNote } from '@/shared/components/RequiredNote'
import { TextField } from '@/shared/components/TextField'
import { useValidationMessage } from '@/shared/hooks/useValidationMessage'
import { defaultAlertLeadDays } from '../constants/alertLeadDayOptions'
import { onboardingSchema, type OnboardingFormValues, type OnboardingValues } from '../schemas/onboardingSchema'
import { AlertLeadDaysField } from './AlertLeadDaysField'

interface OnboardingFormProps {
  defaultFullName: string
  email: string | undefined
  isSubmitting: boolean
  onSubmit: (values: OnboardingValues) => void
  onReadPolicy: () => void
}

/** Right side of onboarding (wireframe 02): name, email, alert lead days and the data policy. */
export function OnboardingForm({ defaultFullName, email, isSubmitting, onSubmit, onReadPolicy }: OnboardingFormProps) {
  const t = useTranslations()
  const validationMessage = useValidationMessage()
  const form = useForm<OnboardingFormValues, unknown, OnboardingValues>({
    resolver: zodResolver(onboardingSchema),
    defaultValues: {
      fullName: defaultFullName,
      alertLeadDays: defaultAlertLeadDays,
      hasAcceptedConsent: false,
    },
  })
  const nameError = form.formState.errors.fullName?.message
  const hasAcceptedConsent = useWatch({ control: form.control, name: 'hasAcceptedConsent' })

  const handleSubmit = form.handleSubmit((values) => {
    // Already saving: a second tap must not send the profile twice.
    if (isSubmitting) {
      return
    }
    onSubmit(values)
  })

  return (
    <form onSubmit={handleSubmit} className="flex w-full max-w-lg flex-col gap-5" noValidate>
      <Image src="/logo-mark.png" alt={t('app.name')} width={48} height={48} className="desktop:hidden" />
      <h1 className="text-h1">{t('onboarding.title')}</h1>
      <RequiredNote />

      <TextField
        id="onboarding-full-name"
        label={t('onboarding.nameLabel')}
        requirement="required"
        icon={UserRound}
        autoComplete="name"
        errorMessage={validationMessage(nameError)}
        {...form.register('fullName')}
      />

      {email !== undefined && (
        <TextField id="onboarding-email" label={t('onboarding.emailLabel')} icon={Mail} value={email} readOnly />
      )}

      <Controller
        control={form.control}
        name="alertLeadDays"
        render={({ field }) => {
          return (
            <AlertLeadDaysField value={field.value} onChange={field.onChange} hint={t('onboarding.leadDaysHint')} />
          )
        }}
      />

      <p className="flex items-start gap-2 rounded-lg bg-info-soft p-3 text-caption">
        <Info className="mt-0.5 size-4 shrink-0 text-info" aria-hidden="true" />
        {t('onboarding.cityNotice')}
      </p>

      <div className="flex items-start gap-3">
        <input
          id="onboarding-consent"
          type="checkbox"
          aria-required
          className="mt-1 size-4 shrink-0 accent-primary"
          {...form.register('hasAcceptedConsent')}
        />
        <div>
          <label htmlFor="onboarding-consent">
            {t('onboarding.consent')}{' '}
            <span className="font-semibold text-destructive-text" aria-hidden="true">
              *
            </span>
          </label>{' '}
          <button
            type="button"
            className="font-semibold text-primary underline-offset-4 hover:underline"
            onClick={onReadPolicy}
          >
            {t('onboarding.readPolicy')}
          </button>
        </div>
      </div>

      <div className="flex flex-col gap-2">
        <Button
          type="submit"
          size="lg"
          disabled={!hasAcceptedConsent}
          isLoading={isSubmitting}
          loadingLabel={t('onboarding.finishing')}
        >
          {t('common.continue')}
          <ArrowRight aria-hidden="true" />
        </Button>
        {!hasAcceptedConsent && (
          <p className="text-center text-caption text-muted-foreground">{t('onboarding.consentHint')}</p>
        )}
      </div>
    </form>
  )
}
