/**
 * Toast Notification System
 * Provides modern, non-blocking notifications with animations
 */

window.Toast = (() => {
    'use strict';

    // Configuration
    const config = {
        duration: 5000, // Default duration in milliseconds
        maxToasts: 3,   // Maximum visible toasts at once
        position: 'top-right' // Future: support multiple positions
    };

    let container = null;
    let toastCounter = 0;

    /**
     * Initialize toast container
     */
    function initContainer() {
        if (container) return;

        container = document.createElement('div');
        container.className = 'toast-container';
        container.setAttribute('role', 'region');
        container.setAttribute('aria-label', 'Notifications');
        document.body.appendChild(container);
    }

    /**
     * Get icon for toast type
     * @param {string} type - success, error, warning, info
     * @returns {string} HTML icon
     */
    function getIcon(type) {
        const icons = {
            success: '<i class="fas fa-check-circle"></i>',
            error: '<i class="fas fa-times-circle"></i>',
            warning: '<i class="fas fa-exclamation-triangle"></i>',
            info: '<i class="fas fa-info-circle"></i>'
        };
        return icons[type] || icons.info;
    }

    /**
     * Create a toast element
     * @param {Object} options - Toast configuration
     * @returns {HTMLElement} Toast element
     */
    function createToast(options) {
        const {
            type = 'info',
            title = '',
            message = '',
            duration = config.duration,
            dismissible = true
        } = options;

        const toastId = `toast-${++toastCounter}`;
        const toast = document.createElement('div');
        toast.className = `toast toast-${type}`;
        toast.id = toastId;
        toast.setAttribute('role', 'alert');
        toast.setAttribute('aria-live', type === 'error' ? 'assertive' : 'polite');
        toast.setAttribute('aria-atomic', 'true');

        // Build toast HTML
        const titleHtml = title ? `<div class="toast-title">${escapeHtml(title)}</div>` : '';
        const messageHtml = message ? `<p class="toast-message">${escapeHtml(message)}</p>` : '';
        const closeBtn = dismissible ? `<button class="toast-close" aria-label="Close notification" type="button">&times;</button>` : '';
        const progress = duration > 0 ? `<div class="toast-progress" style="--duration: ${duration}ms"></div>` : '';

        toast.innerHTML = `
            <div class="toast-icon" aria-hidden="true">
                ${getIcon(type)}
            </div>
            <div class="toast-content">
                ${titleHtml}
                ${messageHtml}
            </div>
            ${closeBtn}
            ${progress}
        `;

        // Add close button listener
        if (dismissible) {
            const closeButton = toast.querySelector('.toast-close');
            closeButton.addEventListener('click', () => removeToast(toastId));
        }

        // Auto-dismiss
        if (duration > 0) {
            setTimeout(() => removeToast(toastId), duration);
        }

        // Pause progress on hover
        toast.addEventListener('mouseenter', () => {
            const progressBar = toast.querySelector('.toast-progress');
            if (progressBar) {
                progressBar.style.animationPlayState = 'paused';
            }
        });

        toast.addEventListener('mouseleave', () => {
            const progressBar = toast.querySelector('.toast-progress');
            if (progressBar) {
                progressBar.style.animationPlayState = 'running';
            }
        });

        return toast;
    }

    /**
     * Escape HTML to prevent XSS
     * @param {string} text - Text to escape
     * @returns {string} Escaped text
     */
    function escapeHtml(text) {
        const div = document.createElement('div');
        div.textContent = text;
        return div.innerHTML;
    }

    /**
     * Show a toast notification
     * @param {Object} options - Toast configuration
     * @returns {string} Toast ID
     */
    function show(options) {
        initContainer();

        const toast = createToast(options);

        // Limit number of visible toasts
        const existingToasts = container.querySelectorAll('.toast:not(.toast-removing)');
        if (existingToasts.length >= config.maxToasts) {
            removeToast(existingToasts[0].id);
        }

        container.insertBefore(toast, container.firstChild);

        return toast.id;
    }

    /**
     * Remove a toast
     * @param {string} toastId - ID of toast to remove
     */
    function removeToast(toastId) {
        const toast = document.getElementById(toastId);
        if (!toast || toast.classList.contains('toast-removing')) return;

        toast.classList.add('toast-removing');

        // Remove after animation completes
        setTimeout(() => {
            if (toast.parentNode) {
                toast.parentNode.removeChild(toast);
            }
        }, 300);
    }

    /**
     * Show success toast
     * @param {string|Object} options - Message or full options
     */
    function success(options) {
        if (typeof options === 'string') {
            options = { message: options };
        }
        return show({ ...options, type: 'success', title: options.title || 'Success' });
    }

    /**
     * Show error toast
     * @param {string|Object} options - Message or full options
     */
    function error(options) {
        if (typeof options === 'string') {
            options = { message: options };
        }
        return show({ ...options, type: 'error', title: options.title || 'Error', duration: 7000 });
    }

    /**
     * Show warning toast
     * @param {string|Object} options - Message or full options
     */
    function warning(options) {
        if (typeof options === 'string') {
            options = { message: options };
        }
        return show({ ...options, type: 'warning', title: options.title || 'Warning', duration: 6000 });
    }

    /**
     * Show info toast
     * @param {string|Object} options - Message or full options
     */
    function info(options) {
        if (typeof options === 'string') {
            options = { message: options };
        }
        return show({ ...options, type: 'info', title: options.title || 'Info' });
    }

    /**
     * Clear all toasts
     */
    function clearAll() {
        if (!container) return;

        const toasts = container.querySelectorAll('.toast');
        toasts.forEach(toast => removeToast(toast.id));
    }

    /**
     * Update configuration
     * @param {Object} newConfig - New configuration values
     */
    function configure(newConfig) {
        Object.assign(config, newConfig);
    }

    // Public API
    return {
        show,
        success,
        error,
        warning,
        info,
        remove: removeToast,
        clearAll,
        configure
    };
})();

// Make it globally accessible
if (typeof module !== 'undefined' && module.exports) {
    module.exports = Toast;
}
