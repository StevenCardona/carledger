import type { CardReading } from '../models/cardReading'
import type { VehicleFormValues } from '../schemas/vehicleFormSchema'

const personalUseModality = 'PersonalUse'

/** The form as it starts after reading the card: the card fields, the city suggested and what has a sure default. */
export function toVehicleFormValues(cardReading: CardReading): VehicleFormValues {
  const { fields } = cardReading
  const onlyTypeOption = cardReading.typeOptions.length === 1 ? cardReading.typeOptions[0] : undefined
  // Private service is personal use unless the user says otherwise (api-reference, Create a vehicle).
  const modality = fields.service === 'Private' ? personalUseModality : null

  return {
    plate: fields.plate ?? '',
    vehicleClass: fields.vehicleClass ?? '',
    service: fields.service,
    brand: fields.brand ?? '',
    line: fields.line ?? '',
    year: toText(fields.year),
    displacementCc: toText(fields.displacementCc),
    fuel: fields.fuel,
    type: onlyTypeOption?.code ?? null,
    municipalityId: cardReading.suggestedMunicipalityId,
    municipalityName: cardReading.suggestedMunicipalityName ?? '',
    km: '',
    modality,
    platforms: '',
    company: '',
    internalNumber: '',
    operationCardNumber: '',
    route: '',
    clients: '',
    purchaseDate: '',
    purchasePrice: '',
    taxAppraisal: '',
    axles: '',
  }
}

function toText(value: number | null): string {
  if (value === null) {
    return ''
  }
  return String(value)
}
