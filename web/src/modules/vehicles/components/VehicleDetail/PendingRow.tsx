'use client'

import { useTranslations } from 'next-intl'
import { cn } from '@/lib/utils'
import { formatCop } from '@/shared/utils/formatCop'
import { formatDate } from '@/shared/utils/formatDate'
import { formatKm } from '@/shared/utils/formatKm'
import { toBusinessDate } from '@/shared/utils/toBusinessDate'
import type { UpcomingItem } from '../../models/vehicleSummary'
import type { MovementCategory } from '../../utils/describeHistoryItem'
import { MovementIcon } from './MovementIcon'

interface PendingRowProps {
  item: UpcomingItem
}

/** One pending item: what it is, when or in how many km, and how urgent. */
export function PendingRow({ item }: PendingRowProps) {
  const t = useTranslations('vehicleDetail.upcoming')
  const tObligation = useTranslations('obligationTypes')
  const category = readCategory(item)

  return (
    <div className="flex items-center gap-3 border-t py-3 first-of-type:border-t-0 first-of-type:pt-0">
      <MovementIcon category={category} />
      <div className="min-w-0 flex-1">
        <div className="truncate font-semibold">{readTitle(item, t, tObligation)}</div>
        <span className="text-caption text-muted-foreground">{readDetail(item, t)}</span>
      </div>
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
        <span
          className={cn(
            'rounded-full px-2.5 py-0.5 text-xs font-semibold whitespace-nowrap',
            item.status === 'Overdue'
              ? 'bg-destructive-soft text-destructive-text'
              : 'bg-warning-soft text-warning-text',
          )}
        >
          {readBadge(item, t)}
        </span>
      )}
    </div>
  )
}

type Translate = ReturnType<typeof useTranslations<'vehicleDetail.upcoming'>>
type ObligationTranslate = ReturnType<typeof useTranslations<'obligationTypes'>>

function readCategory(item: UpcomingItem): MovementCategory {
  if (item.kind === 'Maintenance') {
    return 'maintenance'
  }
  if (item.kind === 'Quota') {
    return 'money'
  }
  return 'legal'
}

function readTitle(item: UpcomingItem, t: Translate, tObligation: ObligationTranslate): string {
  if (item.kind === 'Maintenance') {
    return item.maintenanceName ?? ''
  }
  if (item.kind === 'Quota') {
    const name = item.counterpartyName ?? item.personName ?? ''
    if (item.quotaDirection === 'Incoming') {
      return t('owesYou', { name })
    }
    return t('youOwe', { name })
  }
  if (item.obligationType !== null) {
    return tObligation(item.obligationType)
  }
  return ''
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
  const today = toBusinessDate(new Date().toISOString())
  const dayCount = countDays(today, item.dueDate)
  if (dayCount <= 0) {
    return t('today')
  }
  return t('days', { count: dayCount })
}

function countDays(fromDate: string, toDate: string): number {
  const millisecondsPerDay = 24 * 60 * 60 * 1000
  const fromTime = Date.parse(`${fromDate}T00:00:00Z`)
  const toTime = Date.parse(`${toDate}T00:00:00Z`)
  return Math.round((toTime - fromTime) / millisecondsPerDay)
}
