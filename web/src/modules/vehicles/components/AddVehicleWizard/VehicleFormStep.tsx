'use client'

import { zodResolver } from '@hookform/resolvers/zod'
import {
  ArrowRight,
  Briefcase,
  CalendarDays,
  CarFront,
  Cog,
  Fuel,
  Gauge,
  Landmark,
  Lock,
  RectangleHorizontal,
  Shapes,
  Sparkles,
  Tag,
  Truck,
  X,
} from 'lucide-react'
import Link from 'next/link'
import { useTranslations } from 'next-intl'
import { Controller, useForm, useWatch } from 'react-hook-form'
import { Button } from '@/components/ui/button'
import { ChoiceChips } from '@/shared/components/ChoiceChips'
import { FieldError } from '@/shared/components/FieldError'
import { FieldLabel } from '@/shared/components/FieldLabel'
import { GroupedNumberInput } from '@/shared/components/GroupedNumberInput'
import { HelpTip } from '@/shared/components/HelpTip'
import { MoneyField } from '@/shared/components/MoneyField'
import { NativeSelect } from '@/shared/components/NativeSelect'
import { RequiredNote } from '@/shared/components/RequiredNote'
import { TextField } from '@/shared/components/TextField'
import { useValidationMessage } from '@/shared/hooks/useValidationMessage'
import type { CardReading, FuelType } from '../../models/cardReading'
import type { ServiceType } from '@/shared/models/serviceType'
import type { VehicleCatalog } from '../../models/vehicleCatalog'
import {
  vehicleFormSchema,
  type CheckedVehicleFormValues,
  type VehicleFormValues,
} from '../../schemas/vehicleFormSchema'
import { getModalityOptions } from '../../utils/getModalityOptions'
import { ModalityDetailsFields } from './ModalityDetailsFields'
import { MunicipalityField } from './MunicipalityField'
import { UnreadFieldsNotice } from './UnreadFieldsNotice'
import { VehiclePreview } from './VehiclePreview'
import { VehicleTypeTiles, type VehicleTypeTileOption } from './VehicleTypeTiles'
import { WizardActions } from './WizardActions'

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
  /** A new card for an existing vehicle: km and purchase are not asked (they do not change with the card). */
  isCardReplacement: boolean
}

