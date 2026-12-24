/** `ProfileOutput` of `GET /api/profile` (api-reference.md, Profile). */
export interface Profile {
  fullName: string | null
  email: string | null
  /** Days before a due date to warn: 5, 10, 15 or 20 (15 for a new user). */
  alertLeadDays: number
  consentAcceptedAt: string | null
  consentVersion: string | null
  hasIdCard: boolean
  isOnboardingComplete: boolean
}
