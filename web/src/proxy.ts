import { clerkMiddleware } from '@clerk/nextjs/server'

// Makes the Clerk session available to pages and layouts. The protection itself is `auth.protect()`
// in src/app/(app)/layout.tsx (Clerk's resource-based checks; FE-01 decisions).
export default clerkMiddleware()

export const config = {
  matcher: [
    // Skip Next.js internals and all static files, unless found in search params.
    '/((?!_next|[^?]*\\.(?:html?|css|js(?!on)|jpe?g|webp|png|gif|svg|ttf|woff2?|ico|csv|docx?|xlsx?|zip|webmanifest)).*)',
    // Clerk's own frontend API routes.
    '/__clerk/(.*)',
  ],
}
