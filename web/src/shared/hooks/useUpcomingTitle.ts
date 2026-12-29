import { useTranslations } from 'next-intl'
import type { UpcomingItem } from '@/shared/models/monthFigures'
import { shortenName } from '@/shared/utils/shortenName'

/** What a pending item is, the same words everywhere: "SOAT", "Cambio de aceite", "Carlos Restrepo te debe". */
export function useUpcomingTitle(): (item: UpcomingItem) => string {
  const t = useTranslations('upcomingTitle')
  const tObligation = useTranslations('obligationTypes')

  return (item) => {
    if (item.kind === 'Maintenance') {
      return item.maintenanceName ?? ''
    }
    if (item.kind === 'Licence') {
      return tObligation('DrivingLicence')
    }
    if (item.kind === 'Quota') {
      const name = item.counterpartyName ?? shortenName(item.personName ?? '')
      return item.quotaDirection === 'Outgoing' ? t('youOwe', { name }) : t('owesYou', { name })
    }
    return item.obligationType === null ? '' : tObligation(item.obligationType)
  }
}
