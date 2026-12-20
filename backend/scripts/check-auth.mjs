// Checks authentication and the profile endpoints against the running API and the Clerk development instance.
// Usage (API running on :5346): node backend/scripts/check-auth.mjs
// Reads Clerk__SecretKey and Clerk__Authority from the repo-root .env; never prints them.
import { readFileSync, readdirSync } from "node:fs";
import { generateKeyPairSync, createSign } from "node:crypto";

const apiUrl = process.env.API_URL ?? "http://localhost:5346";
const env = Object.fromEntries(
  readFileSync(new URL("../../.env", import.meta.url), "utf8")
    .split(/\r?\n/)
    .filter((line) => line && !line.startsWith("#") && line.includes("="))
    .map((line) => [line.slice(0, line.indexOf("=")), line.slice(line.indexOf("=") + 1)]),
);
const secretKey = env.Clerk__SecretKey;
const authority = env.Clerk__Authority;
const runId = Date.now();

let failures = 0;
function check(name, passed, detail = "") {
  console.log(`${passed ? "PASS" : "FAIL"}  ${name}${detail ? " — " + detail : ""}`);
  if (!passed) failures++;
}

async function clerk(path, options = {}) {
  const response = await fetch(`https://api.clerk.com/v1${path}`, {
    ...options,
    headers: { Authorization: `Bearer ${secretKey}`, "Content-Type": "application/json" },
  });
  return { status: response.status, body: await response.json().catch(() => ({})) };
}

async function getTestToken(email) {
  const found = await clerk(`/users?email_address=${encodeURIComponent(email)}`);
  let user = Array.isArray(found.body) ? found.body[0] : undefined;
  if (!user) {
    const created = await clerk("/users", {
      method: "POST",
      body: JSON.stringify({ email_address: [email], skip_password_requirement: true }),
    });
    user = created.body;
  }
  const session = await clerk("/sessions", { method: "POST", body: JSON.stringify({ user_id: user.id }) });
  const token = await clerk(`/sessions/${session.body.id}/tokens`, { method: "POST", body: "{}" });
  return { jwt: token.body.jwt, clerkUserId: user.id };
}

function forgeToken(subject) {
  const { privateKey } = generateKeyPairSync("rsa", { modulusLength: 2048 });
  const encode = (value) => Buffer.from(JSON.stringify(value)).toString("base64url");
  const header = encode({ alg: "RS256", typ: "JWT", kid: "other-instance" });
  const now = Math.floor(Date.now() / 1000);
  const payload = encode({ sub: subject, iss: authority, iat: now, exp: now + 300 });
  const signature = createSign("RSA-SHA256").update(`${header}.${payload}`).sign(privateKey).toString("base64url");
  return `${header}.${payload}.${signature}`;
}

async function upload(path, token, files) {
  const form = new FormData();
  for (const [field, { bytes, name, type }] of Object.entries(files)) {
    form.append(field, new Blob([bytes], { type }), name);
  }
  const response = await fetch(`${apiUrl}${path}`, { method: "POST", headers: { Authorization: `Bearer ${token}` }, body: form });
  return { status: response.status, body: await response.json().catch(() => ({})) };
}

async function download(path, token) {
  const response = await fetch(`${apiUrl}${path}`, { headers: { Authorization: `Bearer ${token}` } });
  return { status: response.status, bytes: Buffer.from(await response.arrayBuffer()) };
}

async function api(path, { token, method = "GET", body } = {}) {
  const response = await fetch(`${apiUrl}${path}`, {
    method,
    headers: { ...(token ? { Authorization: `Bearer ${token}` } : {}), ...(body ? { "Content-Type": "application/json" } : {}) },
    body: body ? JSON.stringify(body) : undefined,
  });
  return { status: response.status, body: await response.json().catch(() => ({})) };
}

const health = await api("/health");
check("health is anonymous", health.status === 200, `status ${health.status}`);

const noToken = await api("/api/profile");
check("AC1 no token → 401", noToken.status === 401, `status ${noToken.status}`);

const garbage = await api("/api/profile", { token: "not.a.token" });
check("AC1 garbage token → 401", garbage.status === 401, `status ${garbage.status}`);

const forged = await api("/api/profile", { token: forgeToken("user_forged") });
check("AC1 token signed by another key (other instance) → 401", forged.status === 401, `status ${forged.status}`);

const { jwt, clerkUserId } = await getTestToken(`carledger-check-main-${runId}@example.com`);
const profile = await api("/api/profile", { token: jwt });
check("AC1 valid test-user token → 200", profile.status === 200, `status ${profile.status}`);
check("AC6 a new user gets 15 alert lead days", profile.body.alertLeadDays === 15, `got ${profile.body.alertLeadDays}`);
check("onboarding is not complete yet", profile.body.isOnboardingComplete === false);

// AC2: a brand-new Clerk user whose first requests arrive together must end up as one user.
const fresh = await getTestToken(`carledger-check-parallel-${runId}@example.com`);
const parallel = await Promise.all([1, 2, 3, 4, 5].map(() => api("/api/profile", { token: fresh.jwt })));
check("AC2 five parallel first calls all answer 200", parallel.every((r) => r.status === 200), parallel.map((r) => r.status).join(","));
console.log(`      verify in the database: select count(*) from users where clerk_user_id = '${fresh.clerkUserId}'  (expect 1)`);

