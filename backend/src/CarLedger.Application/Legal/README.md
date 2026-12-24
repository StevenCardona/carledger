# Legal

Which legal documents ("Documentos") apply to a vehicle, when they are due and what they cost a month (KB §6, normativa).

- **Rules are data:** `WebApi/rules/national.json`, `departments/<DANE>.json`, `municipalities/<DANE>.json`, loaded once at startup by `Rules/LegalRulesLoader` (a wrong file stops the API).
- **Resolve:** `Rules/ResolveLegalRules` takes the vehicle's type, group, service, current modality, displacement, registration date and city of registration. Per document, the most specific jurisdiction wins (municipality > department > national); inside one file, the first matching rule. No rule = the document does not apply.
- **Dates and cost:** `CalculateObligationDueDate` (first due from the vehicle, next due after a payment), `Shared/Alerts/CalculateObligationStatus` (alert lead days, shared with driving licences), `CalculateLegalMonthlyCost` (KB §6.3).
- **Flow:** `VehicleObligationsReader` joins the resolved rules with the stored `Obligation` rows (last payment). A payment (`RecordObligationPayment`) saves an `Expense` under the document's concept with the rule id and updates the `Obligation`.
