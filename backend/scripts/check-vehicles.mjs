// Checks vehicle creation against the running API, the Clerk development instance and a real registration card.
// Usage (API running on :5346): node backend/scripts/check-vehicles.mjs
//   AI_UNAVAILABLE=1 node backend/scripts/check-vehicles.mjs   (API started with an AI provider that cannot answer: only checks the 503)
// Needs front.jpeg and back.jpeg (a registration card) and two cédula PDFs in docs/documents (gitignored, personal data).
// Never prints values read from the documents.
import { readFileSync, readdirSync } from "node:fs";
import { api, check, clerk, finish, getTestToken, runId, upload } from "./lib.mjs";

const documentsFolder = new URL("../../docs/documents/", import.meta.url);
const picture = (name) => ({ bytes: readFileSync(new URL(name, documentsFolder)), name, type: "image/jpeg" });
const cardFiles = () => ({ front: picture("front.jpeg"), back: picture("back.jpeg") });

const main = await getTestToken(`carledger-vehicles-main-${runId}@example.com`);
const other = await getTestToken(`carledger-vehicles-other-${runId}@example.com`);

if (process.env.AI_UNAVAILABLE) {
  const unavailable = await upload("/api/vehicles/card-readings", main.jwt, cardFiles());
  check("AC4 AI unavailable → 503 ai.unavailable", unavailable.status === 503 && unavailable.body.code === "ai.unavailable", `status ${unavailable.status} ${unavailable.body.code ?? ""}`);
  await clerk(`/users/${main.clerkUserId}`, { method: "DELETE" });
  await clerk(`/users/${other.clerkUserId}`, { method: "DELETE" });
  finish();
}

// --- catalogs ---
const types = await api("/api/catalog/vehicle-types", { token: main.jwt });
check("catalog: 11 types and 12 modalities", types.status === 200 && types.body.types?.length === 11 && types.body.modalities?.length === 12, `status ${types.status}`);
const places = await api("/api/catalog/municipalities?query=medellin", { token: main.jwt });
check("catalog: searching 'medellin' finds Medellín (no accents needed)", places.status === 200 && places.body.some((place) => place.name.startsWith("Medell")), `found ${places.body.length}`);
const makes = await api("/api/catalog/makes?query=chev", { token: main.jwt });
check("catalog: makes search finds Chevrolet", makes.status === 200 && makes.body.some((make) => make.name === "Chevrolet"));
const models = await api(`/api/catalog/makes/${makes.body[0].id}/models?query=spark`, { token: main.jwt });
check("catalog: models of a make", models.status === 200 && models.body.length >= 1, `status ${models.status}`);
const unknownMake = await api("/api/catalog/makes/00000000-0000-0000-0000-000000000000/models", { token: main.jwt });
check("catalog: unknown make → 404", unknownMake.status === 404);

// --- reading ---
const notACard = await upload("/api/vehicles/card-readings", main.jwt, { front: { bytes: Buffer.concat([Buffer.from("MZ"), Buffer.alloc(100, 1)]), name: "tarjeta.jpg", type: "image/jpeg" } });
check("an .exe renamed .jpg → 400 document.invalid_file", notACard.status === 400 && notACard.body.code === "document.invalid_file");

const reading = await upload("/api/vehicles/card-readings", main.jwt, cardFiles());
const fields = reading.body.fields ?? {};
check("reading a real card returns the plate, brand, line, year and service", reading.status === 200 && ["plate", "brand", "line", "year", "service", "vehicleClass"].every((name) => fields[name] != null), `status ${reading.status} ${reading.body.code ?? ""}`);
check("reading: type options exist and nothing must-match is unread", reading.body.typeOptions?.length >= 1 && reading.body.unreadFields?.length === 0, `unread: ${reading.body.unreadFields}`);
check("reading: the owner is not sent back", !JSON.stringify(reading.body).toLowerCase().includes("owner"));

const municipalityId = reading.body.suggestedMunicipalityId ?? places.body[0].id;
const form = {
  cardReadingId: reading.body.readingId,
  ...fields,
  type: reading.body.typeOptions?.[0]?.code,
  registrationMunicipalityId: municipalityId,
  km: 45000,
  isInMyName: false,
};
const create = (token, body) => api("/api/vehicles", { token, method: "POST", body });

