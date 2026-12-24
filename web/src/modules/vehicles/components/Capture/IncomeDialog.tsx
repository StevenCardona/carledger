'use client'

import { zodResolver } from '@hookform/resolvers/zod'
import { CalendarDays, Gauge, NotebookPen } from 'lucide-react'
import { useTranslations } from 'next-intl'
import { useState } from 'react'
import { Controller, useForm, useWatch } from 'react-hook-form'
import { toast } from 'sonner'
import { ApiError } from '@/shared/api/ApiError'
import { ChoiceChips } from '@/shared/components/ChoiceChips'
import { TextField } from '@/shared/components/TextField'
import { useApiErrorMessage } from '@/shared/hooks/useApiErrorMessage'
import { useValidationMessage } from '@/shared/hooks/useValidationMessage'
import { readToday } from '@/shared/utils/readToday'
import { useRecordMovement } from '../../hooks/capture/useRecordMovement'
import type { IncomeType } from '../../models/movement'
import type { VehicleDetail } from '../../models/vehicleDetail'
import { incomeSchema, type IncomeValues } from '../../schemas/incomeSchema'
import { CaptureDialogFrame } from './CaptureDialogFrame'
import { DetailsToggle } from './DetailsToggle'
import { MoneyField } from './MoneyField'
import { PersonSelect } from './PersonSelect'

interface IncomeDialogProps {
  vehicle: VehicleDetail
  onClose: () => void
}

const incomeTypes: IncomeType[] = ['Takings', 'TripOrFreight', 'Rental', 'Other']
const regressionCode = 'odometer.regression'

/** "Registrar ingreso" (wireframe 11): how much and what it was; a rental also says from when to when. */
export function IncomeDialog({ vehicle, onClose }: IncomeDialogProps) {
  const t = useTranslations('capture.income')
  const apiErrorMessage = useApiErrorMessage()
  const validationMessage = useValidationMessage()
  const recordMutation = useRecordMovement()
  const [today] = useState(readToday)
  const [areDetailsOpen, setAreDetailsOpen] = useState(false)
  const form = useForm<IncomeValues>({
    resolver: zodResolver(incomeSchema),
    defaultValues: {
      amount: '',
      type: 'Takings',
      date: today,
      rentedFrom: '',
      rentedTo: '',
      personId: '',
      km: '',
      note: '',
    },
  })
  const errors = form.formState.errors
  const type = useWatch({ control: form.control, name: 'type' })
  const isRental = type === 'Rental'

  const save = async (values: IncomeValues) => {
    const income = {
      type: values.type,
      amount: Number(values.amount),
      date: values.date === '' ? null : values.date,
      rentedFrom: values.type === 'Rental' && values.rentedFrom !== '' ? values.rentedFrom : null,
      rentedTo: values.type === 'Rental' && values.rentedTo !== '' ? values.rentedTo : null,
      personId: values.personId === '' ? null : values.personId,
      km: values.km === '' ? null : Number(values.km),
      note: values.note.trim() === '' ? null : values.note.trim(),
    }
    try {
      await recordMutation.mutateAsync({ kind: 'income', vehicleId: vehicle.id, income })
      toast.success(t('saved'))
      onClose()
    } catch (error) {
      if (error instanceof ApiError && error.code === regressionCode) {
        setAreDetailsOpen(true)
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
      formId="income-form"
      submitLabel={t('save')}
      isPending={recordMutation.isPending}
      warnings={[]}
      onClose={onClose}
    >
      <form id="income-form" className="flex flex-col gap-4" onSubmit={form.handleSubmit(save)} noValidate>
        <MoneyField
          id="income-amount"
          label={t('amount')}
          control={form.control}
          name="amount"
          errorMessage={validationMessage(errors.amount?.message)}
          autoFocus
        />
        <div className="flex flex-col gap-1.5">
          <span id="income-type" className="text-sm font-medium">
            {t('type')}
          </span>
          <Controller
            control={form.control}
            name="type"
            render={({ field }) => {
              return (
                <ChoiceChips
                  labelledBy="income-type"
                  value={field.value}
                  options={incomeTypes.map((incomeType) => {
                    return { value: incomeType, label: t(`types.${incomeType}`) }
                  })}
                  onChange={field.onChange}
                />
              )
            }}
          />
        </div>
        {isRental && (
          <div className="grid gap-4 sm:grid-cols-2">
            <TextField
              id="income-rented-from"
              label={t('rentedFrom')}
              icon={CalendarDays}
              type="date"
              {...form.register('rentedFrom')}
            />
            <TextField
              id="income-rented-to"
              label={t('rentedTo')}
              icon={CalendarDays}
              type="date"
              errorMessage={validationMessage(errors.rentedTo?.message)}
              {...form.register('rentedTo')}
            />
          </div>
        )}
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
              id="income-date"
              label={t('date')}
              icon={CalendarDays}
              type="date"
              max={today}
              errorMessage={validationMessage(errors.date?.message)}
              {...form.register('date')}
            />
            <PersonSelect
              id="income-person"
              label={t('person')}
              emptyLabel={type === 'Takings' ? t('mainDriver') : t('nobody')}
              includesGenericClient
              registration={form.register('personId')}
            />
            <TextField
              id="income-km"
              label={t('km')}
              icon={Gauge}
              inputMode="numeric"
              placeholder={t('optional')}
              errorMessage={validationMessage(errors.km?.message)}
              {...form.register('km')}
            />
            <TextField
              id="income-note"
              label={t('note')}
              icon={NotebookPen}
              errorMessage={validationMessage(errors.note?.message)}
              {...form.register('note')}
            />
          </div>
        )}
      </form>
    </CaptureDialogFrame>
  )
}
