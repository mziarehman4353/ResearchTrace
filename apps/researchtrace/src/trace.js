export const relationships = ["Supports", "Contradicts", "Provides context"];

export const fields = [
  "title", "question", "claim", "relationship", "limitation",
  "dataset", "source", "method", "configuration", "result",
];

export function validateTrace(input) {
  const trace = Object.fromEntries(fields.map(key => [key, String(input[key] ?? "").trim()]));
  for (const key of fields.filter(key => key !== "limitation")) {
    if (!trace[key]) throw new Error(`Complete the ${key} field.`);
  }
  if (!relationships.includes(trace.relationship)) throw new Error("Choose an evidence relationship.");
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