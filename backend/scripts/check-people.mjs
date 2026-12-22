// Checks BC-08 (people, documents, assignments, generic client, vehicles with their people) against the running API,
// the Clerk development instance, a real registration card and a real cédula.
// Usage (API running, model available): node backend/scripts/check-people.mjs   (API_URL=http://localhost:5347 for another port)
// Needs front.jpeg and back.jpeg (a registration card) and cedula.pdf (a cédula, both sides) in docs/documents (gitignored).
// Never prints values read from the documents.
import { readFileSync } from "node:fs";
import { api, apiUrl, check, download, finish, getTestToken, runId, upload } from "./lib.mjs";

const documentsFolder = new URL("../../docs/documents/", import.meta.url);
const picture = (name, type = "image/jpeg") => ({ bytes: readFileSync(new URL(name, documentsFolder)), name, type });
const send = (token, method, path, body) => api(path, { token, method, body });
const person = (fullName, extra = {}) => ({ fullName, role: "Driver", licenceCategories: [], ...extra });

const main = await getTestToken(`carledger-people-main-${runId}@example.com`);
const other = await getTestToken(`carledger-people-other-${runId}@example.com`);
await send(main.jwt, "GET", "/api/profile");

// A vehicle to work with: read the card and create it.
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

// --- people ---
const list = await send(main.jwt, "GET", "/api/people");
const generic = list.body.items?.find((item) => item.isGenericClient);
check("list: every account has \"Cliente ocasional\" first", list.status === 200 && list.body.items?.[0]?.isGenericClient === true, `status ${list.status}`);
const pedro = await send(main.jwt, "POST", "/api/people", person("Pedro Prueba", { phone: "3001234567", licenceCategories: [{ category: "C1", expiryDate: "2030-01-01" }] }));
check("create → 201 with licence state", pedro.status === 201 && pedro.body.licenceCategories?.[0]?.category === "C1" && pedro.body.licenceStatus === "UpToDate", `status ${pedro.status} ${pedro.body.code ?? ""}`);
const ana = await send(main.jwt, "POST", "/api/people", person("Ana Prueba", { documentType: "CitizenshipCard", documentNumber: "900100200" }));
const repeated = await send(main.jwt, "POST", "/api/people", person("Otra Prueba", { documentType: "CitizenshipCard", documentNumber: "900100200" }));
check("same document twice → 409 person.document_taken", ana.status === 201 && repeated.status === 409 && repeated.body.code === "person.document_taken", `${repeated.status} ${repeated.body.code}`);
const search = await send(main.jwt, "GET", "/api/people?query=pedro");
check("search by name", search.status === 200 && search.body.total === 1 && search.body.items[0].fullName === "Pedro Prueba", `total ${search.body.total}`);

// --- AC4: "Cliente ocasional" is locked ---
const editGeneric = await send(main.jwt, "PUT", `/api/people/${generic?.id}`, person("Otro nombre"));
const inactivateGeneric = await send(main.jwt, "POST", `/api/people/${generic?.id}/inactivate`);
check("AC4 editing or inactivating \"Cliente ocasional\" → 409 person.generic_locked", editGeneric.status === 409 && inactivateGeneric.status === 409 && editGeneric.body.code === "person.generic_locked", `${editGeneric.status} / ${inactivateGeneric.status}`);

// --- assignments ---
const assign = await send(main.jwt, "POST", `/api/vehicles/${vehicleId}/assignments`, { personId: pedro.body.id, role: "MainDriver" });
const vehicleType = created.body.type;
check("assign → 201; a C1 licence in a private vehicle gets the category warning", assign.status === 201 && assign.body.warnings?.some((warning) => warning.code === "assignment.licence_category"), `status ${assign.status} type ${vehicleType} warnings ${(assign.body.warnings ?? []).map((warning) => warning.code).join(",")}`);
const twice = await send(main.jwt, "POST", `/api/vehicles/${vehicleId}/assignments`, { personId: pedro.body.id, role: "Helper" });
check("same person twice in the vehicle → 409 assignment.already_assigned", twice.status === 409 && twice.body.code === "assignment.already_assigned", `${twice.status} ${twice.body.code}`);
const helper = await send(main.jwt, "POST", `/api/vehicles/${vehicleId}/assignments`, { personId: ana.body.id, role: "Helper" });
const vehicleList = await send(main.jwt, "GET", "/api/vehicles");
const detail = await send(main.jwt, "GET", `/api/vehicles/${vehicleId}`);
check("vehicle list and detail show the assigned people with their role", helper.status === 201 && vehicleList.body.items?.[0]?.assignedPeople?.length === 2 && detail.body.assignedPeople?.[0]?.role === "MainDriver", JSON.stringify(detail.body.assignedPeople?.map((item) => item.role)));
const ended = await send(main.jwt, "POST", `/api/assignments/${helper.body.id}/end`, {});
const assignments = await send(main.jwt, "GET", `/api/vehicles/${vehicleId}/assignments`);
check("end assignment → history; current keeps the driver", ended.status === 200 && ended.body.validTo && assignments.body.current?.length === 1 && assignments.body.history?.length === 1, `${ended.status} current ${assignments.body.current?.length} history ${assignments.body.history?.length}`);

