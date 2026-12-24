import { auth } from '@clerk/nextjs/server'
import { SignedInShell } from '@/modules/profile/screens/SignedInShell'
import { QuickAdd } from '@/modules/vehicles/components/Capture/QuickAdd'

export default async function SignedInLayout({ children }: LayoutProps<'/'>) {
  // Without a Clerk session, back to /sign-in.
  await auth.protect()

  return (
    <SignedInShell sidebarAction={<QuickAdd variant="sidebar" />} bottomBarAction={<QuickAdd variant="fab" />}>
      {children}
    </SignedInShell>
  )
}
