/**
 * Admin Events Page JavaScript
 * Handles form interactions, image previews, and animations
 */

(function() {
    'use strict';

    // Track search, status, and active tab so the filters feel cohesive
    const filterState = {
        searchTerm: '',
        status: '',
        activeTab: 'upcoming'
    };

    // Store references used when nudging the interface between tabs
    let filterSummaryElement = null;
    let activeSummaryElement = null;
    let searchClearButton = null;
    let tabButtonUpcoming = null;
    let tabButtonPast = null;

    // Run when DOM is fully loaded
    document.addEventListener('DOMContentLoaded', function() {
        tabButtonUpcoming = document.getElementById('events-tab-upcoming');
        tabButtonPast = document.getElementById('events-tab-past');

        initEventFilters();
        initTabSwitching();
        initImagePreview();
        initFormValidation();
        initToastAutoHide();
        initDeleteConfirmation();
        initDateTimeDefaults();
    });

    /**
     * Tab switching functionality for upcoming and past events
     * Handles tab clicks and content visibility
     */
    function initTabSwitching() {
        const tabButtons = document.querySelectorAll('.events-tab');
        const tabContents = document.querySelectorAll('.events-tab-content');

        if (tabButtons.length === 0 || tabContents.length === 0) return;

        const activeButton = Array.from(tabButtons).find(function(btn) {
            return btn.classList.contains('active');
        });

        if (activeButton) {
            filterState.activeTab = activeButton.getAttribute('data-tab') || 'upcoming';
        }

        tabButtons.forEach(function(button) {
            const isActive = button.classList.contains('active');
            button.setAttribute('aria-selected', isActive ? 'true' : 'false');
            button.setAttribute('tabindex', isActive ? '0' : '-1');
        });

        tabContents.forEach(function(content) {
            if (content.classList.contains('active')) {
                content.removeAttribute('hidden');
            } else {
                content.setAttribute('hidden', 'hidden');
            }
        });

        tabButtons.forEach(function(button) {
            button.addEventListener('click', function() {
                const targetTab = this.getAttribute('data-tab');
                if (!targetTab || filterState.activeTab === targetTab) {
                    return;
                }

                filterState.activeTab = targetTab;

                tabButtons.forEach(function(btn) {
                    const isActive = btn === button;
                    btn.classList.toggle('active', isActive);
                    btn.setAttribute('aria-selected', isActive ? 'true' : 'false');
                    btn.setAttribute('tabindex', isActive ? '0' : '-1');
                });

                tabContents.forEach(function(content) {
                    const isTarget = content.getAttribute('id') === targetTab;
                    content.classList.toggle('active', isTarget);
                    if (isTarget) {
                        content.removeAttribute('hidden');
                        content.focus();
                    } else {
                        content.setAttribute('hidden', 'hidden');
                    }
                });

                applyEventFilters();
            });
        });

        applyEventFilters();
    }

    /**
     * Initialise search and status filtering
     * Keeps the event list easy to scan
     */
    function initEventFilters() {
        const searchInput = document.getElementById('events-search-input');
        const filterButtons = document.querySelectorAll('.events-filter-chip');
        const resetButton = document.querySelector('[data-reset-filters]');

        filterSummaryElement = document.getElementById('events-filter-summary');
        activeSummaryElement = document.getElementById('events-active-summary');
        searchClearButton = document.querySelector('[data-clear-search]');

        if (searchInput) {
            searchInput.addEventListener('input', function() {
                filterState.searchTerm = this.value.trim();
                toggleSearchClearButton(this.value);
                applyEventFilters();
            });
        }

        if (searchClearButton) {
            toggleSearchClearButton(searchInput ? searchInput.value : '');
            searchClearButton.addEventListener('click', function() {
                if (!searchInput) return;
                searchInput.value = '';
                filterState.searchTerm = '';
                toggleSearchClearButton('');
                searchInput.focus();
                applyEventFilters();
            });
        }

        filterButtons.forEach(function(button) {
            button.addEventListener('click', function() {
                const selected = this.getAttribute('data-filter') || '';

                if (filterState.status === selected && this.classList.contains('active')) {
                    return;
                }

                filterState.status = selected;

                if (selected === 'completed' && filterState.activeTab !== 'past' && tabButtonPast) {
                    // Completed always belongs on the past tab, so hop across automatically
                    tabButtonPast.click();
                } else if (selected && selected !== 'completed' && filterState.activeTab !== 'upcoming' && tabButtonUpcoming) {
                    // Any other specific state should live with upcoming records
                    tabButtonUpcoming.click();
                }

                filterButtons.forEach(function(btn) {
                    btn.classList.toggle('active', btn === button);
                });

                applyEventFilters();
            });
        });

        if (resetButton) {
            resetButton.addEventListener('click', function() {
                if (searchInput) {
                    searchInput.value = '';
                }
                filterState.searchTerm = '';
                filterState.status = '';
                toggleSearchClearButton('');
                filterButtons.forEach(function(btn, index) {
                    btn.classList.toggle('active', index === 0);
                });
                applyEventFilters();
            });
        }

        applyEventFilters();
    }

    /**
     * Apply search and status filtering to event cards
     */
    function applyEventFilters() {
        const tabContents = document.querySelectorAll('.events-tab-content');
        if (tabContents.length === 0) return;

        const normalizedSearch = filterState.searchTerm.toLowerCase();
        const counts = {};

        tabContents.forEach(function(content) {
            const tabName = content.getAttribute('id') || '';
            const cards = content.querySelectorAll('.event-card');
            let visibleCount = 0;

            cards.forEach(function(card) {
                const status = (card.getAttribute('data-status') || '').toLowerCase();
                const searchText = (card.getAttribute('data-search-text') || '').toLowerCase();
                const matchesStatus = !filterState.status || status === filterState.status;
                const matchesSearch = !normalizedSearch || searchText.indexOf(normalizedSearch) !== -1;
                const shouldShow = matchesStatus && matchesSearch;

                card.classList.toggle('is-hidden', !shouldShow);
                card.setAttribute('aria-hidden', shouldShow ? 'false' : 'true');

                if (shouldShow) {
                    visibleCount++;
                }
            });

            counts[tabName] = visibleCount;

            const filterEmpty = content.querySelector('.events-filter-empty');
            if (filterEmpty) {
                if (filterState.searchTerm || filterState.status) {
                    filterEmpty.hidden = visibleCount !== 0;
                } else {
                    filterEmpty.hidden = true;
                }
            }
        });

        const activeTab = filterState.activeTab || 'upcoming';
        const activeCount = counts[activeTab] || 0;

        updateActiveSummary(activeCount, activeTab);
        updateToolbarSummary(activeCount);
    }

    /**
     * Update the active tab summary banner
     */
    function updateActiveSummary(count, tabName) {
        if (!activeSummaryElement) return;

        if (!filterState.searchTerm && !filterState.status) {
            const key = tabName === 'past' ? 'pastLabel' : 'upcomingLabel';
            const defaultText = activeSummaryElement.dataset[key];
            if (defaultText) {
                activeSummaryElement.textContent = defaultText;
            }
            return;
        }

        activeSummaryElement.textContent = buildSummary(count, tabName);
    }

    /**
     * Update the toolbar helper text beneath the filters
     */
    function updateToolbarSummary(count) {
        if (!filterSummaryElement) return;

        if (!filterState.searchTerm && !filterState.status) {
            const key = filterState.activeTab === 'past' ? 'pastDefault' : 'upcomingDefault';
            const defaultText = filterSummaryElement.dataset[key];
            if (defaultText) {
                filterSummaryElement.textContent = defaultText;
            }
            return;
        }

        filterSummaryElement.textContent = buildSummary(count, filterState.activeTab);
    }

    /**
     * Build a friendly sentence describing the current results
     */
    function buildSummary(count, tabName) {
        const baseLabel = tabName === 'past' ? 'past event' : 'upcoming event';
        const noun = count === 1 ? baseLabel : baseLabel + 's';
        let summary = 'Showing ' + count + ' ' + noun;

        if (filterState.status) {
            summary += ' with status ' + formatStatusLabel(filterState.status);
        }

        if (filterState.searchTerm) {
            summary += ' matching "' + filterState.searchTerm + '"';
        }

        return summary;
    }

    /**
     * Convert dataset status key into a human readable label
     */
    function formatStatusLabel(status) {
        switch (status) {
            case 'scheduled':
                return 'Scheduled';
            case 'in-progress':
                return 'In progress';
            case 'completed':
                return 'Completed';
            default:
                return status;
        }
    }

    /**
     * Toggle the visibility of the clear search button
     */
    function toggleSearchClearButton(value) {
        if (!searchClearButton) return;

        const hasValue = value && value.trim().length > 0;
        searchClearButton.classList.toggle('is-visible', !!hasValue);

        if (hasValue) {
            searchClearButton.removeAttribute('disabled');
        } else {
            searchClearButton.setAttribute('disabled', 'disabled');
        }
    }

    /**
     * Image preview functionality for file upload
     * Shows a preview thumbnail when user selects an image
     */
    function initImagePreview() {
        const fileInput = document.querySelector('input[type="file"][accept*="image"]');
        if (!fileInput) return;

        fileInput.addEventListener('change', function(e) {
            const file = e.target.files[0];
            if (!file) return;

            // Check file size (5MB max)
            const maxSize = 5 * 1024 * 1024;
            if (file.size > maxSize) {
                alert('Image too large. Maximum size is 5MB.');
                fileInput.value = '';
                return;
            }

            // Check file type
            if (!file.type.startsWith('image/')) {
                alert('Please select an image file.');
                fileInput.value = '';
                return;
            }

            // Create preview if it doesn't exist
            let preview = fileInput.parentElement.querySelector('.image-preview');
            if (!preview) {
                preview = document.createElement('div');
                preview.className = 'image-preview';
                preview.style.cssText = 'margin-top: 0.75rem; border-radius: 0.5rem; overflow: hidden; border: 1px solid var(--events-border);';
                fileInput.parentElement.appendChild(preview);
            }

            // Load and display image
            const reader = new FileReader();
            reader.onload = function(e) {
                preview.innerHTML = `
                    <img src="${e.target.result}" alt="Preview"
                         style="max-width: 100%; height: auto; display: block;">
                    <div style="padding: 0.5rem; background: var(--events-hover-bg); font-size: 0.875rem; color: var(--events-text-muted);">
                        Preview: ${file.name} (${formatFileSize(file.size)})
                    </div>
                `;
            };
            reader.readAsDataURL(file);
        });
    }

    /**
     * Real-time form validation with visual feedback
     * Validates required fields and shows errors immediately
     */
    function initFormValidation() {
        const form = document.querySelector('.event-form form');
        if (!form) return;

        // Get all required inputs
        const requiredInputs = form.querySelectorAll('[required]');

        requiredInputs.forEach(function(input) {
            input.addEventListener('blur', function() {
                validateInput(input);
            });

            input.addEventListener('input', function() {
                // Clear error on input if field becomes valid
                if (input.value.trim()) {
                    input.classList.remove('is-invalid');
                    const error = input.parentElement.querySelector('.text-danger');
                    if (error && error.textContent.includes('required')) {
                        error.textContent = '';
                    }
                }
            });
        });

        // Validate on submit
        form.addEventListener('submit', function(e) {
            let isValid = true;
            requiredInputs.forEach(function(input) {
                if (!validateInput(input)) {
                    isValid = false;
                }
            });

            if (!isValid) {
                e.preventDefault();
                // Scroll to first error
                const firstError = form.querySelector('.is-invalid');
                if (firstError) {
                    firstError.scrollIntoView({ behavior: 'smooth', block: 'center' });
                    firstError.focus();
                }
            }
        });
    }

    /**
     * Validates a single input field
     * Returns true if valid, false otherwise
     */
    function validateInput(input) {
        const value = input.value.trim();
        let errorMessage = '';

        if (input.hasAttribute('required') && !value) {
            errorMessage = 'This field is required.';
        } else if (input.type === 'datetime-local' && value) {
            const selectedDate = new Date(value);
            const now = new Date();

            // Check if start date is in the past (but allow today)
            if (input.name.includes('StartsAt') && selectedDate < now.setHours(0, 0, 0, 0)) {
                errorMessage = 'Start date cannot be in the past.';
            }
        }

        // Show or hide error
        if (errorMessage) {
            input.classList.add('is-invalid');
            let errorElement = input.parentElement.querySelector('.text-danger');
            if (!errorElement) {
                errorElement = document.createElement('span');
                errorElement.className = 'text-danger';
                input.parentElement.appendChild(errorElement);
            }
            errorElement.textContent = errorMessage;
            return false;
        } else {
            input.classList.remove('is-invalid');
            return true;
        }
    }

    /**
     * Auto-hide toast notifications after 5 seconds
     * Adds smooth fade-out animation
     */
    function initToastAutoHide() {
        const toasts = document.querySelectorAll('.events-toast');
        toasts.forEach(function(toast) {
            setTimeout(function() {
                toast.style.opacity = '0';
                toast.style.transform = 'translateY(-20px)';
                setTimeout(function() {
                    toast.remove();
                }, 300);
            }, 5000);
        });
    }

    /**
     * Enhanced delete confirmation with custom modal-style prompt
     * Prevents accidental deletions
     */
    function initDeleteConfirmation() {
        const deleteButtons = document.querySelectorAll('.event-delete-btn');
        deleteButtons.forEach(function(button) {
            button.addEventListener('click', function(e) {
                const eventTitle = this.closest('.event-card')?.querySelector('.event-card-title')?.textContent ||
                                 this.closest('.recent-event-item')?.querySelector('.recent-event-title')?.textContent ||
                                 'this event';

                if (!confirm(`Are you sure you want to delete "${eventTitle}"?\n\nThis action cannot be undone.`)) {
                    e.preventDefault();
                }
            });
        });
    }

    /**
     * Set sensible defaults for date/time inputs
     * Defaults to 1 hour from now for new events
     */
    function initDateTimeDefaults() {
        const startsAtInput = document.querySelector('input[name*="StartsAt"]');
        if (startsAtInput && !startsAtInput.value) {
            const now = new Date();
            now.setHours(now.getHours() + 1);
            now.setMinutes(0);
            startsAtInput.value = formatDateTime(now);
        }

        const endsAtInput = document.querySelector('input[name*="EndsAt"]');
        if (startsAtInput && endsAtInput) {
            startsAtInput.addEventListener('change', function() {
                // Auto-set end time to 2 hours after start if not set
                if (!endsAtInput.value && this.value) {
                    const start = new Date(this.value);
                    start.setHours(start.getHours() + 2);
                    endsAtInput.value = formatDateTime(start);
                }
            });
        }
    }

    /**
     * Format a Date object to datetime-local input format
     * Returns string in format: yyyy-MM-ddTHH:mm
     */
    function formatDateTime(date) {
        const year = date.getFullYear();
        const month = String(date.getMonth() + 1).padStart(2, '0');
        const day = String(date.getDate()).padStart(2, '0');
        const hours = String(date.getHours()).padStart(2, '0');
        const minutes = String(date.getMinutes()).padStart(2, '0');
        return `${year}-${month}-${day}T${hours}:${minutes}`;
    }

    /**
     * Format file size in human-readable format
     * Converts bytes to KB, MB, etc.
     */
    function formatFileSize(bytes) {
        if (bytes === 0) return '0 Bytes';
        const k = 1024;
        const sizes = ['Bytes', 'KB', 'MB'];
        const i = Math.floor(Math.log(bytes) / Math.log(k));
        return Math.round(bytes / Math.pow(k, i) * 100) / 100 + ' ' + sizes[i];
    }

    /**
     * Add smooth scroll behaviour to anchor links
     * Improves navigation experience
     */
    // Guard the smooth scroll helper so stray hashes do not misbehave
    document.querySelectorAll('a[href^="#"]').forEach(function(anchor) {
        anchor.addEventListener('click', function(e) {
            const href = this.getAttribute('href') || '';
            if (href.length <= 1) {
                return;
            }

            let target = null;
            try {
                target = document.querySelector(href);
            } catch (error) {
                target = null;
            }

            if (target) {
                e.preventDefault();
                target.scrollIntoView({ behavior: 'smooth', block: 'start' });
            }
        });
    });

})();
