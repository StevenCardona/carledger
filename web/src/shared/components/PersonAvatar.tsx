import { UserRound } from 'lucide-react'
import { cn } from '@/lib/utils'
import { getInitials } from '@/shared/utils/getInitials'
import { shortenName } from '@/shared/utils/shortenName'

interface PersonAvatarProps {
  fullName: string
  /** "Cliente ocasional" has an icon instead of initials. */
  isGenericClient?: boolean
  size: keyof typeof sizeClassNames
}

const sizeClassNames = {
  sm: 'size-8 text-caption',
  md: 'size-10 text-sm',
  lg: 'size-12 text-base',
  xl: 'size-16 text-xl',
}

/** The circle with a person's initials: first name and first surname, the same on every screen. */
export function PersonAvatar({ fullName, isGenericClient = false, size }: PersonAvatarProps) {
  return (
    <span
      aria-hidden="true"
      className={cn(
        'flex shrink-0 items-center justify-center rounded-full bg-primary-soft font-bold text-primary-hover',
        sizeClassNames[size],
      )}
    >
      {isGenericClient ? <UserRound className="size-5" /> : getInitials(shortenName(fullName))}
    </span>
  )
}
