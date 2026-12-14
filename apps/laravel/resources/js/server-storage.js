const settings = document.body.dataset;

async function request(path = "", method = "GET", body) {
  const response = await fetch(settings.workspaceApi + path, {
    method,
    headers: {
      Accept: "application/json",
      "Content-Type": "application/json",
      "X-CSRF-TOKEN": document.querySelector('meta[name="csrf-token"]').content,
    },
    body: body === undefined ? undefined : JSON.stringify(body),
  });
  if (response.status === 204) return;
  const content = await response.json().catch(() => ({}));
  if (!response.ok) {
    const error = Object.values(content.errors ?? {}).flat()[0] ?? content.message;
    throw new Error(error ?? "The server could not complete the request.");
  }
  return content;
}

export async function listProfiles() {
  return [{ id: settings.workspaceProfile, name: settings.workspaceName }];
}

export const listTraces = () => request();

export function writeTrace(trace, ownerId, expectedRevision, remove = false) {
  if (ownerId !== settings.workspaceProfile) throw new Error("This project is outside your workspace.");
  return request("/" + encodeURIComponent(trace.id), remove ? "DELETE" : "PUT",
    remove ? { revision: expectedRevision } : { revision: expectedRevision, trace });
}

export function saveProfile() {
  throw new Error("An administrator manages researcher accounts.");
}

export const deleteProfile = saveProfile;