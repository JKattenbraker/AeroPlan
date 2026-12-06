import {
    api,
    ApiError
} from '../api.js';

import {
    openModal
} from '../components/modal.js';

import {
    showSuccess,
    showError,
    showWarning
} from '../components/notifications.js';


// =========================================
// Aircraft Status Constants
// =========================================

const AircraftStatus = Object.freeze({
    Available: 0,
    Unavailable: 1
});

const MAX_FIELD_LENGTH = 100;


// =========================================
// Aircraft Page State
// =========================================

let aircraft = [];

let isLoading = false;
let hasLoaded = false;
let isMutating = false;

const filters = {
    search: '',
    status: 'all'
};


// =========================================
// Main Page Rendering
// =========================================

export async function renderAircraftPage() {

    if (isLoading || isMutating) {
        return;
    }

    renderPageActions();

    renderPageLayout();

    await refreshAircraft();
}


// =========================================
// Retrieve Aircraft
// =========================================

async function loadAircraft() {

    const result = await api.get('/aircraft');

    if (!Array.isArray(result)) {

        throw new Error(
            'The API returned an invalid aircraft collection.'
        );
    }

    aircraft = result;
}


// =========================================
// Refresh Aircraft
// =========================================

async function refreshAircraft() {

    if (isLoading) {
        return;
    }

    isLoading = true;
    hasLoaded = false;

    updatePageActionState();

    const tableBody =
        document.getElementById('aircraftTableBody');

    if (!tableBody) {

        isLoading = false;

        return;
    }

    renderTableMessage(
        tableBody,
        'Loading aircraft...'
    );

    try {

        await loadAircraft();

        hasLoaded = true;

        renderStatistics();

        renderAircraftTable();

    } catch (error) {

        console.error(error);

        renderAircraftError(error);

    } finally {

        isLoading = false;

        updatePageActionState();
    }
}


// =========================================
// Page Actions
// =========================================

function renderPageActions() {

    const container =
        document.getElementById('pageActions');

    container.innerHTML = `
        <button type="button"
                class="btn btn-secondary"
                id="refreshAircraftButton">
            Refresh
        </button>

        <button type="button"
                class="btn btn-primary"
                id="addAircraftButton">
            + Add Aircraft
        </button>
    `;

    document.getElementById('refreshAircraftButton')
        .addEventListener('click', renderAircraftPage);

    document.getElementById('addAircraftButton')
        .addEventListener('click', openCreateAircraftModal);
}


function updatePageActionState() {

    const refreshButton =
        document.getElementById('refreshAircraftButton');

    const addButton =
        document.getElementById('addAircraftButton');

    if (refreshButton) {

        refreshButton.disabled =
            isLoading || isMutating;

        refreshButton.textContent = isLoading
            ? 'Refreshing...'
            : 'Refresh';
    }

    if (addButton) {

        addButton.disabled =
            isLoading || isMutating || !hasLoaded;
    }
}


// =========================================
// Page Layout
// =========================================

function renderPageLayout() {

    const container =
        document.getElementById('pageContent');

    container.innerHTML = `

        <div class="statistics-grid">

            <div class="stat-card">

                <span class="stat-label">
                    Total Aircraft
                </span>

                <span class="stat-value"
                      id="totalAircraftCount">
                    —
                </span>

                <span class="stat-description">
                    Registered aircraft
                </span>

            </div>

            <div class="stat-card">

                <span class="stat-label">
                    Available
                </span>

                <span class="stat-value stat-success"
                      id="availableAircraftCount">
                    —
                </span>

                <span class="stat-description">
                    Available for planning
                </span>

            </div>

            <div class="stat-card">

                <span class="stat-label">
                    Unavailable
                </span>

                <span class="stat-value stat-danger"
                      id="unavailableAircraftCount">
                    —
                </span>

                <span class="stat-description">
                    Currently unavailable
                </span>

            </div>

        </div>

        <div class="card table-card">

            <div class="table-toolbar">

                <div class="table-heading">

                    <h2>Aircraft Records</h2>

                    <p>
                        View and manage registered aircraft.
                    </p>

                </div>

                <div class="table-filters">

                    <input type="search"
                           class="form-control search-input"
                           id="aircraftSearch"
                           placeholder="Search aircraft..."
                           aria-label="Search aircraft">

                    <select class="form-control"
                            id="aircraftStatusFilter"
                            aria-label="Filter aircraft status">

                        <option value="all">
                            All statuses
                        </option>

                        <option value="0">
                            Available
                        </option>

                        <option value="1">
                            Unavailable
                        </option>

                    </select>

                    <button type="button"
                            class="btn btn-secondary"
                            id="clearAircraftFilters">

                        Clear

                    </button>

                </div>

            </div>

            <div class="table-responsive">

                <table class="data-table">

                    <thead>

                        <tr>
                            <th scope="col">ID</th>
                            <th scope="col">Aircraft Name</th>
                            <th scope="col">Model</th>
                            <th scope="col">Status</th>
                            <th scope="col">Last Updated</th>
                            <th scope="col">Actions</th>
                        </tr>

                    </thead>

                    <tbody id="aircraftTableBody">

                        <tr>

                            <td colspan="6"
                                class="table-message">

                                Loading aircraft...

                            </td>

                        </tr>

                    </tbody>

                </table>

            </div>

            <div class="table-footer"
                 id="aircraftTableFooter"
                 aria-live="polite">
            </div>

        </div>
    `;

    initializeFilters();
}


