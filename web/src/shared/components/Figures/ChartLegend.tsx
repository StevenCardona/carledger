'use client'

import { useTranslations } from 'next-intl'

/** "■ Ingresos ■ Gastos" next to the chart title. */
export function ChartLegend() {
  const t = useTranslations('vehicleDetail.summary')

  return (
    <div className="flex flex-wrap gap-3 text-caption text-muted-foreground">
      <span className="inline-flex items-center gap-1.5">
        <i className="inline-block size-2.5 rounded-sm bg-brand-secondary" aria-hidden="true" />
        {t('income')}
      </span>
      <span className="inline-flex items-center gap-1.5">
        <i className="inline-block size-2.5 rounded-sm bg-primary" aria-hidden="true" />
        {t('expenses')}
      </span>
    </div>
  )
}
