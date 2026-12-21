'use client'

import { zodResolver } from '@hookform/resolvers/zod'
import { ArrowRight, Info, LoaderCircle } from 'lucide-react'
import Image from 'next/image'
import { useTranslations } from 'next-intl'
import { Controller, useForm, useWatch } from 'react-hook-form'
import { Button } from '@/components/ui/button'
import { Input } from '@/components/ui/input'
import { Label } from '@/components/ui/label'
import { FieldError } from '@/shared/components/FieldError'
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
      <div className="flex flex-col gap-2">
        <span className="text-caption font-semibold text-primary">{t('onboarding.step')}</span>
        <h1 className="text-h1">{t('onboarding.title')}</h1>
      </div>

      <div className="flex flex-col gap-2">
        <Label htmlFor="onboarding-full-name">{t('onboarding.nameLabel')}</Label>
        <Input
          id="onboarding-full-name"
          autoComplete="name"
          aria-invalid={nameError !== undefined}
          aria-describedby="onboarding-full-name-error"
          {...form.register('fullName')}
        />
        <FieldError id="onboarding-full-name-error" message={validationMessage(nameError)} />
      </div>

      {email !== undefined && (
        <div className="flex flex-col gap-2">
          <Label htmlFor="onboarding-email">{t('onboarding.emailLabel')}</Label>
          <Input id="onboarding-email" value={email} readOnly />
        </div>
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
          className="mt-0.5 size-6 shrink-0 accent-primary"
          {...form.register('hasAcceptedConsent')}
        />
        <div>
          <label htmlFor="onboarding-consent">{t('onboarding.consent')}</label>{' '}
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
        <Button type="submit" size="lg" disabled={!hasAcceptedConsent} aria-busy={isSubmitting} aria-live="polite">
          {isSubmitting && <LoaderCircle className="animate-spin" aria-hidden="true" />}
          {isSubmitting && t('onboarding.finishing')}
          {!isSubmitting && t('common.continue')}
          {!isSubmitting && <ArrowRight aria-hidden="true" />}
        </Button>
        {!hasAcceptedConsent && (
          <p className="text-center text-caption text-muted-foreground">{t('onboarding.consentHint')}</p>
        )}
      </div>
    </form>
  )
}
