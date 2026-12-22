/** `GET /api/vehicles/{id}/history` (api-reference, BC-09): newest first, paged in the server. */
export interface VehicleHistory {
  items: HistoryItem[]
  page: number
  pageSize: number
  total: number
  /** "Entró · Salió" of each month on the page, with the same filter. */
  months: HistoryMonth[]
}

export type HistoryFilter = 'All' | 'Fuel' | 'Maintenance' | 'Documents' | 'Income'

export interface HistoryMonth {
  year: number
  month: number
  spent: number
  received: number
}

/** One movement; only the part of its `kind` is filled. */
export interface HistoryItem {
  kind: 'FuelLog' | 'Expense' | 'Income' | 'QuotaEntry' | 'Maintenance'
  id: string
  date: string
  amount: number
  fuelLog: HistoryFuelLog | null
  expense: HistoryExpense | null
  income: HistoryIncome | null
  quotaEntry: HistoryQuotaEntry | null
  maintenance: HistoryMaintenance | null
}

export interface HistoryFuelLog {
  km: number | null
  isFullTank: boolean
  station: string | null
}

export interface HistoryExpense {
  conceptName: string
  categoryCode: string
  km: number | null
  provider: string | null
  description: string | null
}

export interface HistoryIncome {
  type: 'Takings' | 'TripOrFreight' | 'Rental' | 'Other'
  personName: string | null
  note: string | null
}

export interface HistoryQuotaEntry {
  direction: 'Incoming' | 'Outgoing'
  type: 'NotPaid' | 'PartialPayment' | 'NotApplicable' | 'DebtPayment' | 'Forgiveness'
  personName: string | null
  counterpartyName: string | null
}

export interface HistoryMaintenance {
  km: number | null
  items: { name: string; otherDescription: string | null }[]
  workshopName: string | null
}
