const API_BASE_URL = '/api';


// =========================================
// Custom API Exception
// =========================================

export class ApiError extends Error {

    constructor(status, message, problem = null) {

        super(message);

        this.name = 'ApiError';
        this.status = status;
        this.problem = problem;

        this.traceId = problem?.traceId ?? null;
        this.errors = problem?.errors ?? null;
    }
}


// =========================================
// Core HTTP Request Handler
// =========================================

async function request(endpoint, options = {}) {

    const headers = new Headers(options.headers);

    headers.set('Accept', 'application/json');

    if (options.body != null &&
        !headers.has('Content-Type')) {

        headers.set(
            'Content-Type',
            'application/json'
        );
    }

    const response = await fetch(
        `${API_BASE_URL}${endpoint}`,
        {
            ...options,
            headers
        }
    );

    // Successful request with no response body.
    if (response.status === 204) {
        return null;
    }

    const contentType =
        response.headers.get('Content-Type') ?? '';

    let data = null;

    if (contentType.includes('json')) {

        data = await response.json();

    } else {

        data = await response.text();
    }

    // Handle unsuccessful HTTP responses.
    if (!response.ok) {

        const problem =
            typeof data === 'object' && data !== null
                ? data
                : null;

        const message =
            problem?.detail ??
            problem?.title ??
            response.statusText ??
            'An unexpected API error occurred.';

        throw new ApiError(
            response.status,
            message,
            problem
        );
    }

    return data;
}


// =========================================
// Reusable HTTP Methods
// =========================================

export const api = {

    get(endpoint) {

        return request(endpoint, {
            method: 'GET'
        });
    },

    post(endpoint, data) {

        return request(endpoint, {
            method: 'POST',
            body: JSON.stringify(data)
        });
    },

    put(endpoint, data) {

        return request(endpoint, {
            method: 'PUT',
            body: JSON.stringify(data)
        });
    },

    delete(endpoint) {

        return request(endpoint, {
            method: 'DELETE'
        });
    }
};