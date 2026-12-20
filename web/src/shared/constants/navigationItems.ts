import { Bell, CarFront, CircleHelp, House, UserRound, Users, type LucideIcon } from 'lucide-react'

export interface NavigationItem {
  href: string
  /** Key under `nav` in messages/es.json. */
  labelKey: 'home' | 'vehicles' | 'vehiclesShort' | 'upcoming' | 'people' | 'help' | 'profile'
  icon: LucideIcon
}

/** Desktop sidebar (KB §16, DESIGN §6.8): the profile and sign-out go in its footer. */
export const sidebarItems: NavigationItem[] = [
  { href: '/', labelKey: 'home', icon: House },
  { href: '/vehicles', labelKey: 'vehicles', icon: CarFront },
  { href: '/upcoming', labelKey: 'upcoming', icon: Bell },
  { href: '/people', labelKey: 'people', icon: Users },
  { href: '/help', labelKey: 'help', icon: CircleHelp },
]

/** Mobile bottom bar (DESIGN §6.8). The centre "+" quick add arrives with the capture dialogs (FE-07). */
export const bottomBarItems: NavigationItem[] = [
  { href: '/', labelKey: 'home', icon: House },
  { href: '/vehicles', labelKey: 'vehiclesShort', icon: CarFront },
  { href: '/upcoming', labelKey: 'upcoming', icon: Bell },
  { href: '/profile', labelKey: 'profile', icon: UserRound },
]
