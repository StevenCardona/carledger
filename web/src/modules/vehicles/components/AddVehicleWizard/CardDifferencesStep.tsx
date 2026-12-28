'use client'

import { ArrowLeft, Camera, TriangleAlert } from 'lucide-react'
import { useTranslations } from 'next-intl'
import type { ReactNode } from 'react'
import { Button } from '@/components/ui/button'
import type { CardDifference } from '../../models/newVehicle'
import { WizardActions } from './WizardActions'

interface CardDifferencesStepProps {
  differences: CardDifference[]
  onUseCardValue: (difference: CardDifference) => void
  /** "Corregir mi dato" and "Atrás": back to the form. */
  onBackToForm: () => void
  onRetakePhotos: () => void
  /** The "Vista previa" panel on the right. */
  preview: ReactNode
}

/** The API found data that does not match the card (wireframe 05c): use the card's value or fix it. */
export function CardDifferencesStep({
  differences,
  onUseCardValue,
  onBackToForm,
  onRetakePhotos,
  preview,
}: CardDifferencesStepProps) {
  const t = useTranslations('addVehicle')

  return (
    <div className="grid grid-cols-1 items-start gap-6 desktop:grid-cols-[1.7fr_1fr]">
      <section className="flex flex-col rounded-2xl bg-card p-6 shadow-card">
        <h2 className="text-h2">{t('differences.title')}</h2>
        {differences.map((difference) => {
          return (
            <div key={difference.field} className="mt-4 flex flex-col gap-6">
              <div className="flex items-start gap-4 rounded-xl border-l-4 border-warning bg-warning-soft p-4 text-warning-text">
                <TriangleAlert className="mt-0.5 size-5 shrink-0" aria-hidden="true" />
                <div>
                  <strong>
                    {t('differences.found')} · {t(`form.${difference.field}`)}
                  </strong>
                  <p className="mt-1">
                    {t('differences.detail', { cardValue: difference.cardValue, formValue: difference.formValue })}
                  </p>
                </div>
              </div>
              <div className="grid gap-4 sm:grid-cols-2">
                <div className="flex flex-col items-center gap-2 rounded-2xl border p-6 text-center">
                  <span className="text-caption text-muted-foreground">{t('differences.typed')}</span>
                  <span className="text-h3 font-normal text-muted-foreground line-through">{difference.formValue}</span>
                  <Button type="button" variant="outline" size="sm" onClick={onBackToForm}>
                    {t('differences.fixMine')}
                  </Button>
                </div>
                <div className="flex flex-col items-center gap-2 rounded-2xl border p-6 text-center">
                  <span className="text-caption text-muted-foreground">{t('differences.onCard')}</span>
                  <span className="text-h3 font-bold">{difference.cardValue}</span>
                  <Button
                    type="button"
                    size="sm"
                    onClick={() => {
                      onUseCardValue(difference)
                    }}
                  >
                    {t('differences.useCardValue')}
                  </Button>
                </div>
              </div>
            </div>
          )
        })}
        <WizardActions
          start={
            <Button type="button" variant="outline" onClick={onBackToForm}>
              <ArrowLeft aria-hidden="true" />
              {t('differences.back')}
            </Button>
          }
          end={
            <Button type="button" variant="outline" onClick={onRetakePhotos}>
              <Camera aria-hidden="true" />
              {t('differences.retakePhoto')}
            </Button>
          }
        />
      </section>
      {preview}
    </div>
  )
}
