import { httpClient } from '@/shared/api/httpClient'
import type { PagedList } from '@/shared/models/pagedList'
import type { CardReading } from '../models/cardReading'
import type { CreatedVehicle, NewVehicle } from '../models/newVehicle'
import type { VehicleListItem } from '../models/vehicleListItem'

interface VehicleListParams {
  /** A vehicle type code; null lists every type. */
  type: string | null
  page: number
  pageSize: number
}

/** The user's active vehicles, newest first. */
export async function getVehicles(
  params: VehicleListParams,
  signal?: AbortSignal,
): Promise<PagedList<VehicleListItem>> {
  const queryParams = {
    type: params.type ?? undefined,
    page: params.page,
    pageSize: params.pageSize,
  }
  const vehicles = await httpClient.get<PagedList<VehicleListItem>>('/vehicles', { params: queryParams, signal })
  return vehicles
}

/** A vehicle photo as a picture: the route needs the token, so it cannot go straight into an `<img>`. */
export async function getVehiclePhoto(vehicleId: string, photoId: string, signal?: AbortSignal): Promise<Blob> {
  const photo = await httpClient.get<Blob>(`/vehicles/${vehicleId}/photos/${photoId}`, {
    responseType: 'blob',
    signal,
  })
  return photo
}

/** Sends the registration card photos to be read by the AI; nothing is created yet. */
export async function readRegistrationCard(front: File, back: File | null): Promise<CardReading> {
  const formData = new FormData()
  formData.append('front', front)
  if (back !== null) {
    formData.append('back', back)
  }
  const cardReading = await httpClient.post<CardReading>('/vehicles/card-readings', formData)
  return cardReading
}

/** Creates the vehicle; the API checks it against the card first. */
export async function createVehicle(newVehicle: NewVehicle): Promise<CreatedVehicle> {
  const createdVehicle = await httpClient.post<CreatedVehicle>('/vehicles', newVehicle)
  return createdVehicle
}
