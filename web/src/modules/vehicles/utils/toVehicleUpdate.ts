import type { ModalityChange, VehicleChanges, VehicleDetail } from '../models/vehicleDetail'
import type { VehicleCatalog } from '../models/vehicleCatalog'
import type { EditVehicleValues } from '../schemas/editVehicleSchema'
import { toModalityDetailTexts, toModalityDetails } from './toModalityDetails'

export interface VehicleUpdate {
  changes: VehicleChanges
  /** Null when neither the modality nor its details changed: no new modality period is opened. */
  modalityChange: ModalityChange | null
}

/** What "Guardar cambios" sends: the purchase and appraisal always, the modality only when it changed. */
export function toVehicleUpdate(
  values: EditVehicleValues,
  vehicle: VehicleDetail,
  vehicleCatalog: VehicleCatalog,
): VehicleUpdate {
  const changes: VehicleChanges = {
    purchaseDate: values.purchaseDate === '' ? null : values.purchaseDate,
    purchasePrice: toNullableNumber(values.purchasePrice),
    taxAppraisal: toNullableNumber(values.taxAppraisal),
  }
  const modality = vehicleCatalog.modalities.find((entry) => {
    return entry.code === values.modality
  })
  const modalityDetails = toModalityDetails(values, modality)
  const savedDetails = toModalityDetails(toModalityDetailTexts(vehicle.modalityDetails), modality)
  const isSameModality = values.modality === vehicle.modality
  const isSameDetails = JSON.stringify(modalityDetails) === JSON.stringify(savedDetails)
  if (isSameModality && isSameDetails) {
    return { changes, modalityChange: null }
  }
  const modalityChange: ModalityChange = {
    modality: values.modality,
    modalityDetails,
    validFrom: values.since === '' ? null : values.since,
  }
  return { changes, modalityChange }
}

/** The form's starting values: what the vehicle has today. */
export function toEditVehicleValues(vehicle: VehicleDetail): EditVehicleValues {
  return {
    modality: vehicle.modality ?? '',
    since: '',
    ...toModalityDetailTexts(vehicle.modalityDetails),
    purchaseDate: vehicle.purchaseDate ?? '',
    purchasePrice: vehicle.purchasePrice === null ? '' : String(vehicle.purchasePrice),
    taxAppraisal: vehicle.taxAppraisal === null ? '' : String(vehicle.taxAppraisal),
  }
}

function toNullableNumber(text: string): number | null {
  const trimmed = text.trim()
  if (trimmed === '') {
    return null
  }
  return Number(trimmed)
}
