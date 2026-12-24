import { httpClient } from '@/shared/api/httpClient'
import type { ExpenseConceptCategory, NewExpense, NewFuelLog, NewIncome } from '../models/movement'

export async function createFuelLog(vehicleId: string, fuelLog: NewFuelLog): Promise<void> {
  await httpClient.post(`/vehicles/${vehicleId}/fuel-logs`, fuelLog)
}

export async function createExpense(vehicleId: string, expense: NewExpense): Promise<void> {
  await httpClient.post(`/vehicles/${vehicleId}/expenses`, expense)
}

export async function createIncome(vehicleId: string, income: NewIncome): Promise<void> {
  await httpClient.post(`/vehicles/${vehicleId}/incomes`, income)
}

export async function getExpenseConcepts(signal?: AbortSignal): Promise<ExpenseConceptCategory[]> {
  const categories = await httpClient.get<ExpenseConceptCategory[]>('/catalog/expense-concepts', { signal })
  return categories
}
