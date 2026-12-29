'use client'

import { History, MoreHorizontal, Pause, Pencil, Play, Square } from 'lucide-react'
import Link from 'next/link'
import { useTranslations } from 'next-intl'
import { useState } from 'react'
import { toast } from 'sonner'
import { Button } from '@/components/ui/button'
import {
  Dialog,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from '@/components/ui/dialog'
import {
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuItem,
  DropdownMenuSeparator,
  DropdownMenuTrigger,
} from '@/components/ui/dropdown-menu'
import { cn } from '@/lib/utils'
import { useApiErrorMessage } from '@/shared/hooks/useApiErrorMessage'
import { useChangeQuota } from '@/shared/hooks/useChangeQuota'
import type { FixedQuota } from '@/shared/models/fixedQuota'
import type { QuotaExceptionType } from '@/shared/models/quotaPeriods'
import { formatCop } from '@/shared/utils/formatCop'
import { getInitials } from '@/shared/utils/getInitials'
import { describeQuotaDays } from '@/shared/utils/describeQuotaDays'
import { QuotaAmountDialog } from './QuotaAmountDialog'
import { QuotaEntryDialog } from './QuotaEntryDialog'
import { QuotaHistoryDialog } from './QuotaHistoryDialog'
import { QuotaPeriodStrip } from './QuotaPeriodStrip'

interface FixedQuotaCardProps {
  quota: FixedQuota
  today: string
  /** On a person's page the card says which vehicle it is for. */
  showsPlate: boolean
}

type OpenDialog =
  { kind: 'entry'; type: QuotaExceptionType } | { kind: 'history' } | { kind: 'amount' } | { kind: 'end' }

/** One fixed quota (wireframe 06, Cuotas): who and how much, what is owed, the last quotas and one-tap novedades. */
export function FixedQuotaCard({ quota, today, showsPlate }: FixedQuotaCardProps) {
  const t = useTranslations('quotas')
  const tCommon = useTranslations('common')
  const apiErrorMessage = useApiErrorMessage()
  const changeMutation = useChangeQuota(quota.id)
  const [openDialog, setOpenDialog] = useState<OpenDialog | null>(null)
  const isIncoming = quota.direction === 'Incoming'
  const partyName = quota.personName ?? quota.counterpartyName ?? t('noName')
  const owedCount = quota.owedDates.length
  const days = describeQuotaDays(quota.applicableDays)

  const closeDialog = () => {
    setOpenDialog(null)
  }

  const changeStatus = async (kind: 'pause' | 'resume' | 'end') => {
    // Pause and resume come from the menu, which closes at once: the toast says it is working.
    const toastId = toast.loading(tCommon('saving'))
    try {
      await changeMutation.mutateAsync({ kind })
      toast.success(t(`statusSaved.${kind}`), { id: toastId })
      closeDialog()
    } catch (error) {
      toast.error(apiErrorMessage(error), { id: toastId })
    }
  }

  const caption = [
    quota.expenseConceptName,
    t(`every.${quota.frequency}`, { amount: formatCop(quota.currentAmount) }),
    quota.frequency === 'Daily' ? readDaysText() : null,
  ]
    .filter((part) => {
      return part !== null && part !== ''
    })
    .join(', ')

  return (
    <section className="flex flex-col gap-4 rounded-2xl bg-card p-4 shadow-card sm:p-5">
      <div className="flex items-start gap-3">
        <span
          aria-hidden="true"
          className="flex size-10 shrink-0 items-center justify-center rounded-full bg-primary-soft text-sm font-bold text-primary-hover"
        >
          {getInitials(partyName)}
        </span>
        <div className="min-w-0 flex-1">
          {quota.personId !== null && (
            <Link href={`/people/${quota.personId}`} className="block truncate font-semibold hover:underline">
              {partyName}
            </Link>
          )}
          {quota.personId === null && <strong className="block truncate">{partyName}</strong>}
          <span className="block text-caption text-muted-foreground">
            {showsPlate ? `${quota.plate} · ${caption}` : caption}
          </span>
        </div>
        <span
          className={cn(
            'shrink-0 rounded-full px-2.5 py-0.5 text-caption font-semibold',
            isIncoming ? 'bg-success-soft text-success-text' : 'bg-muted text-muted-foreground',
          )}
        >
          {isIncoming ? t('incoming') : t('outgoing')}
        </span>
        <DropdownMenu>
          <DropdownMenuTrigger asChild>
            <Button
              variant="ghost"
              size="icon"
              className="-my-2 -mr-2"
              aria-label={t('menu.label', { name: partyName })}
            >
              <MoreHorizontal aria-hidden="true" />
            </Button>
          </DropdownMenuTrigger>
          <DropdownMenuContent align="end" className="min-w-52">
            <DropdownMenuItem
              onSelect={() => {
                setOpenDialog({ kind: 'history' })
              }}
            >
              <History aria-hidden="true" />
              {t('menu.history')}
            </DropdownMenuItem>
            {quota.status !== 'Ended' && (
              <>
                <DropdownMenuItem
                  onSelect={() => {
                    setOpenDialog({ kind: 'amount' })
                  }}
                >
                  <Pencil aria-hidden="true" />
                  {t('menu.amount')}
                </DropdownMenuItem>
                <DropdownMenuItem
                  disabled={changeMutation.isPending}
                  onSelect={() => {
                    void changeStatus(quota.status === 'Paused' ? 'resume' : 'pause')
                  }}
                >
                  {quota.status === 'Paused' ? <Play aria-hidden="true" /> : <Pause aria-hidden="true" />}
                  {quota.status === 'Paused' ? t('menu.resume') : t('menu.pause')}
                </DropdownMenuItem>
                <DropdownMenuSeparator />
                <DropdownMenuItem
                  variant="destructive"
                  onSelect={() => {
                    setOpenDialog({ kind: 'end' })
                  }}
                >
                  <Square aria-hidden="true" />
                  {t('menu.end')}
                </DropdownMenuItem>
              </>
            )}
          </DropdownMenuContent>
        </DropdownMenu>
      </div>
      <div className="flex flex-wrap items-baseline justify-between gap-2">
        <span className="text-muted-foreground">{readBalanceText()}</span>
        <strong className={cn('text-h3', quota.balance > 0 && isIncoming && 'text-success-text')}>
          {formatCop(quota.balance)}
        </strong>
      </div>
      {(quota.status !== 'Active' || quota.totalQuotas !== null) && (
        <div className="flex flex-wrap gap-2 text-caption">
          {quota.status !== 'Active' && (
            <span className="rounded-full bg-muted px-2.5 py-0.5 font-semibold text-muted-foreground">
              {t(`statuses.${quota.status}`)}
            </span>
          )}
          {quota.totalQuotas !== null && (
            <span className="text-muted-foreground">
              {t('quotaOf', { counted: quota.quotasCounted, total: quota.totalQuotas })}
            </span>
          )}
        </div>
      )}
      <QuotaPeriodStrip quota={quota} today={today} />
      <div className="mt-auto flex flex-wrap gap-2">
        {quota.balance > 0 && (
          <Button
            type="button"
            className="flex-1"
            onClick={() => {
              setOpenDialog({ kind: 'entry', type: 'DebtPayment' })
            }}
          >
            {t('registerPayment')}
          </Button>
        )}
        {quota.status !== 'Ended' && (
          <Button
            type="button"
            variant="secondary"
            className="flex-1"
            onClick={() => {
              setOpenDialog({ kind: 'entry', type: 'NotPaid' })
            }}
          >
            {isIncoming ? t('otherIncoming') : t('otherOutgoing')}
          </Button>
        )}
      </div>
      {openDialog?.kind === 'entry' && (
        <QuotaEntryDialog quota={quota} partyName={partyName} initialType={openDialog.type} onClose={closeDialog} />
      )}
      {openDialog?.kind === 'history' && (
        <QuotaHistoryDialog quota={quota} partyName={partyName} onClose={closeDialog} />
      )}
      {openDialog?.kind === 'amount' && <QuotaAmountDialog quota={quota} onClose={closeDialog} />}
      {openDialog?.kind === 'end' && (
        <Dialog
          open
          onOpenChange={(isOpen) => {
            if (!isOpen) {
              closeDialog()
            }
          }}
        >
          <DialogContent>
            <DialogHeader>
              <DialogTitle>{t('end.title', { name: partyName })}</DialogTitle>
              <DialogDescription>{t('end.description')}</DialogDescription>
            </DialogHeader>
            <DialogFooter>
              <Button type="button" variant="outline" onClick={closeDialog}>
                {t('end.cancel')}
              </Button>
              <Button
                type="button"
                variant="destructive"
                isLoading={changeMutation.isPending}
                loadingLabel={tCommon('saving')}
                onClick={() => {
                  void changeStatus('end')
                }}
              >
                {t('end.confirm')}
              </Button>
            </DialogFooter>
          </DialogContent>
        </Dialog>
      )}
    </section>
  )

  function readDaysText(): string {
    if (days.kind !== 'list') {
      return t(`days.${days.kind}`)
    }
    const names = days.days.map((day) => {
      return t(`weekDayNames.${day}`)
    })
    return names.join(', ')
  }

  function readBalanceText(): string {
    if (quota.balance === 0) {
      return t('upToDate')
    }
    if (isIncoming) {
      return t('owesYou', { count: owedCount })
    }
    return t('youOwe', { count: owedCount })
  }
}
