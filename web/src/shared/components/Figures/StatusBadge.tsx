'use client'

import { useTranslations } from 'next-intl'
import { Badge, type BadgeTone } from '@/shared/components/Badge'
import type { UpcomingItem } from '@/shared/models/monthFigures'

interface StatusBadgeProps {
  status: UpcomingItem['status']
  /** Another word for the same status: a licence is "Vencida", not "Vencido". */
  label?: string
}

const statusTones: Record<UpcomingItem['status'], BadgeTone> = {
  Overdue: 'destructive',
  DueSoon: 'warning',
  UpToDate: 'success',
  NoData: 'neutral',
}

/** Vencido · Por vencer · Al día · Sin datos: the word and its colour (KB §16.1, never the colour alone). */
export function StatusBadge({ status, label }: StatusBadgeProps) {
  const t = useTranslations('obligationStatus')

  return <Badge tone={statusTones[status]}>{label ?? t(status)}</Badge>
}
