export class ApiError extends Error {
    constructor(status, message, details = null) {
        super(message);

        this.name = "ApiError";
        this.status = status;
        this.details = details;
    }
}

async function request(path, options = {}) {
    const headers = new Headers(options.headers || {});

    headers.set(
        "Accept",
        "application/json, application/problem+json"
    );

    if (options.body !== undefined) {
        headers.set("Content-Type", "application/json");
    }

    let response;

    try {
        response = await fetch(`/api${path}`, {
            ...options,
            headers
        });
    } catch (error) {
        throw new ApiError(
            0,
            "Unable to connect to the AeroPlan API.",
            error
        );
    }

    if (response.status === 204) {
        return null;
    }

    const contentType =
        response.headers.get("content-type") || "";

    let data = null;

    if (contentType.includes("json")) {
        data = await response.json();
    } else {
        data = await response.text();
    }

    if (!response.ok) {
        const message = getErrorMessage(
            data,
            response.status
        );

        throw new ApiError(
            response.status,
            message,
            data
        );
    }

    return data;
}

function getErrorMessage(data, status) {
    if (data && typeof data === "object") {

        if (data.errors) {
            const messages = Object.values(data.errors)
                .flat()
                .filter(Boolean);

            if (messages.length > 0) {
                return messages.join("\n");
            }
        }

        return data.detail
            || data.title
            || `Request failed with status ${status}.`;
    }

    return `Request failed with status ${status}.`;
}

export const api = {

    get(path) {
        return request(path, {
            method: "GET"
        });
    },

    post(path, body) {
        return request(path, {
            method: "POST",
            body: JSON.stringify(body)
        });
    },

    put(path, body) {
        return request(path, {
            method: "PUT",
            body: JSON.stringify(body)
        });
    },

    delete(path) {
        return request(path, {
            method: "DELETE"
        });
    }
};

export const aircraftApi = {

    getAll() {
        return api.get("/aircraft");
    },

    getById(aircraftId) {
        return api.get(`/aircraft/${aircraftId}`);
    },

    create(aircraft) {
        return api.post("/aircraft", aircraft);
    },

    update(aircraftId, aircraft) {
        return api.put(
            `/aircraft/${aircraftId}`,
            aircraft
        );
    },

    delete(aircraftId) {
        return api.delete(`/aircraft/${aircraftId}`);
    }
};