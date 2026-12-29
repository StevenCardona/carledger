'use client'

import { Banknote, FileText, IdCard, Wrench, type LucideIcon } from 'lucide-react'
import { useTranslations } from 'next-intl'
import type { ReactNode } from 'react'
import { VehiclePlate } from '@/shared/components/VehiclePlate'
import type { UpcomingItem } from '@/shared/models/monthFigures'
import { countDays } from '@/shared/utils/countDays'
import { formatCop } from '@/shared/utils/formatCop'
import { formatDate } from '@/shared/utils/formatDate'
import { formatKm } from '@/shared/utils/formatKm'
import { readToday } from '@/shared/utils/readToday'
import { shortenName } from '@/shared/utils/shortenName'

interface UpcomingRowProps {
  item: UpcomingItem
  /** The one-tap action (Registrar pago, Registrar abono, Registrar mantenimiento, Ver conductor). */
  action: ReactNode
}

const kindIcons: Record<UpcomingItem['kind'], LucideIcon> = {
  Obligation: FileText,
  UsefulLife: FileText,
  Maintenance: Wrench,
  Licence: IdCard,
  Quota: Banknote,
}

/**
 * One pending item in a line: what, whose, when and what to do. On the phone the plate and the button go below.
 * How urgent it is comes from the heading of its group.
 */
export function UpcomingRow({ item, action }: UpcomingRowProps) {
  const t = useTranslations('upcoming.row')
  const tObligation = useTranslations('obligationTypes')
  const Icon = kindIcons[item.kind]
  const detail = readDetail(item, t)
  const when = readWhen(item, t)
  const isDateShown = item.kind !== 'Quota' && item.status !== 'UpToDate' && item.dueDate !== null

  return (
    <li className="grid grid-cols-[auto_minmax(0,1fr)_auto] items-center gap-x-3 gap-y-2.5 px-4 py-3 md:grid-cols-[auto_minmax(0,2fr)_minmax(8.5rem,1fr)_minmax(8rem,1fr)_13.5rem] md:gap-x-4">
      <Icon className="size-5 text-muted-foreground" aria-hidden="true" />
      <div className="min-w-0">
        <h3 className="font-semibold">{readTitle(item, t, tObligation)}</h3>
        {detail !== '' && <p className="text-caption text-muted-foreground">{detail}</p>}
      </div>
      <div className="text-right md:order-2 md:text-left">
        <p className="font-semibold whitespace-nowrap tabular-nums">{when}</p>
        {isDateShown && item.dueDate !== null && (
          <p className="text-caption whitespace-nowrap text-muted-foreground">{formatDate(item.dueDate)}</p>
        )}
      </div>
      <div className="col-span-3 flex flex-wrap items-center justify-between gap-2 empty:hidden md:contents">
        <div className="md:order-1">
          {item.plate !== null && (
            <VehiclePlate plate={item.plate} city={item.municipalityName ?? ''} isPublic={item.service === 'Public'} />
          )}
        </div>
        <div className="flex justify-end md:order-3">{action}</div>
      </div>
    </li>
  )
}

type Translate = ReturnType<typeof useTranslations<'upcoming.row'>>
type ObligationTranslate = ReturnType<typeof useTranslations<'obligationTypes'>>

function readTitle(item: UpcomingItem, t: Translate, tObligation: ObligationTranslate): string {
  if (item.kind === 'Maintenance') {
    return item.maintenanceName ?? ''
  }
  if (item.kind === 'Licence') {
    return tObligation('DrivingLicence')
  }
  if (item.kind === 'Quota') {
    const name = item.counterpartyName ?? shortenName(item.personName ?? '')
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

/** Under the title: the driver of a licence, or since when a quota is owed. */
function readDetail(item: UpcomingItem, t: Translate): string {
  if (item.kind === 'Licence') {
    return shortenName(item.personName ?? '')
  }
  if (item.kind === 'Quota' && item.dueDate !== null) {
    return t('quotaSince', { date: formatDate(item.dueDate) })
  }
  return ''
}

/** "Hace 3 días", "En 12 días", "Faltan 300 km", "Hasta 28 ago 2027", or the amount of a quota. */
function readWhen(item: UpcomingItem, t: Translate): string {
  if (item.kind === 'Quota') {
    return item.amount === null ? '' : formatCop(item.amount)
  }
  if (item.dueDate !== null) {
    if (item.status === 'UpToDate') {
      return t('until', { date: formatDate(item.dueDate) })
    }
    const today = readToday()
    const dayCount = countDays(today, item.dueDate)
    if (dayCount < 0) {
      return t('expiredAgo', { count: -dayCount })
    }
    if (dayCount === 0) {
      return t('today')
    }
    return t('inDays', { count: dayCount })
  }
  if (item.remainingKm !== null) {
    if (item.remainingKm < 0) {
      return t('kmOver', { km: formatKm(-item.remainingKm) })
    }
    return t('kmLeft', { km: formatKm(item.remainingKm) })
  }
  return ''
}
