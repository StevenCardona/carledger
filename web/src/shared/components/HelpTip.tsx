'use client'

import { Info } from 'lucide-react'
import { useTranslations } from 'next-intl'
import { useState } from 'react'
import { Popover, PopoverContent, PopoverTrigger } from '@/components/ui/popover'

interface HelpTipProps {
  /** 1–2 plain sentences (KB §16.1). Never legal advice. */
  text: string
  /** What the tip explains, for screen readers: "¿Qué es esto? Técnico-mecánica". */
  topic: string
}

/**
 * The ⓘ next to a word or figure that may confuse (KB §16.1, DESIGN §6.9).
 * Opens on mouse hover, keyboard focus and tap; the icon is small but its touch area is 44px.
 */
export function HelpTip({ text, topic }: HelpTipProps) {
  const t = useTranslations('common')
  const [isOpen, setIsOpen] = useState(false)

  const open = () => {
    setIsOpen(true)
  }

  const close = () => {
    setIsOpen(false)
  }

  return (
    <Popover open={isOpen} onOpenChange={setIsOpen}>
      <PopoverTrigger
        className="relative inline-flex size-5 items-center justify-center rounded-full align-middle text-muted-foreground outline-none before:absolute before:-inset-3 before:content-[''] hover:text-primary focus-visible:text-primary focus-visible:ring-3 focus-visible:ring-ring/50"
        aria-label={`${t('helpTip')} ${topic}`}
        onMouseEnter={open}
        onMouseLeave={close}
        onFocus={open}
        onBlur={close}
        onClick={(event) => {
          // A tap focuses (opens) and then clicks: stop Radix from toggling it closed again.
          event.preventDefault()
          open()
        }}
      >
        <Info className="size-[18px]" aria-hidden="true" />
      </PopoverTrigger>
      <PopoverContent
        side="top"
        className="w-64 border-none bg-sidebar p-3 text-caption text-sidebar-accent-foreground"
        onOpenAutoFocus={(event) => {
          // Focus stays on the ⓘ, so a keyboard user can move on with Tab.
          event.preventDefault()
        }}
      >
        {text}
      </PopoverContent>
    </Popover>
  )
}
