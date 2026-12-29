'use client'

import { useTranslations } from 'next-intl'
import type { UpcomingItem } from '../../models/vehicleSummary'
import { PendingRow } from './PendingRow'

interface PendingCardProps {
  items: UpcomingItem[]
}

/** "Pendiente con este vehículo": its Vencido and Por vencer items (BC-12), most urgent first. */
export function PendingCard({ items }: PendingCardProps) {
  const t = useTranslations('vehicleDetail.summary')

  return (
    <section className="rounded-2xl bg-card p-4 shadow-card sm:p-5">
      <h2 className="mb-3 text-h3">{t('pendingTitle')}</h2>
      {items.length === 0 && <p className="text-caption text-muted-foreground">{t('nothingPending')}</p>}
      <ul>
        {items.map((item, itemIndex) => {
          return <PendingRow key={`${item.kind}-${itemIndex}`} item={item} />
        })}
      </ul>
    </section>
  )
}
