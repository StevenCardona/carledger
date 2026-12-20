# BC-02 — Document reading spike

| Field | Value |
| --- | --- |
| Status | In progress |
| Branch | `spec/bc-02-document-reading-spike` |
| Depends on | BC-01 |

## Goal

Know, with numbers, which provider and model reads the Colombian documents of KB §5 well enough: the *licencia de tránsito* (tarjeta de propiedad), the *cédula de ciudadanía* and the *licencia de conducción*, front and back, from a photo or a PDF. The registration card blocks vehicle creation until the form matches (KB §5.2), so this spike also decides **which fields are reliable enough to be in the must-match list**. Choose the default before building features on it.

## Scope

**In:**

- `IAiProvider` with LM-Kit (local vision model), OpenAI and Anthropic, chosen in `appsettings.json` (PrepWise pattern: `AiJson` with schema validation and retries), extended to send images.
- Prompts in `prompts.json`; output records and JSON schemas for the three operations (`ReadRegistrationCard`, `ReadIdentityCard`, `ReadDrivingLicence`).
- PDF pages rendered to images before the call.
- A console harness (`backend/tools/CarLedger.AiEvaluation`) that runs a folder of documents through each provider and compares with hand-written expected values (fields of KB §5.4), re-runnable with one command.
- Time per document, cost where the provider reports usage.
- A results table in this spec and in `bc/overview.md` → Known limits.

**Out:**

- The HTTP endpoint → BC-05.
- Storing images.

## Decisions

- The document images and the expected-values file are personal data: they live in `docs/documents/` (gitignored). The repo versions the harness and an example expected-values file with made-up data.
- Test set available on 2026-12-20 (user's only documents): 1 registration card (front + back photos, a motorbike), 2 cédulas as PDF (a 2022 one and an old-format one). **No driving licence**: `ReadDrivingLicence` is built but not measured. A tiny set gives a first signal, not a final choice; the user will add more documents later.
- API keys: copied from PrepWise's `.env` to `Ai__OpenAi__ApiKey` and `Ai__Anthropic__ApiKey` in this repo's `.env`. Neither account has credit today, so the cloud providers are verified only by the connection (the provider answers with a billing error). Numbers for them are a follow-up.

## Tasks

- [ ] 1. `IAiProvider`, settings, `AiJsonRequest` with images, and the three providers (LM-Kit, OpenAI, Anthropic) in `CarLedger.Infrastructure/Ai/`.
- [ ] 2. `AiJson` (parse, validate, retries) in Application; `prompts.json`; outputs and schemas of the three operations.
- [ ] 3. PDF → images.
- [ ] 4. Harness project, expected-values format (+ example file), one-command run.
- [ ] 5. Run on the available documents; results table; default provider and model in `decisions.md`; must-match list proposal; Known limits in `overview.md`.

## Acceptance criteria

- [ ] AC1 — Results table per provider/model: accuracy per field, average time, cost, per document type (only for what could be measured; the rest listed as pending).
- [ ] AC2 — Default provider and model written in `decisions.md` (provisional if only LM-Kit could be measured).
- [ ] AC3 — The harness can be re-run with one command.
- [ ] AC4 — Must-match field list for the registration card proposed (fields read correctly in ≥ 98 % of the test set `[threshold to agree]`); with so few documents, marked as provisional.
- [ ] AC5 — OpenAI and Anthropic providers connect and return the provider's own error (no credit) instead of failing in our code.

## Follow-ups

- More documents (driving licences, more cards: cars, taxis, trucks, bad light) and credit on the cloud accounts, to rerun the harness and confirm the choice.

## Close-out
