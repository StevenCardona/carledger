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

/** "¿En qué se fue la plata?": this month's spending by category as a donut, with the values below. */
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
    <div className="flex flex-col items-center gap-5">
      <div
        role="img"
        aria-label={t('whereLabel', { month: monthName, parts })}
        className="relative flex size-52 shrink-0 items-center justify-center rounded-full"
        style={{ background: `conic-gradient(${gradientStops})` }}
      >
        <div className="flex size-34 flex-col items-center justify-center rounded-full bg-card text-center">
          <strong className="text-h3 tabular-nums">{formatCop(total)}</strong>
          <span className="text-caption text-muted-foreground">{t('spentCaption')}</span>
        </div>
      </div>
      <ul className="flex w-full flex-col">
        {slices.map((slice, sliceIndex) => {
          return (
            <li key={slice.name} className="flex items-center gap-2 border-t py-2 first:border-t-0">
              <span className={`size-3 shrink-0 rounded-full ${sliceClasses[sliceIndex]}`} aria-hidden="true" />
              <span className="min-w-0 flex-1">{slice.name}</span>
              <strong className="tabular-nums">{formatCop(slice.amount)}</strong>
              <span className="w-11 text-right text-caption text-muted-foreground tabular-nums">
                {Math.round((slice.amount / total) * 100)}%
              </span>
            </li>
          )
        })}
      </ul>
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
