'use client'

import { zodResolver } from '@hookform/resolvers/zod'
import { Banknote, CalendarCheck, CalendarDays } from 'lucide-react'
import { useTranslations } from 'next-intl'
import { Controller, useForm } from 'react-hook-form'
import { toast } from 'sonner'
import { Button } from '@/components/ui/button'
import { Dialog, DialogContent, DialogFooter, DialogHeader, DialogTitle } from '@/components/ui/dialog'
import { Label } from '@/components/ui/label'
import { FieldError } from '@/shared/components/FieldError'
import { GroupedNumberInput } from '@/shared/components/GroupedNumberInput'
import { HelpTip } from '@/shared/components/HelpTip'
import { TextField } from '@/shared/components/TextField'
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
        </DialogHeader>
        <form id="payment-form" className="flex flex-col gap-4" onSubmit={form.handleSubmit(save)} noValidate>
          <span className="self-start rounded-full bg-primary px-3 py-1 text-caption font-semibold text-primary-foreground">
            {vehicle.makeName} {vehicle.lineName} · {vehicle.plate}
          </span>
          <div className="flex flex-col gap-1.5">
            <Label htmlFor="payment-amount">{t('amount')}</Label>
            <Controller
              control={form.control}
              name="amount"
              render={({ field }) => {
                return (
                  <GroupedNumberInput
                    id="payment-amount"
                    icon={Banknote}
                    prefix="$"
                    value={field.value}
                    onChange={field.onChange}
                    onBlur={field.onBlur}
                    aria-invalid={errors.amount !== undefined}
                    aria-describedby="payment-amount-error"
                  />
                )
              }}
            />
            <FieldError id="payment-amount-error" message={validationMessage(errors.amount?.message)} />
          </div>
          <TextField
            id="payment-paid-on"
            label={t('paidOn')}
            icon={CalendarDays}
            type="date"
            errorMessage={validationMessage(errors.paidOn?.message)}
            {...form.register('paidOn')}
          />
          <div className="flex flex-col gap-1.5">
            <Label htmlFor="payment-valid-until" className="flex items-center gap-1">
              {needsValidUntil ? t('validUntil') : t('validUntilOptional')}
              <HelpTip
                text={needsValidUntil ? t('validUntilHelpRequired') : t('validUntilHelp')}
                topic={t('validUntil')}
              />
            </Label>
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
          <Button type="submit" form="payment-form" disabled={paymentMutation.isPending}>
            {t('save')}
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  )
}