// =========================================
// Summary Statistics
// =========================================

function renderStatistics() {

    const total = aircraft.length;

    const available = aircraft.filter(
        item => item.status === AircraftStatus.Available
    ).length;

    const unavailable = aircraft.filter(
        item => item.status === AircraftStatus.Unavailable
    ).length;

    document.getElementById('totalAircraftCount')
        .textContent = total;

    document.getElementById('availableAircraftCount')
        .textContent = available;

    document.getElementById('unavailableAircraftCount')
        .textContent = unavailable;
}


// =========================================
// Filtering
// =========================================

function initializeFilters() {

    const searchInput =
        document.getElementById('aircraftSearch');

    const statusFilter =
        document.getElementById('aircraftStatusFilter');

    const clearButton =
        document.getElementById('clearAircraftFilters');

    searchInput.value = filters.search;

    statusFilter.value = filters.status;

    searchInput.addEventListener('input', event => {

        filters.search = event.target.value;

        renderAircraftTable();
    });

    statusFilter.addEventListener('change', event => {

        filters.status = event.target.value;

        renderAircraftTable();
    });

    clearButton.addEventListener('click', () => {

        filters.search = '';
        filters.status = 'all';

        searchInput.value = '';
        statusFilter.value = 'all';

        renderAircraftTable();
    });
}


function getFilteredAircraft() {

    const search = filters.search
        .trim()
        .toLowerCase();

    return aircraft.filter(item => {

        const matchesSearch =
            String(item.aircraftId).includes(search) ||
            item.name.toLowerCase().includes(search) ||
            item.model.toLowerCase().includes(search);

        const matchesStatus =
            filters.status === 'all' ||
            item.status === Number(filters.status);

        return matchesSearch && matchesStatus;
    });
}


// =========================================
// Data Table Rendering
// =========================================

function renderAircraftTable() {

    if (!hasLoaded) {
        return;
    }

    const tableBody =
        document.getElementById('aircraftTableBody');

    const tableFooter =
        document.getElementById('aircraftTableFooter');

    if (!tableBody || !tableFooter) {
        return;
    }

    const filteredAircraft =
        getFilteredAircraft();

    tableBody.replaceChildren();

    if (filteredAircraft.length === 0) {

        const message = aircraft.length === 0
            ? 'No aircraft have been registered.'
            : 'No aircraft match your search criteria.';

        renderTableMessage(
            tableBody,
            message
        );

    } else {

        filteredAircraft.forEach(item => {

            tableBody.appendChild(
                createAircraftRow(item)
            );
        });
    }

    tableFooter.textContent =
        `Showing ${filteredAircraft.length} of ` +
        `${aircraft.length} aircraft`;
}


function renderTableMessage(tableBody, message) {

    tableBody.replaceChildren();

    const row = document.createElement('tr');

    const cell = document.createElement('td');

    cell.colSpan = 6;

    cell.className = 'table-message';

    cell.textContent = message;

    row.appendChild(cell);

    tableBody.appendChild(row);
}


// =========================================
// Create Aircraft Row
// =========================================

function createAircraftRow(item) {

    const row = document.createElement('tr');

    row.dataset.aircraftId = item.aircraftId;

    row.appendChild(
        createTextCell(item.aircraftId)
    );

    row.appendChild(
        createTextCell(item.name, 'aircraft-name')
    );

    row.appendChild(
        createTextCell(item.model)
    );

    const statusCell =
        document.createElement('td');

    statusCell.appendChild(
        createStatusIndicator(item.status)
    );

    row.appendChild(statusCell);

    row.appendChild(
        createTextCell(
            formatDateTime(item.updatedAt)
        )
    );

    const actionsCell =
        document.createElement('td');

    actionsCell.appendChild(
        createAircraftActions(item)
    );

    row.appendChild(actionsCell);

    return row;
}


