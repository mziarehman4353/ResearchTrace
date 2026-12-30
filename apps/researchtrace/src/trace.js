export const relationships = ["Supports", "Contradicts", "Provides context"];

export const fields = [
  "title", "question", "claim", "relationship", "limitation",
  "dataset", "source", "method", "configuration", "result",
];
export const stages = { draft: "Draft", active: "In progress", ready: "Ready for review" };
export const metadataFields = ["discipline", "abstract", "keywords", "targetDate"];

export function researchChecklist(trace, records = trace.resources ?? []) {
  const complete = keys => keys.every(key => String(trace[key] ?? "").trim());
  const has = kind => records.some(record => record.kind === kind);
  return {
    "Research brief": complete(["title", "question"]),
    "Data and provenance": complete(["dataset", "source"]) && has("dataset"),
    "Method and results": complete(["method", "configuration", "result"]) && has("run"),
    "Claim and evidence": complete(["claim", "relationship", "limitation"]) && has("claim") && has("evidence"),
  };
}

export function validateTrace(input) {
  const trace = Object.fromEntries(fields.map(key => [key, String(input[key] ?? "").trim()]));
  const stage = input.stage;
  if (stage !== undefined && !Object.hasOwn(stages, stage)) throw new Error("Choose a research stage.");
  const required = stage === "draft" ? ["title"] : stage === "active" ? ["title", "question"] : fields.filter(key => key !== "limitation");
  for (const key of required) {
    if (!trace[key]) throw new Error(`Complete the ${key} field.`);
  }
  if (trace.relationship && !relationships.includes(trace.relationship)) throw new Error("Choose an evidence relationship.");
  if (stage !== undefined) trace.stage = stage;
  for (const key of metadataFields) {
    if (input[key] !== undefined) trace[key] = String(input[key] ?? "").trim();
  }
  const limits = { title: 160, dataset: 160, discipline: 100, keywords: 250, targetDate: 10 };
  for (const [key, value] of Object.entries(trace)) {
    if (value.length > (limits[key] ?? 2000)) throw new Error(`The ${key} field is too long.`);
  }
  if (trace.targetDate) {
    const date = new Date(trace.targetDate + "T00:00:00Z");
    if (!/^\d{4}-\d{2}-\d{2}$/.test(trace.targetDate) || !Number.isFinite(date.getTime()) || date.toISOString().slice(0, 10) !== trace.targetDate) {
      throw new Error("Choose a valid target date.");
    }
  }
  if (stage === "ready" && !Object.values(researchChecklist(trace, input.resources ?? [])).every(Boolean)) {
    throw new Error("Complete the research brief, data, experiment, claim and linked evidence, including limitations, before marking the project ready for review.");
  }
  return trace;
}

export function sampleTrace(fixture) {
  const { project, dataset, run, claim } = fixture;
  return {
    id: fixture.fixture_id,
    title: "Tracing a reported count",
    question: project.question,
    claim: claim.text,
    relationship: "Supports",
    limitation: claim.evidence.limitation,
    dataset: dataset.id,
    source: `${dataset.origin}. Values: ${dataset.observations.join(", ")}.`,
    method: run.method,
    configuration: `Threshold: ${run.threshold}`,
    result: String(run.reported_count),
    references: { project: project.id, claim: claim.id, run: run.id, dataset: dataset.id },
  };
}
