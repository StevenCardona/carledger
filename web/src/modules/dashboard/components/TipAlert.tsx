'use client'

import { Lightbulb, X } from 'lucide-react'
import { useTranslations } from 'next-intl'
import { formatCop } from '@/shared/utils/formatCop'
import { formatDate } from '@/shared/utils/formatDate'
import { useDismissTip } from '../hooks/useDismissTip'
import type { Tip } from '../models/tip'

interface TipAlertProps {
  tip: Tip
}

/** One tip at a time, chosen by the API; closing it dismisses it for good. */
export function TipAlert({ tip }: TipAlertProps) {
  const t = useTranslations('home.tip')
  const dismissMutation = useDismissTip()
  const values = {
    name: tip.personName ?? '',
    amount: tip.amount === null ? '' : formatCop(tip.amount),
    vehicle: tip.lineName ?? '',
    plate: tip.plate ?? '',
    date: tip.dueDate === null ? '' : formatDate(tip.dueDate),
  }
  const texts = {
    QuotaOverdue: t('QuotaOverdue', values),
    SoatSoon: t('SoatSoon', values),
    SecondFullTank: t('SecondFullTank', values),
    NotInUserName: t('NotInUserName', values),
  }

  return (
    <div
      role="status"
      className="flex items-start gap-3 rounded-xl border border-info/30 bg-info-soft p-4 text-info-text"
    >
      <Lightbulb className="mt-0.5 size-5 shrink-0" aria-hidden="true" />
      <div className="min-w-0 flex-1">
        <strong>{t('title')}</strong>
        <p className="text-caption">{texts[tip.kind]}</p>
      </div>
      <button
        type="button"
        aria-label={t('close')}
        onClick={() => {
          dismissMutation.mutate(tip.key)
        }}
        className="-m-2 flex size-11 shrink-0 items-center justify-center rounded-lg hover:bg-info/10"
      >
        <X className="size-4" aria-hidden="true" />
      </button>
    </div>
  )
}
