const notificationTypes = Object.freeze({
    success: 'Success',
    error: 'Error',
    warning: 'Warning',
    info: 'Information'
});


export function showNotification(
    message,
    type = 'info',
    duration = 5000
) {
    const container =
        document.getElementById('notificationContainer');

    if (!container) {
        return;
    }

    if (!Object.hasOwn(notificationTypes, type)) {
        type = 'info';
    }

    const notification =
        document.createElement('div');

    notification.className =
        `notification notification-${type}`;

    notification.setAttribute(
        'role',
        type === 'error' ? 'alert' : 'status'
    );

    const content = document.createElement('div');

    content.className = 'notification-content';

    const title = document.createElement('strong');

    title.className = 'notification-title';
    title.textContent = notificationTypes[type];

    const text = document.createElement('p');

    text.className = 'notification-message';
    text.textContent = message;

    const closeButton =
        document.createElement('button');

    closeButton.type = 'button';
    closeButton.className = 'notification-close';
    closeButton.textContent = '\u00D7';

    closeButton.setAttribute(
        'aria-label',
        'Dismiss notification'
    );

    content.append(title, text);

    notification.append(content, closeButton);

    container.appendChild(notification);

    let timer;

    function removeNotification() {

        clearTimeout(timer);

        notification.remove();
    }

    closeButton.addEventListener(
        'click',
        removeNotification
    );

    if (duration > 0) {

        timer = setTimeout(
            removeNotification,
            duration
        );
    }

    return removeNotification;
}


export function showSuccess(message) {

    return showNotification(
        message,
        'success',
        5000
    );
}


export function showError(message) {

    return showNotification(
        message,
        'error',
        8000
    );
}


export function showWarning(message) {

    return showNotification(
        message,
        'warning',
        7000
    );
}


export function showInfo(message) {

    return showNotification(
        message,
        'info',
        5000
    );
}