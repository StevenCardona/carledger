import {
  Banknote,
  CalendarClock,
  Camera,
  HandCoins,
  Info,
  MapPin,
  ShieldCheck,
  UserRoundCog,
  UsersRound,
  Wrench,
  type LucideIcon,
} from 'lucide-react'

/** Frequent questions of Ayuda (wireframe 10), in order; texts under `help.faq.<key>`. */
export const faqItems: { key: FaqKey; icon: LucideIcon }[] = [
  { key: 'cardPhoto', icon: Camera },
  { key: 'notInName', icon: UsersRound },
  { key: 'severalCities', icon: MapPin },
  { key: 'driverOwes', icon: HandCoins },
  { key: 'inWorkshop', icon: Wrench },
  { key: 'changeDriver', icon: UserRoundCog },
  { key: 'whenDue', icon: CalendarClock },
  { key: 'amounts', icon: Banknote },
  { key: 'helpIcon', icon: Info },
  { key: 'photos', icon: ShieldCheck },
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
