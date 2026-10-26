/**
 * Domain user profile from GET/PUT /api/v1/users/me.
 */
export interface IUserProfile {
  id: string;
  clerkUserId: string;
  displayName: string | null;
  email: string | null;
  phone: string | null;
  countryCode: string;
  cityId: string | null;
  dataConsentGranted: boolean;
  dataConsentGrantedAt: string | null;
  /** C2 — optional anonymous aggregates (ISO or null). */
  consentAggregateAt?: string | null;
  consentVersion?: string | null;
  profileComplete: boolean;
}

export interface IUpdateCurrentUserBody {
  cityId: string;
  phone?: string;
  dataConsentGranted: boolean;
  /** C2 — opt into anonymous aggregates for comparatives. Default false. */
  consentAggregateGranted?: boolean;
}
