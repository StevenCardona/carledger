/**
 * City row from GET /catalog/cities.
 */
export interface ICatalogCity {
  id: string;
  daneCode: string;
  name: string;
  departmentId: string;
  departmentName: string;
}

/**
 * Option shown in a searchable select (department or city).
 */
export interface IOnboardingSelectOption {
  id: string;
  label: string;
}

/**
 * Unique departments derived from catalog cities, sorted by name (es).
 */
export function toDepartmentOptions(
  cities: readonly ICatalogCity[],
): IOnboardingSelectOption[] {
  const byId = new Map<string, string>();
  for (const city of cities) {
    if (!byId.has(city.departmentId)) {
      byId.set(city.departmentId, city.departmentName);
    }
  }
  return Array.from(byId.entries())
    .map(([id, label]) => ({ id, label }))
    .sort((a, b) => a.label.localeCompare(b.label, "es"));
}

/**
 * City options for a department, sorted by name (es).
 */
export function toCityOptionsForDepartment(
  cities: readonly ICatalogCity[],
  departmentId: string,
): IOnboardingSelectOption[] {
  if (!departmentId) {
    return [];
  }
  return cities
    .filter((city) => city.departmentId === departmentId)
    .map((city) => ({ id: city.id, label: city.name }))
    .sort((a, b) => a.label.localeCompare(b.label, "es"));
}
