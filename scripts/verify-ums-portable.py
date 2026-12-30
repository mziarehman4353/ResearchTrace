"""Rehearse a freshly initialized, isolated academic demo over HTTP."""

import argparse
import html
import json
import re
from pathlib import Path
from urllib.parse import urlparse

import requests


def verify(condition, message):
    if not condition:
        raise RuntimeError(message)


def csrf(page):
    match = re.search(r'name="_token" value="([^"]+)"', page.text)
    verify(match is not None, "CSRF field missing")
    return html.unescape(match.group(1))


def login(base, email):
    session = requests.Session()
    page = session.get(base + "/sign-in", timeout=15)
    response = session.post(base + "/sign-in", data={"_token": csrf(page), "email": email,
                            "password": "ResearchTrace-Demo-2026!"}, timeout=15)
    verify(response.ok and urlparse(response.url).path == "/dashboard", "Demo sign-in failed")
    return session, response


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("base", help="URL of the isolated portable demo, on a dedicated local port")
    parser.add_argument("live_check", type=Path, help="Private temporary Unity rehearsal configuration")
    args = parser.parse_args()
    base = args.base.rstrip("/")
    parsed = urlparse(base)
    verify(parsed.hostname == "127.0.0.1" and parsed.port not in (None, 8000), "Use a dedicated local rehearsal port, not the normal workspace")
    landing = requests.get(base + "/", timeout=15)
    verify(landing.ok and landing.text.count('class="campus-room-card"') == 6, "Homepage room directory incomplete")
    tour = requests.get(base + "/walkthrough", timeout=15)
    verify(tour.ok and tour.text.count("data-seek=") == 9, "Walkthrough chapters missing")
    for asset in ("walkthrough", "film", "windows"):
        response = requests.get(base + "/presentation/" + asset, headers={"Range": "bytes=0-1023"}, timeout=15, stream=True)
        verify(response.status_code == 206 and response.headers.get("Content-Range", "").startswith("bytes 0-1023/"), f"{asset} partial download failed")
        response.close()
    catalog = requests.get(base + "/api/v1/exhibits", timeout=15).json()["exhibits"]
    verify(len(catalog) == 6, "Public study catalog incomplete")
    for entry in catalog[1:]:
        page = requests.get(base + "/lab", params={"study": entry["projectId"]}, timeout=15)
        verify(page.ok and entry["title"] in html.unescape(page.text), "Public study lab selection failed")
    print("PASS: portable homepage, six room cards, nine film chapters, range downloads and five FKI exhibits")

    owner, dashboard = login(base, "researcher@researchtrace.example")
    reviewer, reviewer_dashboard = login(base, "reviewer@researchtrace.example")
    projects = owner.get(base + "/workspace/projects", timeout=15).json()
    verify(len(projects) == 5 and "Demo Researcher" in dashboard.text and "Demo Reviewer" in reviewer_dashboard.text, "Demo accounts or project seed missing")
    inbox = reviewer.get(base + "/reviews?status=pending", timeout=15)
    match = re.search(r'href="([^\"]*/reviews/[a-f0-9-]{36})"', inbox.text)
    verify(match is not None, "Pending reviewer assignment missing")
    review_url = html.unescape(match.group(1))
    review = reviewer.get(review_url, timeout=15)
    verify(review.ok and "Submit evaluation" in review.text, "Assigned evaluation cannot be opened")
    submitted = next(item for item in projects if item["title"] in html.unescape(review.text))
    uri = base + "/workspace/projects/" + submitted["id"]
    revision = submitted["revision"]
    trace = {**submitted, "abstract": "Isolated academic rehearsal revision; synthetic study."}
    saved = owner.put(uri, json={"revision": revision, "trace": trace}, headers={"X-CSRF-TOKEN": csrf(dashboard), "Accept": "application/json"}, timeout=15)
    verify(saved.ok and saved.json()["revision"] == revision + 1, "Researcher revision update failed")
    review = reviewer.get(review_url, timeout=15)
    verify(f"This evaluation applies to revision {revision} only" in review.text, "Review snapshot did not retain its original revision")
    file_link = re.search(r'href="([^\"]*/workspace/projects/[a-f0-9-]{36}/files/[a-f0-9-]{36})"', review.text)
    verify(file_link is not None and reviewer.get(html.unescape(file_link.group(1)), timeout=15).ok, "Authorized reviewer file download failed")
    feedback = "Portable rehearsal: provenance and illustrative limitations verified."
    decision = reviewer.post(review_url + "/decision", data={"_token": csrf(review), "decision": "approved", "feedback": feedback,
        "ratings[question]": 3, "ratings[provenance]": 3, "ratings[method]": 3, "ratings[evidence]": 3}, timeout=15)
    verify(decision.ok and feedback in decision.text and feedback in owner.get(review_url, timeout=15).text, "Review decision was not returned to the researcher")
    verify(reviewer.get(base + "/workspace/projects", timeout=15).json() == [], "Reviewer can see owner-only editor records")
    print("PASS: isolated researcher and reviewer logins, revision update, immutable submitted snapshot, file download and evaluation feedback")

    dashboard = owner.get(base + "/dashboard", timeout=15)
    issued = owner.post(uri + "/unity-access", data={"_token": csrf(dashboard)}, timeout=15)
    token_match = re.search(r'Read-only token\s*<input[^>]*value="([0-9a-f]{64})"', issued.text)
    verify(token_match is not None, "Unity token was not generated")
    token = token_match.group(1)
    exhibit_url = base + "/api/v1/exhibits/projects/" + submitted["id"]
    verify(requests.get(exhibit_url, timeout=15).status_code == 401, "Private Unity exhibit accepted anonymous access")
    exhibit = requests.get(exhibit_url, headers={"Authorization": "Bearer " + token}, timeout=15)
    verify(exhibit.ok and exhibit.json()["revision"] == revision + 1 and len(exhibit.json()["records"]) == 6, "Unity exhibit revision mismatch")
    args.live_check.write_text(json.dumps({"url": exhibit_url, "token": token, "projectId": submitted["id"], "revision": revision + 1}), encoding="utf-8")
    print("PASS: authenticated private Unity exhibit returns the edited revision and all six room records")


if __name__ == "__main__":
    main()
