import type { JSX } from "react";

import { AcceptInvitationScreen } from "@/features/invitations/accept-invitation-screen";

interface IAcceptInvitationPageProps {
  params: Promise<{ token: string }>;
}

/**
 * Accepts a member invitation: POST /api/v1/invitations/{token}/accept.
 */
export default async function AcceptInvitationPage({
  params,
}: IAcceptInvitationPageProps): Promise<JSX.Element> {
  const { token } = await params;
  return <AcceptInvitationScreen token={decodeURIComponent(token)} />;
}
