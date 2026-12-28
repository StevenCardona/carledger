'use client'

import { zodResolver } from '@hookform/resolvers/zod'
import { BriefcaseBusiness, CalendarDays, FileText, Landmark, Lock, Tag } from 'lucide-react'
import Link from 'next/link'
import { useTranslations } from 'next-intl'
import { useForm, useWatch } from 'react-hook-form'
import { toast } from 'sonner'
import { Button } from '@/components/ui/button'
import {
  Dialog,
  DialogBody,
  DialogContent,
  DialogDescription,
  DialogFooter,
  DialogHeader,
  DialogTitle,
} from '@/components/ui/dialog'
import { FieldError } from '@/shared/components/FieldError'
import { FieldLabel } from '@/shared/components/FieldLabel'
import { HelpTip } from '@/shared/components/HelpTip'
import { MoneyField } from '@/shared/components/MoneyField'
import { NativeSelect } from '@/shared/components/NativeSelect'
import { RequiredNote } from '@/shared/components/RequiredNote'
import { TextField } from '@/shared/components/TextField'
import { useApiErrorMessage } from '@/shared/hooks/useApiErrorMessage'
import { useValidationMessage } from '@/shared/hooks/useValidationMessage'
import { useUpdateVehicle } from '../../hooks/vehicleDetail/useUpdateVehicle'
import type { VehicleCatalog } from '../../models/vehicleCatalog'
import type { VehicleDetail } from '../../models/vehicleDetail'
import { editVehicleSchema, type EditVehicleValues } from '../../schemas/editVehicleSchema'
import { getModalityOptions } from '../../utils/getModalityOptions'
import { toEditVehicleValues, toVehicleUpdate } from '../../utils/toVehicleUpdate'
import { ModalityDetailsFields } from '../AddVehicleWizard/ModalityDetailsFields'

interface EditVehicleDialogProps {
  vehicle: VehicleDetail
  vehicleCatalog: VehicleCatalog
  onClose: () => void
}

/** "Editar datos del vehículo": what it does (and since when), purchase and appraisal; card data stays locked. */
export function EditVehicleDialog({ vehicle, vehicleCatalog, onClose }: EditVehicleDialogProps) {
  const t = useTranslations('vehicleDetail.edit')
  const tCommon = useTranslations('common')
  const apiErrorMessage = useApiErrorMessage()
  const validationMessage = useValidationMessage()
  const updateMutation = useUpdateVehicle(vehicle.id)
  const form = useForm<EditVehicleValues>({
    resolver: zodResolver(editVehicleSchema),
    defaultValues: toEditVehicleValues(vehicle),
  })
  const errors = form.formState.errors
  const modalityOptions = getModalityOptions(vehicleCatalog, vehicle.service, vehicle.type)
  const chosenModalityCode = useWatch({ control: form.control, name: 'modality' })
  const chosenModality = modalityOptions.find((modality) => {
    return modality.code === chosenModalityCode
  })
  const hasModalityChanged = chosenModalityCode !== vehicle.modality

  const save = async (values: EditVehicleValues) => {
    const update = toVehicleUpdate(values, vehicle, vehicleCatalog)
    try {
      await updateMutation.mutateAsync(update)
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
      <DialogContent className="sm:max-w-3xl">
        <DialogHeader className="flex-row flex-wrap items-center gap-x-4 pr-10">
          <DialogTitle>{t('title')}</DialogTitle>
          <DialogDescription>
            {vehicle.makeName} {vehicle.lineName} · {vehicle.plate}
          </DialogDescription>
          <RequiredNote />
        </DialogHeader>
        <DialogBody>
          <form id="edit-vehicle-form" className="flex flex-col gap-4" onSubmit={form.handleSubmit(save)} noValidate>
            <div className="grid gap-4 sm:grid-cols-2">
              <div className="flex flex-col gap-1.5">
                <div className="flex items-center gap-1">
                  <FieldLabel htmlFor="edit-modality" requirement="required">
                    {t('modality')}
                  </FieldLabel>
                  <HelpTip text={t('modalityHelp')} topic={t('modality')} />
                </div>
                <NativeSelect id="edit-modality" icon={BriefcaseBusiness} {...form.register('modality')}>
                  {modalityOptions.map((modality) => {
                    return (
                      <option key={modality.code} value={modality.code}>
                        {modality.name}
                      </option>
                    )
                  })}
                </NativeSelect>
                <FieldError id="edit-modality-error" message={validationMessage(errors.modality?.message)} />
              </div>
              <div className="flex flex-col gap-1.5">
                <TextField
                  id="edit-since"
                  label={t('since')}
                  requirement="optional"
                  icon={CalendarDays}
                  type="date"
                  disabled={!hasModalityChanged}
                  errorMessage={validationMessage(errors.since?.message)}
                  {...form.register('since')}
                />
                <span className="text-caption text-muted-foreground">{t('sinceHint')}</span>
              </div>
            </div>
            <ModalityDetailsFields
              detailNames={chosenModality?.extraData ?? []}
              idPrefix="edit"
              registerDetail={(detailName) => {
                return form.register(detailName)
              }}
            />
            <div className="grid grid-cols-1 items-start gap-4 sm:grid-cols-3">
              <TextField
                id="edit-purchase-date"
                label={t('purchaseDate')}
                requirement="optional"
                icon={CalendarDays}
                type="date"
                errorMessage={validationMessage(errors.purchaseDate?.message)}
                {...form.register('purchaseDate')}
              />
              <MoneyField
                id="edit-purchase-price"
                label={t('purchasePrice')}
                requirement="optional"
                control={form.control}
                name="purchasePrice"
                icon={Tag}
                errorMessage={validationMessage(errors.purchasePrice?.message)}
              />
              <MoneyField
                id="edit-tax-appraisal"
                label={t('taxAppraisal')}
                requirement="optional"
                control={form.control}
                name="taxAppraisal"
                icon={Landmark}
                help={<HelpTip text={t('taxAppraisalHelp')} topic={t('taxAppraisal')} />}
                errorMessage={validationMessage(errors.taxAppraisal?.message)}
              />
            </div>
            <div className="flex flex-col gap-3 rounded-xl border border-dashed p-4">
              <strong className="flex items-center gap-2">
                <Lock className="size-4 text-muted-foreground" aria-hidden="true" />
                {t('lockedTitle')}
              </strong>
              <p className="text-caption text-muted-foreground">{t('lockedDescription')}</p>
              <div className="grid gap-4 sm:grid-cols-2">
                <TextField id="edit-plate" label={t('plate')} value={vehicle.plate} isLocked readOnly />
                <TextField id="edit-city" label={t('city')} value={vehicle.municipalityName} isLocked readOnly />
              </div>
              <Button asChild variant="secondary" size="sm" className="self-start">
                <Link href={`/vehicles/${vehicle.id}/card`}>
                  <FileText aria-hidden="true" />
                  {t('uploadCard')}
                </Link>
              </Button>
            </div>
            <p className="text-caption text-muted-foreground">{t('kmNote')}</p>
          </form>
        </DialogBody>
        <DialogFooter>
          <Button type="button" variant="outline" onClick={onClose}>
            {tCommon('cancel')}
          </Button>
          <Button
            type="submit"
            form="edit-vehicle-form"
            isLoading={updateMutation.isPending}
            loadingLabel={tCommon('saving')}
          >
            {t('save')}
          </Button>
        </DialogFooter>
      </DialogContent>
    </Dialog>
  )
}
