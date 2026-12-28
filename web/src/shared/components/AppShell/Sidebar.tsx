'use client'

import { ChevronRight, LogOut } from 'lucide-react'
import Image from 'next/image'
import Link from 'next/link'
import { usePathname } from 'next/navigation'
import { useTranslations } from 'next-intl'
import type { ReactNode } from 'react'
import { cn } from '@/lib/utils'
import { sidebarItems } from '@/shared/constants/navigationItems'
import { useUpcomingBadge } from '@/shared/hooks/useUpcoming'
import { getInitials } from '@/shared/utils/getInitials'
import { isActivePath } from '@/shared/utils/isActivePath'
import { UpcomingBadge } from './UpcomingBadge'

interface SidebarProps {
  userName: string
  onSignOut: () => void
  action: ReactNode
}

/** Desktop menu (DESIGN §6.8): wordmark for dark backgrounds, "Registrar algo", the sections, then who is signed in and Cerrar sesión. */
export function Sidebar({ userName, onSignOut, action }: SidebarProps) {
  const t = useTranslations()
  const currentPath = usePathname()
  const isProfileActive = isActivePath(currentPath, '/profile')
  const upcomingCount = useUpcomingBadge()

  return (
    <aside className="sticky top-0 hidden h-dvh w-56 shrink-0 flex-col bg-sidebar px-4 py-6 text-sidebar-foreground desktop:flex xl:w-65">
      <Link
        href="/"
        aria-label={t('app.goHome')}
        className="mb-6 flex items-center justify-center rounded-lg outline-none focus-visible:ring-3 focus-visible:ring-sidebar-ring"
      >
        <Image src="/logo-wordmark-dark.png" alt={t('app.name')} width={200} height={44} priority />
      </Link>

      {action}
      <nav aria-label={t('nav.mainMenu')} className="flex flex-1 flex-col gap-0.5">
        {sidebarItems.map((item) => {
          const isActive = isActivePath(currentPath, item.href)
          const Icon = item.icon
          return (
            <Link
              key={item.href}
              href={item.href}
              aria-current={isActive ? 'page' : undefined}
              className={cn(
                'flex min-h-11 items-center gap-3 rounded-lg px-3 py-2.5 font-medium transition-colors',
                isActive && 'bg-sidebar-primary text-sidebar-primary-foreground shadow-md',
                !isActive && 'hover:bg-sidebar-accent hover:text-sidebar-accent-foreground',
              )}
            >
              <Icon className="size-4" aria-hidden="true" />
              {t(`nav.${item.labelKey}`)}
              {item.href === '/upcoming' && <UpcomingBadge count={upcomingCount} className="ml-auto" />}
            </Link>
          )
        })}
      </nav>

      <div className="flex flex-col gap-2 border-t border-sidebar-border pt-4">
        <Link
          href="/profile"
          aria-current={isProfileActive ? 'page' : undefined}
          className={cn(
            'flex min-h-11 items-center gap-3 rounded-lg border px-2.5 py-2',
            isProfileActive && 'border-transparent bg-sidebar-primary',
            !isProfileActive && 'border-sidebar-foreground/25 hover:border-sidebar-foreground/50',
          )}
        >
          <span
            className="flex size-8 shrink-0 items-center justify-center rounded-full bg-primary-soft text-caption font-bold text-primary-hover"
            aria-hidden="true"
          >
            {getInitials(userName)}
          </span>
          <span className="min-w-0 flex-1 truncate font-semibold text-sidebar-accent-foreground">{userName}</span>
          <ChevronRight className="size-4 shrink-0" aria-hidden="true" />
        </Link>
        <button
          type="button"
          onClick={onSignOut}
          className="flex min-h-9 items-center justify-center gap-2 rounded-lg border border-destructive/60 px-3 text-caption font-semibold text-destructive-soft hover:bg-destructive/15"
        >
          <LogOut className="size-4" aria-hidden="true" />
          {t('nav.signOut')}
        </button>
      </div>
    </aside>
  )
}
