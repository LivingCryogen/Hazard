import {
    GLOBAL_SUMMARY_PATH,
    LOCALINSTALLSUMMARY_PATH,
    LOCALSTORAGE_INSTALLID_KEY
} from "./config.js";

// Get prefetched global summary promise (used by default view)
export const globalSummaryPromise = loadJson(GLOBAL_SUMMARY_PATH);

// Get local install ID, then fetch the corresponding install summary JSON if available
const localInstallId = getLocalInstallId();
export const localInstallSummary = localInstallId && /^[0-9a-f]{8}-([0-9a-f]{4}-){3}[0-9a-f]{12}$/i.test(localInstallId)
    ? { id: localInstallId, promise: fetchInstallSummary(localInstallId) }
    : { id: null, promise: Promise.resolve(null) };

// Returns local cached install ID in localStorage if available; otherwise, null
function getLocalInstallId() {
    try {
        return localStorage.getItem(LOCALSTORAGE_INSTALLID_KEY);
    } catch {
        return null; // localStorage unavailable
    }
}
// Loads a JSON file from the server; returns a Promise for the parsed JSON object
async function loadJson(path) {
    const response = await fetch(path);
    if (response.status === 404)
        return null; // No data found at this path
    if (!response.ok) {
        throw new Error(`Failed to load ${path}: ${response.status} ${response.statusText}`);
    }
    return response.json();
}
// Fetches the install summary JSON for a given install ID; returns a Promise for the parsed JSON object
async function fetchInstallSummary(id) {
    return loadJson(`${LOCALINSTALLSUMMARY_PATH}/${id}.json`);
}