/** Step 2 (wireframe 05b): what the card says (locked) and what only the user knows, with the live preview. */
export function VehicleFormStep({
  cardReading,
  vehicleCatalog,
  defaultValues,
  onSubmit,
  onRetakePhotos,
  isCardReplacement,
}: VehicleFormStepProps) {
  const t = useTranslations()
  const validationMessage = useValidationMessage()
  const form = useForm<VehicleFormValues, unknown, CheckedVehicleFormValues>({
    resolver: zodResolver(vehicleFormSchema),
    defaultValues,
  })
  const { errors } = form.formState
  const { fields } = cardReading
  const watched = useWatch({ control: form.control })
  const service = watched.service ?? null
  const type = watched.type ?? null
  const modalityOptions = getModalityOptions(vehicleCatalog, service, type)
  const chosenModality = modalityOptions.find((option) => {
    return option.code === watched.modality
  })
  const typeOptions = toTypeTileOptions(cardReading, vehicleCatalog)
  const chosenType = typeOptions.find((option) => {
    return option.code === type
  })
  const isCargo = chosenType?.group === cargoGroup
  const hasUnreadFields = cardReading.unreadFields.length > 0
  const isTypeLocked = typeOptions.length === 1
  const isServiceLocked = fields.service !== null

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
    <div className="grid grid-cols-1 items-start gap-6 desktop:grid-cols-[1.7fr_1fr]">
      <form onSubmit={handleSubmit} noValidate className="flex flex-col gap-6 rounded-2xl bg-card p-6 shadow-card">
        <p className="flex items-start gap-4 rounded-xl bg-info-soft p-4 text-info-text">
          <Sparkles className="mt-0.5 size-5 shrink-0" aria-hidden="true" />
          {t('addVehicle.form.intro')}
        </p>
        <RequiredNote />
        {hasUnreadFields && (
          <UnreadFieldsNotice unreadFields={cardReading.unreadFields} onRetakePhotos={onRetakePhotos} />
        )}

        <div className="grid gap-6 sm:grid-cols-2">
          <TextField
            id="vehicle-plate"
            icon={RectangleHorizontal}
            label={t('addVehicle.form.plate')}
            isLocked={fields.plate !== null}
            autoCapitalize="characters"
            className="font-mono uppercase"
            {...form.register('plate')}
          />
          {!isCardReplacement && (
            <div className="flex flex-col gap-2">
              <div className="flex items-center gap-1">
                <FieldLabel htmlFor="vehicle-km" requirement="required">
                  {t('addVehicle.form.km')}
                </FieldLabel>
                <HelpTip text={t('addVehicle.form.kmHelp')} topic={t('addVehicle.form.km')} />
              </div>
              <Controller
                control={form.control}
                name="km"
                render={({ field }) => {
                  return (
                    <GroupedNumberInput
                      id="vehicle-km"
                      icon={Gauge}
                      suffix="km"
                      value={field.value}
                      onChange={field.onChange}
                      onBlur={field.onBlur}
                      aria-required
                      aria-invalid={errors.km !== undefined}
                      aria-describedby="vehicle-km-error"
                    />
                  )
                }}
              />
              <FieldError id="vehicle-km-error" message={validationMessage(errors.km?.message)} />
            </div>
          )}
        </div>

        <div className="flex flex-col gap-2">
          <LockableLabel id="vehicle-type-label" text={t('addVehicle.form.type')} isLocked={isTypeLocked} />
          <Controller
            control={form.control}
            name="type"
            render={({ field }) => {
              return (
                <VehicleTypeTiles
                  labelledBy="vehicle-type-label"
                  value={field.value}
                  options={typeOptions}
                  isLocked={isTypeLocked}
                  onChange={(nextType) => {
                    field.onChange(nextType)
                    refreshModality(form.getValues('service'), nextType)
                  }}
                />
              )
            }}
          />
          <FieldError id="vehicle-type-error" message={validationMessage(errors.type?.message)} />
        </div>

        <div className="flex flex-col gap-2">
          <div className="flex items-center gap-1">
            <LockableLabel id="vehicle-service-label" text={t('addVehicle.form.service')} isLocked={isServiceLocked} />
            <HelpTip text={t('addVehicle.form.serviceHelp')} topic={t('addVehicle.form.service')} />
          </div>
          <Controller
            control={form.control}
            name="service"
            render={({ field }) => {
              return (
                <ChoiceChips
                  labelledBy="vehicle-service-label"
                  value={field.value}
                  disabled={isServiceLocked}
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
        </div>

        <div className="grid gap-6 sm:grid-cols-2 lg:grid-cols-3">
          <TextField
            id="vehicle-brand"
            icon={Tag}
            label={t('addVehicle.form.brand')}
            isLocked={fields.brand !== null}
            {...form.register('brand')}
          />
          <TextField
            id="vehicle-line"
            icon={CarFront}
            label={t('addVehicle.form.line')}
            isLocked={fields.line !== null}
            {...form.register('line')}
          />
          <TextField
            id="vehicle-year"
            icon={CalendarDays}
            label={t('addVehicle.form.year')}
            isLocked={fields.year !== null}
            inputMode="numeric"
            errorMessage={validationMessage(errors.year?.message)}
            {...form.register('year')}
          />
          <TextField
            id="vehicle-class"
            icon={Shapes}
            label={t('addVehicle.form.vehicleClass')}
            isLocked={fields.vehicleClass !== null}
            {...form.register('vehicleClass')}
          />
          <TextField
            id="vehicle-displacement"
            icon={Cog}
            label={t('addVehicle.form.displacementCc')}
            requirement="optional"
            isLocked={fields.displacementCc !== null}
            inputMode="numeric"
            errorMessage={validationMessage(errors.displacementCc?.message)}
            {...form.register('displacementCc')}
          />
          {fields.fuel !== null && (
            <TextField
              id="vehicle-fuel"
              icon={Fuel}
              label={t('addVehicle.form.fuel')}
              isLocked
              value={t(`fuelTypes.${fields.fuel}`)}
            />
          )}
          {fields.fuel === null && (
            <div className="flex flex-col gap-2">
              <FieldLabel htmlFor="vehicle-fuel" requirement="optional">
                {t('addVehicle.form.fuel')}
              </FieldLabel>
              <Controller
                control={form.control}
                name="fuel"
                render={({ field }) => {
                  return (
                    <NativeSelect
                      id="vehicle-fuel"
                      icon={Fuel}
                      value={field.value ?? ''}
                      onChange={(event) => {
                        const fuelType = fuelTypes.find((option) => {
                          return option === event.target.value
                        })
                        field.onChange(fuelType ?? null)
                      }}
                    >
                      <option value="">{t('addVehicle.form.modalityPlaceholder')}</option>
                      {fuelTypes.map((fuelType) => {
                        return (
                          <option key={fuelType} value={fuelType}>
                            {t(`fuelTypes.${fuelType}`)}
                          </option>
                        )
                      })}
                    </NativeSelect>
                  )
                }}
              />
            </div>
          )}
        </div>

        <div className="grid gap-6 sm:grid-cols-2">
          <div className="flex flex-col gap-2">
            <div className="flex items-center gap-1">
              <FieldLabel id="vehicle-municipality-label" requirement="required">
                {t('addVehicle.form.municipality')}
              </FieldLabel>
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
                    municipalityName={watched.municipalityName ?? ''}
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
              <FieldLabel htmlFor="vehicle-modality" requirement="required">
                {t('addVehicle.form.modality')}
              </FieldLabel>
              <HelpTip text={t('addVehicle.form.modalityHelp')} topic={t('addVehicle.form.modality')} />
            </div>
            <Controller
              control={form.control}
              name="modality"
              render={({ field }) => {
                return (
                  <NativeSelect
                    id="vehicle-modality"
                    icon={Briefcase}
                    value={field.value ?? ''}
                    disabled={modalityOptions.length === 0}
                    aria-required
                    aria-invalid={errors.modality !== undefined}
                    aria-describedby="vehicle-modality-error"
                    onChange={(event) => {
                      field.onChange(event.target.value === '' ? null : event.target.value)
                    }}
                  >
                    <option value="">
                      {modalityOptions.length === 0
                        ? t('addVehicle.form.modalityNeedsService')
                        : t('addVehicle.form.modalityPlaceholder')}
                    </option>
                    {modalityOptions.map((option) => {
                      return (
                        <option key={option.code} value={option.code}>
                          {option.name}
                        </option>
                      )
                    })}
                  </NativeSelect>
                )
              }}
            />
            <FieldError id="vehicle-modality-error" message={validationMessage(errors.modality?.message)} />
          </div>
        </div>

        <section className="flex flex-col gap-6 border-t pt-6">
          <div className="flex items-center gap-1">
            <h2 className="font-semibold">{t('addVehicle.form.detailsTitle')}</h2>
            <HelpTip text={t('addVehicle.form.detailsHelp')} topic={t('addVehicle.form.detailsTitle')} />
          </div>
          <ModalityDetailsFields
            detailNames={chosenModality?.extraData ?? []}
            idPrefix="vehicle"
            registerDetail={(detailName) => {
              return form.register(detailName)
            }}
          />
          <div className="grid gap-6 sm:grid-cols-2 lg:grid-cols-3">
            {!isCardReplacement && (
              <>
                <TextField
                  id="vehicle-purchase-date"
                  label={t('addVehicle.form.purchaseDate')}
                  requirement="optional"
                  icon={CalendarDays}
                  type="date"
                  {...form.register('purchaseDate')}
                />
                <MoneyField
                  id="vehicle-purchase-price"
                  label={t('addVehicle.form.purchasePrice')}
                  requirement="optional"
                  control={form.control}
                  name="purchasePrice"
                  errorMessage={validationMessage(errors.purchasePrice?.message)}
                />
                <MoneyField
                  id="vehicle-tax-appraisal"
                  label={t('addVehicle.form.taxAppraisal')}
                  requirement="optional"
                  control={form.control}
                  name="taxAppraisal"
                  icon={Landmark}
                  errorMessage={validationMessage(errors.taxAppraisal?.message)}
                />
              </>
            )}
            {isCargo && (
              <TextField
                id="vehicle-axles"
                icon={Truck}
                label={t('addVehicle.form.axles')}
                requirement="optional"
                isLocked={false}
                inputMode="numeric"
                errorMessage={validationMessage(errors.axles?.message)}
                {...form.register('axles')}
              />
            )}
          </div>
        </section>

        <WizardActions
          start={
            <Button variant="outline" asChild>
              <Link href="/vehicles">
                <X aria-hidden="true" />
                {t('addVehicle.form.cancel')}
              </Link>
            </Button>
          }
          end={
            <Button type="submit" disabled={hasUnreadFields}>
              {t('addVehicle.form.continue')}
              <ArrowRight aria-hidden="true" />
            </Button>
          }
        />
      </form>

      <VehiclePreview
        brand={watched.brand ?? ''}
        line={watched.line ?? ''}
        plate={watched.plate ?? ''}
        municipalityName={watched.municipalityName ?? ''}
        service={service}
        year={watched.year ?? ''}
        modalityName={chosenModality?.name ?? null}
        km={watched.km ?? ''}
        note={`${t('addVehicle.preview.photosNote')} ${t('addVehicle.preview.formNote')}`}
      />
    </div>
  )
}

interface LockableLabelProps {
  id: string
  text: string
  isLocked: boolean
}

/** A group label with the padlock when the card already decided it. */
function LockableLabel({ id, text, isLocked }: LockableLabelProps) {
  return (
    <FieldLabel id={id} requirement={isLocked ? undefined : 'required'}>
      {text}
      {isLocked && <Lock className="size-3.5 text-muted-foreground" aria-hidden="true" />}
    </FieldLabel>
  )
}

/** The types the card allows, with their catalog group for the icon. */
function toTypeTileOptions(cardReading: CardReading, vehicleCatalog: VehicleCatalog): VehicleTypeTileOption[] {
  const typeTileOptions = cardReading.typeOptions.map((typeOption) => {
    const catalogType = vehicleCatalog.types.find((entry) => {
      return entry.code === typeOption.code
    })
    return { code: typeOption.code, name: typeOption.name, group: catalogType?.group ?? '' }
  })
  return typeTileOptions
}
