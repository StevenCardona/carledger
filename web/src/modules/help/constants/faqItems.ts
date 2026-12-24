import type { MovementCategory } from '@/shared/models/movementCategory'

/** Frequent questions of Ayuda (wireframe 10), in order; texts under `help.faq.<key>`. */
export const faqItems: { key: FaqKey; category: MovementCategory }[] = [
  { key: 'cardPhoto', category: 'other' },
  { key: 'notInName', category: 'other' },
  { key: 'severalCities', category: 'other' },
  { key: 'driverOwes', category: 'money' },
  { key: 'inWorkshop', category: 'money' },
  { key: 'changeDriver', category: 'money' },
  { key: 'whenDue', category: 'legal' },
  { key: 'amounts', category: 'legal' },
  { key: 'helpIcon', category: 'other' },
  { key: 'photos', category: 'legal' },
]

export type FaqKey =
  | 'cardPhoto'
  | 'notInName'
  | 'severalCities'
  | 'driverOwes'
  | 'inWorkshop'
  | 'changeDriver'
  | 'whenDue'
  | 'amounts'
  | 'helpIcon'
  | 'photos'
