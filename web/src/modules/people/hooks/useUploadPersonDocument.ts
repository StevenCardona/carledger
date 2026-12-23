import { useMutation, useQueryClient } from '@tanstack/react-query'
import { peopleQueryKeys } from '@/shared/hooks/peopleQueryKeys'
import { uploadPersonDocument } from '../apis/personApi'
import type { DocumentPhotos } from './useSavePerson'

/** "Subir cédula o licencia" from the person page. */
export function useUploadPersonDocument(personId: string) {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: (photos: DocumentPhotos) => {
      return uploadPersonDocument(personId, photos.type, photos.front, photos.back)
    },
    onSuccess: async () => {
      await queryClient.invalidateQueries({ queryKey: peopleQueryKeys.all })
    },
  })
}
