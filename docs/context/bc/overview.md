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

None measured yet. BC-02 (document reading spike) adds the first rows: provider, model, accuracy per field and time per document type.
