import { useMutation } from '@tanstack/react-query'
import { readRegistrationCard } from '../../apis/vehicleApi'

interface RegistrationCardPhotos {
  front: File
  back: File | null
}

/** Sends the registration card photos to be read by the AI. */
export function useReadRegistrationCard() {
  return useMutation({
    mutationFn: (photos: RegistrationCardPhotos) => {
      return readRegistrationCard(photos.front, photos.back)
    },
  })
}
