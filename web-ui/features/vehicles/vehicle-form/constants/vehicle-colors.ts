/**
 * Common vehicle body colors for the Legal step selector (Spanish labels).
 * Stored as free-text `color` on the vehicle; not a catalog entity.
 */
export const VEHICLE_COLOR_OPTIONS = [
  "Blanco",
  "Negro",
  "Gris",
  "Plata",
  "Rojo",
  "Azul",
  "Verde",
  "Amarillo",
  "Anaranjado",
  "Beige",
  "Café",
  "Dorado",
  "Vino tinto",
  "Multicolor",
] as const;

/**
 * Options for SearchableSelect; includes a custom value if not in the list.
 */
export function toVehicleColorSelectOptions(
  currentColor: string,
): { id: string; label: string }[] {
  const options = VEHICLE_COLOR_OPTIONS.map((label) => ({
    id: label,
    label,
  }));
  const trimmed = currentColor.trim();
  if (
    trimmed &&
    !VEHICLE_COLOR_OPTIONS.some(
      (label) => label.toLocaleLowerCase("es") === trimmed.toLocaleLowerCase("es"),
    )
  ) {
    return [{ id: trimmed, label: trimmed }, ...options];
  }
  return options;
}
