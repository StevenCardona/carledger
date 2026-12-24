'use client'

import { useTranslations } from 'next-intl'
import { Button } from '@/components/ui/button'
import type { MissingFact } from '../../utils/findMissingFacts'
import { MovementIcon } from '@/shared/components/Figures/MovementIcon'

interface CompleteProfileCardProps {
  missingFacts: MissingFact[]
  onAdd: () => void
}

/** "Completa tu ficha": the editable facts still empty; hidden once everything is filled. */
export function CompleteProfileCard({ missingFacts, onAdd }: CompleteProfileCardProps) {
  const t = useTranslations('vehicleDetail.summary')

  if (missingFacts.length === 0) {
    return null
  }

  return (
    <section className="rounded-2xl bg-card p-4 shadow-card sm:p-5">
      <div className="mb-1 flex items-center justify-between gap-2">
        <h2 className="text-h3">{t('completeTitle')}</h2>
        <span className="text-caption text-muted-foreground">{t('completeCount', { count: missingFacts.length })}</span>
      </div>
      <p className="mb-3 text-caption text-muted-foreground">{t('completeDescription')}</p>
      {missingFacts.map((missingFact) => {
        return (
          <div key={missingFact} className="flex items-center gap-3 border-t py-3 first-of-type:border-t-0">
            <MovementIcon category="legal" />
            <div className="min-w-0 flex-1">
              <div className="font-semibold">{t(`missing.${missingFact}`)}</div>
              <span className="text-caption text-muted-foreground">{t(`missing.${missingFact}Hint`)}</span>
            </div>
            <Button type="button" size="sm" variant="secondary" onClick={onAdd}>
              {t('add')}
            </Button>
          </div>
        )
      })}
    </section>
  )
}
