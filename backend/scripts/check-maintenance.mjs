// Checks BC-11 (maintenance records, workshops, plan, workshop comparison, history) against the running API, the Clerk
// development instance and a real registration card (to create the vehicle).
// Usage (API running, model available): node backend/scripts/check-maintenance.mjs   (API_URL=http://localhost:5347 for another port)
// Needs front.jpeg and back.jpeg (a registration card) in docs/documents (gitignored). Never prints values read from it.
import { readFileSync } from "node:fs";
import { api, check, download, finish, getTestToken, runId, upload } from "./lib.mjs";

const documentsFolder = new URL("../../docs/documents/", import.meta.url);
const picture = (name, type = "image/jpeg") => ({ bytes: readFileSync(new URL(name, documentsFolder)), name, type });
const send = (token, method, path, body) => api(path, { token, method, body });
const daysAgo = (days) => {
  const date = new Date(Date.now() - (5 * 3600 * 1000) - (days * 86400 * 1000));
  return date.toISOString().slice(0, 10);
};

// Clerk session tokens last about a minute: take a fresh one before each block.
const mainEmail = `carledger-maintenance-main-${runId}@example.com`;
const otherEmail = `carledger-maintenance-other-${runId}@example.com`;
let main = await getTestToken(mainEmail);
await send(main.jwt, "GET", "/api/profile");

const reading = await upload("/api/vehicles/card-readings", main.jwt, { front: picture("front.jpeg"), back: picture("back.jpeg") });
const created = await send(main.jwt, "POST", "/api/vehicles", {
  cardReadingId: reading.body.readingId,
  ...(reading.body.fields ?? {}),
  type: reading.body.typeOptions?.[0]?.code,
  registrationMunicipalityId: reading.body.suggestedMunicipalityId ?? (await api("/api/catalog/municipalities?query=medellin", { token: main.jwt })).body[0].id,
  km: 20000,
  isInMyName: false,
});
check("setup: vehicle created at 20.000 km", created.status === 201, `status ${created.status} ${created.body.code ?? ""}`);
const vehicleId = created.body.id;
const base = `/api/vehicles/${vehicleId}`;

// --- catalog ---
const types = await send(main.jwt, "GET", "/api/catalog/maintenance-types");
const typeId = (code) => (types.body ?? []).find((type) => type.code === code)?.id;
check("maintenance types: 20 in catalog order, 'Otro' needs a description",
  types.status === 200 && types.body.length === 20 && types.body.find((type) => type.code === "other")?.requiresDescription === true,
  `${types.status} ${types.body?.length}`);
const oil = [{ maintenanceTypeId: typeId("oil_and_filter") }];

