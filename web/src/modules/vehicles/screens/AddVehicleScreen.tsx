'use client'

import { useRouter } from 'next/navigation'
import { useTranslations } from 'next-intl'
import { toast } from 'sonner'
import { ApiError } from '@/shared/api/ApiError'
import { ErrorState } from '@/shared/components/ErrorState'
import { IdCardDialog } from '@/shared/components/IdCardDialog/IdCardDialog'
import { LoadingState } from '@/shared/components/LoadingState'
import { PageHeader } from '@/shared/components/PageHeader'
import { useIdCardFlow } from '@/shared/hooks/idCard/useIdCardFlow'
import { useApiErrorMessage } from '@/shared/hooks/useApiErrorMessage'
import { AddVehicleSteps } from '../components/AddVehicleWizard/AddVehicleSteps'
import { CardCaptureStep } from '../components/AddVehicleWizard/CardCaptureStep'
import { CardDifferencesStep } from '../components/AddVehicleWizard/CardDifferencesStep'
import { OwnershipStep } from '../components/AddVehicleWizard/OwnershipStep'
import { VehicleFormStep } from '../components/AddVehicleWizard/VehicleFormStep'
import { VehiclePreview } from '../components/AddVehicleWizard/VehiclePreview'
import { useAddVehicleFlow, type AddVehicleStep } from '../hooks/addVehicle/useAddVehicleFlow'
import { useVehicleCatalog } from '../hooks/useVehicleCatalog'
import { useVehicle } from '../hooks/vehicleDetail/useVehicle'
import type { VehicleCatalog } from '../models/vehicleCatalog'

const stepIndexes: Record<AddVehicleStep, number> = {
  capture: 0,
  form: 1,
  confirm: 2,
  differences: 2,
}

interface AddVehicleScreenProps {
  /** Subir tarjeta nueva: the vehicle whose card is replaced; null adds a new vehicle. */
  replacedVehicleId: string | null
}

/**
 * Agregar vehículo (wireframes 05a–05d): card photo → data → "¿Está a tu nombre?" → created (KB §5.2, D-38).
 * The same steps upload a new card for an existing vehicle (D-34).
 */
