'use client'

import { Bell } from 'lucide-react'
import Image from 'next/image'
import Link from 'next/link'
import { useTranslations } from 'next-intl'

/** Phone header: logo and name, and a shortcut to Pendientes (wireframe 03-home). */
export function MobileTopBar() {
  const t = useTranslations()

  return (
    <header className="flex items-center justify-between gap-4 border-b bg-card px-4 py-3 desktop:hidden">
      <Link href="/" aria-label={t('app.goHome')} className="flex items-center gap-2 font-bold">
        <Image src="/logo-mark.png" alt="" width={30} height={30} />
        {t('app.name')}
      </Link>
      <Link
        href="/upcoming"
        aria-label={t('nav.upcoming')}
        className="flex size-11 items-center justify-center rounded-lg border bg-card text-muted-foreground"
      >
        <Bell className="size-4" aria-hidden="true" />
      </Link>
    </header>
  )
}
