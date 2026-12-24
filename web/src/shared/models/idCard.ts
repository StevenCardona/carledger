/** `IdCardOutput` (api-reference.md, User's cédula): fields as printed or as the user confirmed them; any can be null. */
export interface IdCard {
  documentId: string
  uploadedAt: string
  documentNumber: string | null
  lastNames: string | null
  firstNames: string | null
  birthDate: string | null
}

/** One confirmed cédula of `GET /api/profile/id-card` history, newest first. */
export interface IdCardHistoryEntry {
  documentId: string
  uploadedAt: string
  isCurrent: boolean
}

/** `GET /api/profile/id-card`: the current cédula and every confirmed one. */
export interface IdCardList {
  current: IdCard | null
  history: IdCardHistoryEntry[]
}

/** Body of `PUT /api/profile/id-card/{documentId}`: the fields as the user checked them. */
export interface IdCardConfirmation {
  documentNumber: string
  lastNames: string | null
  firstNames: string | null
  birthDate: string | null
}
