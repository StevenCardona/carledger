# CLAUDE.md

@AGENTS.md

## Claude Code specifics

- **Golden rule first (AGENTS.md §1):** simple, clean, professional. Never add files, abstractions, packages or features that were not asked for — propose them instead.
- When starting a spec: read AGENTS.md §3, then show a short plan (tasks + files to create) and wait for the user's OK.
- Before merging into `dev`: show what was done and the acceptance evidence, and ask.
- Reply to the user in Spanish; code, specs, commits and docs in English (the KB stays in Spanish).
- Verify against the running API, not only tests: run it in the background (`--no-launch-profile`, see `docs/context/bc/workflow.md`), stop it before building. Throwaway scripts go in the scratchpad; reusable checks (end-to-end, rule fixtures) go in the repo.
- Scripts read credentials from `.env`; never print, echo or commit them (including `Ai__ApiKey` and Clerk keys).
- The legacy first build exists only in git history (`6d64548`). Read it there only to port what a spec lists; never copy it as is.
- Legal facts: never state a tariff or period as fact unless it is verified in `colombia-normativa.md`; otherwise mark `[por confirmar]`.
- Code style and structure: follow `docs/context/coding-guidelines.md` on every change (no one-liners, glossary names, one type per file, module layout). If a case is not covered, propose the rule and add it there once the user agrees.
