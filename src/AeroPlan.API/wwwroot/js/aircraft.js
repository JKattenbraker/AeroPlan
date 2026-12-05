import { aircraftApi } from "./api.js";

export class AircraftPage {

    constructor(showToast) {
        this.showToast = showToast;

        this.aircraft = [];
        this.deleteAircraftId = null;
        this.loading = false;
        this.saving = false;
        this.deleting = false;

        this.elements = {
            tableBody:
                document.getElementById("aircraft-table-body"),

            tableCount:
                document.getElementById("aircraft-table-count"),

            search:
                document.getElementById("aircraft-search"),

            filter:
                document.getElementById("aircraft-status-filter"),

            total:
                document.getElementById("total-aircraft"),

            available:
                document.getElementById("available-aircraft"),

            unavailable:
                document.getElementById("unavailable-aircraft"),

            addButton:
                document.getElementById("add-aircraft-button"),

            refreshButton:
                document.getElementById("refresh-aircraft-button"),

            error:
                document.getElementById("aircraft-error"),

            dialog:
                document.getElementById("aircraft-dialog"),

            dialogTitle:
                document.getElementById("aircraft-dialog-title"),

            form:
                document.getElementById("aircraft-form"),

            formError:
                document.getElementById("aircraft-form-error"),

            aircraftId:
                document.getElementById("aircraft-id"),

            name:
                document.getElementById("aircraft-name"),

            model:
                document.getElementById("aircraft-model"),

            status:
                document.getElementById("aircraft-status"),

            closeDialog:
                document.getElementById("close-aircraft-dialog"),

            cancelButton:
                document.getElementById("cancel-aircraft-button"),

            saveButton:
                document.getElementById("save-aircraft-button"),

            deleteDialog:
                document.getElementById("delete-dialog"),

            deleteMessage:
                document.getElementById("delete-message"),

            deleteError:
                document.getElementById("delete-error"),

            cancelDelete:
                document.getElementById("cancel-delete-button"),

            confirmDelete:
                document.getElementById("confirm-delete-button")
        };
    }

    async initialize() {
        this.bindEvents();

        await this.loadAircraft();
    }

    bindEvents() {
        const e = this.elements;

        e.addButton.addEventListener("click", () => {
            this.openCreateDialog();
        });

        e.refreshButton.addEventListener("click", () => {
            this.loadAircraft();
        });

        e.search.addEventListener("input", () => {
            this.renderTable();
        });

        e.filter.addEventListener("change", () => {
            this.renderTable();
        });

        e.closeDialog.addEventListener("click", () => {
            e.dialog.close();
        });

        e.cancelButton.addEventListener("click", () => {
            e.dialog.close();
        });

        e.form.addEventListener("submit", event => {
            event.preventDefault();

            this.saveAircraft();
        });

        e.cancelDelete.addEventListener("click", () => {
            e.deleteDialog.close();
        });

        e.confirmDelete.addEventListener("click", () => {
            this.deleteAircraft();
        });

        e.dialog.addEventListener("cancel", event => {
            if (this.saving) {
                event.preventDefault();
            }
        });

        e.deleteDialog.addEventListener("cancel", event => {
            if (this.deleting) {
                event.preventDefault();
            }
        });

        e.tableBody.addEventListener("click", event => {
            const button = event.target.closest(
                "button[data-action]"
            );

            if (!button) {
                return;
            }

            const aircraftId = Number(
                button.dataset.aircraftId
            );

            if (button.dataset.action === "edit") {
                this.openEditDialog(aircraftId);
            }

            if (button.dataset.action === "delete") {
                this.openDeleteDialog(aircraftId);
            }
        });
    }

    async loadAircraft() {
        if (this.loading) {
            return;
        }

        this.loading = true;

        this.elements.refreshButton.disabled = true;

        this.clearError(this.elements.error);

        this.renderEmptyState("Loading aircraft...");

        try {
            this.aircraft = await aircraftApi.getAll();

            this.renderStatistics();

            this.renderTable();

        } catch (error) {

            this.showError(
                this.elements.error,
                error.message
            );

            this.elements.total.textContent = "—";
            this.elements.available.textContent = "—";
            this.elements.unavailable.textContent = "—";
            this.elements.tableCount.textContent =
                "Aircraft could not be loaded.";

            this.renderEmptyState(
                "Unable to load aircraft records."
            );

        } finally {

            this.loading = false;

            this.elements.refreshButton.disabled = false;
        }
    }

