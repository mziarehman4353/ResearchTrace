import { test } from "node:test";
import assert from "node:assert/strict";
import { readFile } from "node:fs/promises";
import { removeResource, updateResources } from "../src/resources.js";

const dataset = { id: "dataset-1", kind: "dataset", title: "Readings", source: "Repository", license: "CC0" };
const run = { id: "run-1", kind: "run", title: "Threshold run", method: "Count", configuration: "5", result: "2", datasetId: dataset.id };

test("run targets must exist in the active project and have the correct kind", () => {
  assert.throws(() => updateResources([], run), /input dataset/);
  assert.throws(() => updateResources([{...dataset, kind: "claim"}], run), /input dataset/);
  assert.equal(updateResources([dataset], run)[1].datasetId, dataset.id);
});

test("linked datasets must be detached before deletion", () => {
  const project = updateResources([dataset], run);
  assert.throws(() => removeResource(project, dataset.id), /linked/);
  assert.deepEqual(removeResource(removeResource(project, run.id), dataset.id), []);
});

test("web and Unity fixtures match the Phase 01 evidence", async () => {
  const paths = [
    "../../../phase-01/trace-example.json",
    "../trace-example.json",
    "../../../unity/ResearchTraceLab/Assets/Resources/trace-example.json",
  ];
  const [baseline, app, unity] = await Promise.all(paths.map(async path =>
    JSON.parse(await readFile(new URL(path, import.meta.url), "utf8"))
  ));
  assert.deepEqual(app, baseline);
  assert.deepEqual(unity, baseline);
});
