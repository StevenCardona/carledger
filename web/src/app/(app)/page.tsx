import { HomeScreen } from '@/modules/dashboard/screens/HomeScreen'
import { QuickAdd } from '@/modules/vehicles/components/Capture/QuickAdd'

export default function HomePage() {
  return <HomeScreen registerAction={<QuickAdd variant="hero" />} />
}