// =========================================
// Reusable Table Cell
// =========================================

function createTextCell(value, className = '') {

    const cell = document.createElement('td');

    cell.textContent = value ?? '—';

    if (className) {

        cell.className = className;
    }

    return cell;
}


// =========================================
// Status Indicator
// =========================================

function createStatusIndicator(status) {

    const indicator =
        document.createElement('span');

    indicator.className = 'status-indicator';

    switch (status) {

        case AircraftStatus.Available:

            indicator.classList.add(
                'status-available'
            );

            indicator.textContent = 'Available';

            break;

        case AircraftStatus.Unavailable:

            indicator.classList.add(
                'status-unavailable'
            );

            indicator.textContent = 'Unavailable';

            break;

        default:

            indicator.classList.add(
                'status-unknown'
            );

            indicator.textContent = 'Unknown';

            break;
    }

    return indicator;
}


// =========================================
// Aircraft Row Actions
// =========================================

function createAircraftActions(item) {

    const container =
        document.createElement('div');

    container.className = 'table-actions';

    const editButton =
        document.createElement('button');

    editButton.type = 'button';

    editButton.className =
        'btn btn-secondary btn-sm';

    editButton.textContent = 'Edit';

    editButton.dataset.aircraftId =
        item.aircraftId;

    editButton.setAttribute(
        'aria-label',
        `Edit ${item.name}`
    );

    editButton.addEventListener('click', () => {

        openEditAircraftModal(item);
    });

    const deleteButton =
        document.createElement('button');

    deleteButton.type = 'button';

    deleteButton.className =
        'btn btn-outline-danger btn-sm';

    deleteButton.textContent = 'Delete';

    deleteButton.dataset.aircraftId =
        item.aircraftId;

    deleteButton.setAttribute(
        'aria-label',
        `Delete ${item.name}`
    );

    deleteButton.addEventListener('click', () => {

        openDeleteAircraftModal(item);
    });

    container.append(
        editButton,
        deleteButton
    );

    return container;
}


// =========================================
// Aircraft Form
// =========================================

function createAircraftForm(item = null) {

    const form =
        document.createElement('form');

    form.className = 'aircraft-form';

    form.noValidate = true;

    form.innerHTML = `

        <div class="form-group">

            <label for="aircraftName">

                Aircraft Name

                <span class="required-indicator">*</span>

            </label>

            <input type="text"
                   id="aircraftName"
                   name="name"
                   class="form-control"
                   maxlength="${MAX_FIELD_LENGTH}"
                   placeholder="e.g. Training Aircraft A"
                   aria-describedby="aircraftNameError"
                   required>

            <span class="form-help">
                Maximum 100 characters.
            </span>

            <span class="field-error"
                  id="aircraftNameError"
                  data-error-for="name">
            </span>

        </div>

        <div class="form-group">

            <label for="aircraftModel">

                Aircraft Model

                <span class="required-indicator">*</span>

            </label>

            <input type="text"
                   id="aircraftModel"
                   name="model"
                   class="form-control"
                   maxlength="${MAX_FIELD_LENGTH}"
                   placeholder="e.g. Cessna 172"
                   aria-describedby="aircraftModelError"
                   required>

            <span class="form-help">
                Maximum 100 characters.
            </span>

            <span class="field-error"
                  id="aircraftModelError"
                  data-error-for="model">
            </span>

        </div>

        <div class="form-group">

            <label for="aircraftStatus">

                Availability

                <span class="required-indicator">*</span>

            </label>

            <select id="aircraftStatus"
                    name="status"
                    class="form-control"
                    aria-describedby="aircraftStatusError"
                    required>

                <option value="0">
                    Available
                </option>

                <option value="1">
                    Unavailable
                </option>

            </select>

            <span class="form-help">

                Determines whether the aircraft is
                available for flight planning.

            </span>

            <span class="field-error"
                  id="aircraftStatusError"
                  data-error-for="status">
            </span>

        </div>
    `;

    if (item) {

        form.elements.name.value = item.name;

        form.elements.model.value = item.model;

        form.elements.status.value =
            String(item.status);
    }

    form.querySelectorAll('input, select')
        .forEach(input => {

            const clear = () => {

                clearFieldError(
                    form,
                    input.name
                );
            };

            input.addEventListener('input', clear);

            input.addEventListener('change', clear);
        });

    return form;
}


// =========================================
// Form Data
// =========================================

