import {
    renderAircraftPage
} from './pages/aircraft.js';


// =========================================
// Page Registry
// =========================================

const pages = {

    aircraft: {
        title: 'Aircraft Management',
        description:
            'Manage aircraft records and availability.',
        breadcrumb: 'Workspace / Aircraft',
        render: renderAircraftPage
    }

};


// =========================================
// Application Navigation
// =========================================

async function navigateTo(pageName) {

    const page = pages[pageName];

    if (!page) {

        console.warn(
            `Page "${pageName}" is not registered.`
        );

        return;
    }

    // Update navigation state.
    document.querySelectorAll('.nav-item')
        .forEach(item => {

            const isActive =
                item.dataset.page === pageName;

            item.classList.toggle(
                'active',
                isActive
            );

            if (isActive) {

                item.setAttribute(
                    'aria-current',
                    'page'
                );

            } else {

                item.removeAttribute(
                    'aria-current'
                );
            }
        });

    // Update page information.
    document.getElementById('pageTitle')
        .textContent = page.title;

    document.getElementById('pageDescription')
        .textContent = page.description;

    document.getElementById('breadcrumb')
        .textContent = page.breadcrumb;

    // Clear the previous page.
    document.getElementById('pageActions')
        .replaceChildren();

    document.getElementById('pageContent')
        .replaceChildren();

    // Render the requested page.
    await page.render();
}


// =========================================
// Application Initialization
// =========================================

async function initializeApplication() {

    document.querySelectorAll('.nav-item')
        .forEach(item => {

            item.addEventListener('click', () => {

                navigateTo(item.dataset.page)
                    .catch(console.error);
            });
        });

    await navigateTo('aircraft');

    console.info(
        'AeroPlan initialized successfully.'
    );
}


document.addEventListener(
    'DOMContentLoaded',
    () => {
        initializeApplication().catch(console.error);
    }
);