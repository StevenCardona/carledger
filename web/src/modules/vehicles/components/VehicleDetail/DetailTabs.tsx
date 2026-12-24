'use client'

import { useTranslations } from 'next-intl'
import { cn } from '@/lib/utils'

export type DetailTab = 'summary' | 'history' | 'quotas' | 'maintenance' | 'documents'

const detailTabs: DetailTab[] = ['summary', 'history', 'quotas', 'maintenance', 'documents']

interface DetailTabsProps {
  activeTab: DetailTab
  onChange: (tab: DetailTab) => void
}

/** Resumen · Historial · Cuotas · Mantenimiento · Documentos: no reload and no scroll jump. */
export function DetailTabs({ activeTab, onChange }: DetailTabsProps) {
  const t = useTranslations('vehicleDetail.tabs')

  return (
    <div role="tablist" aria-label={t('label')} className="flex gap-6 overflow-x-auto border-b">
      {detailTabs.map((tab) => {
        const isActive = tab === activeTab
        return (
          <button
            key={tab}
            type="button"
            role="tab"
            id={`vehicle-tab-${tab}`}
            aria-selected={isActive}
            aria-controls={`vehicle-panel-${tab}`}
            onClick={() => {
              onChange(tab)
            }}
            className={cn(
              '-mb-px min-h-11 shrink-0 border-b-2 px-1 font-semibold whitespace-nowrap outline-none focus-visible:ring-3 focus-visible:ring-ring/50',
              isActive ? 'border-primary text-primary' : 'border-transparent text-muted-foreground hover:text-primary',
            )}
          >
            {t(tab)}
          </button>
        )
      })}
    </div>
  )
}
