import { useMutation } from '@tanstack/react-query'
import { uploadIdCard } from '@/shared/api/idCardApi'

interface IdCardPhotos {
  front: File
  back: File | null
}

/** Sends the cédula photos to be read by the AI; the reading is shown for the user to check. */
export function useUploadIdCard() {
  return useMutation({
    mutationFn: (photos: IdCardPhotos) => {
      return uploadIdCard(photos.front, photos.back)
    },
  })
}