    renderStatistics() {
        const available = this.aircraft.filter(
            aircraft => aircraft.status === 0
        ).length;

        const unavailable = this.aircraft.filter(
            aircraft => aircraft.status === 1
        ).length;

        this.elements.total.textContent =
            this.aircraft.length;

        this.elements.available.textContent = available;

        this.elements.unavailable.textContent =
            unavailable;
    }

    getFilteredAircraft() {
        const search = this.elements.search.value
            .trim()
            .toLowerCase();

        const status = this.elements.filter.value;

        return this.aircraft.filter(aircraft => {

            const matchesSearch =
                aircraft.name.toLowerCase().includes(search)
                || aircraft.model.toLowerCase().includes(search)
                || String(aircraft.aircraftId).includes(search);

            const matchesStatus =
                status === "all"
                || aircraft.status === Number(status);

            return matchesSearch && matchesStatus;
        });
    }

    renderTable() {
        const aircraft = this.getFilteredAircraft();

        this.elements.tableBody.replaceChildren();

        this.elements.tableCount.textContent =
            `Showing ${aircraft.length} of ` +
            `${this.aircraft.length} aircraft`;

        if (aircraft.length === 0) {
            this.renderEmptyState(
                this.aircraft.length === 0
                    ? "No aircraft have been registered."
                    : "No aircraft match your search."
            );

            return;
        }

        const fragment = document.createDocumentFragment();

        for (const item of aircraft) {
            fragment.appendChild(
                this.createAircraftRow(item)
            );
        }

        this.elements.tableBody.appendChild(fragment);
    }

    createAircraftRow(aircraft) {
        const row = document.createElement("tr");

        row.appendChild(
            this.createCell(aircraft.aircraftId)
        );

        row.appendChild(
            this.createCell(aircraft.name)
        );

        row.appendChild(
            this.createCell(aircraft.model)
        );

        const statusCell = document.createElement("td");

        const badge = document.createElement("span");

        badge.className = "status-badge";

        if (aircraft.status === 0) {
            badge.classList.add("status-available");
            badge.textContent = "Available";

        } else if (aircraft.status === 1) {
            badge.classList.add("status-unavailable");
            badge.textContent = "Unavailable";

        } else {
            badge.classList.add("status-unknown");
            badge.textContent = "Unknown";
        }

        statusCell.appendChild(badge);

        row.appendChild(statusCell);

        row.appendChild(
            this.createCell(
                this.formatDate(aircraft.updatedAt)
            )
        );

        const actionCell = document.createElement("td");

        const actions = document.createElement("div");

        actions.className = "row-actions";

        actions.appendChild(
            this.createActionButton(
                "Edit",
                "edit",
                aircraft.aircraftId,
                "action-edit"
            )
        );

        actions.appendChild(
            this.createActionButton(
                "Delete",
                "delete",
                aircraft.aircraftId,
                "action-delete"
            )
        );

        actionCell.appendChild(actions);

        row.appendChild(actionCell);

        return row;
    }

    createCell(value) {
        const cell = document.createElement("td");

        cell.textContent = value ?? "—";

        return cell;
    }

    createActionButton(
        label,
        action,
        aircraftId,
        className
    ) {
        const button = document.createElement("button");

        button.type = "button";

        button.className =
            `action-button ${className}`;

        button.textContent = label;

        button.dataset.action = action;

        button.dataset.aircraftId = aircraftId;

        return button;
    }

    renderEmptyState(message) {
        this.elements.tableBody.replaceChildren();

        const row = document.createElement("tr");

        const cell = document.createElement("td");

        cell.colSpan = 6;

        cell.className = "empty-state";

        cell.textContent = message;

        row.appendChild(cell);

        this.elements.tableBody.appendChild(row);
    }

