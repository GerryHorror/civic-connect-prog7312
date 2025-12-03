/**
 * Button Utilities
 * Helper functions for button loading states and animations
 */

window.ButtonUtils = (() => {
    'use strict';

    /**
     * Set button to loading state
     * @param {HTMLElement|string} button - Button element or selector
     * @param {string} loadingText - Optional loading text
     */
    function setLoading(button, loadingText = null) {
        const btn = typeof button === 'string' ? document.querySelector(button) : button;
        if (!btn) return;

        // Store original content
        btn.dataset.originalContent = btn.innerHTML;
        btn.dataset.originalDisabled = btn.disabled;

        // Apply loading state
        btn.classList.add('btn-loading');
        btn.disabled = true;

        if (loadingText) {
            btn.innerHTML = loadingText;
        }
    }

    /**
     * Remove loading state from button
     * @param {HTMLElement|string} button - Button element or selector
     */
    function removeLoading(button) {
        const btn = typeof button === 'string' ? document.querySelector(button) : button;
        if (!btn) return;

        btn.classList.remove('btn-loading');

        // Restore original content
        if (btn.dataset.originalContent) {
            btn.innerHTML = btn.dataset.originalContent;
            delete btn.dataset.originalContent;
        }

        // Restore disabled state
        if (btn.dataset.originalDisabled !== undefined) {
            btn.disabled = btn.dataset.originalDisabled === 'true';
            delete btn.dataset.originalDisabled;
        } else {
            btn.disabled = false;
        }
    }

    /**
     * Show success state on button
     * @param {HTMLElement|string} button - Button element or selector
     * @param {number} duration - How long to show success (ms)
     */
    function showSuccess(button, duration = 2000) {
        const btn = typeof button === 'string' ? document.querySelector(button) : button;
        if (!btn) return;

        removeLoading(btn);

        // Store original state
        const originalClass = btn.className;
        const originalContent = btn.innerHTML;

        // Apply success state
        btn.classList.remove('btn-primary', 'btn-outline-primary', 'btn-secondary');
        btn.classList.add('btn-success', 'btn-success-check');
        btn.innerHTML = '<i class="fas fa-check"></i>';
        btn.disabled = true;

        // Restore after duration
        setTimeout(() => {
            btn.className = originalClass;
            btn.innerHTML = originalContent;
            btn.disabled = false;
            btn.classList.remove('btn-success-check');
        }, duration);
    }

    /**
     * Show error state on button
     * @param {HTMLElement|string} button - Button element or selector
     * @param {number} duration - How long to show error (ms)
     */
    function showError(button, duration = 2000) {
        const btn = typeof button === 'string' ? document.querySelector(button) : button;
        if (!btn) return;

        removeLoading(btn);

        // Add shake animation
        btn.classList.add('shake');

        setTimeout(() => {
            btn.classList.remove('shake');
        }, 500);

        // Store original state
        const originalClass = btn.className;
        const originalContent = btn.innerHTML;

        // Apply error state
        btn.classList.remove('btn-primary', 'btn-outline-primary', 'btn-success');
        btn.classList.add('btn-danger');
        btn.innerHTML = '<i class="fas fa-times"></i>';
        btn.disabled = true;

        // Restore after duration
        setTimeout(() => {
            btn.className = originalClass;
            btn.innerHTML = originalContent;
            btn.disabled = false;
        }, duration);
    }

    /**
     * Add ripple effect to button
     * @param {HTMLElement} button - Button element
     */
    function addRipple(button) {
        if (!button.classList.contains('btn-ripple')) {
            button.classList.add('btn-ripple');
        }
    }

    /**
     * Add hover lift effect to button
     * @param {HTMLElement} button - Button element
     */
    function addHoverLift(button) {
        if (!button.classList.contains('btn-hover-lift')) {
            button.classList.add('btn-hover-lift');
        }
    }

    /**
     * Initialize button enhancements for all buttons
     * @param {string} selector - CSS selector for buttons to enhance
     */
    function enhanceButtons(selector = '.btn-primary, .btn-success, .btn-outline-primary') {
        const buttons = document.querySelectorAll(selector);

        buttons.forEach(button => {
            // Skip if already enhanced
            if (button.dataset.enhanced === 'true') return;

            // Add ripple effect
            addRipple(button);

            // Add hover lift for non-icon buttons
            if (!button.classList.contains('btn-icon')) {
                addHoverLift(button);
            }

            button.dataset.enhanced = 'true';
        });
    }

    /**
     * Handle async button click with loading state
     * @param {HTMLElement} button - Button element
     * @param {Function} asyncFn - Async function to execute
     * @param {Object} options - Configuration options
     */
    async function handleAsyncClick(button, asyncFn, options = {}) {
        const {
            successMessage = 'Success!',
            errorMessage = 'Error occurred',
            showToast = true,
            loadingText = null
        } = options;

        setLoading(button, loadingText);

        try {
            const result = await asyncFn();

            showSuccess(button, 1500);

            if (showToast && window.Toast) {
                Toast.success(successMessage);
            }

            return result;
        } catch (error) {
            console.error('Button async error:', error);

            showError(button, 1500);

            if (showToast && window.Toast) {
                Toast.error(errorMessage);
            }

            throw error;
        }
    }

    // Auto-enhance buttons on page load
    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', () => enhanceButtons());
    } else {
        enhanceButtons();
    }

    // Public API
    return {
        setLoading,
        removeLoading,
        showSuccess,
        showError,
        addRipple,
        addHoverLift,
        enhanceButtons,
        handleAsyncClick
    };
})();

// Make it globally accessible
if (typeof module !== 'undefined' && module.exports) {
    module.exports = ButtonUtils;
}
