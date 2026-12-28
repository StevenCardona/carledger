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
import { ChoiceChips } from '@/shared/components/ChoiceChips'
import { FieldError } from '@/shared/components/FieldError'
import { FieldLabel } from '@/shared/components/FieldLabel'
import { GroupedNumberInput } from '@/shared/components/GroupedNumberInput'
import { HelpTip } from '@/shared/components/HelpTip'
import { RequiredNote } from '@/shared/components/RequiredNote'
import { TextField } from '@/shared/components/TextField'
import { useApiErrorMessage } from '@/shared/hooks/useApiErrorMessage'
import { useChangeQuota } from '@/shared/hooks/useChangeQuota'
import type { FixedQuota } from '@/shared/models/fixedQuota'
import type { QuotaExceptionType } from '@/shared/models/quotaPeriods'
import { formatCop } from '@/shared/utils/formatCop'
import { readToday } from '@/shared/utils/readToday'
import { checkQuotaEntry } from '@/shared/utils/checkQuotaEntry'

interface QuotaEntryDialogProps {
  quota: FixedQuota
  partyName: string
  initialType: QuotaExceptionType
  onClose: () => void
}

const dayTypes: QuotaExceptionType[] = ['NotPaid', 'PartialPayment', 'NotApplicable']
const debtTypes: QuotaExceptionType[] = ['DebtPayment', 'Forgiveness']

/** "Carlos · cuota de hoy" (wireframe 11): one tap for what went differently; the balance updates at once. */
export function QuotaEntryDialog({ quota, partyName, initialType, onClose }: QuotaEntryDialogProps) {
  const t = useTranslations('quotas.entry')
  const tCommon = useTranslations('common')
  const apiErrorMessage = useApiErrorMessage()
  const changeMutation = useChangeQuota(quota.id)
  const [today] = useState(readToday)
  const [type, setType] = useState<QuotaExceptionType>(initialType)
  const [date, setDate] = useState(today)
  const [amount, setAmount] = useState(initialType === 'DebtPayment' ? String(quota.balance) : '')
  const [errorKey, setErrorKey] = useState<'amountRequired' | 'partialTooHigh' | 'aboveDebt' | null>(null)
  const isEnded = quota.status === 'Ended'
  const availableTypes = isEnded ? debtTypes : [...dayTypes, ...debtTypes]
  const needsAmount = type === 'PartialPayment' || type === 'DebtPayment'
  const allowsAmount = needsAmount || type === 'Forgiveness'
  const needsDate = dayTypes.includes(type)

  const save = async () => {
    const amountValue = amount === '' ? null : Number(amount)
    const problem = checkQuotaEntry(type, amountValue, quota)
    setErrorKey(problem)
    if (problem !== null) {
      return
    }
    try {
      await changeMutation.mutateAsync({
        kind: 'entry',
        entry: { type, date: needsDate ? date : null, amount: allowsAmount ? amountValue : null, note: null },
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
          <DialogTitle>{t('title', { name: partyName })}</DialogTitle>
          <DialogDescription className="flex items-center gap-1">
            {t('quota', { amount: formatCop(quota.currentAmount) })}
            {quota.balance > 0 && ` · ${t('owed', { amount: formatCop(quota.balance) })}`}
            <HelpTip text={t('help')} topic={t('helpTopic')} />
          </DialogDescription>
          {type !== 'Forgiveness' && <RequiredNote />}
        </DialogHeader>
        <div className="flex flex-col gap-4">
          <span id="quota-entry-type" className="sr-only">
            {t('typeLabel')}
          </span>
          <ChoiceChips
            labelledBy="quota-entry-type"
            value={type}
            options={availableTypes.map((availableType) => {
              return { value: availableType, label: t(`types.${availableType}`) }
            })}
            onChange={(nextType) => {
              setType(nextType)
              setErrorKey(null)
              if (nextType === 'DebtPayment' || nextType === 'Forgiveness') {
                setAmount(String(quota.balance))
              } else {
                setAmount('')
              }
            }}
          />
          {allowsAmount && (
            <div className="flex flex-col gap-1.5">
              <FieldLabel htmlFor="quota-entry-amount" requirement={needsAmount ? 'required' : 'optional'}>
                {t(`amountLabel.${type}`)}
              </FieldLabel>
              <GroupedNumberInput
                id="quota-entry-amount"
                icon={Banknote}
                prefix="$"
                value={amount}
                onChange={setAmount}
                aria-invalid={errorKey !== null}
                aria-describedby="quota-entry-amount-error"
              />
              <FieldError
                id="quota-entry-amount-error"
                message={errorKey === null ? undefined : t(`errors.${errorKey}`)}
              />
            </div>
          )}
          {needsDate && (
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
        </div>
        <DialogFooter>
          <Button type="button" variant="outline" onClick={onClose}>
            {tCommon('cancel')}
          </Button>
          <Button
            type="button"
            disabled={needsDate && date === ''}
            isLoading={changeMutation.isPending}
            loadingLabel={tCommon('saving')}
            onClick={() => {
              void save()
            }}
          >
            {tCommon('save')}
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  )
}
