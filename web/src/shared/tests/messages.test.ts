import { readdirSync, readFileSync } from 'node:fs'
import { join } from 'node:path'
import { describe, expect, it } from 'vitest'
import messages from '../../../messages/es.json'

const sourceFolder = join(__dirname, '..', '..')

function listSourceFiles(folder: string): string[] {
  return readdirSync(folder, { withFileTypes: true }).flatMap((entry) => {
    const entryPath = join(folder, entry.name)
    if (entry.isDirectory()) {
      return listSourceFiles(entryPath)
    }
    if (/\.tsx?$/.test(entry.name) && !entry.name.endsWith('.test.ts')) {
      return [entryPath]
    }
    return []
  })
}

function hasMessage(key: string): boolean {
  let current: unknown = messages
  for (const part of key.split('.')) {
    if (typeof current !== 'object' || current === null || !(part in current)) {
      return false
    }
    current = (current as Record<string, unknown>)[part]
  }
  return typeof current === 'string'
}

/** Every literal `t('key')` of a file, prefixed with the namespace of its `useTranslations('ns')`, if any. */
function readUsedKeys(sourceFile: string): string[] {
  const source = readFileSync(sourceFile, 'utf8')
  const namespaceMatch = /(?:useTranslations|getTranslations)\('([\w.]+)'\)/.exec(source)
  const namespace = namespaceMatch?.[1]
  const keyMatches = [...source.matchAll(/\bt\('([\w.]+)'/g)]
  return keyMatches.map((keyMatch) => {
    if (namespace === undefined) {
      return keyMatch[1]
    }
    return `${namespace}.${keyMatch[1]}`
  })
}

describe('messages', () => {
  it('has every key the code uses', () => {
    const missingKeys = listSourceFiles(sourceFolder).flatMap((sourceFile) => {
      return readUsedKeys(sourceFile).filter((key) => {
        return !hasMessage(key)
      })
    })

    expect(missingKeys).toEqual([])
  })

  it('finds the keys it checks (the scan is not empty)', () => {
    const usedKeys = listSourceFiles(sourceFolder).flatMap(readUsedKeys)

    expect(usedKeys.length).toBeGreaterThan(10)
  })
})
