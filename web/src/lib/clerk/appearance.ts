import type { ClerkProvider } from '@clerk/nextjs'
import { shadcn } from '@clerk/ui/themes'
import type { ComponentProps } from 'react'

type ClerkAppearance = NonNullable<ComponentProps<typeof ClerkProvider>['appearance']>

/**
 * Clerk's shadcn theme reads the shadcn CSS variables of globals.css, so it already uses the DESIGN tokens.
 * The elements below only add CarLedger's sizes: big title, 44px controls and 16px text.
 */
export const clerkAppearance: ClerkAppearance = {
  theme: shadcn,
  cssLayerName: 'clerk',
  elements: {
    rootBox: 'w-full',
    cardBox: 'w-full shadow-card',
    headerTitle: 'text-h2 text-foreground',
    headerSubtitle: 'text-body text-muted-foreground',
    formFieldLabel: 'text-caption font-semibold text-foreground',
    formFieldInput: 'min-h-11 text-body',
    formButtonPrimary: 'min-h-11 text-body font-semibold',
    socialButtonsBlockButton: 'min-h-11 text-body',
  },
}
