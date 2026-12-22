// Checks BC-10 (incomes, fixed quotas and their exceptions, person summary, history) against the running API, the Clerk
// development instance and a real registration card (to create the vehicle).
// Usage (API running, model available): node backend/scripts/check-quotas.mjs   (API_URL=http://localhost:5347 for another port)
// Needs front.jpeg and back.jpeg (a registration card) in docs/documents (gitignored). Never prints values read from it.
import { readFileSync } from "node:fs";
import { api, check, finish, getTestToken, runId, upload } from "./lib.mjs";

const documentsFolder = new URL("../../docs/documents/", import.meta.url);
const picture = (name, type = "image/jpeg") => ({ bytes: readFileSync(new URL(name, documentsFolder)), name, type });
const send = (token, method, path, body) => api(path, { token, method, body });
const daysAgo = (days) => {
  const date = new Date(Date.now() - (5 * 3600 * 1000) - (days * 86400 * 1000));
  return date.toISOString().slice(0, 10);
};
const today = daysAgo(0);
const monthStart = `${today.slice(0, 8)}01`;
const dayOfMonth = Number(today.slice(8, 10));
const everyDay = "Monday, Tuesday, Wednesday, Thursday, Friday, Saturday, Sunday";

// Clerk session tokens last about a minute: take a fresh one before each block.
const mainEmail = `carledger-quotas-main-${runId}@example.com`;
const otherEmail = `carledger-quotas-other-${runId}@example.com`;
let main = await getTestToken(mainEmail);
await send(main.jwt, "GET", "/api/profile");

const reading = await upload("/api/vehicles/card-readings", main.jwt, { front: picture("front.jpeg"), back: picture("back.jpeg") });
const created = await send(main.jwt, "POST", "/api/vehicles", {
  cardReadingId: reading.body.readingId,
  ...(reading.body.fields ?? {}),
  type: reading.body.typeOptions?.[0]?.code,
  registrationMunicipalityId: reading.body.suggestedMunicipalityId ?? (await api("/api/catalog/municipalities?query=medellin", { token: main.jwt })).body[0].id,
  km: 45000,
  isInMyName: false,
});
check("setup: vehicle created", created.status === 201, `status ${created.status} ${created.body.code ?? ""}`);
const vehicleId = created.body.id;
const base = `/api/vehicles/${vehicleId}`;
const driver = await send(main.jwt, "POST", "/api/people", { fullName: "Conductor de prueba" });
const assigned = await send(main.jwt, "POST", `${base}/assignments`, { personId: driver.body.id, role: "MainDriver", validFrom: daysAgo(60) });
check("setup: driver created and assigned as main driver", driver.status === 201 && assigned.status === 201, `${driver.status} / ${assigned.status} ${assigned.body.code ?? ""}`);

// --- catalog: suggested quota per modality ---
const types = await send(main.jwt, "GET", "/api/catalog/vehicle-types");
const modalities = types.body.modalities ?? [];
const taxi = modalities.find((modality) => modality.code === "Taxi");
check("catalog: each modality has a suggested quota (taxi → driver daily or weekly)", taxi?.suggestedQuota === "DriverDailyOrWeekly" && modalities.every((modality) => modality.suggestedQuota), JSON.stringify(taxi ?? {}).slice(0, 160));

// --- AC1: daily incoming quota with one not paid and one not applicable ---
const daily = await send(main.jwt, "POST", `${base}/fixed-quotas`, {
  direction: "Incoming", personId: driver.body.id, amount: 90000, frequency: "Daily", applicableDays: everyDay, startDate: daysAgo(9),
});
check("create a daily incoming quota → 201, nothing owed", daily.status === 201 && daily.body.balance === 0 && daily.body.quotasCounted === 10, `${daily.status} ${daily.body.code ?? ""} counted ${daily.body.quotasCounted}`);
const quotaBase = `/api/fixed-quotas/${daily.body.id}`;
const notPaid = await send(main.jwt, "POST", `${quotaBase}/entries`, { type: "NotPaid", date: daysAgo(3) });
const notApplicable = await send(main.jwt, "POST", `${quotaBase}/entries`, { type: "NotApplicable", date: daysAgo(2), note: "Taller" });
check("AC1 one not paid + one not applicable → owes 90.000 for one day, 9 quotas counted",
  notPaid.status === 201 && notApplicable.status === 201 && notApplicable.body.balance === 90000 && notApplicable.body.owedDates?.length === 1 && notApplicable.body.quotasCounted === 9,
  `${notApplicable.status} balance ${notApplicable.body.balance} counted ${notApplicable.body.quotasCounted}`);
