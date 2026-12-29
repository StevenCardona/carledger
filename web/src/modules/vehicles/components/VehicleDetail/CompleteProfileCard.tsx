'use client'

import { useTranslations } from 'next-intl'
import { Button } from '@/components/ui/button'
import type { MissingFact } from '../../utils/findMissingFacts'
import { ListRow } from '@/shared/components/ListRow'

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
      <ul>
        {missingFacts.map((missingFact) => {
          return (
            <ListRow
              key={missingFact}
              category="legal"
              title={t(`missing.${missingFact}`)}
              detail={t(`missing.${missingFact}Hint`)}
            >
              <Button type="button" size="sm" variant="secondary" onClick={onAdd}>
                {t('add')}
              </Button>
            </ListRow>
          )
        })}
      </ul>
    </section>
  )
}
