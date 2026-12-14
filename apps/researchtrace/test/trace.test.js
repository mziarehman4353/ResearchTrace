import { test } from "node:test";
import assert from "node:assert/strict";
import { readFile } from "node:fs/promises";
import { sampleTrace, validateTrace } from "../src/trace.js";

const fixture = JSON.parse(await readFile(new URL("../trace-example.json", import.meta.url), "utf8"));
const sample = sampleTrace(fixture);

test("example retains the original source and exact run", () => {
  assert.equal(sample.references.run, fixture.run.id);
  assert.equal(sample.references.dataset, fixture.dataset.id);
  assert.equal(sample.result, "2");
  assert.match(sample.source, /2, 4, 7, 9/);
});

test("validates and trims the trace while keeping optional limitations", () => {
  const record = validateTrace({ ...sample, title: "  Field study  ", limitation: "" });
  assert.equal(record.title, "Field study");
  assert.equal(record.limitation, "");
  assert.equal(record.id, undefined);
});

test("rejects a missing source or an unsupported relationship", () => {
  assert.throws(() => validateTrace({ ...sample, source: " " }), /source/);
  assert.throws(() => validateTrace({ ...sample, relationship: "Unknown" }), /relationship/);
});