/** `OdometerReading` (api-reference, Odometer): readings are only added, never edited. */
export interface OdometerReading {
  id: string
  km: number
  readingDate: string
  source: string
  isCorrection: boolean
  reason: string | null
}

/** Body of `POST /api/vehicles/{id}/odometer`; a lower km needs `isCorrection` with a reason. */
export interface NewOdometerReading {
  km: number
  isCorrection: boolean
  reason: string | null
}
