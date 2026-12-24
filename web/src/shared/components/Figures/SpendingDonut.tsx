'use client'

import { useTranslations } from 'next-intl'
import { formatCop } from '@/shared/utils/formatCop'
import type { CategoryAmount } from '@/shared/models/monthFigures'

interface SpendingDonutProps {
  monthName: string
  byCategory: CategoryAmount[]
}

/** Chart colours by position (DESIGN tokens only): the three largest categories, then "Otros". */
const sliceColours = [
  'var(--color-primary)',
  'var(--color-brand-secondary)',
  'var(--color-warning)',
  'var(--color-muted-foreground)',
]
const sliceClasses = ['bg-primary', 'bg-brand-secondary', 'bg-warning', 'bg-muted-foreground']
const shownCategoryCount = 3

/** "¿En qué se fue la plata?": this month's spending by category as a donut. */
export function SpendingDonut({ monthName, byCategory }: SpendingDonutProps) {
  const t = useTranslations('vehicleDetail.history')
  const slices = toSlices(byCategory, t('others'))
  const total = slices.reduce((sum, slice) => {
    return sum + slice.amount
  }, 0)

  if (total <= 0) {
    return <p className="text-caption text-muted-foreground">{t('noSpending')}</p>
  }

  const gradientStops = toGradientStops(slices, total)
  const parts = slices
    .map((slice) => {
      return `${slice.name} ${Math.round((slice.amount / total) * 100)}%`
    })
    .join(', ')

  return (
    <div className="flex items-center gap-4">
      <div
        role="img"
        aria-label={t('whereLabel', { month: monthName, parts })}
        className="relative flex size-32 shrink-0 items-center justify-center rounded-full"
        style={{ background: `conic-gradient(${gradientStops})` }}
      >
        <div className="flex size-20 flex-col items-center justify-center rounded-full bg-card text-center">
          <strong className="text-caption tabular-nums">{formatCop(total)}</strong>
          <span className="text-caption text-muted-foreground">{t('spentCaption')}</span>
        </div>
      </div>
      <div className="flex min-w-0 flex-col gap-2 text-caption">
        {slices.map((slice, sliceIndex) => {
          return (
            <div key={slice.name} className="flex items-start gap-2">
              <span className={`mt-1 size-2.5 shrink-0 rounded-full ${sliceClasses[sliceIndex]}`} aria-hidden="true" />
              <span>
                {slice.name}
                <br />
                <strong className="tabular-nums">{formatCop(slice.amount)}</strong> ·{' '}
                {Math.round((slice.amount / total) * 100)}%
              </span>
            </div>
          )
        })}
      </div>
    </div>
  )
}

function toSlices(byCategory: CategoryAmount[], othersLabel: string): { name: string; amount: number }[] {
  const positive = byCategory.filter((category) => {
    return category.amount > 0
  })
  const shown = positive.slice(0, shownCategoryCount).map((category) => {
    return { name: category.name, amount: category.amount }
  })
  const rest = positive.slice(shownCategoryCount).reduce((sum, category) => {
    return sum + category.amount
  }, 0)
  if (rest > 0) {
    shown.push({ name: othersLabel, amount: rest })
  }
  return shown
}

/** The conic-gradient stops: each slice from where the previous one ended. */
function toGradientStops(slices: { amount: number }[], total: number): string {
  const stops: string[] = []
  let sliceStart = 0
  slices.forEach((slice, sliceIndex) => {
    const sliceEnd = sliceStart + (slice.amount / total) * 100
    stops.push(`${sliceColours[sliceIndex]} ${sliceStart}% ${sliceEnd}%`)
    sliceStart = sliceEnd
  })
  return stops.join(', ')
}
