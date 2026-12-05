import { api } from "./api.js";
import { AircraftPage } from "./aircraft.js";

function showToast(message, type = "success") {
    const container =
        document.getElementById("toast-container");

    const toast = document.createElement("div");

    toast.className = `toast toast-${type}`;

    toast.textContent = message;

    container.appendChild(toast);

    window.setTimeout(() => {
        toast.remove();
    }, 5000);
}

async function checkApiConnection() {
    const indicator =
        document.getElementById("connection-indicator");

    const status =
        document.getElementById("connection-status");

    try {

        await api.get("/health");

        indicator.classList.remove("disconnected");

        indicator.classList.add("connected");

        status.textContent = "API Connected";

    } catch (error) {

        indicator.classList.remove("connected");

        indicator.classList.add("disconnected");

        status.textContent = "API Disconnected";
    }
}

async function initializeApplication() {
    const aircraftPage = new AircraftPage(showToast);

    await Promise.all([
        checkApiConnection(),
        aircraftPage.initialize()
    ]);

    window.setInterval(
        checkApiConnection,
        30000
    );
}

initializeApplication().catch(error => {
    console.error(
        "Application initialization failed:",
        error
    );

    showToast(
        "Unable to initialize AeroPlan.",
        "error"
    );
});