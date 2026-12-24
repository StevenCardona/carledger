import { httpClient } from '@/shared/api/httpClient'
import type { TrendMonth } from '@/shared/models/monthFigures'
import type { DashboardSummary } from '../models/dashboardSummary'
import type { Forecast } from '../models/forecast'
import type { QuotaWeek } from '../models/quotaWeek'

/** The month (`yyyy-MM`) of every vehicle. */
export async function getDashboardSummary(month: string, signal?: AbortSignal): Promise<DashboardSummary> {
  const summary = await httpClient.get<DashboardSummary>('/dashboard/summary', { params: { month }, signal })
  return summary
}

/** Income and spending of every vehicle per month, oldest first, ending with the current one. */
export async function getDashboardTrend(months: number, signal?: AbortSignal): Promise<TrendMonth[]> {
  const trend = await httpClient.get<TrendMonth[]>('/dashboard/trend', { params: { months }, signal })
  return trend
}

export async function getQuotaWeek(signal?: AbortSignal): Promise<QuotaWeek> {
  const quotaWeek = await httpClient.get<QuotaWeek>('/dashboard/quota-week', { signal })
  return quotaWeek
}

export async function getForecast(signal?: AbortSignal): Promise<Forecast> {
  const forecast = await httpClient.get<Forecast>('/dashboard/forecast', { signal })
  return forecast
}
