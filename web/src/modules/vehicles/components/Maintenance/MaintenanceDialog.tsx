'use client'

import { zodResolver } from '@hookform/resolvers/zod'
import { CalendarDays, Clock, Gauge, NotebookPen, Paperclip, Wrench } from 'lucide-react'
import { useTranslations } from 'next-intl'
import { useState } from 'react'
import { Controller, useForm, useWatch } from 'react-hook-form'
import { toast } from 'sonner'
import { Label } from '@/components/ui/label'
import { cn } from '@/lib/utils'
import { ChoiceChips } from '@/shared/components/ChoiceChips'
import { FieldError } from '@/shared/components/FieldError'
import { GroupedNumberInput } from '@/shared/components/GroupedNumberInput'
import { TextField } from '@/shared/components/TextField'
import { useApiErrorMessage } from '@/shared/hooks/useApiErrorMessage'
import { useValidationMessage } from '@/shared/hooks/useValidationMessage'
import { checkDocumentFile } from '@/shared/utils/checkDocumentFile'
import { readToday } from '@/shared/utils/readToday'
import { useMaintenanceTypes } from '../../hooks/maintenance/useMaintenanceTypes'
import { useRecordMaintenance } from '../../hooks/maintenance/useRecordMaintenance'
import { useWorkshopSearch } from '../../hooks/maintenance/useWorkshopSearch'
import type { VehicleDetail } from '../../models/vehicleDetail'
import { createMaintenanceSchema, type MaintenanceValues } from '../../schemas/maintenanceSchema'
import { toNewMaintenance } from '../../utils/toNewMaintenance'
import { CaptureDialogFrame } from '../Capture/CaptureDialogFrame'
import { DetailsToggle } from '../Capture/DetailsToggle'
import { MoneyField } from '../Capture/MoneyField'

interface MaintenanceDialogProps {
  vehicle: VehicleDetail
  /** Opened from a plan item: that type comes chosen. */
  initialTypeId: string | null
  onClose: () => void
}

