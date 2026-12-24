import type messages from '../../messages/es.json'

// Type-checks every translation key against the Spanish messages.
declare module 'next-intl' {
  interface AppConfig {
    Messages: typeof messages
  }
}
