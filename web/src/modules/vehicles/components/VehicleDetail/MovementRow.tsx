'use client'

import { useTranslations } from 'next-intl'
import { cn } from '@/lib/utils'
import { formatCop } from '@/shared/utils/formatCop'
import { formatDayMonth } from '@/shared/utils/formatDayMonth'
import { formatKm } from '@/shared/utils/formatKm'
import type { HistoryItem } from '../../models/vehicleHistory'
import { describeHistoryItem } from '../../utils/describeHistoryItem'
import { MovementIcon } from '@/shared/components/Figures/MovementIcon'

interface MovementRowProps {
  item: HistoryItem
  /** Historial shows the km; Resumen keeps the row short. */
  showsKm: boolean
}

/** One movement: icon, what it was, "12 jun · 48.320 km · Terpel" and the signed amount. */
export function MovementRow({ item, showsKm }: MovementRowProps) {
  const t = useTranslations('vehicleDetail.movements')
  const description = describeHistoryItem(item)
  const dateText = formatDayMonth(item.date)
  const kmText = showsKm && description.km !== null ? formatKm(description.km) : null
  const detailParts = [dateText, kmText, ...description.details].filter((part): part is string => {
    return part !== null
  })
  const title = t(description.titleKey, description.titleValues)
  const amount = readSignedAmount(item.amount, description.direction)

  return (
    <div className="flex items-center gap-3 border-t py-3 first:border-t-0 first:pt-0">
      <MovementIcon category={description.category} />
      <div className="min-w-0 flex-1">
        <strong className="block truncate font-semibold">{title}</strong>
        <span className="block truncate text-caption text-muted-foreground">{detailParts.join(' · ')}</span>
      </div>
      <span
        className={cn(
          'font-bold whitespace-nowrap tabular-nums',
          description.direction === 'income' && 'text-success-text',
          description.direction === 'expense' && 'text-destructive-text',
          description.direction === 'none' && 'text-muted-foreground',
        )}
      >
        {formatCop(amount, { signed: description.direction !== 'none' })}
      </span>
    </div>
  )
}

function readSignedAmount(amount: number, direction: string): number {
  if (direction === 'expense') {
    return -Math.abs(amount)
  }
  return Math.abs(amount)
}
