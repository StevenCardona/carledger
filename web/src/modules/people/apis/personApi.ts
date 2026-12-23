import { httpClient } from '@/shared/api/httpClient'
import type { PersonDetail, PersonDocumentUpload, PersonInput, UploadedDocumentType } from '../models/personDetail'

export async function getPerson(personId: string, signal?: AbortSignal): Promise<PersonDetail> {
  const person = await httpClient.get<PersonDetail>(`/people/${personId}`, { signal })
  return person
}

export async function createPerson(input: PersonInput): Promise<PersonDetail> {
  const person = await httpClient.post<PersonDetail>('/people', input)
  return person
}

export async function updatePerson(personId: string, input: PersonInput): Promise<PersonDetail> {
  const person = await httpClient.put<PersonDetail>(`/people/${personId}`, input)
  return person
}

/** Current assignments and fixed quotas end today; the debt stays. */
export async function inactivatePerson(personId: string): Promise<PersonDetail> {
  const person = await httpClient.post<PersonDetail>(`/people/${personId}/inactivate`)
  return person
}

export async function activatePerson(personId: string): Promise<PersonDetail> {
  const person = await httpClient.post<PersonDetail>(`/people/${personId}/activate`)
  return person
}

/** A cédula or licence photo, read by the AI and applied to the person in one step. */
export async function uploadPersonDocument(
  personId: string,
  type: UploadedDocumentType,
  front: File,
  back: File | null,
): Promise<PersonDocumentUpload> {
  const formData = new FormData()
  formData.append('type', type)
  formData.append('front', front)
  if (back !== null) {
    formData.append('back', back)
  }
  const upload = await httpClient.post<PersonDocumentUpload>(`/people/${personId}/document`, formData)
  return upload
}

export async function getPersonDocumentImage(
  personId: string,
  documentId: string,
  side: 'front' | 'back',
  signal?: AbortSignal,
): Promise<Blob> {
  const image = await httpClient.get<Blob>(`/people/${personId}/documents/${documentId}/${side}`, {
    responseType: 'blob',
    signal,
  })
  return image
}