// --- AC1: inactivating ends the current assignments, the person and the history stay ---
const inactivated = await send(main.jwt, "POST", `/api/people/${pedro.body.id}/inactivate`);
const afterInactivate = await send(main.jwt, "GET", `/api/vehicles/${vehicleId}/assignments`);
check("AC1 inactivate → Inactive, its assignment ended today, still in the history", inactivated.status === 200 && inactivated.body.status === "Inactive" && inactivated.body.assignments?.[0]?.validTo != null && afterInactivate.body.current?.length === 0 && afterInactivate.body.history?.length === 2, `${inactivated.status} current ${afterInactivate.body.current?.length}`);
const assignInactive = await send(main.jwt, "POST", `/api/vehicles/${vehicleId}/assignments`, { personId: pedro.body.id, role: "MainDriver" });
check("an inactive person cannot be assigned → 400 person.inactive", assignInactive.status === 400 && assignInactive.body.code === "person.inactive", `${assignInactive.status} ${assignInactive.body.code}`);
const activated = await send(main.jwt, "POST", `/api/people/${pedro.body.id}/activate`);
check("activate → Active", activated.status === 200 && activated.body.status === "Active", `${activated.status}`);

// --- document: a real cédula for a person typed with another name ---
const form = new FormData();
form.append("type", "IdentityCard");
const cedula = picture("cedula.pdf", "application/pdf");
form.append("front", new Blob([cedula.bytes], { type: cedula.type }), cedula.name);
const uploadResponse = await fetch(`${apiUrl}/api/people/${pedro.body.id}/document`, { method: "POST", headers: { Authorization: `Bearer ${main.jwt}` }, body: form });
const uploaded = { status: uploadResponse.status, body: await uploadResponse.json().catch(() => ({})) };
const differenceFields = (uploaded.body.differences ?? []).map((difference) => difference.field);
check("document: cédula read, saved as current, name difference reported, person still saved", uploaded.status === 201 && uploaded.body.document?.isCurrent === true && differenceFields.includes("fullName") && uploaded.body.person?.fullName === "Pedro Prueba", `status ${uploaded.status} ${uploaded.body.code ?? ""} differences: ${differenceFields.join(",")}`);
check("document: the number read fills the empty document of the person", uploaded.body.person?.documentType === "CitizenshipCard" && typeof uploaded.body.person?.documentNumber === "string", "value not printed");
const file = await download(`/api/people/${pedro.body.id}/documents/${uploaded.body.document?.documentId}/front`, main.jwt);
check("document: authenticated download of the front", file.status === 200 && file.bytes.length > 0, `status ${file.status}`);
const badType = await send(main.jwt, "POST", `/api/people/${pedro.body.id}/document`);
check("document without files → 4xx with a code", badType.status >= 400 && badType.status < 500, `status ${badType.status}`);

// --- another user's data → 404 ---
const foreign = [
  ["GET", `/api/people/${pedro.body.id}`], ["PUT", `/api/people/${pedro.body.id}`, person("X")], ["POST", `/api/people/${pedro.body.id}/inactivate`],
  ["GET", `/api/vehicles/${vehicleId}/assignments`], ["POST", `/api/vehicles/${vehicleId}/assignments`, { personId: pedro.body.id, role: "MainDriver" }],
  ["POST", `/api/assignments/${assign.body.id}/end`, {}], ["GET", `/api/people/${pedro.body.id}/documents/${uploaded.body.document?.documentId}/front`],
];
let allNotFound = true;
for (const [method, path, body] of foreign) {
  const answer = await send(other.jwt, method, path, body);
  if (answer.status !== 404) {
    allNotFound = false;
    console.log(`      ${method} ${path} → ${answer.status}`);
  }
}
check("another user's people, assignments and documents → 404", allNotFound);
check("another user's list has only their own \"Cliente ocasional\"", (await send(other.jwt, "GET", "/api/people")).body.total === 1);

finish();
