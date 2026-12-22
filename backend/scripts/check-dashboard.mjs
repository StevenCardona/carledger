// Checks BC-12 (dashboard, vehicle figures, Pendientes, tips) against the running API, the Clerk development instance
// and a real registration card (to create the vehicle).
// Usage (API running, model available): node backend/scripts/check-dashboard.mjs   (API_URL=http://localhost:5347 for another port)
// Needs front.jpeg and back.jpeg (a registration card) in docs/documents (gitignored). Never prints values read from it.
import { readFileSync } from "node:fs";
import { api, check, finish, getTestToken, runId, upload } from "./lib.mjs";

const documentsFolder = new URL("../../docs/documents/", import.meta.url);
const picture = (name, type = "image/jpeg") => ({ bytes: readFileSync(new URL(name, documentsFolder)), name, type });
const send = (token, method, path, body) => api(path, { token, method, body });
const daysFromToday = (days) => {
  const date = new Date(Date.now() - (5 * 3600 * 1000) + (days * 86400 * 1000));
  return date.toISOString().slice(0, 10);
};
const today = daysFromToday(0);
const month = today.slice(0, 7);

// Clerk session tokens last about a minute: take a fresh one before each block.
const mainEmail = `carledger-dashboard-main-${runId}@example.com`;
const otherEmail = `carledger-dashboard-other-${runId}@example.com`;
let main = await getTestToken(mainEmail);
await send(main.jwt, "GET", "/api/profile");

const reading = await upload("/api/vehicles/card-readings", main.jwt, { front: picture("front.jpeg"), back: picture("back.jpeg") });
const created = await send(main.jwt, "POST", "/api/vehicles", {
  cardReadingId: reading.body.readingId,
  ...(reading.body.fields ?? {}),
  type: reading.body.typeOptions?.[0]?.code,
  registrationMunicipalityId: reading.body.suggestedMunicipalityId ?? (await api("/api/catalog/municipalities?query=medellin", { token: main.jwt })).body[0].id,
  km: 30000,
  isInMyName: false,
});
check("setup: vehicle created at 30.000 km, not in the user's name", created.status === 201, `status ${created.status} ${created.body.code ?? ""}`);
const vehicleId = created.body.id;
const base = `/api/vehicles/${vehicleId}`;

main = await getTestToken(mainEmail);

// --- movements of this month ---
await send(main.jwt, "POST", `${base}/incomes`, { type: "Takings", amount: 1000000, km: 30100 });
await send(main.jwt, "POST", `${base}/fuel-logs`, { amount: 150000, quantity: 10, unit: "Gallon", km: 30200, acceptWarnings: true });
await send(main.jwt, "POST", `${base}/fuel-logs`, { amount: 150000, quantity: 10, unit: "Gallon", km: 30600, acceptWarnings: true });
const concepts = await send(main.jwt, "GET", "/api/catalog/expense-concepts");
const tolls = (concepts.body ?? []).flatMap((category) => category.concepts).find((concept) => concept.code === "tolls");
await send(main.jwt, "POST", `${base}/expenses`, { conceptId: tolls?.id, amount: 50000, acceptWarnings: true });
const soat = await send(main.jwt, "POST", `${base}/obligations/Soat/payment`, { amount: 447300, paidOn: daysFromToday(-353), validUntil: daysFromToday(12) });
check("setup: SOAT that ends in 12 days", soat.status === 201, `${soat.status} ${soat.body.code ?? ""}`);
const driver = await send(main.jwt, "POST", "/api/people", { fullName: "Conductor de prueba", role: "Driver", licenceCategories: [{ category: "C1", expiryDate: daysFromToday(10) }] });
const quota = await send(main.jwt, "POST", `${base}/fixed-quotas`, {
  direction: "Incoming", personId: driver.body.id, amount: 250000, frequency: "Monthly", startDate: daysFromToday(-1),
});
await send(main.jwt, "POST", `/api/fixed-quotas/${quota.body.id}/entries`, { type: "NotPaid", date: daysFromToday(-1) });

// --- AC1: summary of the month ---
const summary = await send(main.jwt, "GET", `/api/dashboard/summary?month=${month}`);
check("AC1 summary: received 1.000.000, spent 350.000 (fuel + tolls), left 650.000, owed 250.000 by the driver",
  summary.status === 200 && summary.body.received === 1000000 && summary.body.spent === 350000 && summary.body.leftOver === 650000
    && summary.body.owedToYou === 250000 && summary.body.mainDebtor?.personName === "Conductor de prueba" && summary.body.previous === null,
  `${summary.status} ${summary.body.received} / ${summary.body.spent} / owed ${summary.body.owedToYou}`);
check("AC1 summary: by category, largest first (fuel 300.000, operation 50.000)",
  summary.body.byCategory?.[0]?.code === "fuel" && summary.body.byCategory[0].amount === 300000 && summary.body.byCategory[1]?.code === "operation",
  JSON.stringify(summary.body.byCategory ?? []).slice(0, 160));
const badMonth = await send(main.jwt, "GET", "/api/dashboard/summary?month=2026-13");
check("wrong month → 400 dashboard.invalid_month", badMonth.status === 400 && badMonth.body.code === "dashboard.invalid_month", `${badMonth.status} ${badMonth.body.code}`);

const trend = await send(main.jwt, "GET", "/api/dashboard/trend?months=6");
check("trend: 6 months, the last one is this month with its totals",
  trend.status === 200 && trend.body.length === 6 && trend.body[5].received === 1000000 && trend.body[5].spent === 350000,
  `${trend.status} ${trend.body?.length}`);
