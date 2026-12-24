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
| 9 | Ownership transfer to another registered user, keeping each owner's history ([section](#9-ownership-transfer)) | Vehicles | M | Idea — replaces "Vender o quitar" (2026-12-22) |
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

## 9. Ownership transfer

Origin: the user, 2026-12-22, while reviewing FE-04. Not designed yet; recorded so it is not lost.

- **No "sell" or "remove".** A vehicle is never deleted. The owner keeps its whole history, so it stays clear until when they owned it.
- **Transfer instead of sale.** What changes hands is ownership in the app. The deal between the two people (price, payment) is not CarLedger's business and is not recorded.
- **The new owner must be a user.** They have an account, can sign in and have accepted the data policy (consent, Ley 1581). The transfer names that user.
- **After the transfer:** the vehicle leaves the old owner's totals from that date but stays readable in their history up to the transfer; the new owner starts from that date.
- To decide in its spec: how the new owner is found and accepts (invitation, confirmation), what data passes to them (card, km, maintenance plan; never the old owner's movements or people), what happens to fixed quotas and driver assignments, a vehicle created by mistake (today there is no way to remove it), and the API (today there is no route: api-reference, Manage vehicles).
- Until then the "⋯" menu of the vehicle page has no "Vender o quitar" item (FE-04 follow-up).
