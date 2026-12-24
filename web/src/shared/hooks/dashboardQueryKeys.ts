/** React Query keys of Inicio; every saved change refreshes them (ApiProvider). */
export const dashboardQueryKeys = {
  all: ['dashboard'] as const,
  summary: (month: string) => {
    return ['dashboard', 'summary', month] as const
  },
  trend: ['dashboard', 'trend'] as const,
  quotaWeek: ['dashboard', 'quota-week'] as const,
  forecast: ['dashboard', 'forecast'] as const,
  tip: ['dashboard', 'tip'] as const,
}
