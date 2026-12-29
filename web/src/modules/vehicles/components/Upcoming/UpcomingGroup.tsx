'use client'

import { useTranslations } from 'next-intl'
import { cn } from '@/lib/utils'
import type { UpcomingItem } from '@/shared/models/monthFigures'
import type { UpcomingStatusFilter } from '@/shared/models/upcomingList'
import { upcomingStatusColours } from '../../constants/upcomingStatusColours'
import { UpcomingAction } from './UpcomingAction'
import { UpcomingRow } from './UpcomingRow'

interface UpcomingGroupProps {
  status: UpcomingStatusFilter
  items: UpcomingItem[]
}

/** The items of one status under its name: the heading says how urgent they are, so the rows stay quiet. */
export function UpcomingGroup({ status, items }: UpcomingGroupProps) {
  const t = useTranslations('upcoming.statuses')
  const colours = upcomingStatusColours[status]
  const headingId = `upcoming-${status}`

  return (
    <section aria-labelledby={headingId}>
      <h2 id={headingId} className={cn('mb-2 flex items-center gap-2 font-semibold', colours.text)}>
        <span className={cn('size-2.5 rounded-full', colours.dot)} aria-hidden="true" />
        {t(status)}
        <span className="font-normal text-muted-foreground tabular-nums">{items.length}</span>
      </h2>
      <ul className="divide-y rounded-2xl bg-card shadow-card">
        {items.map((item, itemIndex) => {
          return <UpcomingRow key={itemIndex} item={item} action={<UpcomingAction item={item} />} />
        })}
      </ul>
    </section>
  )
}
