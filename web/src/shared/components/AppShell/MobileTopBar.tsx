'use client'

import { Bell } from 'lucide-react'
import Image from 'next/image'
import Link from 'next/link'
import { useTranslations } from 'next-intl'
import { useUpcomingBadge } from '@/shared/hooks/useUpcoming'
import { UpcomingBadge } from './UpcomingBadge'

/** Phone header: logo and name, and a shortcut to Pendientes (wireframe 03-home). */
export function MobileTopBar() {
  const t = useTranslations()
  const upcomingCount = useUpcomingBadge()

  return (
    <header className="flex items-center justify-between gap-4 border-b bg-card px-4 py-3 desktop:hidden">
      <Link href="/" aria-label={t('app.goHome')} className="flex items-center gap-2 font-bold">
        <Image src="/logo-mark.png" alt="" width={30} height={30} />
        {t('app.name')}
      </Link>
      <Link
        href="/upcoming"
        aria-label={t('nav.upcomingCount', { count: upcomingCount })}
        className="relative flex size-11 items-center justify-center rounded-lg border bg-card text-muted-foreground"
      >
        <Bell className="size-4" aria-hidden="true" />
        <UpcomingBadge count={upcomingCount} className="absolute -top-1.5 -right-1.5" />
      </Link>
    </header>
  )
}