// --- AC2: a changed year ---
const changedYear = await create(main.jwt, { ...form, year: fields.year - 1 });
const yearDifference = changedYear.body.fields?.find((difference) => difference.field === "year");
check("AC2 a changed year → 400 vehicle.card_mismatch listing year with both values", changedYear.status === 400 && changedYear.body.code === "vehicle.card_mismatch" && yearDifference?.cardValue === String(fields.year) && yearDifference?.formValue === String(fields.year - 1), `status ${changedYear.status} ${changedYear.body.code ?? ""}`);

const changedPlate = await create(main.jwt, { ...form, plate: String(fields.plate).replace(/[0-9]/, "O") });
check("a plate with a 0 changed to O is a difference", changedPlate.status === 400 && changedPlate.body.fields?.some((difference) => difference.field === "plate"), `status ${changedPlate.status}`);

const wrongType = await create(main.jwt, { ...form, type: "Motorcycle" });
check("a type that does not match the card class → 400", wrongType.status === 400 && wrongType.body.code === "vehicle.type_not_allowed", `status ${wrongType.status} ${wrongType.body.code ?? ""}`);

// --- AC3: in my name ---
const noIdCard = await create(main.jwt, { ...form, isInMyName: true });
check("in my name without a cédula → vehicle.id_card_required", noIdCard.status === 400 && noIdCard.body.code === "vehicle.id_card_required", `status ${noIdCard.status} ${noIdCard.body.code ?? ""}`);

const idCardPdfs = readdirSync(documentsFolder).filter((name) => /^c.dula.*\.pdf$/i.test(name));
if (idCardPdfs.length > 0) {
  const idCard = await upload("/api/profile/id-card", main.jwt, { front: { bytes: readFileSync(new URL(idCardPdfs[0], documentsFolder)), name: "cedula.pdf", type: "application/pdf" } });
  // The user corrects the number to one that is surely not the card owner's.
  const confirmed = await api(`/api/profile/id-card/${idCard.body.documentId}`, { token: main.jwt, method: "PUT", body: { documentNumber: "1", lastNames: idCard.body.lastNames, firstNames: idCard.body.firstNames } });
  check("the user's cédula is confirmed", confirmed.status === 200, `status ${confirmed.status}`);
  const otherOwner = await create(main.jwt, { ...form, isInMyName: true });
  check("AC3 in my name with a card of another owner → 400 vehicle.owner_mismatch", otherOwner.status === 400 && otherOwner.body.code === "vehicle.owner_mismatch", `status ${otherOwner.status} ${otherOwner.body.code ?? ""}`);
} else {
  console.log("SKIP  owner checks need a cédula PDF in docs/documents");
}

// --- AC1 + AC3: not in my name → created and flagged ---
const created = await create(main.jwt, form);
check("AC1 correct form → 201 vehicle created", created.status === 201 && created.body.plate === fields.plate && created.body.type === form.type, `status ${created.status} ${created.body.code ?? ""}`);
check("AC3 not in my name → created and flagged (isInUserName false)", created.body.isInUserName === false);

const reused = await create(main.jwt, form);
check("the same reading cannot be used twice → 404", reused.status === 404 && reused.body.code === "document.not_found", `status ${reused.status}`);

const secondReading = await upload("/api/vehicles/card-readings", main.jwt, cardFiles());
const duplicate = await create(main.jwt, { ...form, cardReadingId: secondReading.body.readingId });
check("the same plate again → 409 vehicle.plate_taken", duplicate.status === 409 && duplicate.body.code === "vehicle.plate_taken", `status ${duplicate.status} ${duplicate.body.code ?? ""}`);

const thirdReading = await upload("/api/vehicles/card-readings", main.jwt, cardFiles());
const foreign = await create(other.jwt, { ...form, cardReadingId: thirdReading.body.readingId });
check("another user using my reading → 404", foreign.status === 404 && foreign.body.code === "document.not_found", `status ${foreign.status}`);
console.log(`      verify in the database: select count(*) from vehicles where user_id = (select id from users where clerk_user_id = '${main.clerkUserId}')  (expect 1)`);

await clerk(`/users/${main.clerkUserId}`, { method: "DELETE" });
await clerk(`/users/${other.clerkUserId}`, { method: "DELETE" });
finish();
