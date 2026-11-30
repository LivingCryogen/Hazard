// IMPORTS
import { localInstallSummary, globalSummaryPromise } from "./data.js";
import { render } from "./render.js";
import { readURLRoute } from "./router.js"; 

// Base Route call
render(readURLRoute());

// Listen for hash changes and re-render the page with the new route
addEventListener("hashchange", () => render(readURLRoute()));


// Local Install ID pane and form elements

const installForm = document.getElementById("installid-form");
const installInput = document.getElementById("installid-input");
const installSubmit = document.getElementById("installid-submit");
const installForget = document.getElementById("installid-forget");

// Trim whitepsace from install id input aggressively (whenever changed)
installInput.addEventListener("change", () => {
    installInput.value = installInput.value.trim();
});

// Clear custom validity message on input to allow re-validation
installInput.addEventListener("input", () => installInput.setCustomValidity(""));

// Handle install id form submission
installForm.addEventListener("submit", async (event) => {
    event.preventDefault();

    const id = installInput.value.trim();
    installSubmit.disabled = true;
    installInput.setCustomValidity(""); // Clear any previous validity messages

    // Verify install ID exists by fetching install summary
    try {
        const localInstallSummary = await fetchInstallSummary(id);

        if (!localInstallSummary) {
            installInput.setCustomValidity("No stats found for that install ID.");
            installForm.reportValidity();
            return;
        }
        window.localInstallSummary = localInstallSummary;
    }
    catch (err) {
        installInput.setCustomValidity("There was an error fetching stats for install ID.");
        installForm.reportValidity();
        console.error(err);
    }
    finally { 
        installSubmit.disabled = false;
    }

    localStorage.setItem(LOCALSTORAGE_INSTALLID_KEY, id);
    location.hash = `localinstallid=${encodeURIComponent(id)}`; // Update URL hash to reflect new install ID

    render(readURLRoute());
})