const twice = await send(main.jwt, "POST", `${quotaBase}/entries`, { type: "NotPaid", date: daysAgo(3) });
check("the same day twice → 409 quota.entry_exists", twice.status === 409 && twice.body.code === "quota.entry_exists", `${twice.status} ${twice.body.code}`);
const periods = await send(main.jwt, "GET", `${quotaBase}/periods?from=${daysAgo(9)}&to=${today}`);
const states = (periods.body.periods ?? []).map((period) => period.state);
check("periods: 8 paid, 1 not paid, 1 not applicable", states.filter((state) => state === "Paid").length === 8 && states.includes("NotPaid") && states.includes("NotApplicable"), states.join(","));

main = await getTestToken(mainEmail);

// --- AC3: amount change keeps the earlier days; pause; debt payment ---
const changed = await send(main.jwt, "POST", `${quotaBase}/amount`, { date: today, amount: 100000 });
check("AC3 amount 100.000 from today: starting amount stays, current is 100.000, the debt stays 90.000",
  changed.status === 200 && changed.body.startingAmount === 90000 && changed.body.currentAmount === 100000 && changed.body.balance === 90000,
  `${changed.status} ${changed.body.code ?? ""} current ${changed.body.currentAmount} balance ${changed.body.balance}`);
const tooMuch = await send(main.jwt, "POST", `${quotaBase}/entries`, { type: "DebtPayment", date: today, amount: 500000 });
check("a payment above the debt → 400 quota.payment_exceeds_debt", tooMuch.status === 400 && tooMuch.body.code === "quota.payment_exceeds_debt", `${tooMuch.status} ${tooMuch.body.code}`);
const paidBack = await send(main.jwt, "POST", `${quotaBase}/entries`, { type: "DebtPayment", date: today, amount: 90000 });
check("pay the debt → balance 0", paidBack.status === 201 && paidBack.body.balance === 0, `${paidBack.status} balance ${paidBack.body.balance}`);
const paused = await send(main.jwt, "POST", `${quotaBase}/pause`, {});
const pausedAgain = await send(main.jwt, "POST", `${quotaBase}/pause`, {});
const resumed = await send(main.jwt, "POST", `${quotaBase}/resume`, {});
check("pause → Paused, again → 409 quota.already_paused, resume → Active",
  paused.body.status === "Paused" && pausedAgain.status === 409 && pausedAgain.body.code === "quota.already_paused" && resumed.body.status === "Active",
  `${paused.body.status} / ${pausedAgain.status} ${pausedAgain.body.code} / ${resumed.body.status}`);

// --- AC2: outgoing monthly quota counts as spent without recording anything ---
const concepts = await send(main.jwt, "GET", "/api/catalog/expense-concepts");
const allConcepts = (concepts.body ?? []).flatMap((category) => category.concepts);
const anyConcept = allConcepts[0];
const noConcept = await send(main.jwt, "POST", `${base}/fixed-quotas`, { direction: "Outgoing", counterpartyName: "Cootaxi", amount: 250000, frequency: "Monthly", startDate: monthStart });
check("outgoing quota without a concept → 400 quota.concept_required", noConcept.status === 400 && noConcept.body.code === "quota.concept_required", `${noConcept.status} ${noConcept.body.code}`);
const outgoing = await send(main.jwt, "POST", `${base}/fixed-quotas`, {
  direction: "Outgoing", counterpartyName: "Cootaxi", expenseConceptId: anyConcept?.id, amount: 250000, frequency: "Monthly", startDate: monthStart,
});
check("create an outgoing monthly quota of 250.000 → 201", outgoing.status === 201, `${outgoing.status} ${outgoing.body.code ?? ""}`);

// --- incomes ---
const income = await send(main.jwt, "POST", `${base}/incomes`, { type: "Takings", amount: 120000, km: 45200 });
check("income 'producido' → 201 with the main driver", income.status === 201 && income.body.personId === driver.body.id, `${income.status} ${income.body.code ?? ""}`);
const badRental = await send(main.jwt, "POST", `${base}/incomes`, { type: "Rental", amount: 300000, rentedFrom: today, rentedTo: daysAgo(2) });
check("rental returned before it starts → 400 income.invalid_rental_dates", badRental.status === 400 && badRental.body.code === "income.invalid_rental_dates", `${badRental.status} ${badRental.body.code}`);
const editedIncome = await send(main.jwt, "PUT", `${base}/incomes/${income.body.id}`, { type: "Takings", amount: 130000, personId: driver.body.id });
check("edit an income → 200 with the new amount", editedIncome.status === 200 && editedIncome.body.amount === 130000, `${editedIncome.status} ${editedIncome.body.code ?? ""}`);

