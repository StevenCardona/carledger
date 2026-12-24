import type { ReactNode } from 'react'
import { BottomNav } from './BottomNav'
import { MobileTopBar } from './MobileTopBar'
import { Sidebar } from './Sidebar'

interface AppShellProps {
  /** Shown in the sidebar footer with its initials. */
  userName: string
  onSignOut: () => void
  /** "Registrar algo" above the sidebar menu. */
  sidebarAction: ReactNode
  /** The round "+" in the middle of the bottom bar. */
  bottomBarAction: ReactNode
  children: ReactNode
}

/** Signed-in frame: sidebar on desktop; top bar and bottom bar on a phone (below 900px). */
export function AppShell({ userName, onSignOut, sidebarAction, bottomBarAction, children }: AppShellProps) {
  return (
    <div className="flex min-h-dvh">
      <Sidebar userName={userName} onSignOut={onSignOut} action={sidebarAction} />
      <div className="flex min-w-0 flex-1 flex-col">
        <MobileTopBar />
        <main className="mx-auto flex w-full max-w-400 flex-1 flex-col gap-6 p-4 pb-28 desktop:p-6">{children}</main>
        <BottomNav action={bottomBarAction} />
      </div>
    </div>
  )
}
