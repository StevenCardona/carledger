import { z } from "zod";

/** Allowed image MIME types for vehicle photos and expense receipts. */
export const MEDIA_IMAGE_TYPES = new Set([
  "image/jpeg",
  "image/png",
  "image/webp",
]);

/** Max photo size for web UI uploads (vehicle photo and expense receipt). */
export const MEDIA_IMAGE_MAX_BYTES = 2 * 1024 * 1024;

export const MEDIA_IMAGE_FILE_ERROR =
  "Solo fotos JPG, PNG o WebP, de hasta 2 MB.";

export function mediaFileFromValue(value: unknown): File | null {
  if (value == null) {
    return null;
  }
  if (typeof FileList !== "undefined" && value instanceof FileList) {
    return value[0] ?? null;
  }
  if (typeof File !== "undefined" && value instanceof File) {
    return value;
  }
  return null;
}

export function isAllowedMediaImageFile(file: File): boolean {
  return (
    MEDIA_IMAGE_TYPES.has(file.type) && file.size <= MEDIA_IMAGE_MAX_BYTES
  );
}

/**
 * Optional image file field (File or FileList) with type/size allowlist.
 */
export const optionalMediaImageFileSchema = z
  .any()
  .optional()
  .superRefine((value, ctx) => {
    const file = mediaFileFromValue(value);
    if (!file) {
      return;
    }
    if (!isAllowedMediaImageFile(file)) {
      ctx.addIssue({
        code: z.ZodIssueCode.custom,
        message: MEDIA_IMAGE_FILE_ERROR,
      });
    }
  });
