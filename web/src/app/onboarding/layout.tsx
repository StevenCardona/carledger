import { auth } from '@clerk/nextjs/server'

export default async function OnboardingLayout({ children }: LayoutProps<'/onboarding'>) {
  // Without a Clerk session, back to /sign-in.
  await auth.protect()

  return children
}
