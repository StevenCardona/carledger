'use client'

import { useTranslations } from 'next-intl'
import type { ReactNode } from 'react'
import { cn } from '@/lib/utils'
import { MovementIcon } from '@/shared/components/Figures/MovementIcon'
import { VehiclePlate } from '@/shared/components/VehiclePlate'
import type { UpcomingItem } from '@/shared/models/monthFigures'
import type { MovementCategory } from '@/shared/models/movementCategory'
import { countDays } from '@/shared/utils/countDays'
import { formatCop } from '@/shared/utils/formatCop'
import { formatDate } from '@/shared/utils/formatDate'
import { formatDayMonth } from '@/shared/utils/formatDayMonth'
import { formatKm } from '@/shared/utils/formatKm'
import { getInitials } from '@/shared/utils/getInitials'
import { readToday } from '@/shared/utils/readToday'

interface UpcomingCardProps {
  item: UpcomingItem
  /** The one-tap action (Registrar pago, Ya lo hice, Cobrar, Ver conductor). */
  action: ReactNode
}

const statusBorders = {
  Overdue: 'border-l-destructive',
  DueSoon: 'border-l-warning',
  UpToDate: 'border-l-success',
  NoData: 'border-l-border',
}

const badgeColours = {
  Overdue: 'bg-destructive-soft text-destructive-text',
  DueSoon: 'bg-warning-soft text-warning-text',
  UpToDate: 'bg-success-soft text-success-text',
  NoData: 'bg-muted text-muted-foreground',
}

/** One pending item (wireframe 08): what, when, whose, how urgent, and what to do. */
export function UpcomingCard({ item, action }: UpcomingCardProps) {
  const t = useTranslations('upcoming.card')
  const tObligation = useTranslations('obligationTypes')
  const today = readToday()

  return (
    <section
      className={cn('flex flex-col gap-2.5 rounded-2xl border-l-4 bg-card p-4 shadow-card', statusBorders[item.status])}
    >
      <div className="flex min-w-0 items-center gap-2.5">
        <MovementIcon category={readCategory(item)} />
        <h2 className="min-w-0 truncate text-[1.1rem] leading-tight font-bold">{readTitle(item, t, tObligation)}</h2>
      </div>
      <div className="flex flex-wrap items-center justify-between gap-2">
        <span className="font-semibold">{readWhen(item, today, t)}</span>
        <span className={cn('rounded-full px-2.5 py-0.5 text-caption font-semibold', badgeColours[item.status])}>
          {readBadge(item, t)}
        </span>
      </div>
      {item.kind === 'Licence' && (
        <div className="flex items-center gap-2">
          <span
            className="flex size-7 items-center justify-center rounded-full bg-primary-soft text-caption font-bold text-primary-hover"
            aria-hidden="true"
          >
            {getInitials(item.personName ?? '')}
          </span>
          <span className="text-caption text-muted-foreground">{item.personName}</span>
        </div>
      )}
      {item.kind === 'Quota' && item.dueDate !== null && (
        <span className="text-caption text-muted-foreground">
          {t('quotaSince', { date: formatDate(item.dueDate) })}
        </span>
      )}
      {item.kind !== 'Licence' && item.plate !== null && (
        <div className="flex items-center gap-2">
          <VehiclePlate plate={item.plate} city={item.municipalityName ?? ''} isPublic={item.service === 'Public'} />
        </div>
      )}
      {action !== null && <div className="mt-auto flex flex-wrap gap-2 pt-1">{action}</div>}
    </section>
  )
}

type Translate = ReturnType<typeof useTranslations<'upcoming.card'>>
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
  if (item.kind === 'Licence') {
    return tObligation('DrivingLicence')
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

/** "Venció hace 3 días", "En 12 días · 15 jul", "Faltan 300 km", "Hasta 28 ago", or the amount of a quota. */
function readWhen(item: UpcomingItem, today: string, t: Translate): string {
  if (item.kind === 'Quota') {
    return item.amount === null ? '' : formatCop(item.amount)
  }
  if (item.dueDate !== null) {
    const dayCount = countDays(today, item.dueDate)
    if (item.status === 'UpToDate') {
      return t('until', { date: formatDayMonth(item.dueDate) })
    }
    if (dayCount < 0) {
      return t('expiredAgo', { count: -dayCount })
    }
    if (dayCount === 0) {
      return t('today')
    }
    return t('inDays', { count: dayCount, date: formatDayMonth(item.dueDate) })
  }
  if (item.remainingKm !== null) {
    if (item.remainingKm < 0) {
      return t('kmOver', { km: formatKm(-item.remainingKm) })
    }
    return t('kmLeft', { km: formatKm(item.remainingKm) })
  }
  return ''
}

function readBadge(item: UpcomingItem, t: Translate): string {
  if (item.kind === 'Quota') {
    return item.quotaDirection === 'Incoming' ? t('toCollect') : t('toPay')
  }
  const badges = { Overdue: t('overdue'), DueSoon: t('dueSoon'), UpToDate: t('upToDate'), NoData: t('noData') }
  return badges[item.status]
}
