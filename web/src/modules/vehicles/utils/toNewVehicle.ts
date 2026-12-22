import type { CardReading } from '../models/cardReading'
import type { VehicleCatalog } from '../models/vehicleCatalog'
import type { NewVehicle } from '../models/newVehicle'
import type { VehicleFormValues } from '../schemas/vehicleFormSchema'
import { toModalityDetails } from './toModalityDetails'

/** The body of `POST /api/vehicles` from the checked form; only the details the modality asks for are sent. */
export function toNewVehicle(
  cardReading: CardReading,
  formValues: VehicleFormValues,
  vehicleCatalog: VehicleCatalog,
  isInMyName: boolean,
): NewVehicle {
  const modality = vehicleCatalog.modalities.find((entry) => {
    return entry.code === formValues.modality
  })
  const modalityDetails = toModalityDetails(formValues, modality)

  return {
    cardReadingId: cardReading.readingId,
    plate: toNullableText(formValues.plate),
    vehicleClass: toNullableText(formValues.vehicleClass),
    service: formValues.service,
    brand: toNullableText(formValues.brand),
    line: toNullableText(formValues.line),
    year: toNullableNumber(formValues.year),
    displacementCc: toNullableNumber(formValues.displacementCc),
    fuel: formValues.fuel,
    axles: toNullableNumber(formValues.axles),
    type: formValues.type ?? '',
    modality: formValues.modality ?? '',
    modalityDetails,
    registrationMunicipalityId: formValues.municipalityId ?? '',
    km: Number(formValues.km.trim()),
    isInMyName,
    purchaseDate: toNullableText(formValues.purchaseDate),
    purchasePrice: toNullableNumber(formValues.purchasePrice),
    taxAppraisal: toNullableNumber(formValues.taxAppraisal),
  }
}

function toNullableText(text: string): string | null {
  const trimmed = text.trim()
  if (trimmed === '') {
    return null
  }
  return trimmed
}

function toNullableNumber(text: string): number | null {
  const trimmed = text.trim()
  if (trimmed === '') {
    return null
  }
  return Number(trimmed)
}
