/** React Query keys of the vehicles module; `all` is invalidated when a vehicle is created. */
export const vehicleQueryKeys = {
  all: ['vehicles'] as const,
  list: (type: string | null) => {
    return ['vehicles', 'list', type] as const
  },
  photo: (vehicleId: string, photoId: string) => {
    return ['vehicles', vehicleId, 'photos', photoId] as const
  },
  catalog: ['catalog', 'vehicle-types'] as const,
  municipalities: (query: string) => {
    return ['catalog', 'municipalities', query] as const
  },
}
