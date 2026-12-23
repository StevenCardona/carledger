import { httpClient } from '@/shared/api/httpClient'
import type { PagedList } from '@/shared/models/pagedList'
import type { PersonListItem, PersonStatus } from '@/shared/models/personListItem'

interface PeopleParams {
  status: PersonStatus
  page: number
  pageSize: number
}

/** The account's people: "Cliente ocasional" first, then by name. */
export async function getPeople(params: PeopleParams, signal?: AbortSignal): Promise<PagedList<PersonListItem>> {
  const people = await httpClient.get<PagedList<PersonListItem>>('/people', { params, signal })
  return people
}
