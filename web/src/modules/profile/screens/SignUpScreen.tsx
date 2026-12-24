import { SignUp } from '@clerk/nextjs'
import { AuthLayout } from '../components/AuthLayout'

/** Create an account with Clerk, in Spanish (lib/clerk). The API creates the user on its first call. */
export function SignUpScreen() {
  return (
    <AuthLayout>
      <SignUp />
    </AuthLayout>
  )
}
