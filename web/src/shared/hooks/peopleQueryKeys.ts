import type { PersonStatus } from '@/shared/models/personListItem'

/** React Query keys of people; shared because assigning from the vehicle page changes them too. */
export const peopleQueryKeys = {
  all: ['people'] as const,
  list: (status: PersonStatus) => {
    return ['people', 'list', status] as const
  },
  detail: (personId: string) => {
    return ['people', personId, 'detail'] as const
  },
  summary: (personId: string) => {
    return ['people', personId, 'summary'] as const
  },
  documentImage: (personId: string, documentId: string, side: 'front' | 'back') => {
    return ['people', personId, 'documents', documentId, side] as const
  },
}
