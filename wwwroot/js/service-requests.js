(() => {
    'use strict';

    // Animation observer for timeline items, route steps, and MST edges
    const timelineItems = document.querySelectorAll('.sr-timeline li');
    const routeSteps = document.querySelectorAll('.sr-route-step');
    const mstEdges = document.querySelectorAll('.sr-mst-edge');

    const observer = new IntersectionObserver(entries => {
        entries.forEach(entry => {
            if (entry.isIntersecting) {
                entry.target.classList.add('is-active');
            }
        });
    }, { threshold: 0.3 });

    [...timelineItems, ...routeSteps, ...mstEdges].forEach(el => observer.observe(el));
})();

// View Toggle Functionality (for Track and Details pages)
window.ViewToggle = (() => {
    'use strict';

    let currentView = 'citizen'; // Default to citizen view

    /**
     * Switches between citizen and technical views by coordinating DOM visibility, button states, and URL parameters.
     * View coordination requirements:
     * 1. Toggle visibility of .citizen-only and .technical-only DOM elements
     * 2. Update button CSS classes (btn-primary for active, btn-outline-primary for inactive)
     * 3. Update view mode label and description text
     * 4. Synchronise URL query parameters (tech=true for technical, absent for citizen)
     *
     * URL state management:
     * - Citizen view: Removes ?tech parameter from URL
     * - Technical view: Adds ?tech=true to URL
     * - Uses history.replaceState() to update URL without triggering page reload
     * - Allows users to bookmark or share specific views
     *
     * @param {string} view - View mode: 'citizen' (user-friendly) or 'technical' (algorithm details)
     */
    function switchView(view) {
        currentView = view;

        if (view === 'citizen') {
            // Show citizen-friendly elements, hide technical algorithm details
            document.querySelectorAll('.citizen-only').forEach(el => el.style.display = 'block');
            document.querySelectorAll('.technical-only').forEach(el => el.style.display = 'none');

            // Update button states: citizen button becomes active (primary), technical becomes inactive (outline)
            const citizenBtn = document.getElementById('citizenViewBtn');
            const technicalBtn = document.getElementById('technicalViewBtn');
            if (citizenBtn) citizenBtn.className = 'btn btn-sm btn-primary';
            if (technicalBtn) technicalBtn.className = 'btn btn-sm btn-outline-primary';

            // Update view mode label and description
            const label = document.getElementById('viewModeLabel');
            const description = document.getElementById('viewModeDescription');
            if (label) label.textContent = 'Citizen View';
            if (description) description.textContent = getDescriptionText('citizen');

            // Remove tech parameter from URL to reflect citizen view state
            const url = new URL(window.location);
            url.searchParams.delete('tech');
            window.history.replaceState({}, '', url);
        } else {
            // Show technical algorithm details, hide citizen-friendly elements
            document.querySelectorAll('.citizen-only').forEach(el => el.style.display = 'none');
            document.querySelectorAll('.technical-only').forEach(el => el.style.display = 'block');

            // Update button states: technical button becomes active (primary), citizen becomes inactive (outline)
            const citizenBtn = document.getElementById('citizenViewBtn');
            const technicalBtn = document.getElementById('technicalViewBtn');
            if (citizenBtn) citizenBtn.className = 'btn btn-sm btn-outline-primary';
            if (technicalBtn) technicalBtn.className = 'btn btn-sm btn-primary';

            // Update view mode label and description
            const label = document.getElementById('viewModeLabel');
            const description = document.getElementById('viewModeDescription');
            if (label) label.textContent = 'Technical View';
            if (description) description.textContent = getDescriptionText('technical');

            // Add tech=true parameter to URL to reflect technical view state
            const url = new URL(window.location);
            url.searchParams.set('tech', 'true');
            window.history.replaceState({}, '', url);
        }
    }

    /**
     * Gets the description text based on the current page
     * @param {string} view - 'citizen' or 'technical'
     * @returns {string} Description text
     */
    function getDescriptionText(view) {
        const isTrackPage = window.location.pathname.includes('/Track/');

        if (view === 'citizen') {
            return isTrackPage
                ? 'Simple, easy-to-understand status tracking'
                : 'Simple, easy-to-understand request information';
        } else {
            return isTrackPage
                ? 'Algorithm details and data structure visualization'
                : 'Complete technical details and data structures';
        }
    }

    /**
     * Initializes the view toggle functionality
     */
    function initialize() {
        // Check if we're on a page with view toggle
        const citizenBtn = document.getElementById('citizenViewBtn');
        const technicalBtn = document.getElementById('technicalViewBtn');

        if (!citizenBtn || !technicalBtn) {
            return; // Not on a page with view toggle
        }

        // Check URL for ?tech=true parameter on load
        const urlParams = new URLSearchParams(window.location.search);
        if (urlParams.get('tech') === 'true') {
            switchView('technical');
        } else {
            switchView('citizen');
        }

        // Button click handlers
        citizenBtn.addEventListener('click', () => switchView('citizen'));
        technicalBtn.addEventListener('click', () => switchView('technical'));
    }

    /**
     * Gets the current view mode
     * @returns {string} 'citizen' or 'technical'
     */
    function getCurrentView() {
        return currentView;
    }

    // Initialize on DOM ready
    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', initialize);
    } else {
        initialize();
    }

    // Public API
    return {
        switchView,
        getCurrentView,
        initialize
    };
})();
