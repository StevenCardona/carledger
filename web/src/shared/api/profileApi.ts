import { httpClient } from '@/shared/api/httpClient'
import type { Profile } from '@/shared/models/profile'

/** The signed-in user's profile; the first call also creates the user in the API. */
export async function getProfile(signal?: AbortSignal): Promise<Profile> {
  const profile = await httpClient.get<Profile>('/profile', { signal })
  return profile
}
