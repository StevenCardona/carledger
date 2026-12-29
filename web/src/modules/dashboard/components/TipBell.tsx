'use client'

import { Bell, Lightbulb } from 'lucide-react'
import { useTranslations } from 'next-intl'
import { useState } from 'react'
import { Button } from '@/components/ui/button'
import { Popover, PopoverContent, PopoverTrigger } from '@/components/ui/popover'
import { formatCop } from '@/shared/utils/formatCop'
import { formatDate } from '@/shared/utils/formatDate'
import { shortenName } from '@/shared/utils/shortenName'
import { useDismissTip } from '../hooks/useDismissTip'
import type { Tip } from '../models/tip'

interface TipBellProps {
  tip: Tip
}

/** The bell beside the greeting (D-44): its red dot says there is a tip; "Entendido" dismisses it for good. */
export function TipBell({ tip }: TipBellProps) {
  const t = useTranslations('home.tip')
  const dismissMutation = useDismissTip()
  const [isOpen, setIsOpen] = useState(false)
  const values = {
    name: shortenName(tip.personName ?? ''),
    amount: tip.amount === null ? '' : formatCop(tip.amount),
    vehicle: tip.lineName ?? '',
    plate: tip.plate ?? '',
    date: tip.dueDate === null ? '' : formatDate(tip.dueDate),
  }
  const texts = {
    QuotaOverdue: t('QuotaOverdue', values),
    SoatSoon: t('SoatSoon', values),
    SecondFullTank: t('SecondFullTank', values),
    NotInUserName: t('NotInUserName', values),
  }

  return (
    <Popover open={isOpen} onOpenChange={setIsOpen}>
      <PopoverTrigger
        aria-label={t('open')}
        className="relative flex size-11 shrink-0 items-center justify-center rounded-full bg-primary-foreground/15 text-primary-foreground transition-colors outline-none hover:bg-primary-foreground/25 focus-visible:ring-3 focus-visible:ring-primary-foreground/60"
      >
        <Bell className="size-5" aria-hidden="true" />
        <span
          className="absolute top-2 right-2.5 size-2.5 rounded-full bg-destructive ring-2 ring-primary-foreground"
          aria-hidden="true"
        />
      </PopoverTrigger>
      <PopoverContent align="start" className="flex w-80 max-w-[calc(100vw-2rem)] flex-col gap-3">
        <strong className="flex items-center gap-2">
          <Lightbulb className="size-5 text-warning-text" aria-hidden="true" />
          {t('title')}
        </strong>
        <p>{texts[tip.kind]}</p>
        <Button
          type="button"
          variant="outline"
          size="sm"
          className="self-end"
          onClick={() => {
            setIsOpen(false)
            dismissMutation.mutate(tip.key)
          }}
        >
          {t('dismiss')}
        </Button>
      </PopoverContent>
    </Popover>
  )
}
