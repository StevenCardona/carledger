'use client'

import { useTranslations } from 'next-intl'
import { cn } from '@/lib/utils'
import { formatCop } from '@/shared/utils/formatCop'
import type { VehicleFigures } from '../models/vehicleListItem'

interface VehicleMonthFiguresProps {
  figures: VehicleFigures
}

/** "Gasto del mes" and what it left (or cost) this month. */
export function VehicleMonthFigures({ figures }: VehicleMonthFiguresProps) {
  const t = useTranslations('vehicles.figures')
  const kind = figures.result.kind
  const leftOver = figures.result.leftOver
  const resultLabels = { Profit: t('profit'), Loss: t('loss'), NetCost: t('netCost') }

  return (
    <div className="flex justify-between gap-2 border-t pt-2.5 text-caption">
      <div>
        <span className="text-muted-foreground">{t('spent')}</span>
        <strong className="block text-[1.05rem] tabular-nums">{formatCop(figures.spent)}</strong>
      </div>
      {kind !== 'None' && (
        <div className="text-right">
          <span className="text-muted-foreground">{resultLabels[kind]}</span>
          <strong
            className={cn(
              'block text-[1.05rem] tabular-nums',
              leftOver >= 0 ? 'text-success-text' : 'text-destructive-text',
            )}
          >
            {formatCop(leftOver, { signed: true })}
          </strong>
        </div>
      )}
    </div>
  )
}
