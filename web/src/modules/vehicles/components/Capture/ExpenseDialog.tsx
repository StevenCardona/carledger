'use client'

import { zodResolver } from '@hookform/resolvers/zod'
import { CalendarDays, Gauge, NotebookPen, Store } from 'lucide-react'
import { useTranslations } from 'next-intl'
import { useState } from 'react'
import { useForm, useWatch } from 'react-hook-form'
import { toast } from 'sonner'
import { Label } from '@/components/ui/label'
import { ApiError } from '@/shared/api/ApiError'
import { ChoiceChips } from '@/shared/components/ChoiceChips'
import { FieldError } from '@/shared/components/FieldError'
import { NativeSelect } from '@/shared/components/NativeSelect'
import { TextField } from '@/shared/components/TextField'
import { useApiErrorMessage } from '@/shared/hooks/useApiErrorMessage'
import { useValidationMessage } from '@/shared/hooks/useValidationMessage'
import { readToday } from '@/shared/utils/readToday'
import { useExpenseConcepts } from '../../hooks/capture/useExpenseConcepts'
import { useRecordMovement } from '../../hooks/capture/useRecordMovement'
import type { MovementWarning } from '../../models/movement'
import type { VehicleDetail } from '../../models/vehicleDetail'
import { createExpenseSchema, type ExpenseValues } from '../../schemas/expenseSchema'
import { pickQuickConcepts } from '../../utils/pickQuickConcepts'
import { readMovementWarnings } from '../../utils/readMovementWarnings'
import { CaptureDialogFrame } from './CaptureDialogFrame'
import { DetailsToggle } from './DetailsToggle'
import { MoneyField } from './MoneyField'
import { PersonSelect } from './PersonSelect'

interface ExpenseDialogProps {
  vehicle: VehicleDetail
  onClose: () => void
}

const regressionCode = 'odometer.regression'

/** "Registrar gasto" (wireframe 11): what it was (common ones as chips, all by category) and how much. */
export function ExpenseDialog({ vehicle, onClose }: ExpenseDialogProps) {
  const t = useTranslations('capture.expense')
  const apiErrorMessage = useApiErrorMessage()
  const validationMessage = useValidationMessage()
  const recordMutation = useRecordMovement()
  const conceptsQuery = useExpenseConcepts()
  const [today] = useState(readToday)
  const [areDetailsOpen, setAreDetailsOpen] = useState(false)
  const [warnings, setWarnings] = useState<MovementWarning[]>([])
  const categories = conceptsQuery.data ?? []
  const conceptIdsNeedingDescription = categories.flatMap((category) => {
    return category.concepts
      .filter((concept) => {
        return concept.requiresDescription
      })
      .map((concept) => {
        return concept.id
      })
  })
  const form = useForm<ExpenseValues>({
    resolver: zodResolver(createExpenseSchema(conceptIdsNeedingDescription)),
    defaultValues: { conceptId: '', amount: '', date: today, km: '', provider: '', description: '', personId: '' },
  })
  const errors = form.formState.errors
  const conceptId = useWatch({ control: form.control, name: 'conceptId' })
  const needsDescription = conceptIdsNeedingDescription.includes(conceptId)
  const quickConcepts = pickQuickConcepts(categories)

  const save = async (values: ExpenseValues) => {
    const expense = {
      conceptId: values.conceptId,
      amount: Number(values.amount),
      date: values.date === '' ? null : values.date,
      km: values.km === '' ? null : Number(values.km),
      provider: values.provider.trim() === '' ? null : values.provider.trim(),
      description: values.description.trim() === '' ? null : values.description.trim(),
      personId: values.personId === '' ? null : values.personId,
      acceptWarnings: warnings.length > 0,
    }
    try {
      await recordMutation.mutateAsync({ kind: 'expense', vehicleId: vehicle.id, expense })
      toast.success(t('saved'))
      onClose()
    } catch (error) {
      const softWarnings = readMovementWarnings(error)
      if (softWarnings !== null) {
        setWarnings(softWarnings)
        return
      }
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
      formId="expense-form"
      submitLabel={t('save')}
      isPending={recordMutation.isPending}
      warnings={warnings}
      onClose={onClose}
    >
      <form id="expense-form" className="flex flex-col gap-4" onSubmit={form.handleSubmit(save)} noValidate>
        <div className="flex flex-col gap-2">
          <Label htmlFor="expense-concept">{t('concept')}</Label>
          <NativeSelect
            id="expense-concept"
            disabled={conceptsQuery.isPending}
            aria-invalid={errors.conceptId !== undefined}
            aria-describedby="expense-concept-error"
            {...form.register('conceptId')}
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
          {quickConcepts.length > 0 && (
            <ChoiceChips
              labelledBy="expense-concept"
              value={conceptId === '' ? null : conceptId}
              options={quickConcepts.map((concept) => {
                return { value: concept.id, label: concept.name }
              })}
              onChange={(nextConceptId) => {
                form.setValue('conceptId', nextConceptId, { shouldValidate: true })
              }}
            />
          )}
          <FieldError id="expense-concept-error" message={validationMessage(errors.conceptId?.message)} />
        </div>
        <MoneyField
          id="expense-amount"
          label={t('amount')}
          control={form.control}
          name="amount"
          errorMessage={validationMessage(errors.amount?.message)}
        />
        {needsDescription && (
          <TextField
            id="expense-description"
            label={t('description')}
            icon={NotebookPen}
            errorMessage={validationMessage(errors.description?.message)}
            {...form.register('description')}
          />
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
              id="expense-date"
              label={t('date')}
              icon={CalendarDays}
              type="date"
              max={today}
              errorMessage={validationMessage(errors.date?.message)}
              {...form.register('date')}
            />
            <TextField
              id="expense-km"
              label={t('km')}
              icon={Gauge}
              inputMode="numeric"
              placeholder={t('optional')}
              errorMessage={validationMessage(errors.km?.message)}
              {...form.register('km')}
            />
            <TextField
              id="expense-provider"
              label={t('provider')}
              icon={Store}
              errorMessage={validationMessage(errors.provider?.message)}
              {...form.register('provider')}
            />
            {!needsDescription && (
              <TextField
                id="expense-note"
                label={t('note')}
                icon={NotebookPen}
                errorMessage={validationMessage(errors.description?.message)}
                {...form.register('description')}
              />
            )}
            <PersonSelect
              id="expense-person"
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
