export function openModal({
    title,
    content,
    confirmText = 'Save',
    cancelText = 'Cancel',
    danger = false,
    onConfirm = null
}) {
    const container =
        document.getElementById('modalContainer');

    // Prevent multiple modals.
    if (container.querySelector('dialog[open]')) {
        return null;
    }

    const previousFocus = document.activeElement;

    const dialog = document.createElement('dialog');

    dialog.className = 'modal';
    dialog.setAttribute('aria-labelledby', 'modalTitle');

    dialog.innerHTML = `
        <div class="modal-header">

            <h2 id="modalTitle"></h2>

            <button type="button"
                    class="modal-close"
                    aria-label="Close dialog">
                &times;
            </button>

        </div>

        <div class="modal-body"></div>

        <div class="modal-error"
             role="alert"
             hidden>
        </div>

        <div class="modal-footer">

            <button type="button"
                    class="btn btn-secondary modal-cancel">
            </button>

            <button type="button"
                    class="btn modal-confirm">
            </button>

        </div>
    `;

    const titleElement =
        dialog.querySelector('#modalTitle');

    const body =
        dialog.querySelector('.modal-body');

    const errorContainer =
        dialog.querySelector('.modal-error');

    const closeButton =
        dialog.querySelector('.modal-close');

    const cancelButton =
        dialog.querySelector('.modal-cancel');

    const confirmButton =
        dialog.querySelector('.modal-confirm');

    titleElement.textContent = title;
    cancelButton.textContent = cancelText;
    confirmButton.textContent = confirmText;

    confirmButton.classList.add(
        danger ? 'btn-danger' : 'btn-primary'
    );

    body.appendChild(content);

    let busy = false;

    function setBusy(value) {

        busy = value;

        confirmButton.disabled = value;
        cancelButton.disabled = value;
        closeButton.disabled = value;

        confirmButton.textContent = value
            ? 'Processing...'
            : confirmText;

        dialog.setAttribute(
            'aria-busy',
            String(value)
        );
    }

    function showError(message) {

        errorContainer.textContent = message;
        errorContainer.hidden = false;
    }

    function clearError() {

        errorContainer.textContent = '';
        errorContainer.hidden = true;
    }

    function close() {

        if (!busy && dialog.open) {
            dialog.close();
        }
    }

    async function confirm() {

        if (busy) {
            return;
        }

        clearError();

        try {

            setBusy(true);

            if (onConfirm) {

                const result = await onConfirm({
                    dialog,
                    body,
                    showError,
                    clearError
                });

                // Returning false keeps the modal open.
                if (result === false) {
                    return;
                }
            }

            dialog.close();

        } catch (error) {

            console.error(error);

            showError(
                error.message ||
                'An unexpected error occurred.'
            );

        } finally {

            setBusy(false);
        }
    }

    closeButton.addEventListener('click', close);

    cancelButton.addEventListener('click', close);

    confirmButton.addEventListener('click', confirm);

    dialog.addEventListener('cancel', event => {

        if (busy) {
            event.preventDefault();
        }
    });

    dialog.addEventListener('submit', event => {

        event.preventDefault();

        confirm();
    });

    dialog.addEventListener('close', () => {

        dialog.remove();

        if (previousFocus?.isConnected) {
            previousFocus.focus();
        }

    }, { once: true });

    container.appendChild(dialog);

    dialog.showModal();

    const firstInput = body.querySelector(
        'input:not([type="hidden"]), select, textarea'
    );

    if (firstInput) {
        firstInput.focus();
    } else {
        cancelButton.focus();
    }

    return {
        dialog,
        close,
        showError,
        clearError,
        setBusy
    };
}