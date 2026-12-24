import type { CardReading } from '../models/cardReading'
import type { VehicleCatalog } from '../models/vehicleCatalog'

/** A card read as the API answers it: a private car with every must-match field read. */
export function buildCardReading(overrides: Partial<CardReading> = {}): CardReading {
  return {
    readingId: 'reading-1',
    fields: {
      plate: 'ABC123',
      vehicleClass: 'AUTOMOVIL',
      service: 'Private',
      brand: 'CHEVROLET',
      line: 'SPARK GT',
      year: 2019,
      displacementCc: 1206,
      fuel: 'Gasoline',
      color: null,
      bodyType: null,
      capacity: null,
      engineNumber: null,
      vin: null,
      serialNumber: null,
      chassisNumber: null,
      transitLicenceNumber: null,
      transitAuthority: null,
      registrationDate: null,
    },
    typeOptions: [{ code: 'Car', name: 'Carro' }],
    suggestedMunicipalityId: 'municipality-bogota',
    suggestedMunicipalityName: 'Bogotá, D.C.',
    unreadFields: [],
    ...overrides,
  }
}

/** A slice of the real catalog (`GET /api/catalog/vehicle-types`). */
export const vehicleCatalog: VehicleCatalog = {
  types: [
    { code: 'Car', name: 'Carro', group: 'Liviano', classes: ['AUTOMOVIL'], services: ['Private'] },
    { code: 'Taxi', name: 'Taxi', group: 'Liviano', classes: ['AUTOMOVIL'], services: ['Public'] },
    {
      code: 'Truck',
      name: 'Camión pequeño o mediano',
      group: 'Carga',
      classes: ['CAMION'],
      services: ['Private', 'Public'],
    },
  ],
  modalities: [
    {
      code: 'PersonalUse',
      name: 'Uso personal o familiar',
      service: 'Private',
      types: ['Car', 'Truck'],
      extraData: [],
      suggestedQuota: 'None',
      suggestsRodamiento: false,
    },
    {
      code: 'RideHailing',
      name: 'Plataforma de transporte',
      service: 'Private',
      types: ['Car'],
      extraData: ['platforms'],
      suggestedQuota: 'DriverDailyOrWeekly',
      suggestsRodamiento: false,
    },
    {
      code: 'Taxi',
      name: 'Taxi',
      service: 'Public',
      types: ['Taxi'],
      extraData: ['company', 'internalNumber', 'operationCardNumber'],
      suggestedQuota: 'DriverDailyOrWeekly',
      suggestsRodamiento: true,
    },
  ],
}
