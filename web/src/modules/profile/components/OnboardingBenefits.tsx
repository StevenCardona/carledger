import { CalendarClock, Camera, TrendingUp } from 'lucide-react'
import Image from 'next/image'
import { useTranslations } from 'next-intl'

const benefits = [
  { icon: Camera, titleKey: 'benefitPhotoTitle', textKey: 'benefitPhotoText' },
  { icon: CalendarClock, titleKey: 'benefitDueTitle', textKey: 'benefitDueText' },
  { icon: TrendingUp, titleKey: 'benefitMoneyTitle', textKey: 'benefitMoneyText' },
] as const

/** Left side of onboarding on a computer (wireframe 02): what the app will do for them. */
export function OnboardingBenefits() {
  const t = useTranslations()

  return (
    <aside className="hidden flex-1 flex-col justify-start gap-10 bg-linear-160 from-info-soft to-background px-10 pt-[10vh] pb-8 desktop:flex">
      <Image src="/logo-wordmark.png" alt={t('app.name')} width={240} height={53} priority />
      <h2 className="max-w-[22ch] text-h2">{t('onboarding.benefitsTitle')}</h2>
      <ul className="flex max-w-md flex-col gap-5">
        {benefits.map((benefit) => {
          const Icon = benefit.icon
          return (
            <li key={benefit.titleKey} className="flex gap-3 rounded-xl bg-card p-4 shadow-card">
              <span className="flex size-10 shrink-0 items-center justify-center rounded-lg bg-primary-soft text-primary">
                <Icon className="size-5" aria-hidden="true" />
              </span>
              <div className="flex flex-col">
                <strong>{t(`onboarding.${benefit.titleKey}`)}</strong>
                <span className="text-muted-foreground">{t(`onboarding.${benefit.textKey}`)}</span>
              </div>
            </li>
          )
        })}
      </ul>
    </aside>
  )
}
