# BC — Workflow

Backend specifics. General process (branches, Definition of Done, golden rule) lives in [`AGENTS.md`](../../../AGENTS.md); how code is written and where it goes in [`../coding-guidelines.md`](../coding-guidelines.md) — not repeated here.

---

## Adding a use case and its endpoint

1. **Use case** — `CarLedger.Application/<Context>/UseCases/<Name>/<Name>UseCase.cs`, plus `<Name>Input.cs` / `<Name>Output.cs` only when needed. Receives `actorId`, returns `Result` / `Result<T>` with stable error codes (`context.reason`) and a Spanish `detail`. Register it in `Application/DependencyInjection.cs`.
2. **Rules** — pure calculations and legal resolution in `Application/<Context>/Rules/` with unit tests.
3. **Endpoint** — a method in `CarLedger.WebApi/<Context>/<Context>Controller.cs`: verb + route, `/// <summary>` (shown in Swagger), `[AllowAnonymous]` only with a reason. Calls the use case with `CurrentUserId`, keeps the result in a variable, returns `FromResult(result)` — never one line ([`../coding-guidelines.md`](../coding-guidelines.md) §1.1).
4. **Security** — check [`security.md`](security.md): AI or upload route → rate-limit policy and body limit; never log personal data.
5. **AI work** — through `IAiProvider`; prompt in `prompts.json`; output record + JSON schema owned by the use case.
6. **Tests** — `tests/CarLedger.Tests/<Context>/` (InMemory `TestDb`, `FakeAiProvider`, rule fixtures from `Shared/`).
7. **Contract** — update [`api-reference.md`](api-reference.md); try it in Swagger.

## Adding or changing a legal rule

A person or an AI agent can do this; the user never edits rules.

1. Verify the value in the official source; update [`colombia-normativa.md`](../knowledge-base/colombia-normativa.md) (remove `[por confirmar]` only with a source).
2. Edit the JSON in `WebApi/rules/` (`national.json`, `departments/<DANE>.json`, `municipalities/<DANE>.json`; `rules/schema/legal-rules.schema.json` describes the fields): close the old rule with `validTo` and add a new one with `validFrom`, `source` and `verifiedOn`. Never change the value of a rule that was already in force (KB §6.4). Inside one file the first matching rule wins, so specific rules go first; a wrong file stops the API at startup with the file and field to fix.
3. Add or update the fixture test for that city (`tests/CarLedger.Tests/Legal/ResolveLegalRulesTests.cs`); `dotnet test` green; `node backend/scripts/check-legal.mjs` against the running API.
4. Commit on a branch, get the user's OK, deploy (restart). No migration is needed.

Yearly checklist (December–January). Today's files hold only what is verified (BC-07); each line says what to load once the official source confirms it:

- SOAT circular of the Superfinanciera → `annualAmount` per category in `national.json` (`national.soat`).
- SMMLV / SMDLV / UVT of the year → create `reference-values.json` (not created yet; amounts are plain COP until then).
- RTM: tariff caps → `annualAmount`; transition for private vehicles registered before 2023-05-19 (`national.rtm.private` gives them no first date).
- Vehicle tax: base resolution, tariffs and the calendars of Bogotá, Antioquia, Valle del Cauca and Atlántico → `departments/11.json`, `05.json`, `76.json`, `08.json` (none exist yet).
- Bogotá semaforización value (`bogota.traffic-lights`) and Medellín circulation tax tariff (`medellin.circulation-tax`); whether Cali and Barranquilla charge either.
- Operation card period for modalities other than taxi (`national.operation-card`); preventive review interval (`national.preventive-review`); taxi useful life per city.
- Pico y placa of the 4 cities: no rule format exists yet; `restrictions/today` answers "no rule" until the first official decree is loaded (BC-07 follow-up).

## Practical tips

- Run: `dotnet run --project backend/src/CarLedger.WebApi` (opens Swagger). From scripts: `--no-launch-profile` with `ASPNETCORE_ENVIRONMENT=Development` and `ASPNETCORE_URLS=http://localhost:5346`.
- Calling the API from scripts needs a Clerk session token of a test user `[defined in BC-04]`.
- Neon cold start: the first connection may fail; `EnableRetryOnFailure` retries.
- Migrations: run `dotnet ef database update` against Neon's **direct** endpoint (host without `-pooler`); the app uses the pooled one. Do not pass `--no-build` right after `migrations add`.
- Windows + curl: send JSON with accents from a UTF-8 file (`--data-binary @body.json`).
- Stop the running API before `dotnet build` (it locks the output).

## Congruence checklist (before closing a spec)

- [ ] Folders follow `<Context>/` + `Shared/` in every project
- [ ] Limits, rules, texts and states match the KB
- [ ] Every query filtered by user; foreign ids → 404; paging and sorting in SQL
- [ ] No legal value without a verified source
- [ ] `api-reference.md` matches the code
