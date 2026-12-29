'use client'

import { zodResolver } from '@hookform/resolvers/zod'
import { Gauge } from 'lucide-react'
import { useTranslations } from 'next-intl'
import { Controller, useForm, useWatch } from 'react-hook-form'
import { toast } from 'sonner'
import { Button } from '@/components/ui/button'
import { Dialog, DialogContent, DialogFooter, DialogHeader, DialogTitle } from '@/components/ui/dialog'
import { FieldError } from '@/shared/components/FieldError'
import { FieldLabel } from '@/shared/components/FieldLabel'
import { GroupedNumberInput } from '@/shared/components/GroupedNumberInput'
import { RequiredNote } from '@/shared/components/RequiredNote'
import { TextField } from '@/shared/components/TextField'
import { VehicleChip } from '@/shared/components/VehicleChip'
import { ApiError } from '@/shared/api/ApiError'
import { useApiErrorMessage } from '@/shared/hooks/useApiErrorMessage'
import { useValidationMessage } from '@/shared/hooks/useValidationMessage'
import { useAddOdometerReading } from '../../hooks/vehicleDetail/useAddOdometerReading'
import type { VehicleDetail } from '../../models/vehicleDetail'
import { odometerSchema, type OdometerValues } from '../../schemas/odometerSchema'

interface OdometerDialogProps {
  vehicle: VehicleDetail
  onClose: () => void
}

const regressionCode = 'odometer.regression'

/** "¿Cuántos km tiene hoy?": a lower km shows the API message; "Corregir" saves it with a reason. */
export function OdometerDialog({ vehicle, onClose }: OdometerDialogProps) {
  const t = useTranslations('vehicleDetail.odometer')
  const tCommon = useTranslations('common')
  const apiErrorMessage = useApiErrorMessage()
  const validationMessage = useValidationMessage()
  const readingMutation = useAddOdometerReading(vehicle.id)
  const form = useForm<OdometerValues>({
    resolver: zodResolver(odometerSchema),
    defaultValues: { km: '', isCorrection: false, reason: '' },
  })
  const errors = form.formState.errors
  const isCorrection = useWatch({ control: form.control, name: 'isCorrection' })

  const save = async (values: OdometerValues) => {
    const reading = {
      km: Number(values.km),
      isCorrection: values.isCorrection,
      reason: values.isCorrection ? values.reason.trim() : null,
    }
    try {
      await readingMutation.mutateAsync(reading)
      toast.success(t('saved'))
      onClose()
    } catch (error) {
      if (error instanceof ApiError && error.code === regressionCode) {
        form.setError('km', { message: apiErrorMessage(error) })
        return
      }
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
          <RequiredNote />
        </DialogHeader>
        <form id="odometer-form" className="flex flex-col gap-6" onSubmit={form.handleSubmit(save)} noValidate>
          <VehicleChip vehicle={vehicle} />
          <div className="flex flex-col gap-2">
            <FieldLabel htmlFor="odometer-km" requirement="required">
              {t('km')}
            </FieldLabel>
            <Controller
              control={form.control}
              name="km"
              render={({ field }) => {
                return (
                  <GroupedNumberInput
                    id="odometer-km"
                    icon={Gauge}
                    suffix="km"
                    value={field.value}
                    onChange={field.onChange}
                    onBlur={field.onBlur}
                    aria-required
                    aria-invalid={errors.km !== undefined}
                    aria-describedby="odometer-km-error"
                  />
                )
              }}
            />
            <FieldError id="odometer-km-error" message={validationMessage(errors.km?.message)} />
          </div>
          {!isCorrection && (
            <Button
              type="button"
              variant="link"
              className="h-auto self-start px-0 text-left whitespace-normal"
              onClick={() => {
                form.setValue('isCorrection', true)
                form.clearErrors('km')
              }}
            >
              {t('correct')}
            </Button>
          )}
          {isCorrection && (
            <TextField
              id="odometer-reason"
              label={t('reason')}
              requirement="required"
              placeholder={t('reasonPlaceholder')}
              errorMessage={validationMessage(errors.reason?.message)}
              {...form.register('reason')}
            />
          )}
        </form>
        <DialogFooter>
          <Button type="button" variant="outline" onClick={onClose}>
            {tCommon('cancel')}
          </Button>
          <Button
            type="submit"
            form="odometer-form"
            isLoading={readingMutation.isPending}
            loadingLabel={tCommon('saving')}
          >
            {tCommon('save')}
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  )
}