    openCreateDialog() {
        const e = this.elements;

        e.form.reset();

        this.clearError(e.formError);

        e.aircraftId.value = "";

        e.status.value = "0";

        e.dialogTitle.textContent = "Add Aircraft";

        e.saveButton.textContent = "Create Aircraft";

        e.dialog.showModal();

        e.name.focus();
    }

    async openEditDialog(aircraftId) {
        try {
            const aircraft =
                await aircraftApi.getById(aircraftId);

            const e = this.elements;

            if (e.dialog.open) {
                return;
            }

            this.clearError(e.formError);

            e.aircraftId.value = aircraft.aircraftId;

            e.name.value = aircraft.name;

            e.model.value = aircraft.model;

            e.status.value = String(aircraft.status);

            e.dialogTitle.textContent = "Edit Aircraft";

            e.saveButton.textContent = "Save Changes";

            e.dialog.showModal();

            e.name.focus();

        } catch (error) {

            this.showToast(error.message, "error");
        }
    }

    async saveAircraft() {
        if (this.saving) {
            return;
        }

        const e = this.elements;

        this.clearError(e.formError);

        const aircraftId = e.aircraftId.value;

        const request = {
            name: e.name.value.trim(),
            model: e.model.value.trim(),
            status: Number(e.status.value)
        };

        if (!request.name || !request.model) {
            this.showError(
                e.formError,
                "Aircraft name and model are required."
            );

            return;
        }

        this.saving = true;

        e.saveButton.disabled = true;
        e.cancelButton.disabled = true;
        e.closeDialog.disabled = true;

        const originalButtonText =
            e.saveButton.textContent;

        e.saveButton.textContent = "Saving...";

        try {

            if (aircraftId) {

                await aircraftApi.update(
                    Number(aircraftId),
                    request
                );

                this.showToast(
                    "Aircraft updated successfully."
                );

            } else {

                await aircraftApi.create(request);

                this.showToast(
                    "Aircraft created successfully."
                );
            }

            e.dialog.close();

            await this.loadAircraft();

        } catch (error) {

            this.showError(
                e.formError,
                error.message
            );

        } finally {

            this.saving = false;

            e.saveButton.disabled = false;
            e.cancelButton.disabled = false;
            e.closeDialog.disabled = false;

            e.saveButton.textContent =
                originalButtonText;
        }
    }

    openDeleteDialog(aircraftId) {
        const aircraft = this.aircraft.find(
            item => item.aircraftId === aircraftId
        );

        if (!aircraft) {
            return;
        }

        this.deleteAircraftId = aircraftId;

        this.clearError(this.elements.deleteError);

        this.elements.deleteMessage.textContent =
            `Are you sure you want to delete ` +
            `"${aircraft.name}"?`;

        this.elements.deleteDialog.showModal();
    }

    async deleteAircraft() {
        if (this.deleting || !this.deleteAircraftId) {
            return;
        }

        const e = this.elements;

        this.deleting = true;

        this.clearError(e.deleteError);

        e.confirmDelete.disabled = true;
        e.cancelDelete.disabled = true;

        e.confirmDelete.textContent = "Deleting...";

        try {

            await aircraftApi.delete(
                this.deleteAircraftId
            );

            e.deleteDialog.close();

            this.showToast(
                "Aircraft deleted successfully."
            );

            await this.loadAircraft();

        } catch (error) {

            this.showError(
                e.deleteError,
                error.message
            );

        } finally {

            this.deleting = false;

            e.confirmDelete.disabled = false;
            e.cancelDelete.disabled = false;

            e.confirmDelete.textContent =
                "Delete Aircraft";
        }
    }

    showError(element, message) {
        element.textContent = message;

        element.hidden = false;
    }

    clearError(element) {
        element.textContent = "";

        element.hidden = true;
    }

    formatDate(value) {
        if (!value) {
            return "—";
        }

        const date = new Date(value);

        if (Number.isNaN(date.getTime())) {
            return "—";
        }

        return date.toLocaleString(undefined, {
            dateStyle: "medium",
            timeStyle: "short"
        });
    }
}