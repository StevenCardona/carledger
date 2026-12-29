import { useTranslations } from 'next-intl'
import type { UpcomingItem } from '@/shared/models/monthFigures'
import { countDays } from '@/shared/utils/countDays'
import { formatCop } from '@/shared/utils/formatCop'
import { readToday } from '@/shared/utils/readToday'
import { useUpcomingTitle } from '@/shared/hooks/useUpcomingTitle'

/** The tag on a vehicle card photo for its most urgent pending item; undefined when there is none. */
export function useVehicleAlert(item: UpcomingItem | null): { text: string; isOverdue: boolean } | undefined {
  const readUpcomingTitle = useUpcomingTitle()
  const tAlert = useTranslations('vehicles.alert')
  if (item === null) {
    return undefined
  }
  const text = readAlertText(item, readUpcomingTitle(item), tAlert)
  return { text, isOverdue: item.status === 'Overdue' }
}

type AlertTranslate = ReturnType<typeof useTranslations<'vehicles.alert'>>

/** "SOAT · 12 días", "Cambio de aceite · Vencido", "Carlos te debe · $180.000". */
function readAlertText(item: UpcomingItem, title: string, tAlert: AlertTranslate): string {
  if (item.kind === 'Quota') {
    return item.amount === null ? title : `${title} · ${formatCop(item.amount)}`
  }
  if (item.status === 'Overdue') {
    return `${title} · ${tAlert('overdue')}`
  }
  if (item.dueDate === null) {
    return `${title} · ${tAlert('soon')}`
  }
  const dayCount = countDays(readToday(), item.dueDate)
  return `${title} · ${tAlert('days', { count: dayCount })}`
}
