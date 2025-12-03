// Admin Issues - Helper functions for dynamic styling
(function () {
    'use strict';

    // Apply progress bar widths from data attributes
    function applyProgressBarWidths() {
        const progressBars = document.querySelectorAll('.progress-bar-width[data-width]');
        progressBars.forEach(bar => {
            const width = bar.getAttribute('data-width');
            if (width) {
                bar.style.width = width;
            }
        });
    }

    // Toggle modal visibility helper
    function toggleModalVisibility(elementId, show) {
        const element = document.getElementById(elementId);
        if (element) {
            if (show) {
                element.classList.remove('modal-hidden');
                element.classList.add('modal-visible');
            } else {
                element.classList.remove('modal-visible');
                element.classList.add('modal-hidden');
            }
        }
    }

    // Initialize on DOM ready
    document.addEventListener('DOMContentLoaded', function () {
        applyProgressBarWidths();

        // Make toggle function available globally for existing admin-issues.js
        window.toggleModalVisibility = toggleModalVisibility;
    });

    // Reapply after any dynamic content changes
    const observer = new MutationObserver(function (mutations) {
        mutations.forEach(function (mutation) {
            if (mutation.addedNodes.length) {
                applyProgressBarWidths();
            }
        });
    });

    // Observe the table body for changes
    document.addEventListener('DOMContentLoaded', function () {
        const tableBody = document.getElementById('issueRows');
        if (tableBody) {
            observer.observe(tableBody, {
                childList: true,
                subtree: true
            });
        }
    });

})();
