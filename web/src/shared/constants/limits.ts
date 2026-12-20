/** API limits the forms check before sending (api-reference.md §2). The API checks them again. */
export const limits = {
  /** Registration card, cédula and other documents: JPG, PNG, WebP or PDF. */
  documentFileMaxBytes: 5 * 1024 * 1024,
  /** Vehicle photos: JPG, PNG or WebP. */
  vehiclePhotoMaxBytes: 5 * 1024 * 1024,
  vehiclePhotosMax: 5,
  fullNameMaxLength: 200,
  odometerMaxKm: 3_000_000,
  odometerReasonMaxLength: 300,
} as const
