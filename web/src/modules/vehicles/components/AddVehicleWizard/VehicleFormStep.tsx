'use client'

import { zodResolver } from '@hookform/resolvers/zod'
import { ArrowRight, ChevronDown } from 'lucide-react'
import Link from 'next/link'
import { useTranslations } from 'next-intl'
import { Controller, useForm, useWatch } from 'react-hook-form'
import { Button } from '@/components/ui/button'
import { Input } from '@/components/ui/input'
import { Label } from '@/components/ui/label'
import { ChoiceChips } from '@/shared/components/ChoiceChips'
import { FieldError } from '@/shared/components/FieldError'
import { HelpTip } from '@/shared/components/HelpTip'
import { useValidationMessage } from '@/shared/hooks/useValidationMessage'
import type { CardReading, FuelType } from '../../models/cardReading'
import type { ServiceType } from '../../models/vehicleListItem'
import type { VehicleCatalog } from '../../models/vehicleCatalog'
import {
  vehicleFormSchema,
  type CheckedVehicleFormValues,
  type VehicleFormValues,
} from '../../schemas/vehicleFormSchema'
import { getModalityOptions } from '../../utils/getModalityOptions'
import { CardTextField } from './CardTextField'
import { ModalityDetailsFields } from './ModalityDetailsFields'
import { MunicipalityField } from './MunicipalityField'
import { UnreadFieldsNotice } from './UnreadFieldsNotice'

const serviceTypes: ServiceType[] = ['Private', 'Public']
const fuelTypes: FuelType[] = ['Gasoline', 'Diesel', 'NaturalGas', 'Electric', 'Hybrid', 'GasolineNaturalGas']
const personalUseModality = 'PersonalUse'
const cargoGroup = 'Carga'

interface VehicleFormStepProps {
  cardReading: CardReading
  vehicleCatalog: VehicleCatalog
  defaultValues: VehicleFormValues
  onSubmit: (checkedValues: CheckedVehicleFormValues) => void
  onRetakePhotos: () => void
}

