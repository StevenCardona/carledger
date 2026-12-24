'use client'

import { useTranslations } from 'next-intl'
import type { ReactNode } from 'react'
import { formatCop } from '@/shared/utils/formatCop'
import { formatMonthYear } from '@/shared/utils/formatMonthYear'
import type { DashboardSummary } from '../models/dashboardSummary'
import type { MonthOption } from '../utils/readMonthOptions'

interface HomeHeroProps {
  firstName: string
  summary: DashboardSummary | undefined
  pendingCount: number
  month: string
  monthOptions: MonthOption[]
  onMonthChange: (month: string) => void
  registerAction: ReactNode
}

/** "Hola, Steven" on the brand gradient: how the month goes, the month picker and "Registrar algo". */
export function HomeHero({
  firstName,
  summary,
  pendingCount,
  month,
  monthOptions,
  onMonthChange,
  registerAction,
}: HomeHeroProps) {
  const t = useTranslations('home.hero')

  return (
    <section className="relative flex flex-wrap items-center justify-between gap-4 overflow-hidden rounded-2xl bg-brand-gradient px-5 py-4 text-primary-foreground sm:px-6">
      <span
        className="pointer-events-none absolute -top-15 -right-15 size-55 rounded-full bg-primary-foreground/12"
        aria-hidden="true"
      />
      <div className="relative min-w-0">
        <h1 className="text-h2">{firstName === '' ? t('helloNoName') : t('hello', { name: firstName })}</h1>
        {summary !== undefined && (
          <p className="mt-1 text-primary-foreground/85">
            <MonthSentence summary={summary} /> {t('pending', { count: pendingCount })}
          </p>
        )}
      </div>
      <div className="relative flex flex-wrap items-center gap-3">
        <label className="sr-only" htmlFor="home-month">
          {t('monthLabel')}
        </label>
        <select
          id="home-month"
          value={month}
          onChange={(event) => {
            onMonthChange(event.target.value)
          }}
          className="min-h-11 rounded-full border border-primary-foreground/40 bg-primary-foreground/15 px-4 font-semibold text-primary-foreground outline-none focus-visible:ring-3 focus-visible:ring-primary-foreground/50"
        >
          {monthOptions.map((option) => {
            return (
              <option key={option.value} value={option.value} className="text-foreground">
                {formatMonthYear(option.year, option.month)}
              </option>
            )
          })}
        </select>
        {registerAction}
      </div>
    </section>
  )
}

interface MonthSentenceProps {
  summary: DashboardSummary
}

/** "En junio vas ganando $767.250 con tus 3 vehículos activos." */
function MonthSentence({ summary }: MonthSentenceProps) {
  const t = useTranslations('home.hero')
  const monthName = formatMonthYear(summary.year, summary.month).split(' ')[0].toLowerCase()
  const vehicleCount = summary.vehicles.length
  const amount = formatCop(Math.abs(summary.leftOver))
  const kind = summary.result.kind

  if (kind === 'None') {
    return <>{t('noMovements', { month: monthName, count: vehicleCount })}</>
  }
  const sentences = {
    Profit: t.rich('profit', { month: monthName, amount, count: vehicleCount, strong: renderStrong }),
    Loss: t.rich('loss', { month: monthName, amount, count: vehicleCount, strong: renderStrong }),
    NetCost: t.rich('netCost', { month: monthName, amount, count: vehicleCount, strong: renderStrong }),
  }
  return <>{sentences[kind]}</>
}

function renderStrong(chunks: ReactNode) {
  return <strong className="text-primary-foreground">{chunks}</strong>
}
