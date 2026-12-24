'use client'

import { useTranslations } from 'next-intl'
import { useState } from 'react'
import { Skeleton } from '@/components/ui/skeleton'
import { Dialog, DialogContent, DialogDescription, DialogHeader, DialogTitle } from '@/components/ui/dialog'
import { cn } from '@/lib/utils'
import { ErrorState } from '@/shared/components/ErrorState'
import { useApiErrorMessage } from '@/shared/hooks/useApiErrorMessage'
import { useQuotaPeriods } from '@/shared/hooks/useQuotaPeriods'
import type { FixedQuota } from '@/shared/models/fixedQuota'
import { addDays } from '@/shared/utils/addDays'
import { formatCop } from '@/shared/utils/formatCop'
import { formatDate } from '@/shared/utils/formatDate'
import { readToday } from '@/shared/utils/readToday'

interface QuotaHistoryDialogProps {
  quota: FixedQuota
  partyName: string
  onClose: () => void
}

const historyDays = 90

const stateColours = {
  Paid: 'text-success-text',
  PartlyPaid: 'text-warning-text',
  NotPaid: 'text-destructive-text',
  NotApplicable: 'text-muted-foreground',
  Paused: 'text-muted-foreground',
}

/** Period by period (last 90 days): what was due, what was paid and what is owed; then each novedad. */
export function QuotaHistoryDialog({ quota, partyName, onClose }: QuotaHistoryDialogProps) {
  const t = useTranslations('quotas.history')
  const tState = useTranslations('quotas.periodStates')
  const tEvent = useTranslations('quotas.eventTypes')
  const apiErrorMessage = useApiErrorMessage()
  const [today] = useState(readToday)
  const periodsQuery = useQuotaPeriods(quota.id, addDays(today, -historyDays))
  const periods = [...(periodsQuery.data?.periods ?? [])].reverse()
  const events = [...(periodsQuery.data?.events ?? [])].reverse()

  return (
    <Dialog
      open
      onOpenChange={(isOpen) => {
        if (!isOpen) {
          onClose()
        }
      }}
    >
      <DialogContent className="max-h-[90dvh] overflow-y-auto sm:max-w-xl">
        <DialogHeader>
          <DialogTitle>{t('title', { name: partyName })}</DialogTitle>
          <DialogDescription>{t('subtitle', { days: historyDays })}</DialogDescription>
        </DialogHeader>
        {periodsQuery.isPending && <Skeleton className="h-48" />}
        {periodsQuery.isError && <ErrorState message={apiErrorMessage(periodsQuery.error)} />}
        {periodsQuery.isSuccess && (
          <div className="flex flex-col gap-5">
            <section>
              <h3 className="mb-1 font-semibold">{t('periods')}</h3>
              {periods.length === 0 && <p className="text-caption text-muted-foreground">{t('noPeriods')}</p>}
              <ul className="flex flex-col">
                {periods.map((period) => {
                  return (
                    <li key={period.dueDate} className="flex items-center gap-3 border-t py-2 first:border-t-0">
                      <span className="w-28 shrink-0 text-caption">{formatDate(period.dueDate)}</span>
                      <span className={cn('flex-1 text-caption font-semibold', stateColours[period.state])}>
                        {tState(period.state)}
                      </span>
                      <span className="text-right text-caption">
                        {formatCop(period.paid)} / {formatCop(period.amount)}
                        {period.owed > 0 && (
                          <span className="block text-destructive-text">
                            {t('owed', { amount: formatCop(period.owed) })}
                          </span>
                        )}
                      </span>
                    </li>
                  )
                })}
              </ul>
            </section>
            <section>
              <h3 className="mb-1 font-semibold">{t('events')}</h3>
              {events.length === 0 && <p className="text-caption text-muted-foreground">{t('noEvents')}</p>}
              <ul className="flex flex-col">
                {events.map((event) => {
                  return (
                    <li key={event.id} className="flex items-center gap-3 border-t py-2 first:border-t-0">
                      <span className="w-28 shrink-0 text-caption">{formatDate(event.date)}</span>
                      <span className="flex-1 text-caption">{tEvent(event.type)}</span>
                      {event.amount !== null && (
                        <span className="text-caption font-semibold">{formatCop(event.amount)}</span>
                      )}
                    </li>
                  )
                })}
              </ul>
            </section>
          </div>
        )}
      </DialogContent>
    </Dialog>
  )
}
