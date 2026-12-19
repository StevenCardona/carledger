# Specs

What to build, in order. **One spec = one branch = one merge into `dev`.** Process: [`../../AGENTS.md`](../../AGENTS.md) §5.

| Phase | Index | Context |
| --- | --- | --- |
| Backend core | [`bc/`](./bc/README.md) | [`../context/bc/`](../context/bc/overview.md) |
| Frontend | [`frontend/`](./frontend/README.md) | [`../context/frontend/`](../context/frontend/overview.md) |

New spec → copy [`_template.md`](./_template.md), name it `<PHASE>-<NN>-<slug>.md`, add it to the phase index.

## Global order

Risk first: the document reading (BC-02) and the screens (FE-00) are validated before the features that depend on them. Each backend spec is followed by the frontend that uses it, so every merge can be seen working in the browser.

```text
BC-01 ─► BC-02 (spike) ─► FE-00 (wireframes) ─► BC-03 ─► BC-04 ─► FE-01 ─► FE-02
      ─► BC-05 ─► BC-06 ─► FE-03 ─► FE-04 ─► BC-07 ─► FE-05 ─► BC-08 ─► FE-06
      ─► BC-09 ─► BC-10 ─► FE-07 ─► BC-11 ─► FE-08 ─► BC-12 ─► FE-09 ─► BC-13 ─► FE-10 ─► BC-14
```

The order may change only with the user's OK.

## Sizing rule

- **One verifiable outcome** a human can check (run, call, see) in one sitting.
- Roughly **1–3 working sessions** and **one reviewable merge**.
- Do **not** mix a new technical risk (spike, new external system) with lots of feature work — risk first.
- Too big? Split by outcome, not by layer. Too small? It is a task inside a spec.

## Definition of Ready

A spec moves from `Draft` to `Ready` only when, together with the user:

- [ ] Goal, Scope In/Out and acceptance criteria are written and each criterion says how it is verified
- [ ] Every domain fact it uses is in the KB (no `[por confirmar]` it depends on)
- [ ] For frontend specs: its FE-00 wireframes are approved
- [ ] Nothing in it was not asked for (golden rule)

Every spec already has a file with goal, scope, tasks and acceptance criteria as a `Draft`; it is refined with the user and set to `Ready` right before it starts.
