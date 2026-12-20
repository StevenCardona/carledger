# BC-02 — Document reading spike

| Field | Value |
| --- | --- |
| Status | Done |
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
- Time per document. Cost per document is pending: the cloud accounts have no credit, and the local model is free.
- A results table in this spec and in `bc/overview.md` → Known limits.

**Out:**

- The HTTP endpoint → BC-05.
- Storing images.

## Decisions

- The document images and the expected-values file are personal data: they live in `docs/documents/` (gitignored). The repo versions the harness and an example expected-values file with made-up data.
- Test set available on 2026-12-20 (user's only documents): 1 registration card (front + back photos, a motorbike), 2 cédulas as PDF (a 2022 one and an old-format one). **No driving licence**: `ReadDrivingLicence` is built but not measured. A tiny set gives a first signal, not a final choice; the user will add more documents later.
- API keys: copied from PrepWise's `.env` to `Ai__OpenAi__ApiKey` and `Ai__Anthropic__ApiKey` in this repo's `.env`. Neither account has credit today, so the cloud providers are verified only by the connection (the provider answers with a billing error). Numbers for them are a follow-up.

## Tasks

- [x] 1. `IAiProvider`, settings, `AiJsonRequest` with images, and the three providers (LM-Kit, OpenAI, Anthropic) in `CarLedger.Infrastructure/Ai/`.
- [x] 2. `AiJson` (parse, validate, retries) in Application; `prompts.json`; outputs and schemas of the three operations.
- [x] 3. PDF → images.
- [x] 4. Harness project, expected-values format (+ example file), one-command run.
- [x] 5. Run on the available documents; results table; default provider and model in `decisions.md`; must-match list proposal; Known limits in `overview.md`.

## Acceptance criteria

- [x] AC1 — Results table per provider/model: accuracy per field, average time, cost, per document type (only for what could be measured; the rest listed as pending).
- [x] AC2 — Default provider and model written in `decisions.md` (provisional if only LM-Kit could be measured).
- [x] AC3 — The harness can be re-run with one command.
- [x] AC4 — Must-match field list for the registration card proposed (fields read correctly in ≥ 98 % of the test set `[threshold to agree]`); with so few documents, marked as provisional.
- [x] AC5 — OpenAI and Anthropic providers connect and return the provider's own error (no credit) instead of failing in our code.

## Follow-ups

- KB §13 says each field comes with a confidence. The schema returns plain values instead: a small model's self-reported confidence is not reliable, and the measured accuracy per field (this harness) is what decides the must-match list. Proposal: edit KB §13 and §5.4 accordingly (needs the user's OK).
- More documents (driving licences, more cards: cars, taxis, trucks, bad light) and credit on the cloud accounts, to rerun the harness and confirm the choice.

## Close-out

Test set: 1 registration card (motorbike, front + back photos) and 2 cédulas as PDF (2022 and old format). No driving licence: `ReadDrivingLicence` is built and unit-tested through `AiJson`, not measured.

| Provider · model | Document | Fields correct | Seconds per document |
| --- | --- | --- | --- |
| LM-Kit · qwen3-vl:2b | Registration card | 21/21 | 7 |
| LM-Kit · qwen3-vl:2b | Cédula | 8/8 | 3 |
| LM-Kit · qwen3-vl:4b (14 GPU layers) | Registration card | 21/21 | 68 |
| LM-Kit · qwen3-vl:4b (14 GPU layers) | Cédula | 8/8 | 18 |
| OpenAI · gpt-4o | — | not measured: HTTP 429 `insufficient_quota` | — |
| Anthropic · claude-sonnet-5-5 | — | not measured: HTTP 400 credit balance too low | — |

- AC1: table above (the cloud rows stay pending until the accounts have credit; cost per document too).
- AC2: D-36 — LM-Kit with `qwen3-vl:2b`, provisional. The 4B model is as accurate but 10× slower because it does not fit the 4 GB GPU.
- AC3: `dotnet run --project backend/tools/CarLedger.AiEvaluation` (options in `backend/README.md`). A negative control with deliberately wrong expected values was flagged as wrong, so the 100 % is not a harness artefact.
- AC4 (provisional): all 21 card fields were read correctly, so the KB §5.2 list stands: plate, class, service, brand, line, model, and displacement and fuel when legible; owner name and document for the owner check. With one card the 98 % threshold cannot be shown; confirm with more cards. Fields printed as asterisks (serial number) came back empty, as the prompt asks.
- AC5: both cloud providers connect with the PrepWise keys and answer with their own billing error; `AiJson` turns it into `ai.unavailable` (Busy).
- Verified: `dotnet build` 0 warnings, `dotnet test` 16 passed (4 new `AiJson` tests), no vulnerable packages.
- Keys: copied from PrepWise's `.env` (commented lines) to `Ai__OpenAi__ApiKey` and `Ai__Anthropic__ApiKey` in this repo's `.env` (gitignored). `docs/documents/` is gitignored too.
