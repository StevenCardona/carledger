import Image from 'next/image'
import { useTranslations } from 'next-intl'
import type { ReactNode } from 'react'

interface AuthLayoutProps {
  /** The Clerk sign-in or sign-up form. */
  children: ReactNode
}

/** Sign-in and sign-up frame (wireframe 01): what CarLedger is on the left, the form on the right; only the form on a phone. */
export function AuthLayout({ children }: AuthLayoutProps) {
  const t = useTranslations()

  return (
    <div className="flex min-h-dvh">
      <aside className="hidden flex-1 flex-col justify-center gap-6 bg-linear-160 from-info-soft to-background p-8 desktop:flex">
        <Image src="/logo-wordmark.png" alt={t('app.name')} width={260} height={57} priority />
        <h1 className="max-w-[18ch] text-h1">{t('auth.asideTitle')}</h1>
        <p className="max-w-[46ch] text-muted-foreground">{t('auth.asideDescription')}</p>
      </aside>
      <main className="flex flex-1 flex-col items-center justify-center gap-6 bg-card p-6">
        <Image src="/logo-mark.png" alt={t('app.name')} width={56} height={56} className="desktop:hidden" />
        <div className="w-full max-w-100">{children}</div>
      </main>
    </div>
  )
}
