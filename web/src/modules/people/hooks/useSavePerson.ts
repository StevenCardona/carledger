import { useMutation, useQueryClient } from '@tanstack/react-query'
import { peopleQueryKeys } from '@/shared/hooks/peopleQueryKeys'
import { createPerson, updatePerson, uploadPersonDocument } from '../apis/personApi'
import type { DocumentDifference, PersonDetail, PersonInput, UploadedDocumentType } from '../models/personDetail'

export interface DocumentPhotos {
  type: UploadedDocumentType
  front: File
  back: File | null
}

interface SavePersonRequest {
  /** Null creates a new person. */
  personId: string | null
  input: PersonInput
  /** The optional cédula or licence photo, applied after saving. */
  photos: DocumentPhotos | null
}

export interface SavedPerson {
  person: PersonDetail
  differences: DocumentDifference[]
  /** The person was saved but the photo could not be read (the error, to show it). */
  photoError: unknown
}

/** "Guardar persona": saves the data, then applies the photo if there is one (it never blocks the save). */
export function useSavePerson() {
  const queryClient = useQueryClient()

  return useMutation({
    mutationFn: async (request: SavePersonRequest): Promise<SavedPerson> => {
      const person =
        request.personId === null
          ? await createPerson(request.input)
          : await updatePerson(request.personId, request.input)
      if (request.photos === null) {
        return { person, differences: [], photoError: null }
      }
      try {
        const upload = await uploadPersonDocument(
          person.id,
          request.photos.type,
          request.photos.front,
          request.photos.back,
        )
        return { person: upload.person, differences: upload.differences, photoError: null }
      } catch (error) {
        return { person, differences: [], photoError: error }
      }
    },
    onSettled: async () => {
      await queryClient.invalidateQueries({ queryKey: peopleQueryKeys.all })
    },
  })
}
