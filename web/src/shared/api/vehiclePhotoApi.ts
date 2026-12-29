import { httpClient } from '@/shared/api/httpClient'

/** A vehicle photo as a picture: the route needs the token, so it cannot go straight into an `<img>`. */
export async function getVehiclePhoto(vehicleId: string, photoId: string, signal?: AbortSignal): Promise<Blob> {
  const photo = await httpClient.get<Blob>(`/vehicles/${vehicleId}/photos/${photoId}`, {
    responseType: 'blob',
    signal,
  })
  return photo
}
