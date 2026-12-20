import { SignIn } from '@clerk/nextjs'
import { AuthLayout } from '../components/AuthLayout'

/** Sign in with Clerk, in Spanish (lib/clerk). After it, the app shell. */
export function SignInScreen() {
  return (
    <AuthLayout>
      <SignIn />
    </AuthLayout>
  )
}
