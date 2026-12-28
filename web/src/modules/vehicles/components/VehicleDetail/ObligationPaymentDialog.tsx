'use client'

import { zodResolver } from '@hookform/resolvers/zod'
import { CalendarCheck, CalendarDays } from 'lucide-react'
import { useTranslations } from 'next-intl'
import { useForm } from 'react-hook-form'
import { toast } from 'sonner'
import { Button } from '@/components/ui/button'
import { Dialog, DialogContent, DialogFooter, DialogHeader, DialogTitle } from '@/components/ui/dialog'
import { FieldLabel } from '@/shared/components/FieldLabel'
import { HelpTip } from '@/shared/components/HelpTip'
import { MoneyField } from '@/shared/components/MoneyField'
import { RequiredNote } from '@/shared/components/RequiredNote'
import { TextField } from '@/shared/components/TextField'
import { VehicleChip } from '@/shared/components/VehicleChip'
import { useApiErrorMessage } from '@/shared/hooks/useApiErrorMessage'
import { useValidationMessage } from '@/shared/hooks/useValidationMessage'
import { useState } from 'react'
import { readToday } from '@/shared/utils/readToday'
import { useRecordObligationPayment } from '../../hooks/vehicleDetail/useRecordObligationPayment'
import type { Obligation } from '../../models/obligation'
import type { VehicleDetail } from '../../models/vehicleDetail'
import { createObligationPaymentSchema, type ObligationPaymentValues } from '../../schemas/obligationPaymentSchema'

interface ObligationPaymentDialogProps {
  vehicle: VehicleDetail
  obligation: Obligation
  onClose: () => void
}

/** "Registrar pago del SOAT" (wireframe 11): amount, date, and until when it is valid. */
export function ObligationPaymentDialog({ vehicle, obligation, onClose }: ObligationPaymentDialogProps) {
  const t = useTranslations('vehicleDetail.payment')
  const tCommon = useTranslations('common')
  const tObligation = useTranslations('obligationTypes')
  const apiErrorMessage = useApiErrorMessage()
  const validationMessage = useValidationMessage()
  const paymentMutation = useRecordObligationPayment(vehicle.id)
  const needsValidUntil = obligation.periodMonths === null
  const [today] = useState(readToday)
  const form = useForm<ObligationPaymentValues>({
    resolver: zodResolver(createObligationPaymentSchema(needsValidUntil)),
    defaultValues: { amount: '', paidOn: today, validUntil: '' },
  })
  const errors = form.formState.errors

  const save = async (values: ObligationPaymentValues) => {
    const payment = {
      amount: Number(values.amount),
      paidOn: values.paidOn,
      validUntil: values.validUntil === '' ? null : values.validUntil,
    }
    try {
      await paymentMutation.mutateAsync({ type: obligation.type, payment })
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
          <DialogTitle>{t('title', { document: tObligation(obligation.type) })}</DialogTitle>
          <RequiredNote />
        </DialogHeader>
        <form id="payment-form" className="flex flex-col gap-4" onSubmit={form.handleSubmit(save)} noValidate>
          <VehicleChip vehicle={vehicle} />
          <MoneyField
            id="payment-amount"
            label={t('amount')}
            requirement="required"
            control={form.control}
            name="amount"
            errorMessage={validationMessage(errors.amount?.message)}
          />
          <TextField
            id="payment-paid-on"
            label={t('paidOn')}
            requirement="required"
            icon={CalendarDays}
            type="date"
            errorMessage={validationMessage(errors.paidOn?.message)}
            {...form.register('paidOn')}
          />
          <div className="flex flex-col gap-1.5">
            <div className="flex items-center gap-1">
              <FieldLabel htmlFor="payment-valid-until" requirement={needsValidUntil ? 'required' : 'optional'}>
                {t('validUntil')}
              </FieldLabel>
              <HelpTip
                text={needsValidUntil ? t('validUntilHelpRequired') : t('validUntilHelp')}
                topic={t('validUntil')}
              />
            </div>
            <TextField
              id="payment-valid-until"
              icon={CalendarCheck}
              type="date"
              errorMessage={validationMessage(errors.validUntil?.message)}
              {...form.register('validUntil')}
            />
          </div>
        </form>
        <DialogFooter>
          <Button type="button" variant="outline" onClick={onClose}>
            {tCommon('cancel')}
          </Button>
          <Button
            type="submit"
            form="payment-form"
            isLoading={paymentMutation.isPending}
            loadingLabel={tCommon('saving')}
          >
            {t('save')}
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  )
}
