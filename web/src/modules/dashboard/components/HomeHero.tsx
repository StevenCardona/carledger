'use client'

import { useTranslations } from 'next-intl'
import type { ReactNode } from 'react'
import { formatCop } from '@/shared/utils/formatCop'
import { formatMonthYear } from '@/shared/utils/formatMonthYear'
import type { DashboardSummary } from '../models/dashboardSummary'
import { describeMonthResult } from '../utils/describeMonthResult'
import type { MonthOption } from '../utils/readMonthOptions'
import type { Tip } from '../models/tip'
import { MonthPicker } from './MonthPicker'
import { TipBell } from './TipBell'

interface HomeHeroProps {
  firstName: string
  summary: DashboardSummary | undefined
  /** Undefined while Pendientes has not loaded: then the greeting says nothing about it. */
  pendingCount: number | undefined
  tip: Tip | null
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
  tip,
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
        <div className="flex items-center gap-2">
          <h1 className="text-h2">{firstName === '' ? t('helloNoName') : t('hello', { name: firstName })}</h1>
          {tip !== null && <TipBell tip={tip} />}
        </div>
        {summary !== undefined && (
          <p className="mt-1 text-primary-foreground/85">
            <MonthSentence summary={summary} /> {pendingCount !== undefined && t('pending', { count: pendingCount })}
          </p>
        )}
      </div>
      <div className="relative flex flex-wrap items-center gap-3">
        <MonthPicker value={month} options={monthOptions} onChange={onMonthChange} />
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
  const result = describeMonthResult(summary.received, summary.spent, summary.result.kind)

  if (result.word === 'NoMovements') {
    return <>{t('noMovements', { month: monthName, count: vehicleCount })}</>
  }
  const sentences = {
    Profit: t.rich('profit', { month: monthName, amount, count: vehicleCount, strong: renderStrong }),
    Loss: t.rich('loss', { month: monthName, amount, count: vehicleCount, strong: renderStrong }),
    NetCost: t.rich('netCost', { month: monthName, amount, count: vehicleCount, strong: renderStrong }),
    OnlySpending: t.rich('onlySpending', { month: monthName, amount, count: vehicleCount, strong: renderStrong }),
  }
  return <>{sentences[result.word]}</>
}

function renderStrong(chunks: ReactNode) {
  return <strong className="text-primary-foreground">{chunks}</strong>
}