function getAircraftFormData(form) {

    const data = new FormData(form);

    const rawStatus = data.get('status');

    return {

        name: String(
            data.get('name') ?? ''
        ).trim(),

        model: String(
            data.get('model') ?? ''
        ).trim(),

        status: rawStatus === null ||
            rawStatus === ''
            ? null
            : Number(rawStatus)
    };
}


// =========================================
// Frontend Validation
// =========================================

function validateAircraftForm(form, data) {

    clearFormErrors(form);

    let valid = true;

    if (!data.name) {

        setFieldError(
            form,
            'name',
            'Aircraft name is required.'
        );

        valid = false;

    } else if (data.name.length > MAX_FIELD_LENGTH) {

        setFieldError(
            form,
            'name',
            'Aircraft name cannot exceed 100 characters.'
        );

        valid = false;
    }

    if (!data.model) {

        setFieldError(
            form,
            'model',
            'Aircraft model is required.'
        );

        valid = false;

    } else if (data.model.length > MAX_FIELD_LENGTH) {

        setFieldError(
            form,
            'model',
            'Aircraft model cannot exceed 100 characters.'
        );

        valid = false;
    }

    if (
        data.status !== AircraftStatus.Available &&
        data.status !== AircraftStatus.Unavailable
    ) {

        setFieldError(
            form,
            'status',
            'Select a valid aircraft status.'
        );

        valid = false;
    }

    if (!valid) {

        form.querySelector('[aria-invalid="true"]')
            ?.focus();
    }

    return valid;
}


// =========================================
// Field Error Management
// =========================================

function setFieldError(form, field, message) {

    const input =
        form.elements.namedItem(field);

    const errorElement =
        form.querySelector(
            `[data-error-for="${field}"]`
        );

    if (input) {

        input.classList.add('input-invalid');

        input.setAttribute(
            'aria-invalid',
            'true'
        );
    }

    if (errorElement) {

        errorElement.textContent = message;
    }
}


function clearFieldError(form, field) {

    const input =
        form.elements.namedItem(field);

    const errorElement =
        form.querySelector(
            `[data-error-for="${field}"]`
        );

    if (input) {

        input.classList.remove('input-invalid');

        input.removeAttribute('aria-invalid');
    }

    if (errorElement) {

        errorElement.textContent = '';
    }
}


function clearFormErrors(form) {

    ['name', 'model', 'status'].forEach(field => {

        clearFieldError(form, field);
    });
}


// =========================================
// Server Validation Errors
// =========================================

function applyServerValidationErrors(form, error) {

    if (!(error instanceof ApiError) ||
        !error.errors) {

        return false;
    }

    let handled = false;

    for (const [key, messages] of
        Object.entries(error.errors)) {

        const field = key
            .split('.')
            .pop()
            .toLowerCase();

        if (!['name', 'model', 'status'].includes(field)) {
            continue;
        }

        const message = Array.isArray(messages)
            ? messages.join(' ')
            : String(messages);

        setFieldError(
            form,
            field,
            message
        );

        handled = true;
    }

    if (handled) {

        form.querySelector('[aria-invalid="true"]')
            ?.focus();
    }

    return handled;
}


// =========================================
// Create Aircraft Modal
// =========================================

function openCreateAircraftModal() {

    if (isLoading || isMutating || !hasLoaded) {
        return;
    }

    openAircraftFormModal();
}


// =========================================
// Edit Aircraft Modal
// =========================================

function openEditAircraftModal(item) {

    if (isLoading || isMutating) {
        return;
    }

    openAircraftFormModal(item);
}


// =========================================
// Shared Create / Edit Modal
// =========================================

function openAircraftFormModal(item = null) {

    const isEditing = item !== null;

    const form = createAircraftForm(item);

    openModal({

        title: isEditing
            ? 'Edit Aircraft'
            : 'Add Aircraft',

        content: form,

        confirmText: isEditing
            ? 'Save Changes'
            : 'Create Aircraft',

        onConfirm: async ({ showError: showModalError }) => {

            const data =
                getAircraftFormData(form);

            if (!validateAircraftForm(form, data)) {

                return false;
            }

            if (isMutating) {

                return false;
            }

            isMutating = true;

            updatePageActionState();

            const fields =
                form.querySelectorAll('input, select');

            fields.forEach(field => {

                field.disabled = true;
            });

            try {

                if (isEditing) {

                    await updateAircraft(
                        item.aircraftId,
                        data
                    );

                } else {

                    await createAircraft(data);
                }

            } catch (error) {

                console.error(error);

                // Re-enable fields before displaying errors.
                fields.forEach(field => {

                    field.disabled = false;
                });

                const handled =
                    applyServerValidationErrors(
                        form,
                        error
                    );

                if (!handled) {

                    showModalError(
                        getErrorMessage(error)
                    );
                }

                return false;

            } finally {

                fields.forEach(field => {

                    field.disabled = false;
                });

                isMutating = false;

                updatePageActionState();
            }

            showSuccess(
                isEditing
                    ? 'Aircraft updated successfully.'
                    : 'Aircraft created successfully.'
            );

            await refreshAircraft();

            return true;
        }
    });
}


