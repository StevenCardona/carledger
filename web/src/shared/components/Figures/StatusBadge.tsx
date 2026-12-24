'use client'

import { useTranslations } from 'next-intl'
import { cn } from '@/lib/utils'
import type { UpcomingItem } from '@/shared/models/monthFigures'

interface StatusBadgeProps {
  status: UpcomingItem['status']
}

const statusColours: Record<UpcomingItem['status'], string> = {
  Overdue: 'bg-destructive-soft text-destructive-text',
  DueSoon: 'bg-warning-soft text-warning-text',
  UpToDate: 'bg-success-soft text-success-text',
  NoData: 'bg-muted text-muted-foreground',
}

/** Vencido · Por vencer · Al día · Sin datos: the word and its colour (KB §16.1, never the colour alone). */
export function StatusBadge({ status }: StatusBadgeProps) {
  const t = useTranslations('obligationStatus')

  return (
    <span
      className={cn('rounded-full px-2.5 py-0.5 text-caption font-semibold whitespace-nowrap', statusColours[status])}
    >
      {t(status)}
    </span>
  )
}
