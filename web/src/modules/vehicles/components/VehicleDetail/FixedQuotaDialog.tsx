'use client'

import { zodResolver } from '@hookform/resolvers/zod'
import { CalendarDays, Hash, Store } from 'lucide-react'
import { useTranslations } from 'next-intl'
import { useState } from 'react'
import { Controller, useForm, useWatch } from 'react-hook-form'
import { toast } from 'sonner'
import { cn } from '@/lib/utils'
import { ChoiceChips } from '@/shared/components/ChoiceChips'
import { FieldError } from '@/shared/components/FieldError'
import { FieldLabel } from '@/shared/components/FieldLabel'
import { HelpTip } from '@/shared/components/HelpTip'
import { MoneyField } from '@/shared/components/MoneyField'
import { TextField } from '@/shared/components/TextField'
import { useApiErrorMessage } from '@/shared/hooks/useApiErrorMessage'
import { useValidationMessage } from '@/shared/hooks/useValidationMessage'
import { weekDays } from '@/shared/utils/parseWeekDays'
import { readToday } from '@/shared/utils/readToday'
import { useExpenseConcepts } from '../../hooks/capture/useExpenseConcepts'
import { useCreateFixedQuota } from '../../hooks/vehicleDetail/useCreateFixedQuota'
import type { VehicleDetail } from '../../models/vehicleDetail'
import { fixedQuotaSchema, type FixedQuotaValues } from '../../schemas/fixedQuotaSchema'
import type { QuotaPreset } from '../../utils/suggestQuota'
import { toNewFixedQuota } from '../../utils/toNewFixedQuota'
import { CaptureDialogFrame } from '../Capture/CaptureDialogFrame'
import { ExpenseConceptSelect } from '../Capture/ExpenseConceptSelect'
import { PersonSelect } from '../Capture/PersonSelect'

interface FixedQuotaDialogProps {
  vehicle: VehicleDetail
  /** A suggested quota fills direction, frequency and concept. */
  preset: QuotaPreset | null
  onClose: () => void
}

const frequencies = ['Daily', 'Weekly', 'Biweekly', 'Monthly'] as const
const mondayToSaturday: string[] = weekDays.slice(0, 6)

