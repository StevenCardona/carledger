import type { NextConfig } from 'next'
import createNextIntlPlugin from 'next-intl/plugin'

// The API runs on http://localhost:5346 in development. The rewrites keep the app and the API on one origin,
// so no CORS is needed (docs/context/frontend/architecture.md).
const apiUrl = 'http://localhost:5346'

const nextConfig: NextConfig = {
  // No web/AGENTS.md from `next dev`: agent instructions live in the repo-root AGENTS.md.
  agentRules: false,
  // `next dev` listens on the whole network: a phone on the same Wi-Fi opens http://<PC IP>:3001 (only in development).
  allowedDevOrigins: ['192.168.*.*', '10.*.*.*'],
  experimental: {
    agentUpgrade: false,
  },
  async rewrites() {
    return [
      { source: '/api/:path*', destination: `${apiUrl}/api/:path*` },
      { source: '/health', destination: `${apiUrl}/health` },
    ]
  },
  turbopack: {
    rules: {
      '*.css': {
        loaders: ['@tailwindcss/turbopack'],
        as: '*.css',
      },
    },
  },
}

// Points next-intl at src/i18n/request.ts (one locale: Spanish).
const withNextIntl = createNextIntlPlugin()

export default withNextIntl(nextConfig)
