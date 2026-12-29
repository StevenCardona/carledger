'use client'

import { CalendarOff, CircleX, Coins, HandCoins, Handshake, type LucideIcon } from 'lucide-react'
import { useTranslations } from 'next-intl'
import { cn } from '@/lib/utils'
import type { QuotaExceptionType } from '@/shared/models/quotaPeriods'
import { quotaDayTypes } from '@/shared/utils/readQuotaEntryTypes'

interface QuotaEntryTypeTilesProps {
  types: QuotaExceptionType[]
  value: QuotaExceptionType
  onChange: (type: QuotaExceptionType) => void
}

const typeIcons: Record<QuotaExceptionType, LucideIcon> = {
  NotPaid: CircleX,
  PartialPayment: Coins,
  NotApplicable: CalendarOff,
  DebtPayment: HandCoins,
  Forgiveness: Handshake,
}

/** "¿Qué pasó?": a row of tiles for the day (three) and another for the debt (two). */
export function QuotaEntryTypeTiles({ types, value, onChange }: QuotaEntryTypeTilesProps) {
  const t = useTranslations('quotas.entry')

  return (
    <div role="radiogroup" aria-label={t('typeLabel')} className="grid grid-cols-6 gap-2">
      {types.map((type) => {
        const Icon = typeIcons[type]
        const isSelected = type === value
        return (
          <button
            key={type}
            type="button"
            role="radio"
            aria-checked={isSelected}
            onClick={() => {
              onChange(type)
            }}
            className={cn(
              'flex min-h-20 flex-col items-center justify-center gap-1.5 rounded-xl border px-2 py-3 text-center text-caption font-semibold transition-colors outline-none focus-visible:ring-3 focus-visible:ring-ring/50',
              quotaDayTypes.includes(type) ? 'col-span-2' : 'col-span-3',
              isSelected && 'border-primary bg-primary-soft text-primary-hover',
              !isSelected && 'bg-card hover:border-primary',
            )}
          >
            <Icon className="size-6 shrink-0" aria-hidden="true" />
            {t(`types.${type}`)}
          </button>
        )
      })}
    </div>
  )
}
