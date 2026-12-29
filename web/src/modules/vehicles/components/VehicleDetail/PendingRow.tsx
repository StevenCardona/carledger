'use client'

import { useTranslations } from 'next-intl'
import { cn } from '@/lib/utils'
import { formatCop } from '@/shared/utils/formatCop'
import { formatDate } from '@/shared/utils/formatDate'
import { formatKm } from '@/shared/utils/formatKm'
import { countDays } from '@/shared/utils/countDays'
import { readToday } from '@/shared/utils/readToday'
import type { UpcomingItem } from '@/shared/models/monthFigures'
import type { MovementCategory } from '@/shared/models/movementCategory'
import { Badge } from '@/shared/components/Badge'
import { ListRow } from '@/shared/components/ListRow'
import { useUpcomingTitle } from '@/shared/hooks/useUpcomingTitle'

interface PendingRowProps {
  item: UpcomingItem
}

/** One pending item: what it is, when or in how many km, and how urgent. */
export function PendingRow({ item }: PendingRowProps) {
  const t = useTranslations('vehicleDetail.upcoming')
  const readUpcomingTitle = useUpcomingTitle()

  return (
    <ListRow category={readCategory(item)} title={readUpcomingTitle(item)} detail={readDetail(item, t)}>
      {item.kind === 'Quota' && item.amount !== null && (
        <strong
          className={cn(
            'tabular-nums',
            item.quotaDirection === 'Incoming' ? 'text-success-text' : 'text-destructive-text',
          )}
        >
          {formatCop(item.amount)}
        </strong>
      )}
      {item.kind !== 'Quota' && (
        <Badge tone={item.status === 'Overdue' ? 'destructive' : 'warning'}>{readBadge(item, t)}</Badge>
      )}
    </ListRow>
  )
}

type Translate = ReturnType<typeof useTranslations<'vehicleDetail.upcoming'>>

function readCategory(item: UpcomingItem): MovementCategory {
  if (item.kind === 'Maintenance') {
    return 'maintenance'
  }
  if (item.kind === 'Quota') {
    return 'money'
  }
  return 'legal'
}

function readDetail(item: UpcomingItem, t: Translate): string {
  if (item.kind === 'Quota') {
    return item.dueDate === null ? '' : t('since', { date: formatDate(item.dueDate) })
  }
  if (item.dueDate !== null) {
    const date = formatDate(item.dueDate)
    if (item.status === 'Overdue') {
      return t('expiredOn', { date })
    }
    return t('dueOn', { date })
  }
  if (item.remainingKm !== null) {
    if (item.remainingKm < 0) {
      return t('kmOver', { km: formatKm(-item.remainingKm) })
    }
    return t('kmLeft', { km: formatKm(item.remainingKm) })
  }
  return ''
}

/** "12 días" until a date, "Vencido" once it passed, "Pronto" for km. */
function readBadge(item: UpcomingItem, t: Translate): string {
  if (item.status === 'Overdue') {
    return t('overdue')
  }
  if (item.dueDate === null) {
    return t('soon')
  }
  const today = readToday()
  const dayCount = countDays(today, item.dueDate)
  if (dayCount <= 0) {
    return t('today')
  }
  return t('days', { count: dayCount })
}
