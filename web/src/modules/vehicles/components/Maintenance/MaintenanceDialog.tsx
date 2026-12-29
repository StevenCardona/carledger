'use client'

import { zodResolver } from '@hookform/resolvers/zod'
import { CalendarDays, Clock, Gauge, NotebookPen, Wrench } from 'lucide-react'
import { useTranslations } from 'next-intl'
import { useState } from 'react'
import { Controller, useForm, useWatch } from 'react-hook-form'
import { toast } from 'sonner'
import { Skeleton } from '@/components/ui/skeleton'
import { ChoiceChips } from '@/shared/components/ChoiceChips'
import { ErrorState } from '@/shared/components/ErrorState'
import { FieldError } from '@/shared/components/FieldError'
import { FieldLabel } from '@/shared/components/FieldLabel'
import { MoneyField } from '@/shared/components/MoneyField'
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
import { MaintenanceTypeTiles } from './MaintenanceTypeTiles'

interface MaintenanceDialogProps {
  vehicle: VehicleDetail
  /** Opened from a plan item: that type comes chosen. */
  initialTypeId: string | null
  onClose: () => void
}

/** "Registrar mantenimiento": what was done as tiles on the left; cost, km and the rest on the right (D-40). */
export function MaintenanceDialog({ vehicle, initialTypeId, onClose }: MaintenanceDialogProps) {
  const t = useTranslations('maintenance.record')
  const tDocument = useTranslations('documentCapture')
  const apiErrorMessage = useApiErrorMessage()
  const validationMessage = useValidationMessage()
  const typesQuery = useMaintenanceTypes()
  const recordMutation = useRecordMaintenance(vehicle.id)
  const [today] = useState(readToday)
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

  const chooseReceipt = (file: File | null) => {
    const problem = file === null ? null : checkDocumentFile(file)
    if (problem !== null) {
      setReceipt(null)
      setReceiptError(tDocument(problem, { max: 5 }))
      return
    }
    setReceipt(file)
    setReceiptError(undefined)
  }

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
      width="full"
      onClose={onClose}
    >
      <form
        id="maintenance-form"
        className="grid grid-cols-1 items-start gap-x-8 gap-y-6 desktop:grid-cols-2"
        onSubmit={form.handleSubmit(save)}
        noValidate
      >
        <div className="flex flex-col gap-2">
          <FieldLabel id="maintenance-types" requirement="required">
            {t('what')}
          </FieldLabel>
          {typesQuery.isPending && <Skeleton className="h-60 rounded-xl" />}
          {typesQuery.isError && (
            <ErrorState
              onRetry={() => {
                void typesQuery.refetch()
              }}
            />
          )}
          {typesQuery.isSuccess && (
            <Controller
              control={form.control}
              name="typeIds"
              render={({ field }) => {
                return (
                  <MaintenanceTypeTiles
                    labelledBy="maintenance-types"
                    types={types}
                    chosenTypeIds={field.value}
                    onChange={field.onChange}
                  />
                )
              }}
            />
          )}
          <FieldError id="maintenance-types-error" message={validationMessage(errors.typeIds?.message)} />
        </div>
        <div className="grid grid-cols-1 items-start gap-x-6 gap-y-5 sm:grid-cols-2">
          {needsDescription && (
            <div className="sm:col-span-2">
              <TextField
                id="maintenance-other"
                label={t('otherDescription')}
                requirement="required"
                icon={NotebookPen}
                errorMessage={validationMessage(errors.otherDescription?.message)}
                {...form.register('otherDescription')}
              />
            </div>
          )}
          <MoneyField
            id="maintenance-total"
            label={t('total')}
            requirement="required"
            control={form.control}
            name="totalCost"
            errorMessage={validationMessage(errors.totalCost?.message)}
          />
          <TextField
            id="maintenance-km"
            label={t('km')}
            requirement="optional"
            icon={Gauge}
            inputMode="numeric"
            errorMessage={validationMessage(errors.km?.message)}
            {...form.register('km')}
          />
          <div className="flex flex-col gap-2">
            <FieldLabel id="maintenance-corrective" requirement="optional">
              {t('corrective')}
            </FieldLabel>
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
          <TextField
            id="maintenance-date"
            label={t('date')}
            requirement="optional"
            icon={CalendarDays}
            type="date"
            max={today}
            errorMessage={validationMessage(errors.date?.message)}
            {...form.register('date')}
          />
          <TextField
            id="maintenance-workshop"
            label={t('workshop')}
            requirement="optional"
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
          <TextField
            id="maintenance-hours"
            label={t('hours')}
            requirement="optional"
            icon={Clock}
            inputMode="decimal"
            errorMessage={validationMessage(errors.durationHours?.message)}
            {...form.register('durationHours')}
          />
          <MoneyField
            id="maintenance-parts"
            label={t('parts')}
            requirement="optional"
            control={form.control}
            name="partsCost"
            errorMessage={validationMessage(errors.partsCost?.message)}
          />
          <MoneyField
            id="maintenance-labor"
            label={t('labor')}
            requirement="optional"
            control={form.control}
            name="laborCost"
            errorMessage={validationMessage(errors.laborCost?.message)}
          />
          <TextField
            id="maintenance-note"
            label={t('note')}
            requirement="optional"
            icon={NotebookPen}
            errorMessage={validationMessage(errors.note?.message)}
            {...form.register('note')}
          />
          <div className="flex min-w-0 flex-col gap-2">
            <FieldLabel htmlFor="maintenance-receipt" requirement="optional">
              {t('receipt')}
            </FieldLabel>
            <input
              id="maintenance-receipt"
              type="file"
              accept="image/jpeg,image/png,image/webp,application/pdf"
              className="w-full text-caption file:mr-3 file:min-h-11 file:rounded-lg file:border file:bg-card file:px-3 file:font-semibold"
              onChange={(event) => {
                chooseReceipt(event.target.files?.[0] ?? null)
              }}
            />
            <FieldError id="maintenance-receipt-error" message={receiptError} />
          </div>
        </div>
      </form>
    </CaptureDialogFrame>
  )
}
