import type { CardReading } from '../models/cardReading'
import type { VehicleCatalog } from '../models/vehicleCatalog'
import type { ModalityDetails, NewVehicle } from '../models/newVehicle'
import type { VehicleFormValues } from '../schemas/vehicleFormSchema'

/** The body of `POST /api/vehicles` from the checked form; only the details the modality asks for are sent. */
export function toNewVehicle(
  cardReading: CardReading,
  formValues: VehicleFormValues,
  vehicleCatalog: VehicleCatalog,
  isInMyName: boolean,
): NewVehicle {
  const modalityDetails = toModalityDetails(formValues, vehicleCatalog)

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

function toModalityDetails(formValues: VehicleFormValues, vehicleCatalog: VehicleCatalog): ModalityDetails | null {
  const modality = vehicleCatalog.modalities.find((entry) => {
    return entry.code === formValues.modality
  })
  if (modality === undefined || modality.extraData.length === 0) {
    return null
  }
  const asks = (detailName: string) => {
    return modality.extraData.some((extraDataName) => {
      return extraDataName === detailName
    })
  }

  return {
    platforms: asks('platforms') ? toList(formValues.platforms) : [],
    company: asks('company') ? toNullableText(formValues.company) : null,
    internalNumber: asks('internalNumber') ? toNullableText(formValues.internalNumber) : null,
    operationCardNumber: asks('operationCardNumber') ? toNullableText(formValues.operationCardNumber) : null,
    route: asks('route') ? toNullableText(formValues.route) : null,
    clients: asks('clients') ? toList(formValues.clients) : [],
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

function toList(text: string): string[] {
  const items = text
    .split(',')
    .map((item) => {
      return item.trim()
    })
    .filter((item) => {
      return item !== ''
    })
  return items
}
