import { Pencil } from 'lucide-react'
import { useTranslations } from 'next-intl'
import { Button } from '@/components/ui/button'
import { PersonAvatar } from '@/shared/components/PersonAvatar'

interface ProfileSummaryCardProps {
  fullName: string
  email: string | undefined
  onEdit: () => void
}

/** Who you are (wireframe 09): avatar, name, the account email and "Editar mis datos". */
export function ProfileSummaryCard({ fullName, email, onEdit }: ProfileSummaryCardProps) {
  const t = useTranslations('profile')

  return (
    <section className="flex flex-col gap-4 rounded-xl bg-card p-6 shadow-card">
      <div className="flex items-center gap-4">
        <PersonAvatar fullName={fullName} size="xl" />
        <div className="min-w-0">
          <p className="truncate text-h2">{fullName}</p>
          {email !== undefined && <p className="truncate text-muted-foreground">{email}</p>}
        </div>
      </div>
      <Button variant="outline" className="w-full" onClick={onEdit}>
        <Pencil aria-hidden="true" />
        {t('editData')}
      </Button>
    </section>
  )
}