const badTrend = await send(main.jwt, "GET", "/api/dashboard/trend?months=30");
check("trend of 30 months → 400 dashboard.invalid_months", badTrend.status === 400 && badTrend.body.code === "dashboard.invalid_months", `${badTrend.status} ${badTrend.body.code}`);
const week = await send(main.jwt, "GET", "/api/dashboard/quota-week");
check("quota week: Monday to Sunday, no daily quotas here", week.status === 200 && week.body.quotas.length === 0 && week.body.weekStart <= today && week.body.weekEnd >= today, `${week.status}`);
const forecast = await send(main.jwt, "GET", "/api/dashboard/forecast");
const soatForecast = (forecast.body.items ?? []).find((item) => item.obligationType === "Soat");
check("forecast: the SOAT due in 12 days with its last amount", forecast.status === 200 && soatForecast?.amount === 447300 && soatForecast.date === daysFromToday(12), `${forecast.status} ${soatForecast?.date} ${soatForecast?.amount}`);

main = await getTestToken(mainEmail);

// --- AC2 / AC3: Pendientes ---
const upcoming = await send(main.jwt, "GET", "/api/upcoming");
const items = upcoming.body.items ?? [];
const statusOrder = { Overdue: 0, DueSoon: 1, UpToDate: 2 };
const isOrdered = items.every((item, index) => index === 0 || statusOrder[items[index - 1].status] <= statusOrder[item.status]);
check("AC2 Pendientes: only Vencido and Por vencer, most urgent first, badge = items",
  upcoming.status === 200 && items.length > 0 && items.every((item) => item.status !== "UpToDate") && isOrdered && upcoming.body.badge === items.length,
  `${upcoming.status} items ${items.length} badge ${upcoming.body.badge}`);
check("AC2 Pendientes: the quota debt (Vencido), the C1 licence (Por vencer) and the SOAT (Por vencer, 12 days with 15 alert days)",
  items.some((item) => item.kind === "Quota" && item.status === "Overdue" && item.amount === 250000)
    && items.some((item) => item.kind === "Licence" && item.licenceCategory === "C1" && item.status === "DueSoon")
    && items.some((item) => item.obligationType === "Soat" && item.status === "DueSoon"),
  JSON.stringify(items.map((item) => `${item.kind}:${item.status}`)));
await send(main.jwt, "PUT", "/api/profile", { fullName: "Prueba", alertLeadDays: 10 });
const tenDays = await send(main.jwt, "GET", `/api/upcoming?kind=obligation&vehicleId=${vehicleId}`);
check("AC3 with 10 alert days the SOAT in 12 days is not Por vencer", tenDays.status === 200 && !(tenDays.body.items ?? []).some((item) => item.obligationType === "Soat"), `${tenDays.status}`);
const badFilter = await send(main.jwt, "GET", "/api/upcoming?status=late");
check("unknown filter → 400 upcoming.invalid_filter", badFilter.status === 400 && badFilter.body.code === "upcoming.invalid_filter", `${badFilter.status} ${badFilter.body.code}`);

// --- vehicle figures ---
const list = await send(main.jwt, "GET", `/api/vehicles?month=${month}`);
const figures = list.body.items?.[0]?.figures;
check("vehicle list: figures of the month and km per gallon of the last full tank (40)",
  list.status === 200 && figures?.spent === 350000 && figures.received === 1000000 && figures.kmPerUnit === 40,
  `spent ${figures?.spent} received ${figures?.received} km/gal ${figures?.kmPerUnit}`);
const vehicleSummary = await send(main.jwt, "GET", `${base}/summary?month=${month}`);
check("vehicle summary: month km, cost per km, ownership cost from the SOAT, pending items",
  vehicleSummary.status === 200 && vehicleSummary.body.monthKm > 0 && vehicleSummary.body.costPerKm > 0 && vehicleSummary.body.ownershipMonthlyCost > 0 && vehicleSummary.body.upcoming.length > 0,
  `${vehicleSummary.status} km ${vehicleSummary.body.monthKm} ownership ${vehicleSummary.body.ownershipMonthlyCost}`);

// --- AC4: tips ---
const tip = await send(main.jwt, "GET", "/api/tips");
check("tip: the quota the driver owes comes first", tip.status === 200 && tip.body.tip?.kind === "QuotaOverdue", `${tip.status} ${tip.body.tip?.kind}`);
const dismissed = await send(main.jwt, "POST", `/api/tips/${encodeURIComponent(tip.body.tip?.key ?? "x:y")}/dismiss`);
const next = await send(main.jwt, "GET", "/api/tips");
check("AC4 a dismissed tip does not come back", dismissed.status === 204 && next.body.tip?.key !== tip.body.tip?.key, `${dismissed.status} → ${next.body.tip?.kind}`);

// --- isolation ---
const other = await getTestToken(otherEmail);
await send(other.jwt, "GET", "/api/profile");
const foreignSummary = await send(other.jwt, "GET", `${base}/summary`);
const foreignUpcoming = await send(other.jwt, "GET", `/api/upcoming?vehicleId=${vehicleId}`);
const otherDashboard = await send(other.jwt, "GET", "/api/dashboard/summary");
check("another user's vehicle → 404, and their dashboard is empty",
  foreignSummary.status === 404 && foreignUpcoming.status === 404 && otherDashboard.body.received === 0 && otherDashboard.body.vehicles.length === 0,
  `${foreignSummary.status} / ${foreignUpcoming.status}`);

finish();
