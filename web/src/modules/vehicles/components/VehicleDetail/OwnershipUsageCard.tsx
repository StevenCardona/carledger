'use client'

import { useTranslations } from 'next-intl'
import { HelpTip } from '@/shared/components/HelpTip'
import { formatCop } from '@/shared/utils/formatCop'
import { splitOwnershipUsage } from '../../utils/splitOwnershipUsage'

interface OwnershipUsageCardProps {
  ownershipMonthlyCost: number | null
  usageMonthlyCost: number | null
  /** The legal documents part of owning it (KB §6.3); null = "Sin datos". */
  monthlyLegalCost: number | null
}

/** "Tenerlo y usarlo" (KB §6.3): what it costs to own and to use, per month, as one split bar. */
export function OwnershipUsageCard({
  ownershipMonthlyCost,
  usageMonthlyCost,
  monthlyLegalCost,
}: OwnershipUsageCardProps) {
  const t = useTranslations('vehicleDetail.summary')
  const split = splitOwnershipUsage(ownershipMonthlyCost, usageMonthlyCost)

  return (
    <section className="rounded-2xl bg-card p-4 shadow-card sm:p-5">
      <div className="mb-3 flex items-center justify-between gap-2">
        <h2 className="flex items-center gap-1 text-h3">
          {t('ownershipTitle')}
          <HelpTip text={t('ownershipHelp')} topic={t('ownershipTitle')} />
        </h2>
        <span className="text-caption text-muted-foreground">{t('perMonth')}</span>
      </div>
      {split === null && <p className="text-caption text-muted-foreground">{t('ownershipEmpty')}</p>}
      {split !== null && (
        <>
          <div
            role="img"
            aria-label={t('ownershipLabel', {
              ownership: formatCop(split.ownership),
              ownershipPercent: split.ownershipPercent,
              usage: formatCop(split.usage),
              usagePercent: split.usagePercent,
            })}
            className="flex h-3.5 gap-0.5 overflow-hidden rounded-full bg-muted"
          >
            <span className="block h-full bg-primary" style={{ width: `${split.ownershipPercent}%` }} />
            <span className="block h-full bg-brand-secondary" style={{ width: `${split.usagePercent}%` }} />
          </div>
          <div className="mt-3 grid grid-cols-2 gap-3">
            <SplitLegendItem
              dotClassName="bg-primary"
              caption={t('ownership', { percent: split.ownershipPercent })}
              amount={formatCop(split.ownership)}
              detail={
                monthlyLegalCost === null
                  ? t('ownershipDetail')
                  : t('ownershipLegalDetail', { amount: formatCop(monthlyLegalCost) })
              }
            />
            <SplitLegendItem
              dotClassName="bg-brand-secondary"
              caption={t('usage', { percent: split.usagePercent })}
              amount={formatCop(split.usage)}
              detail={t('usageDetail')}
            />
          </div>
        </>
      )}
    </section>
  )
}

interface SplitLegendItemProps {
  dotClassName: string
  caption: string
  amount: string
  detail: string
}

function SplitLegendItem({ dotClassName, caption, amount, detail }: SplitLegendItemProps) {
  return (
    <div className="flex items-start gap-2">
      <span className={`mt-1.5 size-2.5 shrink-0 rounded-full ${dotClassName}`} aria-hidden="true" />
      <div>
        <span className="block text-caption text-muted-foreground">{caption}</span>
        <strong className="block text-[1.1rem] tabular-nums">{amount}</strong>
        <span className="block text-caption text-muted-foreground">{detail}</span>
      </div>
    </div>
  )
}
