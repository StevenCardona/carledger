// Checks BC-09 (fuel logs, expenses, receipts, history) against the running API, the Clerk development instance and a
// real registration card (to create the vehicle).
// Usage (API running, model available): node backend/scripts/check-movements.mjs   (API_URL=http://localhost:5347 for another port)
// Needs front.jpeg and back.jpeg (a registration card) in docs/documents (gitignored). Never prints values read from it.
// AC3 (paging in SQL) is checked in the API log: run the API with
// Serilog__MinimumLevel__Override__Microsoft.EntityFrameworkCore.Database.Command=Information and look for the UNION ALL ... LIMIT query.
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
const mainEmail = `carledger-movements-main-${runId}@example.com`;
const otherEmail = `carledger-movements-other-${runId}@example.com`;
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
check("setup: vehicle created at 45.000 km", created.status === 201, `status ${created.status} ${created.body.code ?? ""}`);
const vehicleId = created.body.id;
const base = `/api/vehicles/${vehicleId}`;

// --- catalog ---
const concepts = await send(main.jwt, "GET", "/api/catalog/expense-concepts");
const allConcepts = (concepts.body ?? []).flatMap((category) => category.concepts);
const tolls = allConcepts.find((concept) => concept.code === "tolls");
check("expense concepts: grouped, without fuel and maintenance", concepts.status === 200 && tolls && !allConcepts.some((concept) => concept.code === "fuel" || concept.code === "maintenance"), `status ${concepts.status} ${allConcepts.length} concepts`);

// --- fuel logs ---
const regression = await send(main.jwt, "POST", `${base}/fuel-logs`, { amount: 150000, quantity: 10, unit: "Gallon", km: 44000 });
check("AC2 fuel log below the last km → 400 odometer.regression", regression.status === 400 && regression.body.code === "odometer.regression", `${regression.status} ${regression.body.code}`);
const firstTank = await send(main.jwt, "POST", `${base}/fuel-logs`, { amount: 150000, quantity: 10, unit: "Gallon", km: 45100 });
// The card is a motorbike: 40 km/gal is below its normal range, so the warning is accepted.
const secondTank = await send(main.jwt, "POST", `${base}/fuel-logs`, { amount: 160000, quantity: 10, unit: "Gallon", km: 45500, acceptWarnings: true });
check("AC1 two full tanks 400 km apart, 10 gal on the second → 40 km/gal", firstTank.status === 201 && secondTank.status === 201 && secondTank.body.kmPerUnit === 40, `${secondTank.status} kmPerUnit ${secondTank.body.kmPerUnit}`);
const odometer = await send(main.jwt, "GET", `${base}/odometer`);
check("the fuel log km became an odometer reading", odometer.body.items?.[0]?.km === 45500 && odometer.body.items?.[0]?.source === "FuelLog", JSON.stringify(odometer.body.items?.[0]));
const expensive = { amount: 600000, quantity: 10, unit: "Gallon", km: 45600 };
const warned = await send(main.jwt, "POST", `${base}/fuel-logs`, expensive);
check("price per gallon out of range → 409 movement.needs_confirmation with the warning, not saved", warned.status === 409 && warned.body.code === "movement.needs_confirmation" && warned.body.fields?.[0]?.code === "fuel.price_out_of_range", `${warned.status} ${warned.body.code}`);
const acceptedFuel = await send(main.jwt, "POST", `${base}/fuel-logs`, { ...expensive, acceptWarnings: true });
check("the same with acceptWarnings → 201", acceptedFuel.status === 201, `${acceptedFuel.status}`);
const editedFuel = await send(main.jwt, "PUT", `${base}/fuel-logs/${acceptedFuel.body.id}`, { amount: 160000, quantity: 10, unit: "Gallon", isFullTank: true, station: "Terpel", acceptWarnings: true });
check("edit a fuel log: amount and station change, km stays", editedFuel.status === 200 && editedFuel.body.amount === 160000 && editedFuel.body.km === 45600 && editedFuel.body.station === "Terpel", `${editedFuel.status} ${editedFuel.body.code ?? ""}`);

main = await getTestToken(mainEmail);

