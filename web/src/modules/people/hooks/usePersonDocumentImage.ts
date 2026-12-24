import { useQuery } from '@tanstack/react-query'
import { peopleQueryKeys } from '@/shared/hooks/peopleQueryKeys'
import { getPersonDocumentImage } from '../apis/personApi'

/** One side of a person's document; asked only while it is shown. */
export function usePersonDocumentImage(personId: string, documentId: string, side: 'front' | 'back') {
  return useQuery({
    queryKey: peopleQueryKeys.documentImage(personId, documentId, side),
    queryFn: ({ signal }) => {
      return getPersonDocumentImage(personId, documentId, side, signal)
    },
    retry: false,
  })
}
