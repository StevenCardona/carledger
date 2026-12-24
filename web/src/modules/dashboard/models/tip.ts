/** `GET /api/tips`: the one tip to show; the app writes the text from its kind. */
export interface Tip {
  /** Names the situation; dismissed, it never comes back. */
  key: string
  kind: TipKind
  vehicleId: string | null
  plate: string | null
  lineName: string | null
  dueDate: string | null
  personName: string | null
  amount: number | null
}

export type TipKind = 'QuotaOverdue' | 'SoatSoon' | 'SecondFullTank' | 'NotInUserName'
