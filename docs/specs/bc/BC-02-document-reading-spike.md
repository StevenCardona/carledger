# BC-02 — Document reading spike

| Field | Value |
| --- | --- |
| Status | Draft |
| Branch | `spec/bc-02-document-reading-spike` |
| Depends on | BC-01 |

## Goal

Know, with numbers, which provider and model reads the three Colombian documents of KB §5 well enough: the *licencia de tránsito* (tarjeta de propiedad), the *cédula de ciudadanía* and the *licencia de conducción*, front and back, from a photo or a PDF. The registration card blocks vehicle creation until the form matches (KB §5.2), so this spike also decides **which fields are reliable enough to be in the must-match list**. Choose the default before building features on it.

## Scope

**In:**

- `IAiProvider` with LM-Kit (local vision model), OpenAI and Anthropic, chosen in `appsettings.json` (PrepWise pattern: `AiJson` with schema validation and retries).
- Prompt in `prompts.json`.
- A console or test harness that runs a set of documents (photos and PDFs) through each provider; PDF pages rendered to images.
- Per-field accuracy against hand-written expected values (fields of KB §5.3).
- Time and cost per document.
- A results table in this spec and in `bc/overview.md` → Known limits.

**Out:**

- The HTTP endpoint → BC-06.
- Storing images.

## Decisions

- The document images are personal data: they stay out of the repo. Only the expected-values file without owner data, and the harness, are versioned.

## Tasks

To refine with the user before it starts. Needs 10–20 real registration cards, 5–10 cédulas (old yellow and new digital) and 5–10 driving licences (old and new formats, car and moto, good and bad light, some PDFs).

## Acceptance criteria

- [ ] AC1 — Results table per provider/model: accuracy per field, average time, cost, per document type.
- [ ] AC2 — Default provider and model written in `decisions.md`.
- [ ] AC3 — The harness can be re-run with one command.
- [ ] AC4 — Must-match field list for the registration card proposed (fields read correctly in ≥ 98 % of the test set `[threshold to agree]`).

## Follow-ups

## Close-out
