import { ClerkProvider } from '@clerk/nextjs'
import type { Metadata } from 'next'
import { Inter } from 'next/font/google'
import { NextIntlClientProvider } from 'next-intl'
import { getTranslations } from 'next-intl/server'
import { Toaster } from '@/components/ui/sonner'
import { clerkAppearance } from '@/lib/clerk/appearance'
import { clerkLocalization } from '@/lib/clerk/localization'
import { ApiProvider } from '@/providers/ApiProvider'
import './globals.css'

const inter = Inter({ subsets: ['latin'], variable: '--font-inter' })

export async function generateMetadata(): Promise<Metadata> {
  const t = await getTranslations('app')
  return {
    title: t('name'),
    description: t('tagline'),
  }
}

export default function RootLayout({ children }: LayoutProps<'/'>) {
  return (
    <html lang="es" className={inter.variable}>
      <body>
        <ClerkProvider localization={clerkLocalization} appearance={clerkAppearance}>
          <NextIntlClientProvider>
            <ApiProvider>
              {children}
              <Toaster position="bottom-right" />
            </ApiProvider>
          </NextIntlClientProvider>
        </ClerkProvider>
      </body>
    </html>
  )
}
