'use client'

import Link from 'next/link'
import { usePathname } from 'next/navigation'
import { useTranslations } from 'next-intl'
import { cn } from '@/lib/utils'
import { bottomBarItems } from '@/shared/constants/navigationItems'
import { isActivePath } from '@/shared/utils/isActivePath'

/** Phone menu fixed at the bottom (DESIGN §6.8): big touch targets, the active section in brand blue. */
export function BottomNav() {
  const t = useTranslations('nav')
  const currentPath = usePathname()

  return (
    <nav
      aria-label={t('mainMenu')}
      className="fixed inset-x-0 bottom-0 z-20 flex items-center justify-around border-t bg-card px-4 py-1.5 pb-[max(0.375rem,env(safe-area-inset-bottom))] desktop:hidden"
    >
      {bottomBarItems.map((item) => {
        const isActive = isActivePath(currentPath, item.href)
        const Icon = item.icon
        return (
          <Link
            key={item.href}
            href={item.href}
            aria-current={isActive ? 'page' : undefined}
            className={cn(
              'flex min-h-11 min-w-16 flex-col items-center justify-center gap-0.5 text-xs font-medium',
              isActive && 'text-primary',
              !isActive && 'text-muted-foreground',
            )}
          >
            <Icon className="size-5" aria-hidden="true" />
            {t(item.labelKey)}
          </Link>
        )
      })}
    </nav>
  )
}
