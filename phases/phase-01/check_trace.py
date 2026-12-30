"""Check the phase-one sample trace and reproduce its reported count."""

import json
from pathlib import Path


def main():
    fixture_path = Path(__file__).with_name("trace-example.json")
    fixture = json.loads(fixture_path.read_text(encoding="utf-8"))
    claim = fixture["claim"]
    run = fixture["run"]
    dataset = fixture["dataset"]

    if claim["run_id"] != run["id"]:
        raise SystemExit("The claim references a missing run.")
    if run["dataset_id"] != dataset["id"]:
        raise SystemExit("The run references a missing dataset.")
    if claim["evidence"]["dataset_id"] != dataset["id"]:
        raise SystemExit("The claim references missing evidence.")

    count = sum(value > run["threshold"] for value in dataset["observations"])
    if count != run["reported_count"]:
        raise SystemExit(f"The run reports {run['reported_count']}, but reproduced {count}.")
    print(f"{claim['id']} -> {run['id']} -> {dataset['id']}")
    print(f"Reproduced {count} observations above {run['threshold']}.")


if __name__ == "__main__":
    main()
