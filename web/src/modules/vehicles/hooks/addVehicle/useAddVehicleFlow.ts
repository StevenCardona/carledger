import { useState } from 'react'
import { ApiError } from '@/shared/api/ApiError'
import type { CardReading } from '../../models/cardReading'
import type { CardDifference, CreatedVehicle } from '../../models/newVehicle'
import type { VehicleCatalog } from '../../models/vehicleCatalog'
import type { VehicleFormValues } from '../../schemas/vehicleFormSchema'
import { readCardDifferences } from '../../utils/readCardErrorFields'
import { toNewVehicle } from '../../utils/toNewVehicle'
import { toVehicleFormValues } from '../../utils/toVehicleFormValues'
import { useCreateVehicle } from './useCreateVehicle'
import { useReadRegistrationCard } from './useReadRegistrationCard'

export type AddVehicleStep = 'capture' | 'form' | 'confirm' | 'differences' | 'done'

/**
 * Agregar vehículo (KB §5.2, D-38): card photos → AI reading → form → "¿Está a tu nombre?" → created.
 * There are no drafts: leaving the page loses the reading, and nothing exists until the API creates it.
 */
export function useAddVehicleFlow() {
  const [step, setStep] = useState<AddVehicleStep>('capture')
  const [front, setFront] = useState<File | null>(null)
  const [back, setBack] = useState<File | null>(null)
  const [cardReading, setCardReading] = useState<CardReading | null>(null)
  const [formValues, setFormValues] = useState<VehicleFormValues | null>(null)
  const [isInMyName, setIsInMyName] = useState<boolean | null>(null)
  const [differences, setDifferences] = useState<CardDifference[]>([])
  const [createdVehicle, setCreatedVehicle] = useState<CreatedVehicle | null>(null)
  const [isIdCardNeeded, setIsIdCardNeeded] = useState(false)
  const readMutation = useReadRegistrationCard()
  const createMutation = useCreateVehicle()

  const read = async () => {
    if (front === null) {
      return
    }
    const reading = await readMutation.mutateAsync({ front, back })
    setCardReading(reading)
    setFormValues(toVehicleFormValues(reading))
    setStep('form')
  }

  /** Back to the photos with new ones: the reading is single use and nothing typed is kept. */
  const retakePhotos = () => {
    setFront(null)
    setBack(null)
    setCardReading(null)
    setFormValues(null)
    setIsInMyName(null)
    setDifferences([])
    readMutation.reset()
    createMutation.reset()
    setStep('capture')
  }

  const submitForm = (checkedValues: VehicleFormValues) => {
    setFormValues(checkedValues)
    createMutation.reset()
    setStep('confirm')
  }

  const backToForm = () => {
    createMutation.reset()
    setStep('form')
  }

  const save = async (vehicleCatalog: VehicleCatalog) => {
    if (cardReading === null || formValues === null || isInMyName === null) {
      return
    }
    const newVehicle = toNewVehicle(cardReading, formValues, vehicleCatalog, isInMyName)
    try {
      const vehicle = await createMutation.mutateAsync(newVehicle)
      setCreatedVehicle(vehicle)
      setStep('done')
    } catch (error) {
      handleSaveError(error)
    }
  }

  const handleSaveError = (error: unknown) => {
    if (!(error instanceof ApiError)) {
      return
    }
    if (error.code === 'vehicle.id_card_required') {
      setIsIdCardNeeded(true)
      return
    }
    if (error.code === 'vehicle.card_mismatch') {
      setDifferences(readCardDifferences(error.fields))
      setStep('differences')
    }
  }

  /** "Usar lo de la tarjeta": the card value replaces the typed one; with no difference left, back to confirm. */
  const applyCardValue = (difference: CardDifference) => {
    if (formValues === null) {
      return
    }
    setFormValues({ ...formValues, [difference.field]: difference.cardValue })
    const remainingDifferences = differences.filter((remaining) => {
      return remaining.field !== difference.field
    })
    setDifferences(remainingDifferences)
    if (remainingDifferences.length === 0) {
      createMutation.reset()
      setStep('confirm')
    }
  }

  /** The cédula was confirmed in its dialog: try to save again. */
  const continueAfterIdCard = (vehicleCatalog: VehicleCatalog) => {
    setIsIdCardNeeded(false)
    void save(vehicleCatalog)
  }

  return {
    step,
    front,
    back,
    setFront,
    setBack,
    cardReading,
    formValues,
    isInMyName,
    setIsInMyName,
    differences,
    createdVehicle,
    isIdCardNeeded,
    setIsIdCardNeeded,
    read,
    retakePhotos,
    submitForm,
    backToForm,
    save,
    applyCardValue,
    continueAfterIdCard,
    isReading: readMutation.isPending,
    readError: readMutation.error,
    isSaving: createMutation.isPending,
    saveError: createMutation.error,
  }
}
