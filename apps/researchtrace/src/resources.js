import { relationships } from "./trace.js?v=4";

export const resourceTypes = {
  dataset: { label: "Dataset", fields: { source: "Original source", license: "License or license status" } },
  publication: { label: "Publication", fields: { authors: "Authors", locator: "DOI or source locator" } },
  claim: { label: "Claim", fields: { statement: "Statement" } },
  run: { label: "Run", fields: { method: "Method", configuration: "Configuration", result: "Reported result" },
    links: { datasetId: ["Input dataset", ["dataset"]] } },
  evidence: { label: "Evidence link", fields: { limitation: "Limitation" },
    links: { claimId: ["Claim", ["claim"]], sourceId: ["Source", ["dataset", "publication", "run"]] } },
};

export function updateResources(records, input) {
  const type = resourceTypes[input.kind];
  if (!Object.hasOwn(resourceTypes, input.kind)) throw new Error("Choose a record type.");
  const existing = records.find(item => item.id === input.id);
  if (existing && existing.kind !== input.kind) throw new Error("Record type cannot change.");
  const result = { id: input.id, kind: input.kind, title: String(input.title ?? "").trim() };
  if (!result.title) throw new Error("Enter a title.");
  for (const [name, label] of Object.entries(type.fields)) {
    result[name] = String(input[name] ?? "").trim();
    if (!result[name] && name !== "limitation") throw new Error(`Enter ${label.toLowerCase()}.`);
  }
  for (const [name, [label, kinds]] of Object.entries(type.links ?? {})) {
    const target = records.find(item => item.id === input[name] && kinds.includes(item.kind));
    if (!target) throw new Error(`Select a valid ${label.toLowerCase()} from this project.`);
    result[name] = target.id;
  }
  if (input.kind === "evidence") {
    if (!relationships.includes(input.relationship)) throw new Error("Select an evidence relationship.");
    result.relationship = input.relationship;
  }
  return existing ? records.map(item => item.id === result.id ? result : item) : [...records, result];
}

export function removeResource(records, id) {
  if (records.some(item => Object.keys(resourceTypes[item.kind].links ?? {}).some(key => item[key] === id))) {
    throw new Error("Remove or change the records linked to this item first.");
  }
  return records.filter(item => item.id !== id);
}