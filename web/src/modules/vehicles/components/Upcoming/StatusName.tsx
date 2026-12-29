import { useTranslations } from 'next-intl'
import { cn } from '@/lib/utils'
import type { UpcomingStatusFilter } from '@/shared/models/upcomingList'
import { upcomingStatusColours } from '../../constants/upcomingStatusColours'

interface StatusNameProps {
  status: UpcomingStatusFilter
}

/** The dot and the name in the colour of the status: in the filter and in the headings of the list. */
export function StatusName({ status }: StatusNameProps) {
  const t = useTranslations('upcoming.statuses')
  const colours = upcomingStatusColours[status]

  return (
    <span className={cn('inline-flex items-center gap-1.5 font-semibold whitespace-nowrap', colours.text)}>
      <span className={cn('size-2.5 rounded-full', colours.dot)} aria-hidden="true" />
      {t(status)}
    </span>
  )
}
