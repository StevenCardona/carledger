'use client'

import { Banknote, CalendarDays } from 'lucide-react'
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
import { FieldError } from '@/shared/components/FieldError'
import { FieldLabel } from '@/shared/components/FieldLabel'
import { GroupedNumberInput } from '@/shared/components/GroupedNumberInput'
import { TextField } from '@/shared/components/TextField'
import { useApiErrorMessage } from '@/shared/hooks/useApiErrorMessage'
import { useChangeQuota } from '@/shared/hooks/useChangeQuota'
import type { FixedQuota } from '@/shared/models/fixedQuota'
import type { QuotaExceptionType, QuotaPeriod } from '@/shared/models/quotaPeriods'
import { checkQuotaEntry } from '@/shared/utils/checkQuotaEntry'
import { formatCop } from '@/shared/utils/formatCop'
import { formatDayMonth } from '@/shared/utils/formatDayMonth'
import { readWeekDay } from '@/shared/utils/parseWeekDays'
import { quotaDayTypes, readQuotaEntryTypes } from '@/shared/utils/readQuotaEntryTypes'
import { readToday } from '@/shared/utils/readToday'
import { QuotaEntryTypeTiles } from './QuotaEntryTypeTiles'

interface QuotaEntryDialogProps {
  quota: FixedQuota
  /** The day that was tapped: the dialog is about that quota and does not ask for the date. */
  period?: QuotaPeriod
  /** What the button that opens it is for; without it, the payment of the debt or, if there is none, the day. */
  initialType?: QuotaExceptionType
  onClose: () => void
}

/** "Novedad de la cuota" (D-43): what happened, how much if it takes an amount, and Guardar. */
export function QuotaEntryDialog({ quota, period, initialType, onClose }: QuotaEntryDialogProps) {
  const t = useTranslations('quotas.entry')
  const tDay = useTranslations('quotas.weekDayNames')
  const tCommon = useTranslations('common')
  const apiErrorMessage = useApiErrorMessage()
  const changeMutation = useChangeQuota(quota.id)
  const types = readQuotaEntryTypes(quota, period ?? null)
  const [today] = useState(readToday)
  const usualType = types.includes('DebtPayment') ? 'DebtPayment' : types[0]
  const [type, setType] = useState<QuotaExceptionType>(initialType ?? usualType)
  const [date, setDate] = useState(period?.dueDate ?? today)
  const [amount, setAmount] = useState(readInitialAmount(type))
  const [errorKey, setErrorKey] = useState<'amountRequired' | 'partialTooHigh' | 'aboveDebt' | null>(null)
  const isAboutTheDay = quotaDayTypes.includes(type)
  const needsAmount = type === 'PartialPayment' || type === 'DebtPayment'
  const allowsAmount = needsAmount || type === 'Forgiveness'
  const asksDate = isAboutTheDay && period === undefined
  const quotaAmount = period?.amount ?? quota.currentAmount

  const save = async () => {
    const amountValue = amount === '' ? null : Number(amount)
    const problem = checkQuotaEntry(type, amountValue, { currentAmount: quotaAmount, balance: quota.balance })
    setErrorKey(problem)
    if (problem !== null) {
      return
    }
    try {
      await changeMutation.mutateAsync({
        kind: 'entry',
        entry: { type, date: isAboutTheDay ? date : null, amount: allowsAmount ? amountValue : null, note: null },
      })
      toast.success(t(`saved.${type}`))
      onClose()
    } catch (error) {
      toast.error(apiErrorMessage(error))
    }
  }

  return (
    <Dialog
      open
      onOpenChange={(isOpen) => {
        if (!isOpen) {
          onClose()
        }
      }}
    >
      <DialogContent>
        <DialogHeader>
          <DialogTitle>{t('title')}</DialogTitle>
          <DialogDescription className="first-letter:uppercase">{readDescription()}</DialogDescription>
        </DialogHeader>
        <form
          id="quota-entry-form"
          className="flex flex-col gap-5"
          noValidate
          onSubmit={(event) => {
            event.preventDefault()
            void save()
          }}
        >
          <QuotaEntryTypeTiles
            types={types}
            value={type}
            onChange={(nextType) => {
              setType(nextType)
              setAmount(readInitialAmount(nextType))
              setErrorKey(null)
            }}
          />
          {allowsAmount && (
            <div className="flex flex-col gap-2">
              <FieldLabel htmlFor="quota-entry-amount" requirement={needsAmount ? 'required' : 'optional'}>
                {t(`amountLabel.${type}`)}
              </FieldLabel>
              <GroupedNumberInput
                id="quota-entry-amount"
                icon={Banknote}
                prefix="$"
                autoFocus={type === 'PartialPayment'}
                value={amount}
                onChange={setAmount}
                aria-required={needsAmount}
                aria-invalid={errorKey !== null}
                aria-describedby="quota-entry-amount-error"
              />
              <FieldError
                id="quota-entry-amount-error"
                message={errorKey === null ? undefined : t(`errors.${errorKey}`)}
              />
            </div>
          )}
          {asksDate && (
            <TextField
              id="quota-entry-date"
              label={t('date')}
              requirement="required"
              icon={CalendarDays}
              type="date"
              max={today}
              value={date}
              onChange={(event) => {
                setDate(event.target.value)
              }}
            />
          )}
        </form>
        <DialogFooter>
          <Button type="button" variant="outline" onClick={onClose}>
            {tCommon('cancel')}
          </Button>
          <Button
            type="submit"
            form="quota-entry-form"
            disabled={asksDate && date === ''}
            isLoading={changeMutation.isPending}
            loadingLabel={tCommon('saving')}
          >
            {tCommon('save')}
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  )

  /** The debt comes filled in with all of it: the usual case is paying everything. */
  function readInitialAmount(nextType: QuotaExceptionType): string {
    return quotaDayTypes.includes(nextType) ? '' : String(quota.balance)
  }

  function readDescription(): string {
    if (!isAboutTheDay) {
      const debt = formatCop(quota.balance)
      return quota.owedDates.length > 1 ? t('debtOldestFirst', { amount: debt }) : t('debt', { amount: debt })
    }
    const quotaText = t('quota', { amount: formatCop(quotaAmount) })
    if (period === undefined) {
      return quotaText
    }
    return `${tDay(readWeekDay(period.dueDate))} ${formatDayMonth(period.dueDate)} · ${quotaText}`
  }
}
