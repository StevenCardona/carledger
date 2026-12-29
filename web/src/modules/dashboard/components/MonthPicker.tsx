'use client'

import { ChevronDown, ChevronLeft, ChevronRight } from 'lucide-react'
import { useTranslations } from 'next-intl'
import { useState } from 'react'
import { Popover, PopoverContent, PopoverTrigger } from '@/components/ui/popover'
import { cn } from '@/lib/utils'
import { formatMonthYear } from '@/shared/utils/formatMonthYear'
import { groupMonthsByYear } from '../utils/groupMonthsByYear'
import type { MonthOption } from '../utils/readMonthOptions'

interface MonthPickerProps {
  /** `yyyy-MM`. */
  value: string
  /** Newest first. */
  options: MonthOption[]
  onChange: (month: string) => void
}

const arrowClassName =
  'flex size-11 items-center justify-center rounded-full outline-none hover:bg-primary-foreground/15 focus-visible:ring-3 focus-visible:ring-primary-foreground/50 disabled:pointer-events-none disabled:opacity-40'

/** "‹ Diciembre 2026 ›" on the banner of Inicio: arrows for the next month, the name opens every month at once. */
export function MonthPicker({ value, options, onChange }: MonthPickerProps) {
  const t = useTranslations('home.month')
  const [isOpen, setIsOpen] = useState(false)
  const selectedIndex = options.findIndex((option) => {
    return option.value === value
  })
  const selected = options[selectedIndex]
  const previousMonth = options[selectedIndex + 1]
  const nextMonth = options[selectedIndex - 1]
  const years = groupMonthsByYear(options)

  return (
    <div
      role="group"
      aria-label={t('label')}
      className="flex items-center rounded-full border border-primary-foreground/40 bg-primary-foreground/15"
    >
      <button
        type="button"
        aria-label={t('previous')}
        disabled={previousMonth === undefined}
        onClick={() => {
          onChange(previousMonth.value)
        }}
        className={arrowClassName}
      >
        <ChevronLeft className="size-5" aria-hidden="true" />
      </button>
      <Popover open={isOpen} onOpenChange={setIsOpen}>
        <PopoverTrigger className="flex min-h-11 min-w-40 items-center justify-center gap-1.5 rounded-full px-2 font-semibold outline-none focus-visible:ring-3 focus-visible:ring-primary-foreground/50">
          <span aria-live="polite">{formatMonthYear(selected.year, selected.month)}</span>
          <ChevronDown className={cn('size-4 transition-transform', isOpen && 'rotate-180')} aria-hidden="true" />
        </PopoverTrigger>
        <PopoverContent className="w-72" aria-label={t('label')}>
          <div className="flex flex-col gap-3">
            {years.map((yearGroup) => {
              return (
                <div key={yearGroup.year}>
                  <div className="mb-1.5 text-caption font-semibold text-muted-foreground">{yearGroup.year}</div>
                  <div className="grid grid-cols-3 gap-1.5">
                    {yearGroup.months.map((option) => {
                      const isSelected = option.value === value
                      const monthName = formatMonthYear(option.year, option.month).split(' ')[0]
                      return (
                        <button
                          key={option.value}
                          type="button"
                          aria-label={formatMonthYear(option.year, option.month)}
                          aria-pressed={isSelected}
                          onClick={() => {
                            onChange(option.value)
                            setIsOpen(false)
                          }}
                          className={cn(
                            'min-h-11 rounded-lg text-caption font-semibold outline-none focus-visible:ring-3 focus-visible:ring-ring/50',
                            isSelected && 'bg-primary text-primary-foreground',
                            !isSelected && 'hover:bg-accent',
                          )}
                        >
                          {monthName.slice(0, 3)}
                        </button>
                      )
                    })}
                  </div>
                </div>
              )
            })}
          </div>
        </PopoverContent>
      </Popover>
      <button
        type="button"
        aria-label={t('next')}
        disabled={nextMonth === undefined}
        onClick={() => {
          onChange(nextMonth.value)
        }}
        className={arrowClassName}
      >
        <ChevronRight className="size-5" aria-hidden="true" />
      </button>
    </div>
  )
}
