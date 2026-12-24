// Checks FE-09 (Inicio, Pendientes, vehicle card figures, tips, Ayuda) end to end, through the Next.js proxy as the browser does.
// Usage (API on 5346 and `npm run dev` on 3001, model available): API_URL=http://localhost:3001 node backend/scripts/check-home-pages.mjs
// Needs front.jpeg and back.jpeg (a registration card) in docs/documents (gitignored). Never prints values read from it.
import { readFileSync } from "node:fs";
import { api, check, finish, getTestToken, runId, upload } from "./lib.mjs";

const documentsFolder = new URL("../../docs/documents/", import.meta.url);
const picture = (name) => ({ bytes: readFileSync(new URL(name, documentsFolder)), name, type: "image/jpeg" });
const send = (token, method, path, body) => api(path, { token, method, body });
const today = new Date(Date.now() - 5 * 60 * 60 * 1000).toISOString().slice(0, 10);
const month = today.slice(0, 7);

const mainEmail = `carledger-home-pages-${runId}@example.com`;
let main = await getTestToken(mainEmail);
await send(main.jwt, "GET", "/api/profile");

// --- setup: one vehicle, one driver, an income, an expense and a daily quota with a day not paid ---
const reading = (await upload("/api/vehicles/card-readings", main.jwt, { front: picture("front.jpeg"), back: picture("back.jpeg") })).body;
const created = await send(main.jwt, "POST", "/api/vehicles", {
  cardReadingId: reading.readingId,
  ...(reading.fields ?? {}),
  type: reading.typeOptions?.[0]?.code,
  registrationMunicipalityId: reading.suggestedMunicipalityId ?? (await api("/api/catalog/municipalities?query=medellin", { token: main.jwt })).body[0].id,
  km: 30000,
  isInMyName: false,
});
check("setup: vehicle created", created.status === 201, `status ${created.status} ${created.body.code ?? ""}`);
const vehicleId = created.body.id;
const base = `/api/vehicles/${vehicleId}`;
main = await getTestToken(mainEmail);
const carlos = await send(main.jwt, "POST", "/api/people", { fullName: "Carlos Prueba", role: "Driver", licenceCategories: [] });
const concepts = (await send(main.jwt, "GET", "/api/catalog/expense-concepts")).body.flatMap((category) => category.concepts);
const tolls = concepts.find((concept) => concept.code === "tolls");
const expense = await send(main.jwt, "POST", `${base}/expenses`, { conceptId: tolls.id, amount: 40000, date: null, km: null, provider: null, description: null, personId: null, acceptWarnings: false });
const income = await send(main.jwt, "POST", `${base}/incomes`, { type: "Takings", amount: 250000, date: null, rentedFrom: null, rentedTo: null, personId: carlos.body.id, km: null, note: null });
const quota = await send(main.jwt, "POST", `${base}/fixed-quotas`, {
  direction: "Incoming", personId: carlos.body.id, counterpartyName: null, expenseConceptId: null, amount: 90000,
  frequency: "Daily", applicableDays: "Monday, Tuesday, Wednesday, Thursday, Friday, Saturday, Sunday", startDate: null, endDate: null, totalQuotas: null,
});
const notPaid = await send(main.jwt, "POST", `/api/fixed-quotas/${quota.body.id}/entries`, { type: "NotPaid", date: today, amount: null, note: null });
check("setup: expense, income, daily quota and \"No se pagó\" saved", expense.status === 201 && income.status === 201 && quota.status === 201 && notPaid.status === 201,
  `statuses ${expense.status} ${income.status} ${quota.status} ${notPaid.status}`);

// --- AC1: Inicio adds up exactly what was recorded, and every card agrees ---
const summary = await send(main.jwt, "GET", `/api/dashboard/summary?month=${month}`);
const vehicleRow = summary.body.vehicles?.find((vehicle) => vehicle.vehicleId === vehicleId);
check("AC1 Inicio: Entró / Salió / Resultado are the month's income and spending",
  summary.status === 200 && summary.body.received === 250000 && summary.body.spent >= 40000 && summary.body.leftOver === summary.body.received - summary.body.spent,
  `status ${summary.status} received ${summary.body.received} spent ${summary.body.spent}`);
check("AC1 Te deben: the unpaid day is owed by the driver (mainDebtor)",
  summary.body.owedToYou === 90000 && summary.body.mainDebtor?.personName === "Carlos Prueba", `owed ${summary.body.owedToYou}`);
check("AC1 ranking: the vehicle row has the same figures as the totals",
  vehicleRow?.received === summary.body.received && vehicleRow?.spent === summary.body.spent && typeof vehicleRow?.result?.kind === "string", `rows ${summary.body.vehicles?.length}`);
const trend = await send(main.jwt, "GET", "/api/dashboard/trend?months=6");
const currentMonth = trend.body.at?.(-1);
check("AC1 trend: six months, the last one equals this month's totals",
  trend.status === 200 && trend.body.length === 6 && currentMonth.received === summary.body.received && currentMonth.spent === summary.body.spent, `months ${trend.body.length}`);
const vehicles = await send(main.jwt, "GET", "/api/vehicles?status=Active&page=1&pageSize=50");
const card = vehicles.body.items?.find((vehicle) => vehicle.id === vehicleId);
check("vehicle card: figures match Inicio (spent, received, result) and the driver list is there",
  card?.figures?.spent === summary.body.spent && card?.figures?.received === summary.body.received && Array.isArray(card?.assignedPeople), `figures ${card?.figures !== null}`);
