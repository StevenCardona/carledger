export interface OwnershipUsageSplit {
  ownership: number
  usage: number
  /** Whole percentages that add up to 100. */
  ownershipPercent: number
  usagePercent: number
}

/** "Tenerlo y usarlo": both monthly costs and their share; null when neither is known. */
export function splitOwnershipUsage(
  ownershipMonthlyCost: number | null,
  usageMonthlyCost: number | null,
): OwnershipUsageSplit | null {
  if (ownershipMonthlyCost === null && usageMonthlyCost === null) {
    return null
  }
  const ownership = ownershipMonthlyCost ?? 0
  const usage = usageMonthlyCost ?? 0
  const total = ownership + usage
  if (total <= 0) {
    return null
  }
  const ownershipPercent = Math.round((ownership / total) * 100)
  return { ownership, usage, ownershipPercent, usagePercent: 100 - ownershipPercent }
}
