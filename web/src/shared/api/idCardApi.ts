import { httpClient } from '@/shared/api/httpClient'
import type { IdCard, IdCardConfirmation, IdCardList } from '@/shared/models/idCard'

/** The current cédula and the history of confirmed ones. */
export async function getIdCards(signal?: AbortSignal): Promise<IdCardList> {
  const idCardList = await httpClient.get<IdCardList>('/profile/id-card', { signal })
  return idCardList
}

/** Uploads the photos and returns what the AI read; nothing is saved as the current cédula until it is confirmed. */
export async function uploadIdCard(front: File, back: File | null): Promise<IdCard> {
  const formData = new FormData()
  formData.append('front', front)
  if (back !== null) {
    formData.append('back', back)
  }
  const idCardReading = await httpClient.post<IdCard>('/profile/id-card', formData)
  return idCardReading
}

/** Confirms the reading with the fields as the user checked them. */
export async function confirmIdCard(documentId: string, confirmation: IdCardConfirmation): Promise<IdCard> {
  const idCard = await httpClient.put<IdCard>(`/profile/id-card/${documentId}`, confirmation)
  return idCard
}
