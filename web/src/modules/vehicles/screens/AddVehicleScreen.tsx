'use client'

import { useRouter } from 'next/navigation'
import { useTranslations } from 'next-intl'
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
import type { VehicleCatalog } from '../models/vehicleCatalog'

const stepIndexes: Record<AddVehicleStep, number> = {
  capture: 0,
  form: 1,
  confirm: 2,
  differences: 2,
}

/** Agregar vehículo (wireframes 05a–05d): card photo → data → "¿Está a tu nombre?" → created (KB §5.2, D-38). */
export function AddVehicleScreen() {
  const t = useTranslations()
  const apiErrorMessage = useApiErrorMessage()
  const catalogQuery = useVehicleCatalog()
  const flow = useAddVehicleFlow()
  const idCardFlow = useIdCardFlow()
  const router = useRouter()

  /** Saved: straight to the new vehicle with its "¡Listo!" dialog (Mis vehículos until FE-04 adds the detail). */
  const saveVehicle = async (vehicleCatalog: VehicleCatalog) => {
    const createdVehicle = await flow.save(vehicleCatalog)
    if (createdVehicle === null) {
      return
    }
    router.replace(`/vehicles?created=${createdVehicle.id}`)
  }

  if (catalogQuery.isPending) {
    return (
      <>
        <PageHeader title={t('pages.addVehicle.title')} subtitle={t('pages.addVehicle.subtitle')} />
        <LoadingState cardCount={1} />
      </>
    )
  }

  if (catalogQuery.isError) {
    return (
      <>
        <PageHeader title={t('pages.addVehicle.title')} subtitle={t('pages.addVehicle.subtitle')} />
        <ErrorState
          message={apiErrorMessage(catalogQuery.error)}
          onRetry={() => {
            void catalogQuery.refetch()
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
      <h1 className="sr-only">{t('pages.addVehicle.title')}</h1>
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
