'use client'

import { Camera, TriangleAlert } from 'lucide-react'
import { useTranslations } from 'next-intl'
import { Button } from '@/components/ui/button'
import type { CardDifference } from '../../models/newVehicle'

interface CardDifferencesStepProps {
  differences: CardDifference[]
  onUseCardValue: (difference: CardDifference) => void
  onRetakePhotos: () => void
}

/** The API found data that does not match the card (wireframe 05c): use the card's value or take another photo. */
export function CardDifferencesStep({ differences, onUseCardValue, onRetakePhotos }: CardDifferencesStepProps) {
  const t = useTranslations('addVehicle')

  return (
    <section className="flex flex-col gap-5 rounded-xl bg-card p-4 shadow-card sm:p-6">
      <div className="flex items-start gap-3">
        <TriangleAlert className="size-8 shrink-0 text-warning" aria-hidden="true" />
        <div>
          <h2 className="text-h2">{t('differences.title')}</h2>
          <p className="mt-1 text-muted-foreground">{t('differences.intro')}</p>
        </div>
      </div>
      <ul className="flex flex-col gap-4">
        {differences.map((difference) => {
          return (
            <li key={difference.field} className="flex flex-col gap-3 rounded-lg border p-4">
              <h3 className="font-semibold">{t(`form.${difference.field}`)}</h3>
              <dl className="grid grid-cols-2 gap-4">
                <div>
                  <dt className="text-caption text-muted-foreground">{t('differences.typed')}</dt>
                  <dd className="text-h3 line-through decoration-destructive">{difference.formValue}</dd>
                </div>
                <div>
                  <dt className="text-caption text-muted-foreground">{t('differences.onCard')}</dt>
                  <dd className="text-h3 text-success-text">{difference.cardValue}</dd>
                </div>
              </dl>
              <Button
                type="button"
                className="self-start"
                onClick={() => {
                  onUseCardValue(difference)
                }}
              >
                {t('differences.useCardValue')}
              </Button>
            </li>
          )
        })}
      </ul>
      <div className="flex justify-end">
        <Button type="button" variant="outline" onClick={onRetakePhotos}>
          <Camera aria-hidden="true" />
          {t('differences.retakePhoto')}
        </Button>
      </div>
    </section>
  )
}
