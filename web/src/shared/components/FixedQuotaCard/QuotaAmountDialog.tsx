'use client'

import { Banknote } from 'lucide-react'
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
import { Label } from '@/components/ui/label'
import { FieldError } from '@/shared/components/FieldError'
import { GroupedNumberInput } from '@/shared/components/GroupedNumberInput'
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
      <DialogContent>
        <DialogHeader>
          <DialogTitle>{t('title')}</DialogTitle>
          <DialogDescription>{t('description')}</DialogDescription>
        </DialogHeader>
        <div className="flex flex-col gap-1.5">
          <Label htmlFor="quota-amount">{t('label')}</Label>
          <GroupedNumberInput
            id="quota-amount"
            icon={Banknote}
            prefix="$"
            value={amount}
            onChange={setAmount}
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
            disabled={!isValid || changeMutation.isPending}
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
