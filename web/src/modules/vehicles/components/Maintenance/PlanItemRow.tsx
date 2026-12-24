'use client'

import { Wrench } from 'lucide-react'
import { useTranslations } from 'next-intl'
import { Button } from '@/components/ui/button'
import { cn } from '@/lib/utils'
import { formatDate } from '@/shared/utils/formatDate'
import { formatKm } from '@/shared/utils/formatKm'
import type { MaintenancePlanItem } from '../../models/maintenance'
import { readPlanProgress } from '../../utils/readPlanProgress'
import { StatusBadge } from '@/shared/components/Figures/StatusBadge'

interface PlanItemRowProps {
  item: MaintenancePlanItem
  onAdjust: () => void
}

const barColours = {
  Overdue: 'bg-destructive',
  DueSoon: 'bg-warning',
  UpToDate: 'bg-success',
  NoData: 'bg-muted-foreground',
}

/** One plan item (wireframe 06): name, a bar of the interval used, km left and about when; or "¿cuándo fue la última?". */
export function PlanItemRow({ item, onAdjust }: PlanItemRowProps) {
  const t = useTranslations('maintenance.plan')
  const progress = readPlanProgress(item)
  const hasLast = item.lastSource !== null
  const parts: string[] = []
  if (item.lastSource === 'Record' && item.lastDate !== null) {
    parts.push(t('doneOn', { date: formatDate(item.lastDate) }))
  }
  if (item.remainingKm !== null) {
    parts.push(
      item.remainingKm > 0
        ? t('kmLeft', { km: formatKm(item.remainingKm) })
        : t('kmOver', { km: formatKm(-item.remainingKm) }),
    )
  }
  if (item.nextDate !== null) {
    parts.push(t('about', { date: formatDate(item.nextDate) }))
  }

  return (
    <div className="flex items-center gap-3 border-t py-3 first-of-type:border-t-0">
      <span className="flex size-10 shrink-0 items-center justify-center rounded-full bg-primary-soft text-primary">
        <Wrench className="size-4" aria-hidden="true" />
      </span>
      <div className="min-w-0 flex-1">
        <div className="font-semibold">{item.name}</div>
        {!item.isActive && <span className="text-caption text-muted-foreground">{t('inactive')}</span>}
        {item.isActive && progress !== null && (
          <div className="my-1.5 h-1.5 overflow-hidden rounded-full bg-muted" aria-hidden="true">
            <div className={cn('h-full rounded-full', barColours[item.status])} style={{ width: `${progress}%` }} />
          </div>
        )}
        {item.isActive && hasLast && parts.length > 0 && (
          <span className="text-caption text-muted-foreground">{parts.join(' · ')}</span>
        )}
        {item.isActive && !hasLast && <span className="text-caption text-muted-foreground">{t('noRecord')}</span>}
      </div>
      {item.isActive && hasLast && <StatusBadge status={item.status} />}
      <Button type="button" variant={hasLast || !item.isActive ? 'ghost' : 'secondary'} size="sm" onClick={onAdjust}>
        {hasLast || !item.isActive ? t('adjust') : t('addData')}
      </Button>
    </div>
  )
}
