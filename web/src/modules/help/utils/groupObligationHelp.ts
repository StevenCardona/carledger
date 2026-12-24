import type { ObligationHelp, ObligationHelpGroup } from '../models/obligationHelp'

const levelOrder = { National: 0, Department: 1, Municipality: 2 }

/** One entry per document in the order the API gives them; inside, national first, then by place. */
export function groupObligationHelp(rules: ObligationHelp[]): ObligationHelpGroup[] {
  const groups: ObligationHelpGroup[] = []
  for (const rule of rules) {
    const group = groups.find((candidateGroup) => {
      return candidateGroup.type === rule.type
    })
    if (group === undefined) {
      groups.push({ type: rule.type, rules: [rule] })
    } else {
      group.rules.push(rule)
    }
  }
  for (const group of groups) {
    group.rules.sort((first, second) => {
      const levelDifference = levelOrder[first.jurisdictionLevel] - levelOrder[second.jurisdictionLevel]
      if (levelDifference !== 0) {
        return levelDifference
      }
      return (first.jurisdictionName ?? '').localeCompare(second.jurisdictionName ?? '', 'es')
    })
  }
  return groups
}
