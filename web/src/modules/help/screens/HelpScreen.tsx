'use client'

import { useTranslations } from 'next-intl'
import { DocumentsHelpCard } from '../components/DocumentsHelpCard'
import { HelpItem } from '../components/HelpItem'
import { faqItems } from '../constants/faqItems'

/** Ayuda (wireframe 10): frequent questions and what each document is; no title block, search or guide (D-30). */
export function HelpScreen() {
  const t = useTranslations('help')

  return (
    <>
      <h1 className="sr-only">{t('title')}</h1>
      <div className="grid items-start gap-4 lg:grid-cols-[minmax(0,1fr)_380px]">
        <section className="rounded-2xl bg-card p-4 shadow-card sm:p-5">
          <h2 className="mb-2 text-h3">{t('faqTitle')}</h2>
          {faqItems.map((item, itemIndex) => {
            return (
              <HelpItem
                key={item.key}
                category={item.category}
                question={t(`faq.${item.key}.question`)}
                isOpen={itemIndex === 0}
              >
                <p>{t(`faq.${item.key}.answer`)}</p>
              </HelpItem>
            )
          })}
        </section>
        <DocumentsHelpCard />
      </div>
    </>
  )
}
