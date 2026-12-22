import type { HistoryIncome, HistoryItem, HistoryQuotaEntry } from '../models/vehicleHistory'

export type MovementCategory = 'fuel' | 'maintenance' | 'legal' | 'money' | 'other'

/** How money moved: in, out, or not at all (a quota not paid, forgiven or not charged). */
export type MovementDirection = 'income' | 'expense' | 'none'

/** Keys of `vehicleDetail.movements` in es.json. */
export type MovementTitleKey =
  | 'fuelFull'
  | 'fuelPartial'
  | 'expense'
  | 'maintenance'
  | `income${HistoryIncome['type']}`
  | `quota${HistoryQuotaEntry['type']}`
  | 'unknown'

export interface MovementDescription {
  category: MovementCategory
  direction: MovementDirection
  /** Message key under `vehicleDetail.movements` and its values. */
  titleKey: MovementTitleKey
  titleValues: Record<string, string>
  /** Plain parts after the date ("48.320 km", "Terpel Calle 100"); the km is a number, formatted by the view. */
  km: number | null
  details: string[]
}

const documentsCategory = 'documents_and_taxes'
const maintenanceCategory = 'maintenance'
const fuelCategory = 'fuel'

/** What a history row shows: icon, sign, title and details, from the part of its kind (pure, no texts). */
export function describeHistoryItem(item: HistoryItem): MovementDescription {
  if (item.fuelLog !== null) {
    const titleKey: MovementTitleKey = item.fuelLog.isFullTank ? 'fuelFull' : 'fuelPartial'
    return describe('fuel', 'expense', titleKey, {}, item.fuelLog.km, [item.fuelLog.station])
  }
  if (item.expense !== null) {
    const category = toExpenseCategory(item.expense.categoryCode)
    const details = [item.expense.provider, item.expense.description]
    return describe(category, 'expense', 'expense', { concept: item.expense.conceptName }, item.expense.km, details)
  }
  if (item.maintenance !== null) {
    const names = item.maintenance.items.map((maintenanceItem) => {
      return maintenanceItem.otherDescription ?? maintenanceItem.name
    })
    const titleValues = { names: names.join(', ') }
    const details = [item.maintenance.workshopName]
    return describe('maintenance', 'expense', 'maintenance', titleValues, item.maintenance.km, details)
  }
  if (item.income !== null) {
    const titleKey: MovementTitleKey = `income${item.income.type}`
    const details = [item.income.personName, item.income.note]
    return describe('money', 'income', titleKey, {}, null, details)
  }
  if (item.quotaEntry !== null) {
    const direction = toQuotaDirection(item.quotaEntry)
    const titleKey: MovementTitleKey = `quota${item.quotaEntry.type}`
    const details = [item.quotaEntry.personName ?? item.quotaEntry.counterpartyName]
    return describe('money', direction, titleKey, {}, null, details)
  }
  return describe('other', 'none', 'unknown', {}, null, [])
}

function describe(
  category: MovementCategory,
  direction: MovementDirection,
  titleKey: MovementTitleKey,
  titleValues: Record<string, string>,
  km: number | null,
  details: (string | null)[],
): MovementDescription {
  const filledDetails = details.filter((detail): detail is string => {
    return detail !== null && detail.trim() !== ''
  })
  return { category, direction, titleKey, titleValues, km, details: filledDetails }
}

function toExpenseCategory(categoryCode: string): MovementCategory {
  if (categoryCode === documentsCategory) {
    return 'legal'
  }
  if (categoryCode === maintenanceCategory) {
    return 'maintenance'
  }
  if (categoryCode === fuelCategory) {
    return 'fuel'
  }
  return 'other'
}

/** Only partial payments and debt payments move money; the sign follows who pays whom. */
function toQuotaDirection(quotaEntry: NonNullable<HistoryItem['quotaEntry']>): MovementDirection {
  const movesMoney = quotaEntry.type === 'PartialPayment' || quotaEntry.type === 'DebtPayment'
  if (!movesMoney) {
    return 'none'
  }
  return quotaEntry.direction === 'Incoming' ? 'income' : 'expense'
}
