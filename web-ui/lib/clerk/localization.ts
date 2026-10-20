import { esES } from "@clerk/localizations";

/**
 * Spanish Clerk copy with warmer SignIn / SignUp headers for CarLedger.
 */
export const clerkLocalization = {
  ...esES,
  signIn: {
    ...esES.signIn,
    start: {
      ...esES.signIn?.start,
      title: "Qué bueno verte de nuevo",
      subtitle: "Inicia sesión para seguir con el control de tus vehículos",
    },
  },
  signUp: {
    ...esES.signUp,
    start: {
      ...esES.signUp?.start,
      title: "Tu flota, en un solo lugar",
      subtitle:
        "Crea tu cuenta y empieza a registrar gastos e ingresos en minutos",
    },
  },
};