main = await getTestToken(mainEmail);

// --- history and month totals ---
const history = await send(main.jwt, "GET", `${base}/history?type=Income`);
const kinds = (history.body.items ?? []).map((item) => item.kind);
check("history 'Ingresos': the income and the incoming quota exceptions, not the outgoing quota",
  history.status === 200 && kinds.includes("Income") && kinds.includes("QuotaEntry"), `${history.status} ${kinds.join(",")}`);
const all = await send(main.jwt, "GET", `${base}/history`);
const thisMonth = (all.body.months ?? []).find((month) => `${month.year}-${String(month.month).padStart(2, "0")}` === today.slice(0, 7));
check("AC2 the month counts the 250.000 outgoing quota as spent and the assumed daily quotas as received",
  thisMonth && thisMonth.spent >= 250000 && thisMonth.received >= 130000 + 90000, JSON.stringify(thisMonth ?? {}));

// --- person: summary, list, inactivate ends the quota ---
const summary = await send(main.jwt, "GET", `/api/people/${driver.body.id}/summary?month=${today.slice(0, 7)}`);
check("person summary → delivered this month, quotas due and met, owes nothing",
  summary.status === 200 && summary.body.deliveredAmount > 0 && summary.body.quotasDue >= summary.body.quotasMet && summary.body.owesAmount === 0,
  `${summary.status} due ${summary.body.quotasDue} met ${summary.body.quotasMet} day ${dayOfMonth}`);
const badMonth = await send(main.jwt, "GET", `/api/people/${driver.body.id}/summary?month=diciembre`);
check("summary with a bad month → 400 person.invalid_month", badMonth.status === 400 && badMonth.body.code === "person.invalid_month", `${badMonth.status} ${badMonth.body.code}`);
const people = await send(main.jwt, "GET", "/api/people");
const listed = (people.body.items ?? []).find((person) => person.id === driver.body.id);
check("people list shows the current quota at 100.000", listed?.currentQuota?.amount === 100000 && listed?.currentQuota?.fixedQuotaId === daily.body.id, `amount ${listed?.currentQuota?.amount} ${listed?.currentQuota?.frequency}`);
const inactivated = await send(main.jwt, "POST", `/api/people/${driver.body.id}/inactivate`);
const quotasAfter = await send(main.jwt, "GET", `${base}/fixed-quotas`);
const endedQuota = (quotasAfter.body ?? []).find((quota) => quota.id === daily.body.id);
check("inactivating the person ends their quota", inactivated.status === 200 && endedQuota?.status === "Ended", `${inactivated.status} ${endedQuota?.status}`);
const afterEnd = await send(main.jwt, "POST", `${quotaBase}/pause`, {});
check("pausing an ended quota → 409 quota.ended", afterEnd.status === 409 && afterEnd.body.code === "quota.ended", `${afterEnd.status} ${afterEnd.body.code}`);

// --- another user → 404 ---
const other = await getTestToken(otherEmail);
const foreign = [
  ["POST", `${base}/fixed-quotas`, { direction: "Incoming", personId: driver.body.id, amount: 1, frequency: "Daily" }],
  ["GET", `${base}/fixed-quotas`],
  ["PUT", quotaBase, {}],
  ["POST", `${quotaBase}/entries`, { type: "NotPaid", date: today }],
  ["GET", `${quotaBase}/periods`],
  ["POST", `${quotaBase}/end`, {}],
  ["POST", `${base}/incomes`, { type: "Takings", amount: 1 }],
  ["DELETE", `${base}/incomes/${income.body.id}`],
  ["GET", `/api/people/${driver.body.id}/summary`],
];
let allNotFound = true;
for (const [method, path, body] of foreign) {
  const answer = await send(other.jwt, method, path, body);
  if (answer.status !== 404) {
    allNotFound = false;
    console.log(`      ${method} ${path} → ${answer.status}`);
  }
}
check("another user's quotas, incomes and summary → 404", allNotFound);

main = await getTestToken(mainEmail);
const deletedIncome = await send(main.jwt, "DELETE", `${base}/incomes/${income.body.id}`);
check("delete an income → 204", deletedIncome.status === 204, `${deletedIncome.status}`);

finish();