/** "Registrar mantenimiento" (wireframe 11): what was done, cost, km and preventive or corrective. */
export function MaintenanceDialog({ vehicle, initialTypeId, onClose }: MaintenanceDialogProps) {
  const t = useTranslations('maintenance.record')
  const tDocument = useTranslations('documentCapture')
  const apiErrorMessage = useApiErrorMessage()
  const validationMessage = useValidationMessage()
  const typesQuery = useMaintenanceTypes()
  const recordMutation = useRecordMaintenance(vehicle.id)
  const [today] = useState(readToday)
  const [areDetailsOpen, setAreDetailsOpen] = useState(false)
  const [receipt, setReceipt] = useState<File | null>(null)
  const [receiptError, setReceiptError] = useState<string | undefined>(undefined)
  const types = typesQuery.data ?? []
  const typeIdsNeedingDescription = types
    .filter((type) => {
      return type.requiresDescription
    })
    .map((type) => {
      return type.id
    })
  const form = useForm<MaintenanceValues>({
    resolver: zodResolver(createMaintenanceSchema(typeIdsNeedingDescription)),
    defaultValues: {
      typeIds: initialTypeId === null ? [] : [initialTypeId],
      otherDescription: '',
      totalCost: '',
      km: vehicle.currentKm === null ? '' : String(vehicle.currentKm),
      date: today,
      workshopName: '',
      partsCost: '',
      laborCost: '',
      durationHours: '',
      isCorrective: false,
      note: '',
    },
  })
  const errors = form.formState.errors
  const typeIds = useWatch({ control: form.control, name: 'typeIds' })
  const workshopName = useWatch({ control: form.control, name: 'workshopName' })
  const workshopsQuery = useWorkshopSearch(workshopName)
  const needsDescription = typeIds.some((typeId) => {
    return typeIdsNeedingDescription.includes(typeId)
  })

  const save = async (values: MaintenanceValues) => {
    try {
      const result = await recordMutation.mutateAsync({
        maintenance: toNewMaintenance(values, typeIdsNeedingDescription),
        receipt,
      })
      if (result.receiptFailed) {
        toast.warning(t('receiptFailed'))
      } else {
        toast.success(t('saved'))
      }
      onClose()
    } catch (error) {
      toast.error(apiErrorMessage(error))
    }
  }

  return (
    <CaptureDialogFrame
      title={t('title')}
      vehicle={vehicle}
      formId="maintenance-form"
      submitLabel={t('save')}
      isPending={recordMutation.isPending}
      warnings={[]}
      onClose={onClose}
    >
      <form id="maintenance-form" className="flex flex-col gap-4" onSubmit={form.handleSubmit(save)} noValidate>
        <div className="flex flex-col gap-1.5">
          <span id="maintenance-types" className="text-sm font-medium">
            {t('what')}
          </span>
          <Controller
            control={form.control}
            name="typeIds"
            render={({ field }) => {
              return (
                <div role="group" aria-labelledby="maintenance-types" className="flex flex-wrap gap-2">
                  {types.map((type) => {
                    const isChosen = field.value.includes(type.id)
                    return (
                      <button
                        key={type.id}
                        type="button"
                        aria-pressed={isChosen}
                        onClick={() => {
                          const nextTypeIds = isChosen
                            ? field.value.filter((chosenTypeId) => {
                                return chosenTypeId !== type.id
                              })
                            : [...field.value, type.id]
                          field.onChange(nextTypeIds)
                        }}
                        className={cn(
                          'min-h-11 rounded-full border px-4 text-sm font-semibold outline-none focus-visible:ring-3 focus-visible:ring-ring/50',
                          isChosen
                            ? 'border-primary bg-primary text-primary-foreground'
                            : 'bg-card hover:border-primary',
                        )}
                      >
                        {type.name}
                      </button>
                    )
                  })}
                </div>
              )
            }}
          />
          <FieldError id="maintenance-types-error" message={validationMessage(errors.typeIds?.message)} />
        </div>
        {needsDescription && (
          <TextField
            id="maintenance-other"
            label={t('otherDescription')}
            icon={NotebookPen}
            errorMessage={validationMessage(errors.otherDescription?.message)}
            {...form.register('otherDescription')}
          />
        )}
        <MoneyField
          id="maintenance-total"
          label={t('total')}
          control={form.control}
          name="totalCost"
          errorMessage={validationMessage(errors.totalCost?.message)}
        />
        <TextField
          id="maintenance-km"
          label={t('km')}
          icon={Gauge}
          inputMode="numeric"
          errorMessage={validationMessage(errors.km?.message)}
          {...form.register('km')}
        />
        <div className="flex flex-col gap-1.5">
          <span id="maintenance-corrective" className="text-sm font-medium">
            {t('corrective')}
          </span>
          <Controller
            control={form.control}
            name="isCorrective"
            render={({ field }) => {
              return (
                <ChoiceChips
                  labelledBy="maintenance-corrective"
                  value={field.value ? 'corrective' : 'preventive'}
                  options={[
                    { value: 'preventive', label: t('preventive') },
                    { value: 'corrective', label: t('correctiveOption') },
                  ]}
                  onChange={(choice) => {
                    field.onChange(choice === 'corrective')
                  }}
                />
              )
            }}
          />
        </div>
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
              id="maintenance-date"
              label={t('date')}
              icon={CalendarDays}
              type="date"
              max={today}
              errorMessage={validationMessage(errors.date?.message)}
              {...form.register('date')}
            />
            <TextField
              id="maintenance-workshop"
              label={t('workshop')}
              icon={Wrench}
              list="maintenance-workshops"
              autoComplete="off"
              placeholder={t('workshopPlaceholder')}
              errorMessage={validationMessage(errors.workshopName?.message)}
              {...form.register('workshopName')}
            />
            <datalist id="maintenance-workshops">
              {(workshopsQuery.data ?? []).map((workshop) => {
                return <option key={workshop.id} value={workshop.name} />
              })}
            </datalist>
            <div className="grid gap-4 sm:grid-cols-2">
              <OptionalPesosField
                id="maintenance-parts"
                label={t('parts')}
                form={form}
                name="partsCost"
                error={validationMessage(errors.partsCost?.message)}
              />
              <OptionalPesosField
                id="maintenance-labor"
                label={t('labor')}
                form={form}
                name="laborCost"
                error={validationMessage(errors.laborCost?.message)}
              />
            </div>
            <TextField
              id="maintenance-hours"
              label={t('hours')}
              icon={Clock}
              inputMode="decimal"
              placeholder={t('hoursPlaceholder')}
              errorMessage={validationMessage(errors.durationHours?.message)}
              {...form.register('durationHours')}
            />
            <TextField
              id="maintenance-note"
              label={t('note')}
              icon={NotebookPen}
              errorMessage={validationMessage(errors.note?.message)}
              {...form.register('note')}
            />
            <div className="flex flex-col gap-1.5">
              <Label htmlFor="maintenance-receipt" className="flex items-center gap-2">
                <Paperclip className="size-4" aria-hidden="true" />
                {t('receipt')}
              </Label>
              <input
                id="maintenance-receipt"
                type="file"
                accept="image/jpeg,image/png,image/webp,application/pdf"
                className="text-caption file:mr-3 file:rounded-lg file:border file:bg-card file:px-3 file:py-2 file:font-semibold"
                onChange={(event) => {
                  const file = event.target.files?.[0] ?? null
                  if (file === null) {
                    setReceipt(null)
                    setReceiptError(undefined)
                    return
                  }
                  const problem = checkDocumentFile(file)
                  if (problem !== null) {
                    setReceipt(null)
                    setReceiptError(tDocument(problem, { max: 5 }))
                    return
                  }
                  setReceipt(file)
                  setReceiptError(undefined)
                }}
              />
              <FieldError id="maintenance-receipt-error" message={receiptError} />
            </div>
          </div>
        )}
      </form>
    </CaptureDialogFrame>
  )
}

interface OptionalPesosFieldProps {
  id: string
  label: string
  form: ReturnType<typeof useForm<MaintenanceValues>>
  name: 'partsCost' | 'laborCost'
  error: string | undefined
}

function OptionalPesosField({ id, label, form, name, error }: OptionalPesosFieldProps) {
  return (
    <div className="flex flex-col gap-1.5">
      <Label htmlFor={id}>{label}</Label>
      <Controller
        control={form.control}
        name={name}
        render={({ field }) => {
          return (
            <GroupedNumberInput
              id={id}
              prefix="$"
              value={field.value}
              onChange={field.onChange}
              onBlur={field.onBlur}
              aria-invalid={error !== undefined}
              aria-describedby={`${id}-error`}
            />
          )
        }}
      />
      <FieldError id={`${id}-error`} message={error} />
    </div>
  )
}
