import { httpClient } from '@/shared/api/httpClient'
import type { Profile } from '../models/profile'
import type { ProfileUpdate } from '../models/profileUpdate'

/** The signed-in user's profile; the first call also creates the user in the API. */
export async function getProfile(signal?: AbortSignal): Promise<Profile> {
  const profile = await httpClient.get<Profile>('/profile', { signal })
  return profile
}

/** Saves the name and the alert lead days (5, 10, 15 or 20). */
export async function updateProfile(profileUpdate: ProfileUpdate): Promise<Profile> {
  const profile = await httpClient.put<Profile>('/profile', profileUpdate)
  return profile
}

/** Records that the user accepted the data policy of that version. */
export async function acceptConsent(version: string): Promise<Profile> {
  const profile = await httpClient.post<Profile>('/profile/consent', { version })
  return profile
}
