import type { RegistrationCardReplacement } from '../models/vehicleDetail'
import type { NewVehicle } from '../models/newVehicle'

/** The new card body from the same checked form as a new vehicle: km and purchase stay out (they do not change). */
export function toCardReplacement(newVehicle: NewVehicle): RegistrationCardReplacement {
  return {
    cardReadingId: newVehicle.cardReadingId,
    plate: newVehicle.plate,
    vehicleClass: newVehicle.vehicleClass,
    service: newVehicle.service,
    brand: newVehicle.brand,
    line: newVehicle.line,
    year: newVehicle.year,
    displacementCc: newVehicle.displacementCc,
    fuel: newVehicle.fuel,
    type: newVehicle.type,
    modality: newVehicle.modality,
    modalityDetails: newVehicle.modalityDetails,
    registrationMunicipalityId: newVehicle.registrationMunicipalityId,
    isInMyName: newVehicle.isInMyName,
  }
}
