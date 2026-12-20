import { esES } from '@clerk/localizations'
import messages from '../../../messages/es.json'

/** Clerk in Spanish, with CarLedger's own sign-in and sign-up headers (copy in messages/es.json). */
export const clerkLocalization = {
  ...esES,
  signIn: {
    ...esES.signIn,
    start: {
      ...esES.signIn?.start,
      title: messages.auth.signInTitle,
      subtitle: messages.auth.signInSubtitle,
    },
  },
  signUp: {
    ...esES.signUp,
    start: {
      ...esES.signUp?.start,
      title: messages.auth.signUpTitle,
      subtitle: messages.auth.signUpSubtitle,
    },
  },
}
