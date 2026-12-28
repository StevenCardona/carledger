import type { MonthResultDescription } from '../utils/describeMonthResult'

/** Text colour of a month's result; always next to its word, never colour alone (KB §14). */
export const resultToneColours: Record<MonthResultDescription['tone'], string> = {
  good: 'text-success-text',
  bad: 'text-destructive-text',
  neutral: 'text-foreground',
}
