# Future — ideas not planned yet

Nothing here is approved. An idea becomes work only when the user agrees; then it becomes a spec in [`../../specs/`](../../specs/README.md).

- **New idea** → add a row and, if needed, a short section (problem, proposal, size, origin).
- **Approved** → write the spec, set status to `Spec <ID>`; remove it when the spec is done.
- **Rejected** → remove it, or keep one line with the reason.

Many rows come from the first CarLedger design (October 2026). They were removed from the scope on 2026-12-19 to focus on the core; some had legacy code, which is not kept.

| # | Idea | Area | Size | Status |
| --- | --- | --- | --- | --- |
| 1 | Notifications outside the app (email, WhatsApp, push) for what is due | Alerts | M | Idea — likely first after v1 |
| 2 | Several users per account with roles (owner, admin, viewer); invitations by link | Accounts | L | Idea (legacy had a half-done version) |
| 3 | Drivers log in and register fuel, expenses and daily income themselves | People | L | Idea |
| 4 | Driver payroll and settlements beyond quotas (advances, social security, payslips) | People | M | Idea (quotas and debts are in v1) |
| 5 | Admin screen (or database table) to edit legal rules (today: JSON files) | Legal | M | Idea — only if a non-technical person must edit them |
| 6 | Import the Ministry's official appraisal table (tax base) every year | Legal | M | Idea |
| 7 | Payment of SOAT/taxes from the app through partners | Legal | L | Not planned |
| 8 | Public, shareable vehicle history sheet for selling (QR, hidden amounts) | Vehicles | M | Idea |
| 9 | Ownership transfer keeping the history | Vehicles | M | Idea |
| 10 | Benchmarks against other users of the same model (anonymous, with consent) | Data | L | Idea |
| 11 | Fuel price map by station | Data | M | Idea |
| 12 | Import history from CSV/Excel | Movements | M | Idea |
| 13 | Invoice OCR to prefill an expense or maintenance | AI | M | Idea (reuses `IAiProvider`) |
| 14 | Native mobile app (Expo) with offline queue | Frontend | L | Idea |
| 15 | Fleet grouping and fleet-level dashboard | Vehicles | S | Idea |
| 16 | Buy/sell marketplace and paperwork agents (needs legal opinion) | Business | L | Not planned |
| 17 | Custom reminders the user creates ("renovar GPS") | Alerts | S | Idea |
| 18 | CI on GitHub Actions (build, test, lint, audit from a clean clone) | Tooling | S | Waiting for a remote repository |
| 19 | Tractor-trailers and articulated vehicles (B3/C3), cargo manifests | Vehicles | L | Not planned for now (decision D-15) |
| 20 | More cities with verified local rules | Legal | S per city | Idea — after launch |
| 21 | Other documents with files and AI reading (SOAT, RTM certificate, policies, operation card) | Documents | M | Idea (v1 stores only the registration card and the driving licence) |
