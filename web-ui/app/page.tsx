import { redirect } from "next/navigation";

/**
 * Root entry. Unauthenticated visitors are stopped by proxy.ts;
 * signed-in users land on the vehicles list destination.
 */
export default function HomePage(): never {
  redirect("/vehicles");
}
