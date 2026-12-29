'use client'

import { useTranslations } from 'next-intl'
import { useState } from 'react'
import { Skeleton } from '@/components/ui/skeleton'
import { cn } from '@/lib/utils'
import { ChoiceChips } from '@/shared/components/ChoiceChips'
import type { QuotaPeriods } from '@/shared/models/quotaPeriods'
import { formatCop } from '@/shared/utils/formatCop'
import { formatDayMonth } from '@/shared/utils/formatDayMonth'
import { buildPersonActivity } from '../utils/buildPersonActivity'

interface PersonActivityProps {
  firstName: string
  periods: QuotaPeriods | undefined
}

type ActivityFilter = 'all' | 'deliveries' | 'events'

/** "Lo que ha pasado con Carlos" (D-43): the month's deliveries and novedades, newest first, in a list that scrolls. */
export function PersonActivity({ firstName, periods }: PersonActivityProps) {
  const t = useTranslations('people.activity')
  const [filter, setFilter] = useState<ActivityFilter>('all')

  if (periods === undefined) {
    return <Skeleton className="h-48 rounded-2xl" />
  }
  const items = buildPersonActivity(periods.periods, periods.events).filter((item) => {
    return filter === 'all' || item.group === filter
  })

  return (
    <section className="rounded-2xl bg-card p-4 shadow-card sm:p-5">
      <div className="mb-3 flex flex-wrap items-center justify-between gap-2">
        <h2 id="person-activity" className="text-h3">
          {t('title', { name: firstName })}
        </h2>
        <ChoiceChips
          labelledBy="person-activity"
          value={filter}
          options={[
            { value: 'all', label: t('filters.all') },
            { value: 'deliveries', label: t('filters.deliveries') },
            { value: 'events', label: t('filters.events') },
          ]}
          onChange={setFilter}
        />
      </div>
      {items.length === 0 && <p className="text-caption text-muted-foreground">{t('none')}</p>}
      <ul
        // Reachable with the keyboard, so it can be scrolled without a mouse.
        tabIndex={0}
        aria-labelledby="person-activity"
        className="-mr-2 flex max-h-80 flex-col overflow-y-auto pr-2 outline-none focus-visible:ring-3 focus-visible:ring-ring/50"
      >
        {items.map((item) => {
          if (item.kind === 'NotApplicable') {
            return (
              <li
                key={item.key}
                className="flex items-center justify-between gap-3 border-t bg-muted/60 px-2 py-1.5 text-caption text-muted-foreground first:border-t-0"
              >
                <span>{t(`kinds.${item.kind}`)}</span>
                <span>{formatDayMonth(item.date)}</span>
              </li>
            )
          }
          return (
            <li key={item.key} className="flex items-center gap-3 border-t py-2.5 first:border-t-0">
              <div className="min-w-0 flex-1">
                <strong className="block">{t(`kinds.${item.kind}`)}</strong>
                <span className="text-caption text-muted-foreground">{formatDayMonth(item.date)}</span>
              </div>
              {item.amount !== null && (
                <span
                  className={cn(
                    'font-semibold',
                    item.kind === 'PartialPayment'
                      ? 'rounded-full bg-warning-soft px-2.5 py-0.5 text-warning-text'
                      : 'text-success-text',
                  )}
                >
                  +{formatCop(item.amount)}
                </span>
              )}
            </li>
          )
        })}
      </ul>
    </section>
  )
}
