import { fields, relationships, sampleTrace, validateTrace } from "./trace.js?v=4";
import { deleteProfile, listProfiles, listTraces, saveProfile, writeTrace } from "./storage.js?v=4";
import { removeResource, resourceTypes, updateResources } from "./resources.js?v=4";

const hosted = document.body.dataset.workspaceMode === "server";
const get = id => document.getElementById(id);
const form = get("trace-form");
const detail = get("detail");
const list = get("trace-list");
const title = get("trace-title");
const edit = get("edit-trace");
const connection = get("connection");
if (hosted) {
  form.querySelector('[type="submit"]').textContent = "Save project";
}

let records = [];
let example;
let selected;
let draft;
let saving = false;
let profiles = [];
let activeProfile;
let editingProfile;
let editingResource;
const profileSelect = get("profile-select");
const profileForm = get("profile-form");
const profileDialog = get("profile-dialog");
const resourceForm = get("resource-form");
const resourceDialog = get("resource-dialog");
const kindSelect = resourceForm.elements.namedItem("kind");

for (const [kind, type] of Object.entries(resourceTypes)) kindSelect.add(new Option(type.label, kind));

function report(text, error = false) {
  const message = get("message");
  message.textContent = text;
  message.classList.toggle("error", error);
}

function renderList() {
  const buttons = [example, ...records].filter(Boolean).map(record => {
    const button = document.createElement("button");
    button.type = "button";
    button.className = "trace-button";
    button.textContent = record.title;
    if (record.id === selected?.id) button.setAttribute("aria-current", "true");
    button.addEventListener("click", () => show(record, true));
    return button;
  });
  list.replaceChildren(...buttons);
}

function section(heading, entries) {
  const container = document.createElement("section");
  container.className = "trace-section";
  const label = document.createElement("h3");
  label.textContent = heading;
  const data = document.createElement("dl");
  for (const [key, value] of entries) {
    const term = document.createElement("dt");
    term.textContent = key;
    const description = document.createElement("dd");
    description.textContent = value;
    data.append(term, description);
  }
  container.append(label, data);
  return container;
}

function show(record, focus = false) {
  if (saving) return;
  selected = record;
  draft = undefined;
  renderList();
  form.hidden = true;
  detail.hidden = false;
  edit.hidden = !record;
  get("delete-trace").hidden = !record || record === example;
  get("export-project").hidden = !record || record === example;
  get("resources").hidden = !record || record === example;
  if (record && record !== example) renderResources(record.resources ?? []);
  edit.textContent = record === example ? "Use as template" : "Edit trace";
  title.textContent = record?.title ?? "No saved projects";
  get("trace-kind").textContent = record ? (record === example ? "Synthetic example" : (hosted ? "Saved to workspace" : "Saved on this device")) : "";
  report("");
  detail.replaceChildren();
  if (record) {
    const ids = record.references ?? {};
    detail.append(
      section("Research question", [["Question", record.question]]),
      section("Claim and evidence", [
        ["Claim", record.claim], ["Relationship", record.relationship],
        ["Limitation", record.limitation || "Unspecified"],
        ["Dataset", record.dataset], ["Source", record.source],
      ]),
      section("Experiment run", [
        ["Run", ids.run ?? record.id], ["Method", record.method],
        ["Configuration", record.configuration], ["Reported result", record.result],
      ]),
    );
  }
  if (focus) title.focus();
}

function openForm(record) {
  if (saving || !activeProfile) return;
  draft = record === example ? undefined : record;
  form.reset();
  if (record) {
    for (const key of fields) form.elements.namedItem(key).value = record[key] ?? "";
  }
  title.textContent = draft ? "Edit trace" : "New trace";
  get("trace-kind").textContent = "";
  detail.hidden = true;
  edit.hidden = true;
  get("delete-trace").hidden = true;
  get("export-project").hidden = true;
  get("resources").hidden = true;
  form.hidden = false;
  report("");
  form.elements.namedItem("title").focus();
}

