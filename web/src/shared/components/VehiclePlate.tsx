import { cn } from '@/lib/utils'

interface VehiclePlateProps {
  plate: string
  city: string
  /** Public service plates are white; private ones yellow. */
  isPublic: boolean
  size?: 'sm' | 'md'
}

/** The Colombian plate (DESIGN plate): number on top, city below, yellow or white. */
export function VehiclePlate({ plate, city, isPublic, size = 'sm' }: VehiclePlateProps) {
  return (
    <span
      className={cn(
        'inline-flex shrink-0 flex-col items-center justify-center rounded-md border-2 border-plate-text leading-none whitespace-nowrap text-plate-text shadow-sm',
        isPublic ? 'bg-plate-public' : 'bg-plate',
        size === 'sm' && 'px-2 pt-0.5 pb-px',
        size === 'md' && 'px-2.5 pt-1 pb-0.5',
      )}
    >
      <span className={cn('font-extrabold tracking-widest', size === 'sm' ? 'text-sm' : 'text-lg')}>{plate}</span>
      <span className={cn('font-bold tracking-widest uppercase', size === 'sm' ? 'text-[0.5rem]' : 'text-[0.6rem]')}>
        {city}
      </span>
    </span>
  )
}
