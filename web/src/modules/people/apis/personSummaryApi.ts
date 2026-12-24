import { httpClient } from '@/shared/api/httpClient'
import type { PersonSummary } from '../models/personSummary'

/** This month's figures of the person (metrics of wireframe 07b). */
export async function getPersonSummary(personId: string, signal?: AbortSignal): Promise<PersonSummary> {
  const summary = await httpClient.get<PersonSummary>(`/people/${personId}/summary`, { signal })
  return summary
}