form.addEventListener("submit", async event => {
  event.preventDefault();
  if (saving) return;
  const submit = form.querySelector('[type="submit"]');
  saving = true;
  submit.disabled = true;
  try {
    const content = validateTrace(Object.fromEntries(new FormData(form)));
    const revision = draft?.revision ?? 0;
    const record = {
      ...draft, ...content, ownerId: activeProfile.id,
      id: draft?.id ?? crypto.randomUUID(), revision: revision + 1,
    };
    await writeTrace(record, activeProfile.id, revision);
    records = [record, ...records.filter(item => item.id !== record.id)];
    saving = false;
    show(record, true);
    report(hosted ? "Project saved." : "Trace saved on this device.");
  } catch (error) {
    report(error.message, true);
  } finally {
    submit.disabled = false;
    saving = false;
  }
});

get("new-trace").addEventListener("click", () => openForm());
get("cancel").addEventListener("click", () => show(selected, true));
edit.addEventListener("click", () => openForm(selected));

function updateConnection() {
  const online = navigator.onLine;
  const ready = Boolean(navigator.serviceWorker?.controller);
  connection.textContent = ready
    ? (online ? "Ready offline" : "Offline")
    : (online ? "Preparing offline access" : "Offline access unavailable");
}

async function initialize() {
  get("new-trace").disabled = true;
  get("manage-profiles").disabled = true;
  const [fixtureResult, profileResult] = await Promise.allSettled([
    fetch(document.body.dataset.workspaceFixture ?? "./trace-example.json").then(response => {
      if (!response.ok) throw new Error("Example unavailable");
      return response.json();
    }),
    listProfiles(),
  ]);
  if (fixtureResult.status === "fulfilled") example = sampleTrace(fixtureResult.value);
  try {
    if (profileResult.status === "rejected") throw profileResult.reason;
    profiles = profileResult.value;
    await activateProfile(profiles.find(profile => profile.id === rememberedProfile()) ?? profiles[0]);
    get("new-trace").disabled = false;
    get("manage-profiles").disabled = false;
    get("import-project").hidden = !hosted;
  } catch {
    show(example);
    report(hosted ? "Could not load the workspace. Sign in again or reload the page." : "Device storage is unavailable. Close older tabs and reload.", true);
  }
}

if (!hosted) {
  window.addEventListener("online", updateConnection);
  window.addEventListener("offline", updateConnection);
  let hadController = Boolean(navigator.serviceWorker?.controller);
  navigator.serviceWorker?.addEventListener("controllerchange", () => {
    updateConnection();
    if (hadController) {
      if (saving || !form.hidden || profileDialog.open || resourceDialog.open) {
        report("Update ready. Finish your changes, then reload.");
      } else {
        window.location.reload();
      }
    }
    hadController = true;
  });
  updateConnection();
  if (navigator.serviceWorker) {
    navigator.serviceWorker.register("./sw.js").catch(() => {
      connection.textContent = "Offline access unavailable";
    });
  } else {
    connection.textContent = "Offline access unavailable";
  }
}
initialize();
function rememberedProfile(id) {
  try {
    if (id) localStorage.setItem("researchtrace:profile", id);
    return localStorage.getItem("researchtrace:profile");
  } catch {
    return undefined;
  }
}

async function activateProfile(profile) {
  profileSelect.disabled = true;
  saving = true;
  try {
    const nextRecords = await listTraces(profile.id);
    activeProfile = profile;
    records = nextRecords;
    rememberedProfile(profile.id);
    profileSelect.replaceChildren(...profiles.map(item => new Option(item.name, item.id)));
    profileSelect.value = profile.id;
  } finally {
    saving = false;
    profileSelect.disabled = false;
  }
  show(records[0] ?? example);
}

function profileEditor(profile) {
  editingProfile = profile;
  profileForm.elements.namedItem("name").value = profile?.name ?? "";
  get("delete-profile").hidden = !profile;
  get("profile-message").textContent = "";
}