export function AddVehicleScreen({ replacedVehicleId }: AddVehicleScreenProps) {
  const t = useTranslations()
  const apiErrorMessage = useApiErrorMessage()
  const catalogQuery = useVehicleCatalog()
  const replacedVehicleQuery = useVehicle(replacedVehicleId)
  const replacedVehicle = replacedVehicleQuery.data ?? null
  const flow = useAddVehicleFlow(replacedVehicle)
  const idCardFlow = useIdCardFlow()
  const router = useRouter()

  const isCardReplacement = replacedVehicleId !== null
  const title = isCardReplacement ? t('pages.newCard.title') : t('pages.addVehicle.title')
  const subtitle = isCardReplacement ? t('pages.newCard.subtitle') : t('pages.addVehicle.subtitle')

  /** Saved: straight to the vehicle, with its "¡Listo!" dialog when it is new. */
  const saveVehicle = async (vehicleCatalog: VehicleCatalog) => {
    const savedVehicleId = await flow.save(vehicleCatalog)
    if (savedVehicleId === null) {
      return
    }
    if (isCardReplacement) {
      toast.success(t('vehicleDetail.card.saved'))
      router.replace(`/vehicles/${savedVehicleId}`)
      return
    }
    router.replace(`/vehicles/${savedVehicleId}?created=1`)
  }

  if (catalogQuery.isPending || (isCardReplacement && replacedVehicleQuery.isPending)) {
    return (
      <>
        <PageHeader title={title} subtitle={subtitle} />
        <LoadingState cardCount={1} />
      </>
    )
  }

  if (catalogQuery.isError || replacedVehicleQuery.isError) {
    const error = catalogQuery.error ?? replacedVehicleQuery.error
    return (
      <>
        <PageHeader title={title} subtitle={subtitle} />
        <ErrorState
          message={apiErrorMessage(error)}
          onRetry={() => {
            void catalogQuery.refetch()
            void replacedVehicleQuery.refetch()
          }}
        />
      </>
    )
  }

  const vehicleCatalog = catalogQuery.data
  const readErrorMessage = toReadErrorMessage(flow.readError, apiErrorMessage, t('addVehicle.capture.aiUnavailable'))
  const saveErrorCode = flow.saveError instanceof ApiError ? flow.saveError.code : undefined
  const saveErrorMessage = toSaveErrorMessage(flow.saveError, saveErrorCode, apiErrorMessage)
  const stepIndex = stepIndexes[flow.step]
  const formValues = flow.formValues
  const modalityName =
    vehicleCatalog.modalities.find((modality) => {
      return modality.code === formValues?.modality
    })?.name ?? null
  const buildPreview = (note: string | undefined, showsSummaryRows: boolean) => {
    if (formValues === null) {
      return null
    }
    return (
      <VehiclePreview
        brand={formValues.brand}
        line={formValues.line}
        plate={formValues.plate}
        municipalityName={formValues.municipalityName}
        service={formValues.service}
        year={formValues.year}
        modalityName={modalityName}
        km={formValues.km}
        note={note}
        showsSummaryRows={showsSummaryRows}
      />
    )
  }

  return (
    <>
      {/* The wizard has no page header (wireframes 05a–05d): the steps lead. */}
      <h1 className="sr-only">{title}</h1>
      <div className="flex flex-col gap-6">
        <AddVehicleSteps currentStepIndex={stepIndex} />

        {flow.step === 'capture' && (
          <CardCaptureStep
            front={flow.front}
            back={flow.back}
            onFrontChange={flow.setFront}
            onBackChange={flow.setBack}
            isReading={flow.isReading}
            errorMessage={readErrorMessage}
            onRead={() => {
              // A failed reading is shown in the step (readError).
              flow.read().catch(() => {})
            }}
          />
        )}

        {flow.step === 'form' && flow.cardReading !== null && flow.formValues !== null && (
          <VehicleFormStep
            cardReading={flow.cardReading}
            vehicleCatalog={vehicleCatalog}
            defaultValues={flow.formValues}
            onSubmit={flow.submitForm}
            onRetakePhotos={flow.retakePhotos}
            isCardReplacement={isCardReplacement}
          />
        )}

        {flow.step === 'confirm' && flow.formValues !== null && (
          <OwnershipStep
            vehicleName={`${flow.formValues.brand} ${flow.formValues.line}`}
            plate={flow.formValues.plate}
            isInMyName={flow.isInMyName}
            onIsInMyNameChange={flow.setIsInMyName}
            isSaving={flow.isSaving}
            errorMessage={saveErrorMessage}
            isOwnerMismatch={saveErrorCode === 'vehicle.owner_mismatch'}
            onSave={() => {
              void saveVehicle(vehicleCatalog)
            }}
            onBack={flow.backToForm}
            preview={buildPreview(undefined, true)}
          />
        )}

        {flow.step === 'differences' && (
          <CardDifferencesStep
            differences={flow.differences}
            onUseCardValue={flow.applyCardValue}
            onBackToForm={flow.backToForm}
            onRetakePhotos={flow.retakePhotos}
            preview={buildPreview(t('addVehicle.preview.differencesNote'), false)}
          />
        )}
      </div>

      <IdCardDialog
        open={flow.isIdCardNeeded}
        onOpenChange={flow.setIsIdCardNeeded}
        flow={idCardFlow}
        onConfirmed={() => {
          // The cédula is saved: try to save the vehicle again.
          flow.setIsIdCardNeeded(false)
          void saveVehicle(vehicleCatalog)
        }}
      />
    </>
  )
}

function toReadErrorMessage(
  readError: Error | null,
  apiErrorMessage: (error: unknown) => string,
  aiUnavailableMessage: string,
): string | undefined {
  if (readError === null) {
    return undefined
  }
  if (readError instanceof ApiError && readError.code === 'ai.unavailable') {
    return aiUnavailableMessage
  }
  return apiErrorMessage(readError)
}

/** The cédula request opens its dialog and a card difference has its own step: neither shows a message. */
function toSaveErrorMessage(
  saveError: Error | null,
  saveErrorCode: string | undefined,
  apiErrorMessage: (error: unknown) => string,
): string | null {
  if (saveError === null) {
    return null
  }
  if (saveErrorCode === 'vehicle.id_card_required' || saveErrorCode === 'vehicle.card_mismatch') {
    return null
  }
  return apiErrorMessage(saveError)
}
