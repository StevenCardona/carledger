import { httpClient } from '@/shared/api/httpClient'
import type { Tip } from '../models/tip'

export async function getTip(signal?: AbortSignal): Promise<Tip | null> {
  const response = await httpClient.get<{ tip: Tip | null }>('/tips', { signal })
  return response.tip
}

/** That tip never comes back. */
export async function dismissTip(key: string): Promise<void> {
  await httpClient.post<void>(`/tips/${encodeURIComponent(key)}/dismiss`)
}