profileSelect.addEventListener("change", async () => {
  if (saving) {
    profileSelect.value = activeProfile.id;
    return;
  }
  const profile = profiles.find(item => item.id === profileSelect.value);
  try {
    await activateProfile(profile);
  } catch (error) {
    profileSelect.value = activeProfile.id;
    report(error.message, true);
  }
});

get("manage-profiles").addEventListener("click", () => {
  if (saving) return;
  profileEditor(activeProfile);
  profileDialog.showModal();
});
get("new-profile").addEventListener("click", () => {
  if (saving) return;
  profileEditor(undefined);
  profileForm.elements.namedItem("name").focus();
});
get("close-profiles").addEventListener("click", () => {
  if (!saving) profileDialog.close();
});

async function changeProfile(operation, id) {
  if (saving) return;
  saving = true;
  try {
    await operation();
    profiles = await listProfiles();
    await activateProfile(profiles.find(item => item.id === id) ?? profiles[0]);
    profileDialog.close();
  } catch (error) {
    get("profile-message").textContent = error.message;
  } finally {
    saving = false;
  }
}

profileForm.addEventListener("submit", event => {
  event.preventDefault();
  const name = profileForm.elements.namedItem("name").value.trim();
  if (!name) {
    get("profile-message").textContent = "Enter a profile name.";
    return;
  }
  const revision = editingProfile?.revision ?? 0;
  const profile = { id: editingProfile?.id ?? crypto.randomUUID(), name, revision: revision + 1 };
  changeProfile(() => saveProfile(profile, revision), profile.id);
});
get("delete-profile").addEventListener("click", () => {
  if (!editingProfile || !confirm("Delete this local profile?")) return;
  const profile = editingProfile;
  changeProfile(() => deleteProfile(profile));
});
get("delete-trace").addEventListener("click", async () => {
  if (!selected || selected === example || saving || !confirm("Delete this project and its records?")) return;
  const record = selected;
  saving = true;
  try {
    await writeTrace(record, activeProfile.id, record.revision, true);
    records = records.filter(item => item.id !== record.id);
    saving = false;
    show(records[0] ?? example, true);
    report("Project deleted.");
  } catch (error) {
    report(error.message, true);
  } finally {
    saving = false;
  }
});

function renderResources(items) {
  const groups = Object.entries(resourceTypes).map(([kind, type]) => {
    const group = document.createElement("section");
    const heading = document.createElement("h4");
    heading.textContent = type.label;
    group.append(heading);
    for (const item of items.filter(record => record.kind === kind)) {
      const entries = [["Title", item.title], ...Object.entries(type.fields).map(([key, label]) => [label, item[key] || "Unspecified"])];
      for (const [key, [label]] of Object.entries(type.links ?? {})) {
        entries.push([label, items.find(record => record.id === item[key])?.title ?? "Unavailable"]);
      }
      if (item.relationship) entries.push(["Relationship", item.relationship]);
      const card = section(item.title, entries.slice(1));
      const actions = document.createElement("div");
      actions.className = "actions record-actions";
      for (const [label, action] of [
        ["Edit", () => openResource(item)],
        ["Delete", () => {
          if (confirm("Delete this project record?")) updateProjectRecords(records => removeResource(records, item.id));
        }],
      ]) {
        const button = document.createElement("button");
        button.textContent = label;
        button.setAttribute("aria-label", label + " " + item.title);
        button.addEventListener("click", action);
        actions.append(button);
      }
      card.append(actions);
      group.append(card);
    }
    return group;
  }).filter(group => group.children.length > 1);
  const empty = document.createElement("p");
  empty.textContent = "Add datasets, publications, claims, evidence links, or runs.";
  get("resource-list").replaceChildren(...(groups.length ? groups : [empty]));
}

function resourceField(name, label, control, value, required = true) {
  const container = document.createElement("label");
  const caption = document.createElement("span");
  caption.id = "resource-label-" + name;
  caption.textContent = label;
  container.append(caption);
  control.setAttribute("aria-labelledby", caption.id);
  control.name = name;
  control.required = required;
  control.value = value ?? "";
  container.append(control);
  return container;
}

