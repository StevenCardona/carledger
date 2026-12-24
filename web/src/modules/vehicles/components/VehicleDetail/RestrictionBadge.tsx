'use client'

import { useTranslations } from 'next-intl'
import { HelpTip } from '@/shared/components/HelpTip'
import { useTodayRestriction } from '../../hooks/vehicleDetail/useTodayRestriction'

interface RestrictionBadgeProps {
  vehicleId: string
}

/** "Hoy no circula": only when the city has a pico y placa rule in force and it applies today. */
export function RestrictionBadge({ vehicleId }: RestrictionBadgeProps) {
  const t = useTranslations('vehicleDetail.restriction')
  const restrictionQuery = useTodayRestriction(vehicleId)
  const restriction = restrictionQuery.data

  if (restriction === undefined || !restriction.hasRule || !restriction.isRestricted) {
    return null
  }

  return (
    <span className="inline-flex items-center gap-1">
      <span className="rounded-full bg-warning-soft px-2.5 py-0.5 text-caption font-semibold text-warning-text">
        {t('today')}
      </span>
      <HelpTip text={t('help')} topic={t('topic')} />
    </span>
  )
}
