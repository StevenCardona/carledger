import type { ObligationType } from '@/shared/models/monthFigures'

/** One rule in force of `GET /api/help/obligations` (api-reference, BC-07). */
export interface ObligationHelp {
  ruleId: string
  type: ObligationType
  jurisdictionLevel: 'National' | 'Department' | 'Municipality'
  jurisdictionName: string | null
  appliesTo: string | null
  help: string
  source: string
  sourceUrl: string | null
}

/** Every rule of one document, the national one first. */
export interface ObligationHelpGroup {
  type: ObligationType
  rules: ObligationHelp[]
}
