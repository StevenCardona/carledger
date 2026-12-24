'use client'

import { zodResolver } from '@hookform/resolvers/zod'
import { CalendarDays, Hash, Store } from 'lucide-react'
import { useTranslations } from 'next-intl'
import { useState } from 'react'
import { Controller, useForm, useWatch } from 'react-hook-form'
import { toast } from 'sonner'
import { Button } from '@/components/ui/button'
import { Dialog, DialogContent, DialogFooter, DialogHeader, DialogTitle } from '@/components/ui/dialog'
import { Label } from '@/components/ui/label'
import { cn } from '@/lib/utils'
import { ChoiceChips } from '@/shared/components/ChoiceChips'
import { FieldError } from '@/shared/components/FieldError'
import { NativeSelect } from '@/shared/components/NativeSelect'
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
import { DetailsToggle } from '../Capture/DetailsToggle'
import { MoneyField } from '../Capture/MoneyField'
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
  const tCommon = useTranslations('common')
  const tDays = useTranslations('quotas.weekDayInitials')
  const apiErrorMessage = useApiErrorMessage()
  const validationMessage = useValidationMessage()
  const createMutation = useCreateFixedQuota(vehicle.id)
  const conceptsQuery = useExpenseConcepts()
  const [today] = useState(readToday)
  const [areDetailsOpen, setAreDetailsOpen] = useState(false)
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
    <Dialog
      open
      onOpenChange={(isOpen) => {
        if (!isOpen) {
          onClose()
        }
      }}
    >
      <DialogContent className="max-h-[90dvh] overflow-y-auto">
        <DialogHeader>
          <DialogTitle>{t('title')}</DialogTitle>
        </DialogHeader>
        <span className="self-start rounded-full bg-primary px-3 py-1 text-caption font-semibold text-primary-foreground">
          {vehicle.makeName} {vehicle.lineName} · {vehicle.plate}
        </span>
        <form id="fixed-quota-form" className="flex flex-col gap-4" onSubmit={form.handleSubmit(save)} noValidate>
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
          <div className="flex flex-col gap-1.5">
            <PersonSelect
              id="quota-person"
              label={isIncoming ? t('whoPays') : t('whoYouPay')}
              emptyLabel={isIncoming ? t('pickPerson') : t('notAPerson')}
              includesGenericClient={false}
              registration={form.register('personId')}
            />
            <FieldError id="quota-person-error" message={validationMessage(errors.personId?.message)} />
          </div>
          {!isIncoming && (
            <>
              <TextField
                id="quota-counterparty"
                label={t('counterparty')}
                icon={Store}
                placeholder={t('counterpartyPlaceholder')}
                errorMessage={validationMessage(errors.counterpartyName?.message)}
                {...form.register('counterpartyName')}
              />
              <div className="flex flex-col gap-1.5">
                <Label htmlFor="quota-concept">{t('concept')}</Label>
                <NativeSelect
                  id="quota-concept"
                  disabled={conceptsQuery.isPending}
                  {...form.register('expenseConceptId')}
                >
                  <option value="">{t('pickConcept')}</option>
                  {categories.map((category) => {
                    return (
                      <optgroup key={category.code} label={category.name}>
                        {category.concepts.map((concept) => {
                          return (
                            <option key={concept.id} value={concept.id}>
                              {concept.name}
                            </option>
                          )
                        })}
                      </optgroup>
                    )
                  })}
                </NativeSelect>
                <FieldError id="quota-concept-error" message={validationMessage(errors.expenseConceptId?.message)} />
              </div>
            </>
          )}
          <MoneyField
            id="quota-amount"
            label={t('amount')}
            control={form.control}
            name="amount"
            errorMessage={validationMessage(errors.amount?.message)}
          />
          <div className="flex flex-col gap-1.5">
            <span id="quota-frequency" className="text-sm font-medium">
              {t('frequency')}
            </span>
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
            <div className="flex flex-col gap-1.5">
              <span id="quota-days" className="text-sm font-medium">
                {isIncoming ? t('daysIncoming') : t('daysOutgoing')}
              </span>
              <Controller
                control={form.control}
                name="applicableDays"
                render={({ field }) => {
                  return (
                    <div role="group" aria-labelledby="quota-days" className="flex flex-wrap gap-1.5">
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
          <DetailsToggle
            label={t('details')}
            isOpen={areDetailsOpen}
            onToggle={() => {
              setAreDetailsOpen(!areDetailsOpen)
            }}
          />
          {areDetailsOpen && (
            <div className="flex flex-col gap-4">
              <div className="grid gap-4 sm:grid-cols-2">
                <TextField
                  id="quota-start"
                  label={t('startDate')}
                  icon={CalendarDays}
                  type="date"
                  max={today}
                  {...form.register('startDate')}
                />
                <TextField
                  id="quota-end"
                  label={t('endDate')}
                  icon={CalendarDays}
                  type="date"
                  errorMessage={validationMessage(errors.endDate?.message)}
                  {...form.register('endDate')}
                />
              </div>
              <TextField
                id="quota-total"
                label={t('totalQuotas')}
                icon={Hash}
                inputMode="numeric"
                placeholder={t('totalQuotasPlaceholder')}
                errorMessage={validationMessage(errors.totalQuotas?.message)}
                {...form.register('totalQuotas')}
              />
            </div>
          )}
        </form>
        <DialogFooter>
          <Button type="button" variant="outline" onClick={onClose}>
            {tCommon('cancel')}
          </Button>
          <Button type="submit" form="fixed-quota-form" disabled={createMutation.isPending}>
            {t('save')}
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  )
}
