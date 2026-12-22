import { useMutation, useQueryClient } from '@tanstack/react-query'
import { deleteVehiclePhoto, setCoverPhoto, uploadVehiclePhoto } from '../../apis/vehicleDetailApi'
import type { PhotoChanges } from '../../utils/planPhotoChanges'
import { vehicleQueryKeys } from '../vehicleQueryKeys'

/**
 * "Guardar fotos": removes first (so there is room for up to 5), uploads the new ones, then sets the cover.
 * A failure stops there; what was already saved stays and the list is reloaded.
 */
export function useSaveVehiclePhotos(vehicleId: string) {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: async (photoChanges: PhotoChanges) => {
      for (const photoId of photoChanges.removedPhotoIds) {
        await deleteVehiclePhoto(vehicleId, photoId)
      }
      const uploadedPhotoIds: string[] = []
      for (const file of photoChanges.newFiles) {
        const photoId = await uploadVehiclePhoto(vehicleId, file)
        uploadedPhotoIds.push(photoId)
      }
      const coverPhotoId = resolveCoverPhotoId(photoChanges, uploadedPhotoIds)
      if (coverPhotoId !== null) {
        await setCoverPhoto(vehicleId, coverPhotoId)
      }
    },
    onSettled: async () => {
      await queryClient.invalidateQueries({ queryKey: vehicleQueryKeys.all })
    },
  })
}

function resolveCoverPhotoId(photoChanges: PhotoChanges, uploadedPhotoIds: string[]): string | null {
  const cover = photoChanges.cover
  if (cover === null) {
    return null
  }
  if (cover.kind === 'saved') {
    return cover.photoId
  }
  return uploadedPhotoIds[cover.newFileIndex] ?? null
}
