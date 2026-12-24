'use client'

import { ShieldCheck } from 'lucide-react'
import { useTranslations } from 'next-intl'
import { Button } from '@/components/ui/button'
import { HelpTip } from '@/shared/components/HelpTip'
import { formatCop } from '@/shared/utils/formatCop'
import { formatDate } from '@/shared/utils/formatDate'
import type { Obligation } from '../../models/obligation'
import { describeObligation, type ObligationCost, type ObligationWhen } from '../../utils/describeObligation'
import { StatusBadge } from '@/shared/components/Figures/StatusBadge'

interface ObligationCardProps {
  obligation: Obligation
  today: string
  onRecordPayment: () => void
}

/** One legal document (wireframe 06 Documentos): name with ⓘ, when it is due, status, cost and "Registrar pago". */
export function ObligationCard({ obligation, today, onRecordPayment }: ObligationCardProps) {
  const t = useTranslations('vehicleDetail.documents')
  const tObligation = useTranslations('obligationTypes')
  const description = describeObligation(obligation, today)
  const name = tObligation(obligation.type)

  return (
    <section className="flex flex-col gap-2.5 rounded-2xl bg-card p-4 shadow-card">
      <div className="flex min-w-0 items-center gap-2.5">
        <span className="flex size-9 shrink-0 items-center justify-center rounded-full bg-primary-soft text-primary">
          <ShieldCheck className="size-4" aria-hidden="true" />
        </span>
        <h3 className="text-[1.1rem] leading-tight font-bold">{name}</h3>
        <HelpTip text={obligation.help} topic={name} />
      </div>
      <div className="flex flex-wrap items-center justify-between gap-2">
        <span className="font-semibold">{readWhen(description.when, t)}</span>
        <StatusBadge status={obligation.status} />
      </div>
      <span className="text-caption text-muted-foreground">
        {readCost(description.cost, description.when, t)}
        {description.cost.kind === 'estimated' && obligation.sourceUrl !== null && (
          <>
            {' · '}
            <a
              href={obligation.sourceUrl}
              target="_blank"
              rel="noopener noreferrer"
              title={obligation.source}
              className="text-primary underline-offset-4 hover:underline"
            >
              {t('whereFrom')}
            </a>
          </>
        )}
      </span>
      {obligation.isPayable && (
        <div className="mt-auto flex">
          <Button type="button" size="sm" variant="secondary" className="flex-1" onClick={onRecordPayment}>
            {t('recordPayment')}
          </Button>
        </div>
      )}
    </section>
  )
}

type Translate = ReturnType<typeof useTranslations<'vehicleDetail.documents'>>

function readWhen(when: ObligationWhen, t: Translate): string {
  if (when.kind === 'noDate') {
    return t('noDate')
  }
  if (when.kind === 'overdue') {
    return t('expiredOn', { date: formatDate(when.date) })
  }
  if (when.kind === 'dueIn') {
    return t('dueIn', { count: when.days })
  }
  return t('until', { date: formatDate(when.date) })
}

/** "15 jul 2026 · último pago $620.000", "Faltan 56 días · costo: sin datos para tu ciudad"… */
function readCost(cost: ObligationCost, when: ObligationWhen, t: Translate): string {
  const parts: string[] = []
  if (when.kind === 'dueIn') {
    parts.push(formatDate(when.date))
  }
  if (when.kind === 'until') {
    parts.push(t('daysLeft', { count: when.days }))
  }
  if (cost.kind === 'lastPaid') {
    parts.push(t('lastPaid', { amount: formatCop(cost.amount) }))
  }
  if (cost.kind === 'estimated') {
    parts.push(t('estimated', { amount: formatCop(cost.amount) }))
  }
  if (cost.kind === 'noData') {
    parts.push(t('noCost'))
  }
  return parts.join(' · ')
}
