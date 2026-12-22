# BC-10 — Incomes & fixed quotas

| Field | Value |
| --- | --- |
| Status | Done |
| Branch | `spec/bc-10-incomes-and-fixed-quotas` |
| Depends on | BC-08, BC-09 |

## Goal

The user records one-off incomes and configures fixed quotas — what they are paid (daily delivery, weekly rent, monthly school route) and what they pay (rodamiento, loan, parking) — once; the app assumes each quota is paid and only exceptions are recorded, so "lo que te queda", "te deben" and "debes" are right.

## Scope

**In:**

- `POST/PUT/DELETE /api/vehicles/{id}/incomes` (type: producido, viaje o flete, alquiler, otro; amount; date or from–to; person or client; km; note).
- Fixed quotas: `POST/PUT /api/vehicles/{id}/fixed-quotas` (direction in/out, person/counterparty, concept for out, amount, frequency, days, from/to, optional total of quotas), pause, change amount from a date, end.
- Inactivating a person (BC-08) ends their fixed quotas; the debt stays visible until paid or written off.
- Exceptions: `POST /api/fixed-quotas/{id}/entries` (not paid, partial, not applicable, payment of debt, write-off) for a date or period.
- Rules (pure, unit-tested): expected quotas for a period, paid amount, balance, "quota N of M".
- `GET /api/vehicles/{id}/fixed-quotas` with balances; `GET /api/fixed-quotas/{id}/periods?from=&to=` (period-by-period history).
- Result by use for a month (KB §10: Ganancia / Pérdida / Costo neto) as a pure rule; BC-12 shows it on cards, the vehicle summary and the dashboard.
- Quota figures of a person (D-35): `GET /api/people/{id}/summary?month=` — delivered this month (amount and number of quotas), days met of the days due, owes today (amount and which days), delivered this year — and the "Entregas" history (week by week and events: paid, not paid, not charged, payment of debt, write-off) through `GET /api/fixed-quotas/{id}/periods`. `GET /api/people` items gain the current quota and balance.
- Suggested quota per modality (KB §7.3) in the vehicle-types catalog.
- History includes incomes and quota exceptions.
- `api-reference.md`.

**Out:** dashboard totals and vehicle figures (BC-12).

## Decisions (2026-12-21)

1. An amount change, a pause and a resume are entries of the quota (`AmountChange`, `Pause`, `Resume`, stored as text: no migration). `FixedQuota.Amount` keeps the starting amount; the amount of a period is the last change on or before it.
2. Due dates: daily = each applicable day; weekly and biweekly = every 7 or 14 days from the start date; monthly = the same day each month (the last day when the month is shorter). A quota is due on the first day of its period.
3. "Not paid" and "not applicable" accept from–to and create one entry per due date in the range. Forgiving without an amount forgives the whole balance on that date.
4. Frequency, applicable days and start date are not edited (they would change the past): end the quota and create another. The amount changes "from a date".
5. A new income takes the current main driver only for "producido" (`Takings`); other types take nobody unless given.
6. Deleting an exception recorded by mistake is not in this spec (follow-up).

## Tasks

- [ ] 1. One-off incomes
- [ ] 2. Fixed quota entity use cases
- [ ] 3. Quota rules with tests (daily Mon–Sat, weekly, biweekly, monthly; pauses; amount change; partial; payment of debt; write-off; total reached)
- [ ] 4. Balances and periods endpoints
- [ ] 5. Monthly result by use
- [ ] 6. Tests + api-reference

## Acceptance criteria

- [x] AC1 — Daily quota $90.000 Mon–Sat from the 1st; on the 10th, with one "not paid" and one "not applicable" → paid = 6 × 90.000 and balance = 90.000 (test with a fixed calendar)
- [x] AC2 — A monthly out quota (rodamiento $250.000) counts as an expense each month without any entry
- [x] AC3 — Changing the amount from a date keeps earlier periods at the old amount
- [x] AC4 — Monthly result for a taxi shows Ganancia; for a personal car with a loan income shows Costo neto
- [x] AC5 — Build 0 warnings, tests green, api-reference updated

## Follow-ups

- Deleting a quota exception recorded by mistake (decision 6): not built; today a wrong "not paid" is offset with a debt payment or forgiveness.
- The monthly result (Ganancia / Pérdida / Costo neto) is a tested pure rule (`CalculateMonthlyResult`); no endpoint shows it until the dashboard (BC-12).
- The people list shows one current quota (the oldest that has not ended); a person paying two quotas at once only shows the first, while `quotaBalance` adds them all.

## Close-out

Done on 2026-12-21 on `spec/bc-10-incomes-and-fixed-quotas`.

- **Built:** incomes (create, edit, delete; "producido" takes the main driver; km → odometer reading); fixed quotas in and out with the rule `CalculateQuotaStanding` (due dates per frequency, exceptions, amount changes and pauses as entries, partial payments, debt payments and forgiveness oldest first, total quotas); quota periods; person summary (D-35); people list with the current quota and balance; inactivating a person ends their quotas; history with incomes and quota exceptions, and month totals that count the assumed quotas; suggested quota per modality in the catalog. No migration: the new entry types are stored as text.
- **AC1:** `QuotaRulesTests.DailyMondayToSaturday_OnThe10th_WithOneNotPaidAndOneNotApplicable_Paid6AndOwes1` (November 2026, fixed calendar) and, against the API, a daily quota with one not paid and one not applicable owes 90.000 for one day.
- **AC2:** `MonthlyOutgoingQuota_CountsAsPaidEachMonth_WithoutAnyEntry` and, against the API, the month of the history shows `spent` 250.000 for an outgoing monthly quota with no entry.
- **AC3:** `AmountChangedFromADate_KeepsEarlierPeriodsAtTheOldAmount` and, against the API, the amount changed to 100.000 from today keeps the starting 90.000 and the 90.000 debt.
- **AC4:** `MonthlyResult_TaxiShowsProfitOrLoss_PersonalCarWithIncomeShowsNetCost`.
- **AC5:** Release build with 0 warnings; 258 tests green; no vulnerable packages; `api-reference.md` updated.
- **End-to-end:** `backend/scripts/check-quotas.mjs` 25/25 against the API (port 5347) with the real registration card; `check-movements.mjs` 16/16 and `check-people.mjs` passed again.

