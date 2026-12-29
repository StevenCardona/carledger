'use client'

import { useTranslations } from 'next-intl'
import { cn } from '@/lib/utils'
import { formatCop } from '@/shared/utils/formatCop'
import { formatDayMonth } from '@/shared/utils/formatDayMonth'
import { formatKm } from '@/shared/utils/formatKm'
import type { HistoryItem } from '../../models/vehicleHistory'
import { describeHistoryItem } from '../../utils/describeHistoryItem'
import { ListRow } from '@/shared/components/ListRow'

interface MovementRowProps {
  item: HistoryItem
  /** Historial shows the km; Resumen keeps the row short. */
  showsKm: boolean
}

/** One movement: icon, what it was, "12 jun · 48.320 km · Terpel" and the amount, green with "+" or red. */
export function MovementRow({ item, showsKm }: MovementRowProps) {
  const t = useTranslations('vehicleDetail.movements')
  const description = describeHistoryItem(item)
  const dateText = formatDayMonth(item.date)
  const kmText = showsKm && description.km !== null ? formatKm(description.km) : null
  const detailParts = [dateText, kmText, ...description.details].filter((part): part is string => {
    return part !== null
  })
  const title = t(description.titleKey, description.titleValues)

  return (
    <ListRow category={description.category} title={title} detail={detailParts.join(' · ')}>
      <span
        className={cn(
          'font-bold whitespace-nowrap tabular-nums',
          description.direction === 'income' && 'text-success-text',
          description.direction === 'expense' && 'text-destructive-text',
          description.direction === 'none' && 'text-muted-foreground',
        )}
      >
        {formatCop(Math.abs(item.amount), { signed: description.direction === 'income' })}
      </span>
    </ListRow>
  )
}
