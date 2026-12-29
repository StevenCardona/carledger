import { useTranslations } from 'next-intl'
import type { UpcomingItem } from '@/shared/models/monthFigures'
import { countDays } from '@/shared/utils/countDays'
import { formatCop } from '@/shared/utils/formatCop'
import { readToday } from '@/shared/utils/readToday'
import { shortenName } from '@/shared/utils/shortenName'

/** The tag on a vehicle card photo for its most urgent pending item; undefined when there is none. */
export function useVehicleAlert(item: UpcomingItem | null): { text: string; isOverdue: boolean } | undefined {
  const tObligation = useTranslations('obligationTypes')
  const tAlert = useTranslations('vehicles.alert')
  if (item === null) {
    return undefined
  }
  const text = readAlertText(item, tAlert, tObligation)
  return { text, isOverdue: item.status === 'Overdue' }
}

type AlertTranslate = ReturnType<typeof useTranslations<'vehicles.alert'>>
type ObligationTranslate = ReturnType<typeof useTranslations<'obligationTypes'>>

/** "SOAT · 12 días", "Cambio de aceite · Vencido", "Carlos te debe · $180.000". */
function readAlertText(item: UpcomingItem, tAlert: AlertTranslate, tObligation: ObligationTranslate): string {
  const what = readAlertWhat(item, tAlert, tObligation)
  if (item.kind === 'Quota') {
    return item.amount === null ? what : `${what} · ${formatCop(item.amount)}`
  }
  if (item.status === 'Overdue') {
    return `${what} · ${tAlert('overdue')}`
  }
  if (item.dueDate === null) {
    return `${what} · ${tAlert('soon')}`
  }
  const dayCount = countDays(readToday(), item.dueDate)
  return `${what} · ${tAlert('days', { count: dayCount })}`
}

function readAlertWhat(item: UpcomingItem, tAlert: AlertTranslate, tObligation: ObligationTranslate): string {
  if (item.kind === 'Maintenance') {
    return item.maintenanceName ?? ''
  }
  if (item.kind === 'Quota') {
    return tAlert('owesYou', { name: item.counterpartyName ?? shortenName(item.personName ?? '') })
  }
  if (item.kind === 'Licence') {
    return tObligation('DrivingLicence')
  }
  return item.obligationType === null ? '' : tObligation(item.obligationType)
}