// --- expenses and receipt ---
const expense = await send(main.jwt, "POST", `${base}/expenses`, { conceptId: tolls?.id, amount: 20000, provider: "Vía a Girardot" });
check("expense → 201 with its concept", expense.status === 201 && expense.body.conceptCode === "tolls" && expense.body.categoryCode === "operation", `${expense.status} ${expense.body.code ?? ""}`);
const receipt = await upload(`${base}/expenses/${expense.body.id}/receipt`, main.jwt, { file: picture("front.jpeg") });
const receiptFile = await download(`${base}/expenses/${expense.body.id}/receipt`, main.jwt);
check("receipt: upload → 201 and authenticated download", receipt.status === 201 && receiptFile.status === 200 && receiptFile.bytes.length > 0, `${receipt.status} / ${receiptFile.status}`);
const badReceipt = await upload(`${base}/fuel-logs/${firstTank.body.id}/receipt`, main.jwt, { file: { bytes: Buffer.from("not a picture"), name: "a.txt", type: "text/plain" } });
check("receipt that is not a picture or PDF → 400 receipt.invalid_file", badReceipt.status === 400 && badReceipt.body.code === "receipt.invalid_file", `${badReceipt.status} ${badReceipt.body.code}`);
const deleted = await send(main.jwt, "DELETE", `${base}/expenses/${expense.body.id}`);
check("delete an expense → 204", deleted.status === 204, `${deleted.status}`);

// --- AC3: 60 movements, pages of 20 newest first ---
for (let day = 60; day >= 1; day--) {
  const date = daysAgo(day);
  const km = 30000 + ((60 - day) * 200);
  const body = day % 2 === 0
    ? { amount: 150000, quantity: 10, unit: "Gallon", km, date, acceptWarnings: true }
    : { conceptId: tolls?.id, amount: 20000, date, acceptWarnings: true };
  if (day % 20 === 0) {
    main = await getTestToken(mainEmail);
  }

  await send(main.jwt, "POST", `${base}/${day % 2 === 0 ? "fuel-logs" : "expenses"}`, body);
}
main = await getTestToken(mainEmail);
const page1 = await send(main.jwt, "GET", `${base}/history?page=1`);
const page4 = await send(main.jwt, "GET", `${base}/history?page=4`);
const dates = (page1.body.items ?? []).map((item) => item.date);
const sorted = [...dates].sort().reverse();
check("AC3 history: total 63, pages of 20, newest first, month totals", page1.status === 200 && page1.body.total === 63 && page1.body.items.length === 20 && JSON.stringify(dates) === JSON.stringify(sorted) && page1.body.months?.length >= 1, `total ${page1.body.total} items ${page1.body.items?.length}`);
check("AC3 last page has the rest", page4.body.items?.length === 3, `items ${page4.body.items?.length}`);
const fuelOnly = await send(main.jwt, "GET", `${base}/history?type=Fuel`);
check("history filter Fuel → only fuel logs", fuelOnly.body.total === 33 && fuelOnly.body.items.every((item) => item.kind === "FuelLog"), `total ${fuelOnly.body.total}`);

// --- another user → 404 ---
const other = await getTestToken(otherEmail);
const foreign = [
  ["POST", `${base}/fuel-logs`, { amount: 1, quantity: 1, unit: "Gallon", km: 1 }],
  ["PUT", `${base}/fuel-logs/${firstTank.body.id}`, { amount: 1, quantity: 1, unit: "Gallon", isFullTank: true }],
  ["DELETE", `${base}/fuel-logs/${firstTank.body.id}`],
  ["POST", `${base}/expenses`, { conceptId: tolls?.id, amount: 1 }],
  ["GET", `${base}/history`],
  ["GET", `${base}/expenses/${expense.body.id}/receipt`],
];
let allNotFound = true;
for (const [method, path, body] of foreign) {
  const answer = await send(other.jwt, method, path, body);
  if (answer.status !== 404) {
    allNotFound = false;
    console.log(`      ${method} ${path} → ${answer.status}`);
  }
}
check("another user's vehicle, fuel logs, expenses and receipts → 404", allNotFound);

finish();
