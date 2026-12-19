/** Member row from GET /vehicles/{id}/members (B-01). */
export interface IVehicleMemberApiItem {
  id: string;
  vehicleId: string;
  userId: string | null;
  displayName: string | null;
  email: string | null;
  role: "owner" | "admin" | "collaborator" | "viewer" | string;
  status: "pending" | "active" | "revoked" | string;
  inviteExpiresAt: string | null;
  acceptedAt: string | null;
}

export interface ICreateMemberInvitationBody {
  role: "admin" | "collaborator" | "viewer";
}

export interface ICreateMemberInvitationResult {
  memberId: string;
  inviteUrl: string;
  inviteToken: string;
  expiresAt: string;
}

export function memberRoleLabel(role: string): string {
  switch (role) {
    case "owner":
      return "Propietario";
    case "admin":
      return "Administrador";
    case "collaborator":
      return "Colaborador";
    case "viewer":
      return "Lector";
    default:
      return role;
  }
}

/** Badge on vehicle list when myRole is not owner. */
export function myRoleListBadge(
  role: string | null | undefined,
): string | null {
  switch (role) {
    case "admin":
      return "Administras";
    case "collaborator":
      return "Colaboras";
    case "viewer":
      return "Solo consulta";
    default:
      return null;
  }
}