/** Step 2 (wireframe 05b): what the card says (locked) and what only the user knows (km, city, what it does). */
export function VehicleFormStep({
  cardReading,
  vehicleCatalog,
  defaultValues,
  onSubmit,
  onRetakePhotos,
}: VehicleFormStepProps) {
  const t = useTranslations()
  const validationMessage = useValidationMessage()
  const form = useForm<VehicleFormValues, unknown, CheckedVehicleFormValues>({
    resolver: zodResolver(vehicleFormSchema),
    defaultValues,
  })
  const { errors } = form.formState
  const { fields } = cardReading
  const service = useWatch({ control: form.control, name: 'service' })
  const type = useWatch({ control: form.control, name: 'type' })
  const modality = useWatch({ control: form.control, name: 'modality' })
  const modalityOptions = getModalityOptions(vehicleCatalog, service, type)
  const chosenModality = modalityOptions.find((option) => {
    return option.code === modality
  })
  const chosenType = vehicleCatalog.types.find((entry) => {
    return entry.code === type
  })
  const isCargo = chosenType?.group === cargoGroup
  const hasUnreadFields = cardReading.unreadFields.length > 0
  const isTypeLocked = cardReading.typeOptions.length === 1

  /** Service or type changed: keep the modality only if it still fits; private service starts as personal use. */
  const refreshModality = (nextService: ServiceType | null, nextType: string | null) => {
    const nextOptions = getModalityOptions(vehicleCatalog, nextService, nextType)
    const currentModality = form.getValues('modality')
    const stillFits = nextOptions.some((option) => {
      return option.code === currentModality
    })
    if (stillFits) {
      return
    }
    const personalUse = nextOptions.find((option) => {
      return option.code === personalUseModality
    })
    form.setValue('modality', personalUse?.code ?? null)
  }

  const handleSubmit = form.handleSubmit((checkedValues) => {
    onSubmit(checkedValues)
  })

  return (
    <form onSubmit={handleSubmit} noValidate className="flex flex-col gap-5 rounded-xl bg-card p-4 shadow-card sm:p-6">
      <p className="text-muted-foreground">{t('addVehicle.form.intro')}</p>
      {hasUnreadFields && (
        <UnreadFieldsNotice unreadFields={cardReading.unreadFields} onRetakePhotos={onRetakePhotos} />
      )}

      <div className="grid gap-4 sm:grid-cols-2">
        <CardTextField
          id="vehicle-plate"
          label={t('addVehicle.form.plate')}
          isLocked={fields.plate !== null}
          autoCapitalize="characters"
          className="font-mono uppercase"
          {...form.register('plate')}
        />
        <div className="flex flex-col gap-2">
          <Label htmlFor="vehicle-km">{t('addVehicle.form.km')}</Label>
          <div className="relative">
            <Input
              id="vehicle-km"
              inputMode="numeric"
              autoComplete="off"
              className="pr-12"
              aria-invalid={errors.km !== undefined}
              aria-describedby="vehicle-km-hint vehicle-km-error"
              {...form.register('km')}
            />
            <span className="pointer-events-none absolute top-1/2 right-3 -translate-y-1/2 text-muted-foreground">
              km
            </span>
          </div>
          <p id="vehicle-km-hint" className="text-caption text-muted-foreground">
            {t('addVehicle.form.kmHint')}
          </p>
          <FieldError id="vehicle-km-error" message={validationMessage(errors.km?.message)} />
        </div>
        <CardTextField
          id="vehicle-brand"
          label={t('addVehicle.form.brand')}
          isLocked={fields.brand !== null}
          {...form.register('brand')}
        />
        <CardTextField
          id="vehicle-line"
          label={t('addVehicle.form.line')}
          isLocked={fields.line !== null}
          {...form.register('line')}
        />
        <CardTextField
          id="vehicle-year"
          label={t('addVehicle.form.year')}
          isLocked={fields.year !== null}
          inputMode="numeric"
          errorMessage={validationMessage(errors.year?.message)}
          {...form.register('year')}
        />
        <CardTextField
          id="vehicle-class"
          label={t('addVehicle.form.vehicleClass')}
          isLocked={fields.vehicleClass !== null}
          {...form.register('vehicleClass')}
        />
        <CardTextField
          id="vehicle-displacement"
          label={t('addVehicle.form.displacementCc')}
          isLocked={fields.displacementCc !== null}
          inputMode="numeric"
          errorMessage={validationMessage(errors.displacementCc?.message)}
          {...form.register('displacementCc')}
        />
        {fields.fuel !== null && (
          <CardTextField
            id="vehicle-fuel"
            label={t('addVehicle.form.fuel')}
            isLocked
            value={t(`fuelTypes.${fields.fuel}`)}
          />
        )}
      </div>

      {fields.fuel === null && (
        <div className="flex flex-col gap-2">
          <Label id="vehicle-fuel-label">{t('addVehicle.form.fuel')}</Label>
          <Controller
            control={form.control}
            name="fuel"
            render={({ field }) => {
              return (
                <ChoiceChips
                  labelledBy="vehicle-fuel-label"
                  value={field.value}
                  options={fuelTypes.map((fuelType) => {
                    return { value: fuelType, label: t(`fuelTypes.${fuelType}`) }
                  })}
                  onChange={field.onChange}
                />
              )
            }}
          />
        </div>
      )}

      <div className="grid gap-4 sm:grid-cols-2">
        <div className="flex flex-col gap-2">
          <div className="flex items-center gap-1">
            <Label id="vehicle-service-label">{t('addVehicle.form.service')}</Label>
            <HelpTip text={t('addVehicle.form.serviceHelp')} topic={t('addVehicle.form.service')} />
          </div>
          {fields.service !== null && (
            <CardTextField
              id="vehicle-service"
              aria-labelledby="vehicle-service-label"
              isLocked
              value={t(`serviceTypes.${fields.service}`)}
            />
          )}
          {fields.service === null && (
            <Controller
              control={form.control}
              name="service"
              render={({ field }) => {
                return (
                  <ChoiceChips
                    labelledBy="vehicle-service-label"
                    value={field.value}
                    options={serviceTypes.map((serviceType) => {
                      return { value: serviceType, label: t(`serviceTypes.${serviceType}`) }
                    })}
                    onChange={(nextService) => {
                      field.onChange(nextService)
                      refreshModality(nextService, form.getValues('type'))
                    }}
                  />
                )
              }}
            />
          )}
        </div>

        <div className="flex flex-col gap-2">
          <Label id="vehicle-type-label">{t('addVehicle.form.type')}</Label>
          {isTypeLocked && (
            <CardTextField
              id="vehicle-type"
              aria-labelledby="vehicle-type-label"
              isLocked
              value={cardReading.typeOptions[0].name}
            />
          )}
          {!isTypeLocked && (
            <Controller
              control={form.control}
              name="type"
              render={({ field }) => {
                return (
                  <ChoiceChips
                    labelledBy="vehicle-type-label"
                    value={field.value}
                    options={cardReading.typeOptions.map((typeOption) => {
                      return { value: typeOption.code, label: typeOption.name }
                    })}
                    onChange={(nextType) => {
                      field.onChange(nextType)
                      refreshModality(form.getValues('service'), nextType)
                    }}
                  />
                )
              }}
            />
          )}
          <FieldError id="vehicle-type-error" message={validationMessage(errors.type?.message)} />
        </div>
      </div>

      <div className="flex flex-col gap-2">
        <div className="flex items-center gap-1">
          <Label id="vehicle-municipality-label">{t('addVehicle.form.municipality')}</Label>
          <HelpTip text={t('addVehicle.form.municipalityHelp')} topic={t('addVehicle.form.municipality')} />
        </div>
        <Controller
          control={form.control}
          name="municipalityId"
          render={({ field }) => {
            return (
              <MunicipalityField
                labelId="vehicle-municipality-label"
                municipalityId={field.value}
                municipalityName={form.getValues('municipalityName')}
                errorMessage={validationMessage(errors.municipalityId?.message)}
                onChange={(municipalityId, municipalityName) => {
                  form.setValue('municipalityName', municipalityName)
                  field.onChange(municipalityId)
                }}
              />
            )
          }}
        />
      </div>

      <div className="flex flex-col gap-2">
        <div className="flex items-center gap-1">
          <Label id="vehicle-modality-label">{t('addVehicle.form.modality')}</Label>
          <HelpTip text={t('addVehicle.form.modalityHelp')} topic={t('addVehicle.form.modality')} />
        </div>
        {modalityOptions.length === 0 && (
          <p className="text-caption text-muted-foreground">{t('addVehicle.form.modalityNeedsService')}</p>
        )}
        <Controller
          control={form.control}
          name="modality"
          render={({ field }) => {
            return (
              <ChoiceChips
                labelledBy="vehicle-modality-label"
                value={field.value}
                options={modalityOptions.map((option) => {
                  return { value: option.code, label: option.name }
                })}
                onChange={field.onChange}
              />
            )
          }}
        />
        <FieldError id="vehicle-modality-error" message={validationMessage(errors.modality?.message)} />
        <ModalityDetailsFields detailNames={chosenModality?.extraData ?? []} register={form.register} />
      </div>

      <details className="group rounded-lg border">
        <summary className="flex min-h-11 cursor-pointer list-none items-center justify-between gap-2 px-3 font-semibold">
          {t('addVehicle.form.moreDetails')}
          <ChevronDown className="size-5 transition-transform group-open:rotate-180" aria-hidden="true" />
        </summary>
        <div className="grid gap-4 p-3 pt-0 sm:grid-cols-2">
          <div className="flex flex-col gap-2">
            <Label htmlFor="vehicle-purchase-date">{t('addVehicle.form.purchaseDate')}</Label>
            <Input id="vehicle-purchase-date" type="date" {...form.register('purchaseDate')} />
          </div>
          <div className="flex flex-col gap-2">
            <Label htmlFor="vehicle-purchase-price">{t('addVehicle.form.purchasePrice')}</Label>
            <Input
              id="vehicle-purchase-price"
              inputMode="numeric"
              placeholder={t('addVehicle.form.pesos')}
              aria-invalid={errors.purchasePrice !== undefined}
              aria-describedby="vehicle-purchase-price-error"
              {...form.register('purchasePrice')}
            />
            <FieldError id="vehicle-purchase-price-error" message={validationMessage(errors.purchasePrice?.message)} />
          </div>
          <div className="flex flex-col gap-2">
            <Label htmlFor="vehicle-tax-appraisal">{t('addVehicle.form.taxAppraisal')}</Label>
            <Input
              id="vehicle-tax-appraisal"
              inputMode="numeric"
              placeholder={t('addVehicle.form.pesos')}
              aria-invalid={errors.taxAppraisal !== undefined}
              aria-describedby="vehicle-tax-appraisal-error"
              {...form.register('taxAppraisal')}
            />
            <FieldError id="vehicle-tax-appraisal-error" message={validationMessage(errors.taxAppraisal?.message)} />
          </div>
          {isCargo && (
            <div className="flex flex-col gap-2">
              <Label htmlFor="vehicle-axles">{t('addVehicle.form.axles')}</Label>
              <Input
                id="vehicle-axles"
                inputMode="numeric"
                aria-invalid={errors.axles !== undefined}
                aria-describedby="vehicle-axles-error"
                {...form.register('axles')}
              />
              <FieldError id="vehicle-axles-error" message={validationMessage(errors.axles?.message)} />
            </div>
          )}
        </div>
      </details>

      <div className="flex flex-col-reverse gap-2 sm:flex-row sm:justify-end">
        <Button variant="outline" asChild>
          <Link href="/vehicles">{t('addVehicle.form.cancel')}</Link>
        </Button>
        <Button type="submit" disabled={hasUnreadFields}>
          {t('addVehicle.form.continue')}
          <ArrowRight aria-hidden="true" />
        </Button>
      </div>
    </form>
  )
}
