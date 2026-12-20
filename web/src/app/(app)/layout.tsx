import { auth } from '@clerk/nextjs/server'
import { SignedInShell } from '@/modules/profile/screens/SignedInShell'

export default async function SignedInLayout({ children }: LayoutProps<'/'>) {
  // Without a Clerk session, back to /sign-in.
  await auth.protect()

  return <SignedInShell>{children}</SignedInShell>
}
