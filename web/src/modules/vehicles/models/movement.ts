/** Bodies of the capture dialogs (api-reference, BC-09 and BC-10). Amounts are whole pesos. */
export interface NewFuelLog {
  amount: number
  quantity: number
  unit: FuelUnit
  km: number
  isFullTank: boolean
  date: string | null
  station: string | null
  personId: string | null
  acceptWarnings: boolean
}

export type FuelUnit = 'Gallon' | 'CubicMeter' | 'KilowattHour'

export interface NewExpense {
  conceptId: string
  amount: number
  date: string | null
  km: number | null
  provider: string | null
  description: string | null
  personId: string | null
  acceptWarnings: boolean
}

export interface NewIncome {
  type: IncomeType
  amount: number
  date: string | null
  rentedFrom: string | null
  rentedTo: string | null
  personId: string | null
  km: number | null
  note: string | null
}

/** `Takings` = "producido del día". */
export type IncomeType = 'Takings' | 'TripOrFreight' | 'Rental' | 'Other'

/** A soft warning (KB §14): nothing was saved until "Guardar de todos modos". */
export interface MovementWarning {
  code: string
  detail: string
}

/** `GET /api/catalog/expense-concepts`: concepts by category in catalog order (fuel and maintenance excluded). */
export interface ExpenseConceptCategory {
  code: string
  name: string
  concepts: { id: string; code: string; name: string; requiresDescription: boolean }[]
}

export type MovementKind = 'fuel' | 'expense' | 'income' | 'maintenance'