/** "Nueva cuota fija" (wireframe 11): te pagan o pagas, who, how much, how often and which days. */
export function FixedQuotaDialog({ vehicle, preset, onClose }: FixedQuotaDialogProps) {
  const t = useTranslations('vehicleDetail.quotaForm')
  const tDays = useTranslations('quotas.weekDayInitials')
  const apiErrorMessage = useApiErrorMessage()
  const validationMessage = useValidationMessage()
  const createMutation = useCreateFixedQuota(vehicle.id)
  const conceptsQuery = useExpenseConcepts()
  const [today] = useState(readToday)
  const categories = conceptsQuery.data ?? []
  const presetConceptId =
    categories
      .flatMap((category) => {
        return category.concepts
      })
      .find((concept) => {
        return concept.code === preset?.conceptCode
      })?.id ?? ''
  const form = useForm<FixedQuotaValues>({
    resolver: zodResolver(fixedQuotaSchema),
    values: {
      direction: preset?.direction ?? 'Incoming',
      personId: '',
      counterpartyName: '',
      expenseConceptId: presetConceptId,
      amount: '',
      frequency: preset?.frequency ?? 'Daily',
      applicableDays: mondayToSaturday,
      startDate: today,
      endDate: '',
      totalQuotas: '',
    },
    resetOptions: { keepDirtyValues: true },
  })
  const errors = form.formState.errors
  const direction = useWatch({ control: form.control, name: 'direction' })
  const frequency = useWatch({ control: form.control, name: 'frequency' })
  const personId = useWatch({ control: form.control, name: 'personId' })
  const isIncoming = direction === 'Incoming'

  const save = async (values: FixedQuotaValues) => {
    try {
      await createMutation.mutateAsync(toNewFixedQuota(values))
      toast.success(t('saved'))
      onClose()
    } catch (error) {
      toast.error(apiErrorMessage(error))
    }
  }

  return (
    <CaptureDialogFrame
      title={t('title')}
      vehicle={vehicle}
      formId="fixed-quota-form"
      submitLabel={t('save')}
      isPending={createMutation.isPending}
      warnings={[]}
      width="wide"
      onClose={onClose}
    >
      <form
        id="fixed-quota-form"
        className="grid grid-cols-1 items-start gap-6 sm:grid-cols-6"
        onSubmit={form.handleSubmit(save)}
        noValidate
      >
        <div className="sm:col-span-6">
          <span id="quota-direction" className="sr-only">
            {t('direction')}
          </span>
          <Controller
            control={form.control}
            name="direction"
            render={({ field }) => {
              return (
                <ChoiceChips
                  labelledBy="quota-direction"
                  value={field.value}
                  options={[
                    { value: 'Incoming', label: t('incoming') },
                    { value: 'Outgoing', label: t('outgoing') },
                  ]}
                  onChange={field.onChange}
                />
              )
            }}
          />
        </div>
        <div className="sm:col-span-3">
          <PersonSelect
            id="quota-person"
            label={isIncoming ? t('whoPays') : t('whoYouPay')}
            requirement={isIncoming ? 'required' : 'optional'}
            emptyLabel={isIncoming ? t('pickPerson') : t('notAPerson')}
            includesGenericClient={false}
            errorMessage={validationMessage(errors.personId?.message)}
            registration={form.register('personId')}
          />
        </div>
        {!isIncoming && (
          <>
            <div className="sm:col-span-3">
              <TextField
                id="quota-counterparty"
                label={t('counterparty')}
                requirement={personId === '' ? 'required' : 'optional'}
                icon={Store}
                placeholder={t('counterpartyPlaceholder')}
                errorMessage={validationMessage(errors.counterpartyName?.message)}
                {...form.register('counterpartyName')}
              />
            </div>
            <div className="sm:col-span-3">
              <ExpenseConceptSelect
                id="quota-concept"
                label={t('concept')}
                pickLabel={t('pickConcept')}
                errorMessage={validationMessage(errors.expenseConceptId?.message)}
                registration={form.register('expenseConceptId')}
              />
            </div>
          </>
        )}
        <div className="sm:col-span-3">
          <MoneyField
            id="quota-amount"
            label={t('amount')}
            requirement="required"
            control={form.control}
            name="amount"
            errorMessage={validationMessage(errors.amount?.message)}
          />
        </div>
        <div className="flex flex-wrap gap-6 sm:col-span-6">
          <div className="flex flex-col gap-2">
            <FieldLabel id="quota-frequency" requirement="required">
              {t('frequency')}
            </FieldLabel>
            <Controller
              control={form.control}
              name="frequency"
              render={({ field }) => {
                return (
                  <ChoiceChips
                    labelledBy="quota-frequency"
                    value={field.value}
                    options={frequencies.map((option) => {
                      return { value: option, label: t(`frequencies.${option}`) }
                    })}
                    onChange={field.onChange}
                  />
                )
              }}
            />
          </div>
          {frequency === 'Daily' && (
            <div className="flex flex-col gap-2">
              <FieldLabel id="quota-days" requirement="required">
                {isIncoming ? t('daysIncoming') : t('daysOutgoing')}
              </FieldLabel>
              <Controller
                control={form.control}
                name="applicableDays"
                render={({ field }) => {
                  return (
                    <div role="group" aria-labelledby="quota-days" className="flex flex-wrap gap-2">
                      {weekDays.map((weekDay) => {
                        const isChosen = field.value.includes(weekDay)
                        return (
                          <button
                            key={weekDay}
                            type="button"
                            aria-pressed={isChosen}
                            aria-label={t(`dayNames.${weekDay}`)}
                            onClick={() => {
                              const nextDays = isChosen
                                ? field.value.filter((chosenDay) => {
                                    return chosenDay !== weekDay
                                  })
                                : [...field.value, weekDay]
                              field.onChange(nextDays)
                            }}
                            className={cn(
                              'flex size-11 items-center justify-center rounded-full border font-semibold outline-none focus-visible:ring-3 focus-visible:ring-ring/50',
                              isChosen
                                ? 'border-primary bg-primary text-primary-foreground'
                                : 'bg-card hover:border-primary',
                            )}
                          >
                            {tDays(weekDay)}
                          </button>
                        )
                      })}
                    </div>
                  )
                }}
              />
              <FieldError id="quota-days-error" message={validationMessage(errors.applicableDays?.message)} />
            </div>
          )}
        </div>
        <div className="sm:col-span-2">
          <TextField
            id="quota-start"
            label={t('startDate')}
            requirement="optional"
            icon={CalendarDays}
            type="date"
            max={today}
            {...form.register('startDate')}
          />
        </div>
        <div className="sm:col-span-2">
          <TextField
            id="quota-end"
            label={t('endDate')}
            requirement="optional"
            icon={CalendarDays}
            type="date"
            errorMessage={validationMessage(errors.endDate?.message)}
            {...form.register('endDate')}
          />
        </div>
        <div className="sm:col-span-2">
          <TextField
            id="quota-total"
            label={t('totalQuotas')}
            requirement="optional"
            icon={Hash}
            inputMode="numeric"
            help={<HelpTip text={t('totalQuotasHelp')} topic={t('totalQuotas')} />}
            errorMessage={validationMessage(errors.totalQuotas?.message)}
            {...form.register('totalQuotas')}
          />
        </div>
      </form>
    </CaptureDialogFrame>
  )
}
