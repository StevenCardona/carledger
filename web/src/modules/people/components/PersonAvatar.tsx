import { UserRound } from 'lucide-react'
import { cn } from '@/lib/utils'
import { getInitials } from '@/shared/utils/getInitials'

interface PersonAvatarProps {
  fullName: string
  /** "Cliente ocasional" has an icon instead of initials. */
  isGenericClient: boolean
  size: 'md' | 'lg'
}

export function PersonAvatar({ fullName, isGenericClient, size }: PersonAvatarProps) {
  return (
    <span
      aria-hidden="true"
      className={cn(
        'flex shrink-0 items-center justify-center rounded-full bg-primary-soft font-bold text-primary-hover',
        size === 'md' ? 'size-12 text-base' : 'size-16 text-xl',
      )}
    >
      {isGenericClient ? <UserRound className="size-5" /> : getInitials(fullName)}
    </span>
  )
}
