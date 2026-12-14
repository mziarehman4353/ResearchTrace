export const defaultProfile = { id: "local-default", name: "Local researcher", revision: 1 };

function openDatabase() {
  return new Promise((resolve, reject) => {
    const request = indexedDB.open("researchtrace", 2);
    request.onupgradeneeded = event => {
      const database = request.result;
      const transaction = request.transaction;
      const traces = event.oldVersion === 0
        ? database.createObjectStore("traces", { keyPath: "id" })
        : transaction.objectStore("traces");
      traces.createIndex("ownerId", "ownerId");
      database.createObjectStore("profiles", { keyPath: "id" }).add(defaultProfile);
      if (event.oldVersion === 1) {
        const cursor = traces.openCursor();
        cursor.onsuccess = () => {
          const row = cursor.result;
          if (!row) return;
          row.update({ ...row.value, ownerId: defaultProfile.id });
          row.continue();
        };
      }
    };
    request.onsuccess = () => {
      const database = request.result;
      database.onversionchange = () => database.close();
      resolve(database);
    };
    request.onerror = () => reject(request.error);
    request.onblocked = () => reject(new Error("Close older ResearchTrace tabs and reload to update storage."));
  });
}

async function transact(names, mode, operation) {
  const database = await openDatabase();
  try {
    return await new Promise((resolve, reject) => {
      const tx = database.transaction(names, mode);
      tx.oncomplete = () => resolve(result);
      tx.onabort = () => reject(reason ?? tx.error ?? new Error("Storage transaction failed."));
      let result;
      let reason;
      const abort = message => {
        reason = new Error(message);
        tx.abort();
      };
      operation(tx, value => { result = value; }, abort);
    });
  } finally {
    database.close();
  }
}

function read(name, query) {
  return transact([name], "readonly", (tx, done) => {
    query(tx.objectStore(name)).onsuccess = event => done(event.target.result);
  });
}

export const listProfiles = () => read("profiles", store => store.getAll());
export const listTraces = ownerId => read("traces", store => store.index("ownerId").getAll(ownerId));

export function saveProfile(profile, expectedRevision) {
  return transact(["profiles"], "readwrite", (tx, done, abort) => {
    const store = tx.objectStore("profiles");
    store.get(profile.id).onsuccess = event => {
      if ((event.target.result?.revision ?? 0) !== expectedRevision) {
        abort("This profile changed in another tab. Reload before editing.");
        return;
      }
      store.put(profile);
    };
  });
}

export function deleteProfile(profile) {
  return transact(["profiles", "traces"], "readwrite", (tx, done, abort) => {
    const profiles = tx.objectStore("profiles");
    const traces = tx.objectStore("traces");
    profiles.get(profile.id).onsuccess = event => {
      if (event.target.result?.revision !== profile.revision) {
        abort("This profile changed in another tab. Reload before deleting.");
        return;
      }
      profiles.count().onsuccess = count => {
        if (count.target.result <= 1) {
          abort("Keep at least one local profile.");
          return;
        }
        traces.index("ownerId").count(profile.id).onsuccess = projects => {
          if (projects.target.result) {
            abort("Remove this profile’s projects before deleting it.");
            return;
          }
          profiles.delete(profile.id);
        };
      };
    };
  });
}

export function writeTrace(trace, ownerId, expectedRevision, remove = false) {
  return transact(["profiles", "traces"], "readwrite", (tx, done, abort) => {
    const store = tx.objectStore("traces");
    tx.objectStore("profiles").get(ownerId).onsuccess = profile => {
      if (!profile.target.result || trace.ownerId !== ownerId) {
        abort("This project is outside the active profile.");
        return;
      }
      store.get(trace.id).onsuccess = event => {
        const current = event.target.result;
        if ((current && current.ownerId !== ownerId) || (remove && !current)) {
          abort("This project is outside the active profile.");
          return;
        }
        if ((current?.revision ?? 0) !== expectedRevision) {
          abort("This project changed in another tab. Reload before editing.");
          return;
        }
        if (remove) store.delete(trace.id);
        else store.put(trace);
      };
    };
  });
}