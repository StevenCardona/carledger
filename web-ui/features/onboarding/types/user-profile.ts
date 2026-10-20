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
  profileComplete: boolean;
}

export interface IUpdateCurrentUserBody {
  cityId: string;
  phone?: string;
  dataConsentGranted: boolean;
}
