import { httpClient } from '@/shared/api/httpClient'
import type { NewOdometerReading, OdometerReading } from '../models/odometerReading'
import type { DocumentSide, VehicleDocument } from '../models/vehicleDocument'
import type {
  ModalityChange,
  RegistrationCardReplacement,
  VehicleChanges,
  VehicleDetail,
} from '../models/vehicleDetail'
import type { HistoryFilter, VehicleHistory } from '../models/vehicleHistory'
import type { TrendMonth, VehicleSummary } from '../models/vehicleSummary'

/** One vehicle with its fact sheet; another user's vehicle is a 404. */
export async function getVehicle(vehicleId: string, signal?: AbortSignal): Promise<VehicleDetail> {
  const vehicle = await httpClient.get<VehicleDetail>(`/vehicles/${vehicleId}`, { signal })
  return vehicle
}

export async function updateVehicle(vehicleId: string, changes: VehicleChanges): Promise<VehicleDetail> {
  const vehicle = await httpClient.patch<VehicleDetail>(`/vehicles/${vehicleId}`, changes)
  return vehicle
}

export async function changeModality(vehicleId: string, change: ModalityChange): Promise<VehicleDetail> {
  const vehicle = await httpClient.post<VehicleDetail>(`/vehicles/${vehicleId}/modality`, change)
  return vehicle
}

/** A new registration card for the vehicle, verified like the first one; what the card shows wins. */
export async function replaceRegistrationCard(
  vehicleId: string,
  replacement: RegistrationCardReplacement,
): Promise<VehicleDetail> {
  const vehicle = await httpClient.post<VehicleDetail>(`/vehicles/${vehicleId}/card`, replacement)
  return vehicle
}

export async function addOdometerReading(vehicleId: string, reading: NewOdometerReading): Promise<OdometerReading> {
  const savedReading = await httpClient.post<OdometerReading>(`/vehicles/${vehicleId}/odometer`, reading)
  return savedReading
}

/** Uploads one photo (JPG, PNG or WebP, up to 5 MB); the first one becomes the cover. */
export async function uploadVehiclePhoto(vehicleId: string, file: File): Promise<string> {
  const formData = new FormData()
  formData.append('file', file)
  const uploadedPhoto = await httpClient.post<{ photoId: string }>(`/vehicles/${vehicleId}/photos`, formData)
  return uploadedPhoto.photoId
}

export async function setCoverPhoto(vehicleId: string, photoId: string): Promise<void> {
  await httpClient.put<void>(`/vehicles/${vehicleId}/photos/${photoId}/cover`)
}

export async function deleteVehiclePhoto(vehicleId: string, photoId: string): Promise<void> {
  await httpClient.delete<void>(`/vehicles/${vehicleId}/photos/${photoId}`)
}

export async function getVehicleSummary(vehicleId: string, signal?: AbortSignal): Promise<VehicleSummary> {
  const summary = await httpClient.get<VehicleSummary>(`/vehicles/${vehicleId}/summary`, { signal })
  return summary
}

/** Received and spent of the last `months` months, oldest first, ending with the current one. */
export async function getVehicleTrend(vehicleId: string, months: number, signal?: AbortSignal): Promise<TrendMonth[]> {
  const queryParams = { months, vehicleId }
  const trend = await httpClient.get<TrendMonth[]>('/dashboard/trend', { params: queryParams, signal })
  return trend
}

interface HistoryParams {
  type: HistoryFilter
  page: number
  pageSize: number
}

export async function getVehicleHistory(
  vehicleId: string,
  params: HistoryParams,
  signal?: AbortSignal,
): Promise<VehicleHistory> {
  const history = await httpClient.get<VehicleHistory>(`/vehicles/${vehicleId}/history`, { params, signal })
  return history
}

export async function getVehicleDocuments(vehicleId: string, signal?: AbortSignal): Promise<VehicleDocument[]> {
  const documents = await httpClient.get<VehicleDocument[]>(`/vehicles/${vehicleId}/documents`, { signal })
  return documents
}

/** A card picture as a blob: the route needs the token, so it cannot go straight into an `<img>`. */
export async function getVehicleDocumentImage(
  vehicleId: string,
  documentId: string,
  side: DocumentSide,
  signal?: AbortSignal,
): Promise<Blob> {
  const image = await httpClient.get<Blob>(`/vehicles/${vehicleId}/documents/${documentId}/${side}`, {
    responseType: 'blob',
    signal,
  })
  return image
}