function drawResourceFields() {
  const kind = kindSelect.value;
  const type = resourceTypes[kind];
  const values = editingResource ?? {};
  const controls = Object.entries(type.fields).map(([key, label]) => {
    const input = document.createElement("textarea");
    input.maxLength = 2000;
    return resourceField(key, label, input, values[key], key !== "limitation");
  });
  for (const [key, [label, kinds]] of Object.entries(type.links ?? {})) {
    const select = document.createElement("select");
    select.add(new Option("Choose " + label.toLowerCase(), ""));
    for (const item of (selected.resources ?? []).filter(item => kinds.includes(item.kind))) {
      select.add(new Option(item.title, item.id));
    }
    controls.push(resourceField(key, label, select, values[key]));
  }
  if (kind === "evidence") {
    const relation = document.createElement("select");
    for (const label of relationships) relation.add(new Option(label, label));
    controls.push(resourceField("relationship", "Relationship", relation, values.relationship ?? relationships[0]));
  }
  get("resource-fields").replaceChildren(...controls);
}

function openResource(resource) {
  if (saving) return;
  editingResource = resource;
  resourceForm.reset();
  kindSelect.value = resource?.kind ?? "dataset";
  kindSelect.disabled = Boolean(resource);
  resourceForm.elements.namedItem("title").value = resource?.title ?? "";
  get("resource-message").textContent = "";
  drawResourceFields();
  resourceDialog.showModal();
}

async function updateProjectRecords(change) {
  if (saving) return;
  saving = true;
  try {
    const updated = { ...selected, resources: change(selected.resources ?? []), revision: selected.revision + 1 };
    await writeTrace(updated, activeProfile.id, selected.revision);
    records = records.map(item => item.id === updated.id ? updated : item);
    resourceDialog.close();
    saving = false;
    show(updated);
    report("Project records updated.");
  } catch (error) {
    if (resourceDialog.open) get("resource-message").textContent = error.message;
    else report(error.message, true);
  } finally {
    saving = false;
  }
}

get("add-resource").addEventListener("click", () => openResource());
get("close-resource").addEventListener("click", () => {
  if (!saving) resourceDialog.close();
});
kindSelect.addEventListener("change", drawResourceFields);
resourceForm.addEventListener("submit", event => {
  event.preventDefault();
  const data = Object.fromEntries(new FormData(resourceForm));
  const item = { ...data, id: editingResource?.id ?? crypto.randomUUID(), kind: kindSelect.value };
  updateProjectRecords(records => updateResources(records, item));
});

get("export-project").addEventListener("click", () => {
  if (!selected || selected === example || saving) return;
  const trace = { ...validateTrace(selected), resources: selected.resources ?? [] };
  const data = JSON.stringify({ format: "researchtrace-project", version: 1, trace }, null, 2);
  const link = document.createElement("a");
  link.href = URL.createObjectURL(new Blob([data], { type: "application/json" }));
  link.download = "researchtrace-project.json";
  link.click();
  setTimeout(() => URL.revokeObjectURL(link.href), 1000);
});

const projectFile = get("project-file");
get("import-project").addEventListener("click", () => {
  if (!saving && form.hidden) projectFile.click();
});
projectFile.addEventListener("change", async () => {
  const file = projectFile.files[0];
  projectFile.value = "";
  if (!file || saving || !hosted) return;
  saving = true;
  try {
    if (file.size > 2 * 1024 * 1024) throw new Error("Choose a project export under 2 MB.");
    const data = JSON.parse(await file.text());
    if (data.format !== "researchtrace-project" || data.version !== 1) throw new Error("Choose a ResearchTrace project export.");
    const record = {
      ...validateTrace(data.trace),
      resources: data.trace.resources ?? [],
      id: crypto.randomUUID(), ownerId: activeProfile.id, revision: 1,
    };
    await writeTrace(record, activeProfile.id, 0);
    records = [record, ...records];
    saving = false;
    show(record, true);
    report("Project imported.");
  } catch (error) {
    report(error.message, true);
  } finally {
    saving = false;
  }
});
