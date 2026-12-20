# BC — Overview

Backend core of CarLedger: an ASP.NET Core (.NET 10) API on PostgreSQL (Neon) that owns every business rule, every legal calculation and every AI call. The frontend only shows what this API returns.

Domain truth: [`../knowledge-base/carledger.md`](../knowledge-base/carledger.md) · How it is built: [`architecture.md`](architecture.md) · Contract: [`api-reference.md`](api-reference.md) · Security: [`security.md`](security.md) · Specs and status: [`../../specs/bc/README.md`](../../specs/bc/README.md)

---

## What it will do (v1)

| Area | Can |
| --- | --- |
| Profile | Account created from the Clerk token; onboarding (name, alert lead days, consent); the user's cédula |
| Catalog | DIVIPOLA, vehicle classes, makes and models, expense concepts, maintenance types |
| Vehicles | Create only with a registration card that matches the form (AI reading + verification), type and modality, edit what is editable (card data only through a new card), photos, sell or remove, card history, odometer readings, informative value estimate |
| Legal | Obligations per vehicle from versioned rules by type, service, modality and city of registration; due dates; legal monthly cost; pico y placa |
| Movements | Fuel logs, expenses, one-off incomes, fixed quotas in and out with exceptions and balances |
| Maintenance | Records with workshop, items, cost, duration; plan per vehicle; projections by km/day; workshop comparison |
| People | Drivers and helpers; optional ID card or licence read with AI; "Cliente ocasional"; assignments with history; licence alerts |
| Dashboard | Month summary, trend and expenses by category; figures per vehicle (cards and summary); who owes you and what you owe; "Pendientes" (upcoming); one tip |

## Out of scope

See KB §17 and [`../future/README.md`](../future/README.md).

## Known limits

Measured in BC-02 (2026-12-20) on a very small set: 1 registration card (motorbike, front + back photos) and 2 cédulas (PDF, a 2022 one and an old format). No driving licence yet.

| Provider · model | Document | Fields correct | Seconds per document |
| --- | --- | --- | --- |
| LM-Kit · qwen3-vl:2b (1.4 GB, all on the 4 GB GPU) | Registration card | 21/21 | 7 |
| LM-Kit · qwen3-vl:2b | Cédula | 8/8 | 3 |
| LM-Kit · qwen3-vl:4b (14 layers on GPU, rest on CPU) | Registration card | 21/21 | 68 |
| LM-Kit · qwen3-vl:4b | Cédula | 8/8 | 18 |
| OpenAI · gpt-4o, Anthropic · claude-sonnet-5-5 | — | not measured: the accounts have no credit (the connection works) | — |

100 % on three documents is a first signal, not a guarantee: more cards (cars, taxis, trucks, bad light), driving licences and credit for the cloud providers are needed to confirm it (BC-02 follow-ups). Re-run: `dotnet run --project backend/tools/CarLedger.AiEvaluation`.
