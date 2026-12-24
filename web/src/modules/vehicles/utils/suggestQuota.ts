import type { QuotaDirection } from '@/shared/models/fixedQuota'
import type { QuotaFrequency } from '@/shared/models/personListItem'
import type { ModalityEntry } from '../models/vehicleCatalog'

export interface QuotaPreset {
  direction: QuotaDirection
  frequency: QuotaFrequency
  /** Concept code of an outgoing quota ("affiliation_fee" for rodamiento). */
  conceptCode: string | null
}

export interface QuotaSuggestion {
  /** What to tell the user (key under `vehicleDetail.quotas.suggestions`). */
  kind: 'driverQuota' | 'monthlyClient' | 'rentalIncomes' | 'oneOffIncomes' | 'rodamiento'
  /** Null when the advice is to record incomes instead of a quota. */
  preset: QuotaPreset | null
}

/** The usual quotas of what the vehicle does (catalog `suggestedQuota`, `suggestsRodamiento`). */
export function suggestQuota(modality: ModalityEntry | undefined): QuotaSuggestion[] {
  if (modality === undefined) {
    return []
  }
  const suggestions: QuotaSuggestion[] = []
  if (modality.suggestedQuota === 'DriverDailyOrWeekly') {
    suggestions.push({ kind: 'driverQuota', preset: { direction: 'Incoming', frequency: 'Daily', conceptCode: null } })
  }
  if (modality.suggestedQuota === 'MonthlyPerClient') {
    suggestions.push({
      kind: 'monthlyClient',
      preset: { direction: 'Incoming', frequency: 'Monthly', conceptCode: null },
    })
  }
  if (modality.suggestedQuota === 'RentalByDays') {
    suggestions.push({ kind: 'rentalIncomes', preset: null })
  }
  if (modality.suggestedQuota === 'OneOffIncomes') {
    suggestions.push({ kind: 'oneOffIncomes', preset: null })
  }
  if (modality.suggestsRodamiento) {
    suggestions.push({
      kind: 'rodamiento',
      preset: { direction: 'Outgoing', frequency: 'Monthly', conceptCode: 'affiliation_fee' },
    })
  }
  return suggestions
}
