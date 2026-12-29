'use client'

import { Banknote } from 'lucide-react'
import { useTranslations } from 'next-intl'
import { useState } from 'react'
import { toast } from 'sonner'
import { Button } from '@/components/ui/button'
import { Dialog, DialogContent, DialogFooter, DialogHeader, DialogTitle } from '@/components/ui/dialog'
import { FieldError } from '@/shared/components/FieldError'
import { FieldLabel } from '@/shared/components/FieldLabel'
import { GroupedNumberInput } from '@/shared/components/GroupedNumberInput'
import { HelpTip } from '@/shared/components/HelpTip'
import { RequiredNote } from '@/shared/components/RequiredNote'
import { useApiErrorMessage } from '@/shared/hooks/useApiErrorMessage'
import { useChangeQuota } from '@/shared/hooks/useChangeQuota'
import type { FixedQuota } from '@/shared/models/fixedQuota'

interface QuotaAmountDialogProps {
  quota: FixedQuota
  onClose: () => void
}

/** "Cambiar el monto": applies from today; the quotas already due keep their amount. */
export function QuotaAmountDialog({ quota, onClose }: QuotaAmountDialogProps) {
  const t = useTranslations('quotas.amount')
  const tCommon = useTranslations('common')
  const apiErrorMessage = useApiErrorMessage()
  const changeMutation = useChangeQuota(quota.id)
  const [amount, setAmount] = useState(String(quota.currentAmount))
  const isValid = amount !== '' && Number(amount) > 0

  const save = async () => {
    try {
      await changeMutation.mutateAsync({ kind: 'amount', amount: Number(amount) })
      toast.success(t('saved'))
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
      <DialogContent aria-describedby={undefined}>
        <DialogHeader>
          <DialogTitle>{t('title')}</DialogTitle>
          <RequiredNote />
        </DialogHeader>
        <div className="flex flex-col gap-2">
          <div className="flex items-center gap-1">
            <FieldLabel htmlFor="quota-amount" requirement="required">
              {t('label')}
            </FieldLabel>
            <HelpTip text={t('help')} topic={t('label')} />
          </div>
          <GroupedNumberInput
            id="quota-amount"
            icon={Banknote}
            prefix="$"
            autoFocus
            value={amount}
            onChange={setAmount}
            aria-required
            aria-invalid={!isValid}
            aria-describedby="quota-amount-error"
          />
          <FieldError id="quota-amount-error" message={isValid ? undefined : t('required')} />
        </div>
        <DialogFooter>
          <Button type="button" variant="outline" onClick={onClose}>
            {tCommon('cancel')}
          </Button>
          <Button
            type="button"
            disabled={!isValid}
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