const invalidDays = await api("/api/profile", { token: jwt, method: "PUT", body: { fullName: "Prueba Check", alertLeadDays: 7 } });
check("AC6 alertLeadDays 7 → 400 profile.invalid_alert_lead_days", invalidDays.status === 400 && invalidDays.body.code === "profile.invalid_alert_lead_days", `status ${invalidDays.status} ${invalidDays.body.code ?? ""}`);

const saved = await api("/api/profile", { token: jwt, method: "PUT", body: { fullName: "Prueba Check", alertLeadDays: 20 } });
check("AC6 alertLeadDays 20 → saved", saved.status === 200 && saved.body.alertLeadDays === 20);

const reread = await api("/api/profile", { token: jwt });
check("AC6 GET returns the saved value", reread.body.alertLeadDays === 20 && reread.body.fullName === "Prueba Check");

const wrongConsent = await api("/api/profile/consent", { token: jwt, method: "POST", body: { version: "old" } });
check("consent with an old version → 400", wrongConsent.status === 400 && wrongConsent.body.code === "profile.invalid_consent_version");

const consent = await api("/api/profile/consent", { token: jwt, method: "POST", body: { version: reread.body.consentVersion ?? "2026-12-20" } });
check("consent with the current version → onboarding complete", consent.status === 200 && consent.body.isOnboardingComplete === true, `status ${consent.status}`);


// --- ID card (AC3, AC4, AC5): needs the cédula PDFs of docs/documents (gitignored, personal data) ---
const documentsFolder = new URL("../../docs/documents/", import.meta.url);
const idCardPdfs = readdirSync(documentsFolder).filter((name) => /^c.dula.*\.pdf$/i.test(name));
if (idCardPdfs.length < 2) {
  console.log("SKIP  ID card checks need two cédula PDFs in docs/documents");
} else {
  const pdf = (name) => ({ bytes: readFileSync(new URL(name, documentsFolder)), name: "cedula.pdf", type: "application/pdf" });

  const fakeExe = await upload("/api/profile/id-card", jwt, {
    front: { bytes: Buffer.concat([Buffer.from("MZ"), Buffer.alloc(200, 1)]), name: "foto.jpg", type: "image/jpeg" },
  });
  check("AC5 an .exe renamed .jpg → 400 document.invalid_file", fakeExe.status === 400 && fakeExe.body.code === "document.invalid_file", `status ${fakeExe.status} ${fakeExe.body.code ?? ""}`);

  const noFront = await upload("/api/profile/id-card", jwt, {});
  check("upload without a front → 400", noFront.status === 400 && noFront.body.code === "document.invalid_file");

  const first = await upload("/api/profile/id-card", jwt, { front: pdf(idCardPdfs[0]) });
  const readOk = first.status === 200 && Boolean(first.body.documentNumber) && Boolean(first.body.lastNames) && Boolean(first.body.firstNames);
  check("AC3 a real cédula returns number and names", readOk, `status ${first.status} ${first.body.code ?? ""}`);

  const confirmFirst = await api(`/api/profile/id-card/${first.body.documentId}`, { token: jwt, method: "PUT", body: { documentNumber: first.body.documentNumber, lastNames: first.body.lastNames, firstNames: first.body.firstNames, birthDate: first.body.birthDate } });
  check("confirming the reading → 200", confirmFirst.status === 200, `status ${confirmFirst.status}`);

  const again = await api(`/api/profile/id-card/${first.body.documentId}`, { token: jwt, method: "PUT", body: { documentNumber: first.body.documentNumber } });
  check("confirming twice → 409", again.status === 409 && again.body.code === "document.already_confirmed");

  const profileAfter = await api("/api/profile", { token: jwt });
  check("profile shows the cédula is uploaded", profileAfter.body.hasIdCard === true);

  const front = await download(`/api/profile/id-card/${first.body.documentId}/front`, jwt);
  check("owner downloads the front, decrypted (a PDF)", front.status === 200 && front.bytes.subarray(0, 5).toString() === "%PDF-", `status ${front.status}`);

  const foreign = await download(`/api/profile/id-card/${first.body.documentId}/front`, fresh.jwt);
  check("another user downloading it → 404", foreign.status === 404, `status ${foreign.status}`);

  const foreignConfirm = await api(`/api/profile/id-card/${first.body.documentId}`, { token: fresh.jwt, method: "PUT", body: { documentNumber: "1" } });
  check("another user confirming it → 404", foreignConfirm.status === 404, `status ${foreignConfirm.status}`);

  const second = await upload("/api/profile/id-card", jwt, { front: pdf(idCardPdfs[1]) });
  const confirmSecond = await api(`/api/profile/id-card/${second.body.documentId}`, { token: jwt, method: "PUT", body: { documentNumber: second.body.documentNumber, lastNames: second.body.lastNames, firstNames: second.body.firstNames } });
  const history = await api("/api/profile/id-card", { token: jwt });
  const isNewCurrent = history.body.current?.documentId === second.body.documentId;
  check("AC4 a second cédula keeps the first in history", confirmSecond.status === 200 && history.body.history?.length === 2 && isNewCurrent, `history ${history.body.history?.length}`);
  console.log(`      verify in the database: select identity_document_number from users where clerk_user_id = '${clerkUserId}'  (expect text that is not the number)`);
}

await clerk(`/users/${fresh.clerkUserId}`, { method: "DELETE" });
await clerk(`/users/${clerkUserId}`, { method: "DELETE" });

console.log(failures === 0 ? "\nAll checks passed." : `\n${failures} check(s) failed.`);
process.exit(failures === 0 ? 0 : 1);
