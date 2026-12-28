'use client'

import { ArrowRight } from 'lucide-react'
import Link from 'next/link'
import { useTranslations } from 'next-intl'
import { Skeleton } from '@/components/ui/skeleton'
import { ErrorState } from '@/shared/components/ErrorState'
import { PendingRow } from '@/shared/components/Figures/PendingRow'
import { defaultUpcomingStatuses, useUpcoming } from '@/shared/hooks/useUpcoming'

const shownItemCount = 4

/** The top of Pendientes in the rail of Inicio, with "Ver pendientes →". */
export function HomePendingCard() {
  const t = useTranslations('home.pending')
  const upcomingQuery = useUpcoming(defaultUpcomingStatuses, [])
  const upcoming = upcomingQuery.data

  return (
    <section className="rounded-2xl bg-card p-4 shadow-card">
      <div className="mb-3 flex flex-wrap items-center justify-between gap-2">
        <h2 className="flex items-center gap-2 text-h3">
          {t('title')}
          {upcoming !== undefined && upcoming.badge > 0 && (
            <span className="rounded-full bg-destructive-soft px-2 py-0.5 text-caption font-bold text-destructive-text">
              {upcoming.badge}
            </span>
          )}
        </h2>
        <Link href="/upcoming" className="inline-flex items-center gap-1 text-caption font-semibold text-primary">
          {t('seeAll')}
          <ArrowRight className="size-4" aria-hidden="true" />
        </Link>
      </div>
      {upcomingQuery.isPending && <Skeleton className="h-32" />}
      {upcoming === undefined && upcomingQuery.isError && (
        <ErrorState
          onRetry={() => {
            void upcomingQuery.refetch()
          }}
        />
      )}
      {upcoming !== undefined && upcoming.items.length === 0 && (
        <p className="text-caption text-muted-foreground">{t('nothing')}</p>
      )}
      {upcoming !== undefined &&
        upcoming.items.slice(0, shownItemCount).map((item, itemIndex) => {
          return <PendingRow key={itemIndex} item={item} />
        })}
    </section>
  )
}
