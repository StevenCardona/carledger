const digitsPattern = /^\d+$/

interface PlanItemValues {
  lastDoneDate: string
  lastDoneKm: string
  intervalKm: string
  intervalMonths: string
  isActive: boolean
}

/** What is wrong before sending a plan change (the API checks again); null when it is fine. */
export function checkPlanItemChange(
  values: PlanItemValues,
  today: string,
): 'numbersOnly' | 'intervalRequired' | 'futureDate' | null {
  const isBadKm = values.lastDoneKm !== '' && !digitsPattern.test(values.lastDoneKm)
  const intervals = [values.intervalKm, values.intervalMonths]
  const isBadInterval = intervals.some((interval) => {
    return interval !== '' && (!digitsPattern.test(interval) || Number(interval) === 0)
  })
  const hasBadNumber = isBadKm || isBadInterval
  if (hasBadNumber) {
    return 'numbersOnly'
  }
  if (values.lastDoneDate !== '' && values.lastDoneDate > today) {
    return 'futureDate'
  }
  if (values.isActive && values.intervalKm === '' && values.intervalMonths === '') {
    return 'intervalRequired'
  }
  return null
}