const badMonth = await send(main.jwt, "GET", "/api/dashboard/summary?month=2026-13");
check("month picker: an invalid month is a 400", badMonth.status === 400, `status ${badMonth.status}`);

// --- Entregas de esta semana and Vas a necesitar ---
const week = await send(main.jwt, "GET", "/api/dashboard/quota-week");
const weekRow = week.body.quotas?.find((row) => row.fixedQuotaId === quota.body.id);
const todayBox = weekRow?.days.find((day) => day.date === today);
check("Entregas: the driver's week has 7 squares and today is \"No pagó\"",
  week.status === 200 && weekRow?.days.length === 7 && todayBox?.state === "NotPaid" && weekRow.owedThisWeek === 90000, `state ${todayBox?.state}`);
const forecast = await send(main.jwt, "GET", "/api/dashboard/forecast");
check("Vas a necesitar: items with a total", forecast.status === 200 && Array.isArray(forecast.body.items) && typeof forecast.body.total === "number", `items ${forecast.body.items?.length}`);

// --- AC2: Pendientes; each action has what its dialog needs; Al día only when turned on ---
const upcoming = await send(main.jwt, "GET", "/api/upcoming");
const items = upcoming.body.items ?? [];
check("Pendientes: default list is Vencido + Por vencer only, and badge = their count",
  upcoming.status === 200 && items.every((item) => item.status === "Overdue" || item.status === "DueSoon") && upcoming.body.badge === upcoming.body.byStatus.overdue + upcoming.body.byStatus.dueSoon,
  `items ${items.length} badge ${upcoming.body.badge}`);
const quotaItem = items.find((item) => item.kind === "Quota" && item.fixedQuotaId === quota.body.id);
const periods = quotaItem === undefined ? { status: 0, body: {} } : await send(main.jwt, "GET", `/api/fixed-quotas/${quotaItem.fixedQuotaId}/periods?from=${today}`);
check("AC2 Cobrar: the quota item opens the entry dialog with its quota (Abono)",
  quotaItem?.amount === 90000 && quotaItem?.quotaDirection === "Incoming" && periods.status === 200 && periods.body.quota?.id === quota.body.id, `found ${quotaItem !== undefined}`);
const obligationItem = items.find((item) => item.kind === "Obligation");
if (obligationItem !== undefined) {
  const obligations = await send(main.jwt, "GET", `${base}/obligations`);
  check("AC2 Registrar pago: the document item matches a payable document of its vehicle",
    obligations.status === 200 && obligations.body.some((obligation) => obligation.type === obligationItem.obligationType && obligation.isPayable), `type ${obligationItem.obligationType}`);
}
const withOk = await send(main.jwt, "GET", "/api/upcoming?status=overdue,soon,ok");
check("AC2 Al día: items Al día appear only after turning Al día on",
  !items.some((item) => item.status === "UpToDate") && withOk.status === 200 && withOk.body.items.length === items.length + withOk.body.byStatus.upToDate,
  `default ${items.length} with ok ${withOk.body.items?.length} upToDate ${withOk.body.byStatus?.upToDate}`);
const onlyMoney = await send(main.jwt, "GET", "/api/upcoming?kind=quota");
const onlyDocuments = await send(main.jwt, "GET", "/api/upcoming?kind=obligation,usefulLife");
check("type chips: Cobros y pagos and Documentos filter by kind",
  onlyMoney.status === 200 && onlyMoney.body.items.every((item) => item.kind === "Quota") && onlyDocuments.status === 200 && onlyDocuments.body.items.every((item) => item.kind === "Obligation" || item.kind === "UsefulLife"),
  `money ${onlyMoney.body.items?.length} documents ${onlyDocuments.body.items?.length}`);

// --- maintenance action prefill: "Ya lo hice" opens the dialog on that type ---
const plan = await send(main.jwt, "GET", `${base}/maintenance-plan`);
const planItem = plan.body.items.find((item) => item.intervalKm !== null && item.isActive);
await send(main.jwt, "PUT", `${base}/maintenance-plan/${planItem.maintenanceTypeId}`, { intervalKm: planItem.intervalKm, intervalMonths: planItem.intervalMonths, isActive: true, lastDoneDate: "2025-01-10", lastDoneKm: 30000 - planItem.intervalKm });
const withMaintenance = await send(main.jwt, "GET", "/api/upcoming?kind=maintenance");
const maintenanceItem = withMaintenance.body.items?.find((item) => item.maintenanceTypeId === planItem.maintenanceTypeId);
check("AC2 Ya lo hice: the maintenance item carries its type for the dialog", maintenanceItem?.vehicleId === vehicleId, `items ${withMaintenance.body.items?.length}`);

// --- tips ---
const tip = await send(main.jwt, "GET", "/api/tips");
check("Consejo: one tip or none, with a key and a kind the app writes", tip.status === 200 && (tip.body.tip === null || (typeof tip.body.tip.key === "string" && typeof tip.body.tip.kind === "string")), `kind ${tip.body.tip?.kind}`);
if (tip.body.tip !== null) {
  const dismissed = await send(main.jwt, "POST", `/api/tips/${encodeURIComponent(tip.body.tip.key)}/dismiss`);
  const next = await send(main.jwt, "GET", "/api/tips");
  check("Consejo: closing it dismisses it for good", dismissed.status === 204 && next.body.tip?.key !== tip.body.tip.key, `status ${dismissed.status}`);
}

// --- Ayuda ---
const help = await send(main.jwt, "GET", "/api/help/obligations");
check("Ayuda: every document has its plain-words text and source", help.status === 200 && help.body.length > 0 && help.body.every((rule) => rule.help && rule.source && rule.type), `rules ${help.body.length}`);

finish();