// =========================================
// Create Aircraft
// =========================================

async function createAircraft(data) {

    return await api.post(
        '/aircraft',
        data
    );
}


// =========================================
// Update Aircraft
// =========================================

async function updateAircraft(aircraftId, data) {

    return await api.put(
        `/aircraft/${aircraftId}`,
        data
    );
}


// =========================================
// Delete Aircraft Modal
// =========================================

function openDeleteAircraftModal(item) {

    if (isLoading || isMutating) {
        return;
    }

    const content =
        document.createElement('div');

    content.className = 'delete-confirmation';

    const warning =
        document.createElement('div');

    warning.className = 'delete-warning';

    warning.textContent =
        'This action cannot be undone.';

    const message =
        document.createElement('p');

    message.textContent =
        'Are you sure you want to delete this aircraft?';

    const details =
        document.createElement('div');

    details.className = 'delete-record-details';

    const name =
        document.createElement('strong');

    name.textContent = item.name;

    const model =
        document.createElement('span');

    model.textContent = item.model;

    const identifier =
        document.createElement('span');

    identifier.textContent =
        `Aircraft ID: ${item.aircraftId}`;

    details.append(
        name,
        model,
        identifier
    );

    const note =
        document.createElement('p');

    note.className = 'form-help';

    note.textContent =
        'Aircraft assigned to a flight plan cannot be deleted.';

    content.append(
        warning,
        message,
        details,
        note
    );

    openModal({

        title: 'Delete Aircraft',

        content,

        confirmText: 'Delete Aircraft',

        danger: true,

        onConfirm: async ({ showError: showModalError }) => {

            if (isMutating) {
                return false;
            }

            isMutating = true;

            updatePageActionState();

            try {

                await deleteAircraft(
                    item.aircraftId
                );

            } catch (error) {

                console.error(error);

                if (error instanceof ApiError &&
                    error.status === 409) {

                    showModalError(
                        error.message ||
                        'This aircraft is assigned to a flight plan.'
                    );

                    return false;
                }

                showModalError(
                    getErrorMessage(error)
                );

                return false;

            } finally {

                isMutating = false;

                updatePageActionState();
            }

            showSuccess(
                'Aircraft deleted successfully.'
            );

            await refreshAircraft();

            return true;
        }
    });
}


// =========================================
// Delete Aircraft
// =========================================

async function deleteAircraft(aircraftId) {

    return await api.delete(
        `/aircraft/${aircraftId}`
    );
}


// =========================================
// Date Formatting
// =========================================

function formatDateTime(value) {

    if (!value) {
        return '—';
    }

    const date = new Date(value);

    if (Number.isNaN(date.getTime())) {

        return '—';
    }

    return new Intl.DateTimeFormat('en-US', {

        dateStyle: 'medium',

        timeStyle: 'short'

    }).format(date);
}


// =========================================
// Centralized Page Error Messages
// =========================================

function getErrorMessage(error) {

    if (error instanceof ApiError) {

        switch (error.status) {

            case 400:

                return error.message ||
                    'Check the provided aircraft information.';

            case 404:

                return 'The requested aircraft no longer exists. ' +
                    'Refresh the aircraft list and try again.';

            case 409:

                return error.message ||
                    'The operation conflicts with existing records.';

            case 500:

                return 'An unexpected server error occurred.' +
                    (
                        error.traceId
                            ? ` Reference: ${error.traceId}`
                            : ''
                    );

            default:

                return error.message ||
                    'The API request failed.';
        }
    }

    return 'Unable to communicate with the AeroPlan API. ' +
        'Please try again.';
}


// =========================================
// Page Error State
// =========================================

function renderAircraftError(error) {

    const container =
        document.getElementById('pageContent');

    container.innerHTML = `

        <div class="card">

            <div class="empty-state">

                <h2>Unable to load aircraft</h2>

                <p id="aircraftErrorMessage"></p>

                <button type="button"
                        class="btn btn-primary"
                        id="retryAircraftButton">

                    Retry

                </button>

            </div>

        </div>
    `;

    document.getElementById('aircraftErrorMessage')
        .textContent = getErrorMessage(error);

    document.getElementById('retryAircraftButton')
        .addEventListener(
            'click',
            renderAircraftPage
        );
}