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
 * Option shown in the onboarding city select.
 */
export interface IOnboardingCityOption {
  id: string;
  name: string;
}

/**
 * Maps a catalog city to a select option label.
 */
export function toOnboardingCityOption(city: ICatalogCity): IOnboardingCityOption {
  const label = city.departmentName
    ? `${city.name} (${city.departmentName})`
    : city.name;
  return { id: city.id, name: label };
}
