'use client'

import Link from 'next/link'
import { usePathname } from 'next/navigation'
import { useTranslations } from 'next-intl'
import { Fragment, type ReactNode } from 'react'
import { cn } from '@/lib/utils'
import { bottomBarItems } from '@/shared/constants/navigationItems'
import { useUpcomingBadge } from '@/shared/hooks/useUpcoming'
import { isActivePath } from '@/shared/utils/isActivePath'
import { UpcomingBadge } from './UpcomingBadge'

/** Phone menu fixed at the bottom (DESIGN §6.8): big touch targets, the active section in brand blue. */
interface BottomNavProps {
  /** The round "+" placed in the middle of the bar. */
  action: ReactNode
}

export function BottomNav({ action }: BottomNavProps) {
  const t = useTranslations('nav')
  const currentPath = usePathname()
  const upcomingCount = useUpcomingBadge()

  return (
    <nav
      aria-label={t('mainMenu')}
      className="fixed inset-x-0 bottom-0 z-20 flex items-center justify-around border-t bg-card px-4 py-1.5 pb-[max(0.375rem,env(safe-area-inset-bottom))] desktop:hidden"
    >
      {bottomBarItems.map((item, index) => {
        const isActive = isActivePath(currentPath, item.href)
        const Icon = item.icon
        const isMiddle = index === bottomBarItems.length / 2
        return (
          <Fragment key={item.href}>
            {isMiddle && action}
            <Link
              href={item.href}
              aria-current={isActive ? 'page' : undefined}
              className={cn(
                'flex min-h-11 min-w-16 flex-col items-center justify-center gap-0.5 text-caption font-medium',
                isActive && 'text-primary',
                !isActive && 'text-muted-foreground',
              )}
            >
              <span className="relative">
                <Icon className="size-5" aria-hidden="true" />
                {item.href === '/upcoming' && (
                  <UpcomingBadge
                    count={upcomingCount}
                    className="absolute -top-2 left-3 min-w-5 px-1 text-caption leading-5"
                  />
                )}
              </span>
              {t(item.labelKey)}
            </Link>
          </Fragment>
        )
      })}
    </nav>
  )
}
