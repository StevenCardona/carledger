'use client'

import { zodResolver } from '@hookform/resolvers/zod'
import { CalendarDays, Droplets, Fuel, Gauge } from 'lucide-react'
import { useTranslations } from 'next-intl'
import { useState } from 'react'
import { Controller, useForm } from 'react-hook-form'
import { toast } from 'sonner'
import { ApiError } from '@/shared/api/ApiError'
import { ChoiceChips } from '@/shared/components/ChoiceChips'
import { HelpTip } from '@/shared/components/HelpTip'
import { TextField } from '@/shared/components/TextField'
import { useApiErrorMessage } from '@/shared/hooks/useApiErrorMessage'
import { useValidationMessage } from '@/shared/hooks/useValidationMessage'
import { readToday } from '@/shared/utils/readToday'
import { useRecordMovement } from '../../hooks/capture/useRecordMovement'
import type { FuelUnit, MovementWarning } from '../../models/movement'
import type { VehicleDetail } from '../../models/vehicleDetail'
import { fuelLogSchema, type FuelLogValues } from '../../schemas/fuelLogSchema'
import { parseQuantity } from '../../utils/parseQuantity'
import { readFuelUnit, readFuelUnits } from '../../utils/readFuelUnit'
import { readMovementWarnings } from '../../utils/readMovementWarnings'
import { CaptureDialogFrame } from './CaptureDialogFrame'
import { DetailsToggle } from './DetailsToggle'
import { MoneyField } from './MoneyField'
import { PersonSelect } from './PersonSelect'

interface FuelLogDialogProps {
  vehicle: VehicleDetail
  onClose: () => void
}

const regressionCode = 'odometer.regression'

/** "Registrar tanqueo" (wireframe 11): amount, quantity and km, full tank on by default; three taps with the defaults. */
export function FuelLogDialog({ vehicle, onClose }: FuelLogDialogProps) {
  const t = useTranslations('capture.fuel')
  const apiErrorMessage = useApiErrorMessage()
  const validationMessage = useValidationMessage()
  const recordMutation = useRecordMovement()
  const [today] = useState(readToday)
  const [areDetailsOpen, setAreDetailsOpen] = useState(false)
  const [warnings, setWarnings] = useState<MovementWarning[]>([])
  const units = readFuelUnits(vehicle.fuel)
  const form = useForm<FuelLogValues>({
    resolver: zodResolver(fuelLogSchema),
    defaultValues: {
      amount: '',
      quantity: '',
      unit: readFuelUnit(vehicle.fuel),
      km: vehicle.currentKm === null ? '' : String(vehicle.currentKm),
      isFullTank: true,
      date: today,
      station: '',
      personId: '',
    },
  })
  const errors = form.formState.errors

  const save = async (values: FuelLogValues) => {
    const fuelLog = {
      amount: Number(values.amount),
      quantity: parseQuantity(values.quantity) ?? 0,
      unit: values.unit,
      km: Number(values.km),
      isFullTank: values.isFullTank,
      date: values.date === '' ? null : values.date,
      station: values.station.trim() === '' ? null : values.station.trim(),
      personId: values.personId === '' ? null : values.personId,
      acceptWarnings: warnings.length > 0,
    }
    try {
      await recordMutation.mutateAsync({ kind: 'fuel', vehicleId: vehicle.id, fuelLog })
      toast.success(t('saved'))
      onClose()
    } catch (error) {
      const softWarnings = readMovementWarnings(error)
      if (softWarnings !== null) {
        setWarnings(softWarnings)
        return
      }
      if (error instanceof ApiError && error.code === regressionCode) {
        form.setError('km', { message: error.detail })
        return
      }
      toast.error(apiErrorMessage(error))
    }
  }

  return (
    <CaptureDialogFrame
      title={t('title')}
      vehicle={vehicle}
      formId="fuel-log-form"
      submitLabel={t('save')}
      isPending={recordMutation.isPending}
      warnings={warnings}
      onClose={onClose}
    >
      <form id="fuel-log-form" className="flex flex-col gap-4" onSubmit={form.handleSubmit(save)} noValidate>
        <MoneyField
          id="fuel-amount"
          label={t('amount')}
          control={form.control}
          name="amount"
          errorMessage={validationMessage(errors.amount?.message)}
          autoFocus
        />
        <div className="flex flex-col gap-2">
          <TextField
            id="fuel-quantity"
            label={t('quantity')}
            icon={Droplets}
            inputMode="decimal"
            placeholder="0"
            errorMessage={validationMessage(errors.quantity?.message)}
            {...form.register('quantity')}
          />
          {units.length > 1 && (
            <Controller
              control={form.control}
              name="unit"
              render={({ field }) => {
                return (
                  <ChoiceChips
                    labelledBy="fuel-quantity"
                    value={field.value}
                    options={units.map((unit: FuelUnit) => {
                      return { value: unit, label: t(`units.${unit}`) }
                    })}
                    onChange={field.onChange}
                  />
                )
              }}
            />
          )}
          {units.length === 1 && <span className="text-caption text-muted-foreground">{t(`units.${units[0]}`)}</span>}
        </div>
        <TextField
          id="fuel-km"
          label={t('km')}
          icon={Gauge}
          inputMode="numeric"
          errorMessage={validationMessage(errors.km?.message)}
          {...form.register('km')}
        />
        <label className="flex min-h-11 items-center gap-3">
          <input type="checkbox" className="size-5 accent-primary" {...form.register('isFullTank')} />
          <span className="font-medium">{t('fullTank')}</span>
          <HelpTip text={t('fullTankHelp')} topic={t('fullTank')} />
        </label>
        <DetailsToggle
          label={t('details')}
          isOpen={areDetailsOpen}
          onToggle={() => {
            setAreDetailsOpen(!areDetailsOpen)
          }}
        />
        {areDetailsOpen && (
          <div className="flex flex-col gap-4">
            <TextField
              id="fuel-date"
              label={t('date')}
              icon={CalendarDays}
              type="date"
              max={today}
              errorMessage={validationMessage(errors.date?.message)}
              {...form.register('date')}
            />
            <TextField
              id="fuel-station"
              label={t('station')}
              icon={Fuel}
              errorMessage={validationMessage(errors.station?.message)}
              {...form.register('station')}
            />
            <PersonSelect
              id="fuel-person"
              label={t('person')}
              emptyLabel={t('mainDriver')}
              includesGenericClient={false}
              registration={form.register('personId')}
            />
          </div>
        )}
      </form>
    </CaptureDialogFrame>
  )
}