// --- records and workshops ---
const first = await send(main.jwt, "POST", `${base}/maintenance`, { items: oil, totalCost: 180000, km: 20000, date: daysAgo(60), workshopName: "Taller Pérez", partsCost: 120000, laborCost: 60000, durationHours: 1.5 });
check("maintenance → 201 with its type and workshop", first.status === 201 && first.body.items?.[0]?.code === "oil_and_filter" && first.body.workshopName === "Taller Pérez", `${first.status} ${first.body.code ?? ""}`);
const second = await send(main.jwt, "POST", `${base}/maintenance`, { items: oil, totalCost: 140000, km: 21500, date: daysAgo(30), workshopName: "  taller   perez " });
check("AC4 'taller perez' is the same workshop as 'Taller Pérez'", second.status === 201 && second.body.workshopId === first.body.workshopId, `${second.status} ${second.body.code ?? ""}`);
const third = await send(main.jwt, "POST", `${base}/maintenance`, { items: oil, totalCost: 100000, km: 22250, date: daysAgo(0), workshopName: "Lubricentro B" });
const workshops = await send(main.jwt, "GET", "/api/workshops?query=PEREZ");
check("workshop autocomplete finds one 'Taller Pérez'", workshops.status === 200 && workshops.body.length === 1 && workshops.body[0].name === "Taller Pérez", `${workshops.status} ${workshops.body?.length}`);
const regression = await send(main.jwt, "POST", `${base}/maintenance`, { items: oil, totalCost: 50000, km: 1000 });
check("km below the last → 400 odometer.regression", regression.status === 400 && regression.body.code === "odometer.regression", `${regression.status} ${regression.body.code}`);
const noDescription = await send(main.jwt, "POST", `${base}/maintenance`, { items: [{ maintenanceTypeId: typeId("other") }], totalCost: 50000 });
check("'Otro' without a description → 400 maintenance.description_required", noDescription.status === 400 && noDescription.body.code === "maintenance.description_required", `${noDescription.status} ${noDescription.body.code}`);
const defaultKm = await send(main.jwt, "POST", `${base}/maintenance`, { items: [{ maintenanceTypeId: typeId("brakes") }, { maintenanceTypeId: typeId("battery") }], totalCost: 300000, isCorrective: true });
check("without km → the last known km (22.250), two types", defaultKm.status === 201 && defaultKm.body.km === 22250 && defaultKm.body.items?.length === 2 && defaultKm.body.isCorrective === true, `${defaultKm.status} km ${defaultKm.body.km}`);

main = await getTestToken(mainEmail);

const edited = await send(main.jwt, "PUT", `${base}/maintenance/${defaultKm.body.id}`, { items: [{ maintenanceTypeId: typeId("brakes") }], totalCost: 250000, workshopName: "Frenos Ya", isCorrective: true });
check("edit: items replaced, km stays", edited.status === 200 && edited.body.items?.length === 1 && edited.body.km === 22250 && edited.body.totalCost === 250000, `${edited.status} ${edited.body.code ?? ""}`);
const moved = await send(main.jwt, "PUT", `${base}/maintenance/${defaultKm.body.id}`, { items: [{ maintenanceTypeId: typeId("brakes") }], totalCost: 250000, date: daysAgo(5) });
check("changing the date → 400 movement.date_locked", moved.status === 400 && moved.body.code === "movement.date_locked", `${moved.status} ${moved.body.code}`);
const receipt = await upload(`${base}/maintenance/${first.body.id}/receipt`, main.jwt, { file: picture("front.jpeg") });
const receiptFile = await download(`${base}/maintenance/${first.body.id}/receipt`, main.jwt);
check("receipt of a maintenance: upload → 201 and download", receipt.status === 201 && receiptFile.status === 200 && receiptFile.bytes.length > 0, `${receipt.status} / ${receiptFile.status}`);

// --- AC3: comparison (latest price per workshop, single-type records) ---
const comparisons = await send(main.jwt, "GET", `${base}/workshop-comparisons`);
const oilComparison = (comparisons.body ?? []).find((comparison) => comparison.code === "oil_and_filter");
check("AC3 latest oil change: Taller Pérez 140.000 vs Lubricentro B 100.000 → 40.000 more",
  comparisons.status === 200 && oilComparison?.difference === 40000 && oilComparison.expensiveWorkshopName === "Taller Pérez" && oilComparison.cheapWorkshopName === "Lubricentro B",
  JSON.stringify(oilComparison ?? {}).slice(0, 200));

// --- plan ---
const plan = await send(main.jwt, "GET", `${base}/maintenance-plan`);
const oilItem = (plan.body.items ?? []).find((item) => item.code === "oil_and_filter");
check("plan: reference note, km per day from the readings, oil counted from its last record",
  plan.status === 200 && plan.body.note?.length > 0 && plan.body.kmPerDay > 0 && oilItem?.lastSource === "Record" && oilItem?.lastKm === 22250 && oilItem?.remainingKm === oilItem?.intervalKm,
  `${plan.status} kmPerDay ${plan.body.kmPerDay} remaining ${oilItem?.remainingKm} interval ${oilItem?.intervalKm}`);
