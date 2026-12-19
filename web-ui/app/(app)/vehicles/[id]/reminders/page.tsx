import { redirect } from "next/navigation";

interface IRemindersRedirectPageProps {
  params: Promise<{ id: string }>;
}

/**
 * Legacy reminders route → detalle tab Pendientes (UX-05).
 */
export default async function VehicleRemindersRedirectPage({
  params,
}: IRemindersRedirectPageProps) {
  const { id } = await params;
  redirect(`/vehicles/${id}?tab=pendientes`);
}
