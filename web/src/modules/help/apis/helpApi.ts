import { httpClient } from '@/shared/api/httpClient'
import type { ObligationHelp } from '../models/obligationHelp'

/** What each document is, from the rules in force. */
export async function getObligationHelp(signal?: AbortSignal): Promise<ObligationHelp[]> {
  const rules = await httpClient.get<ObligationHelp[]>('/help/obligations', { signal })
  return rules
}