check("AC1-like: with usage the plan gives an estimated date", oilItem?.estimatedDate && oilItem?.nextDate, `${oilItem?.estimatedDate} ${oilItem?.nextDate}`);
const battery = (plan.body.items ?? []).find((item) => item.code === "battery");
const changed = await send(main.jwt, "PUT", `${base}/maintenance-plan/${typeId("oil_and_filter")}`, { intervalKm: 4000, isActive: true });
const removed = await send(main.jwt, "PUT", `${base}/maintenance-plan/${typeId("tyres")}`, { isActive: false });
const changedOil = (changed.body.items ?? []).find((item) => item.code === "oil_and_filter");
const removedTyres = (removed.body.items ?? []).find((item) => item.code === "tyres");
check("change the oil interval to 4.000 km, remove tyres from the plan",
  changed.status === 200 && changedOil?.intervalKm === 4000 && changedOil?.isCustomized && removed.status === 200 && removedTyres?.isActive === false,
  `${changed.status} ${changedOil?.intervalKm} / ${removed.status} ${removedTyres?.isActive} (battery last ${battery?.lastSource})`);
const noInterval = await send(main.jwt, "PUT", `${base}/maintenance-plan/${typeId("air_filter")}`, { isActive: true });
check("an active item without interval → 400 maintenance.interval_required", noInterval.status === 400 && noInterval.body.code === "maintenance.interval_required", `${noInterval.status} ${noInterval.body.code}`);
const entered = await send(main.jwt, "PUT", `${base}/maintenance-plan/${typeId("air_filter")}`, { intervalKm: 10000, isActive: true, lastDoneDate: daysAgo(90), lastDoneKm: 18000 });
const airFilter = (entered.body.items ?? []).find((item) => item.code === "air_filter");
check("'¿Cuándo fue el último?' → counted from the entered km", entered.status === 200 && airFilter?.lastSource === "Entered" && airFilter?.remainingKm === 18000 + 10000 - 22250, `${entered.status} ${airFilter?.remainingKm}`);

main = await getTestToken(mainEmail);

// --- history ---
const history = await send(main.jwt, "GET", `${base}/history?type=Maintenance`);
check("history 'Mantenimiento': 4 records, the month counts them",
  history.status === 200 && history.body.total === 4 && history.body.items.every((item) => item.kind === "Maintenance") && history.body.months?.[0]?.spent >= 100000 + 250000,
  `${history.status} total ${history.body.total} spent ${history.body.months?.[0]?.spent}`);
const deleted = await send(main.jwt, "DELETE", `${base}/maintenance/${third.body.id}`);
check("delete a maintenance → 204", deleted.status === 204, `${deleted.status}`);

// --- another user → 404 ---
const other = await getTestToken(otherEmail);
const foreign = [
  ["POST", `${base}/maintenance`, { items: oil, totalCost: 1 }],
  ["PUT", `${base}/maintenance/${first.body.id}`, { items: oil, totalCost: 1 }],
  ["DELETE", `${base}/maintenance/${first.body.id}`],
  ["GET", `${base}/maintenance-plan`],
  ["PUT", `${base}/maintenance-plan/${typeId("oil_and_filter")}`, { intervalKm: 5000 }],
  ["GET", `${base}/workshop-comparisons`],
  ["GET", `${base}/maintenance/${first.body.id}/receipt`],
];
let allNotFound = true;
for (const [method, path, body] of foreign) {
  const answer = await send(other.jwt, method, path, body);
  if (answer.status !== 404) {
    allNotFound = false;
    console.log(`      ${method} ${path} → ${answer.status}`);
  }
}
const otherWorkshops = await send(other.jwt, "GET", "/api/workshops?query=perez");
check("another user's maintenance, plan and comparison → 404; their workshops are not shared", allNotFound && otherWorkshops.body?.length === 0, `workshops ${otherWorkshops.body?.length}`);

finish();
