import { useState } from 'react'
import { ApiError } from '@/shared/api/ApiError'
import type { CardReading } from '../../models/cardReading'
import type { CardDifference } from '../../models/newVehicle'
import type { VehicleDetail } from '../../models/vehicleDetail'
import type { VehicleCatalog } from '../../models/vehicleCatalog'
import type { VehicleFormValues } from '../../schemas/vehicleFormSchema'
import { readCardDifferences } from '../../utils/readCardErrorFields'
import { toCardReplacement } from '../../utils/toCardReplacement'
import { toCardReplacementFormValues } from '../../utils/toCardReplacementFormValues'
import { toNewVehicle } from '../../utils/toNewVehicle'
import { toVehicleFormValues } from '../../utils/toVehicleFormValues'
import { useCreateVehicle } from './useCreateVehicle'
import { useReplaceRegistrationCard } from './useReplaceRegistrationCard'
import { useReadRegistrationCard } from './useReadRegistrationCard'

export type AddVehicleStep = 'capture' | 'form' | 'confirm' | 'differences'

/**
 * Agregar vehículo (KB §5.2, D-38): card photos → AI reading → form → "¿Está a tu nombre?" → created.
 * There are no drafts: leaving the page loses the reading, and nothing exists until the API creates it.
 * With `replacedVehicle` the same steps save a new registration card for that vehicle (D-34).
 */
export function useAddVehicleFlow(replacedVehicle: VehicleDetail | null) {
  const [step, setStep] = useState<AddVehicleStep>('capture')
  const [front, setFront] = useState<File | null>(null)
  const [back, setBack] = useState<File | null>(null)
  const [cardReading, setCardReading] = useState<CardReading | null>(null)
  const [formValues, setFormValues] = useState<VehicleFormValues | null>(null)
  const [isInMyName, setIsInMyName] = useState<boolean | null>(null)
  const [differences, setDifferences] = useState<CardDifference[]>([])
  const [isIdCardNeeded, setIsIdCardNeeded] = useState(false)
  const readMutation = useReadRegistrationCard()
  const createMutation = useCreateVehicle()
  const replaceMutation = useReplaceRegistrationCard()
  const saveMutation = replacedVehicle === null ? createMutation : replaceMutation

  const read = async () => {
    if (front === null) {
      return
    }
    const reading = await readMutation.mutateAsync({ front, back })
    setCardReading(reading)
    const readValues =
      replacedVehicle === null ? toVehicleFormValues(reading) : toCardReplacementFormValues(reading, replacedVehicle)
    setFormValues(readValues)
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
    saveMutation.reset()
    setStep('capture')
  }

  const submitForm = (checkedValues: VehicleFormValues) => {
    setFormValues(checkedValues)
    saveMutation.reset()
    setStep('confirm')
  }

  const backToForm = () => {
    saveMutation.reset()
    setStep('form')
  }

  /** The saved vehicle's id, or null when the API refused it (the error is in `saveError`). */
  const save = async (vehicleCatalog: VehicleCatalog): Promise<string | null> => {
    if (cardReading === null || formValues === null || isInMyName === null) {
      return null
    }
    const newVehicle = toNewVehicle(cardReading, formValues, vehicleCatalog, isInMyName)
    try {
      if (replacedVehicle !== null) {
        const replacement = toCardReplacement(newVehicle)
        await replaceMutation.mutateAsync({ vehicleId: replacedVehicle.id, replacement })
        return replacedVehicle.id
      }
      const vehicle = await createMutation.mutateAsync(newVehicle)
      return vehicle.id
    } catch (error) {
      handleSaveError(error)
      return null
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
      saveMutation.reset()
      setStep('confirm')
    }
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
    isIdCardNeeded,
    setIsIdCardNeeded,
    read,
    retakePhotos,
    submitForm,
    backToForm,
    save,
    applyCardValue,
    isReading: readMutation.isPending,
    readError: readMutation.error,
    isSaving: saveMutation.isPending,
    saveError: saveMutation.error,
  }
}
