import { PersonDetailScreen } from '@/modules/people/screens/PersonDetailScreen'

interface PersonPageProps {
  params: Promise<{ id: string }>
}

export default async function PersonPage({ params }: PersonPageProps) {
  const { id } = await params

  return <PersonDetailScreen personId={id} />
}
