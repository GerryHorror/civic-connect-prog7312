/**
 * Issue Index - Enhanced Search, Filter, and Sort Functionality
 * Provides real-time client-side filtering, sorting, and interactive features
 */
(() => {
    'use strict';

    // ========== DOM Element References ==========
    const elements = {
        searchInput: document.getElementById('q'),
        statusFilter: document.getElementById('status'),
        clearFiltersBtn: document.getElementById('clearFilters'),
        issueRows: document.querySelectorAll('#issueRows tr'),
        visibleCount: document.getElementById('visibleCount'),
        sortableHeaders: document.querySelectorAll('th.sortable'),
        modal: document.getElementById('issueDetailsModal'),
        modalLoading: document.getElementById('modalLoading'),
        modalError: document.getElementById('modalError'),
        modalErrorMessage: document.getElementById('modalErrorMessage'),
        modalContent: document.getElementById('modalContent'),
        viewButtons: document.querySelectorAll('.view-issue-btn')
    };

    // Convert NodeList to Array for easier manipulation
    const rows = Array.from(elements.issueRows);

    // ========== State Management ==========
    let state = {
        filterStats: {
            total: rows.length,
            visible: rows.length,
            hidden: 0
        },
        currentSort: {
            column: 'date',
            direction: 'desc' // Default: newest first
        }
    };

    // ========== Sorting Functions ==========
    /**
     * Gets the sort value from a row for a given column
     * @param {HTMLElement} row - The table row element
     * @param {string} column - The column to sort by
     * @returns {string|number} The value to sort by
     */
    function getSortValue(row, column) {
        switch (column) {
            case 'date':
                return parseInt(row.dataset.ts || '0', 10);
            case 'category':
                return (row.dataset.category || '').toLowerCase();
            case 'location':
                return (row.dataset.location || '').toLowerCase();
            case 'priority':
                return parseInt(row.dataset.priority || '0', 10);
            case 'progress':
                return parseInt(row.dataset.progress || '0', 10);
            default:
                return '';
        }
    }

    /**
     * Sorts the table rows by the specified column
     * @param {string} column - The column to sort by
     */
    function sortTable(column) {
        // Toggle direction if clicking the same column, otherwise default to ascending
        if (state.currentSort.column === column) {
            state.currentSort.direction = state.currentSort.direction === 'asc' ? 'desc' : 'asc';
        } else {
            state.currentSort.column = column;
            // For date, default to descending (newest first), for others ascending
            state.currentSort.direction = column === 'date' ? 'desc' : 'asc';
        }

        // Sort the rows array
        rows.sort((a, b) => {
            const aValue = getSortValue(a, column);
            const bValue = getSortValue(b, column);

            let comparison = 0;
            if (aValue < bValue) comparison = -1;
            if (aValue > bValue) comparison = 1;

            return state.currentSort.direction === 'asc' ? comparison : -comparison;
        });

        // Re-append rows to the table in the new order
        const tbody = document.getElementById('issueRows');
        if (tbody) {
            rows.forEach(row => tbody.appendChild(row));
        }

        // Update header indicators
        updateSortIndicators();
    }

    /**
     * Updates the visual indicators on sortable headers
     */
    function updateSortIndicators() {
        elements.sortableHeaders.forEach(header => {
            const column = header.dataset.sort;
            const indicator = header.querySelector('.sort-indicator');

            if (column === state.currentSort.column) {
                header.classList.add('sorted');
                header.setAttribute('aria-sort', state.currentSort.direction === 'asc' ? 'ascending' : 'descending');
                if (indicator) {
                    indicator.textContent = state.currentSort.direction === 'asc' ? ' ↑' : ' ↓';
                }
            } else {
                header.classList.remove('sorted');
                header.setAttribute('aria-sort', 'none');
                if (indicator) {
                    indicator.textContent = '';
                }
            }
        });
    }

    // ========== Filter Functions ==========
    /**
     * Checks if a row matches the search query
     * @param {HTMLElement} row - The table row element
     * @param {string} query - The search query (lowercase)
     * @returns {boolean} True if row matches the search query
     */
    function matchesSearchQuery(row, query) {
        if (!query) return true;

        const searchableText = (row.dataset.text || '').toLowerCase();
        return searchableText.includes(query);
    }

    /**
     * Checks if a row matches the status filter
     * @param {HTMLElement} row - The table row element
     * @param {string} statusValue - The selected status filter value
     * @returns {boolean} True if row matches the status filter
     */
    function matchesStatusFilter(row, statusValue) {
        if (!statusValue) return true;

        const progress = parseInt(row.dataset.progress || '0', 10);

        switch (statusValue) {
            case 'open':
                return progress < 100;
            case 'done':
                return progress >= 100;
            default:
                return true;
        }
    }

    /**
     * Applies all active filters to the issue rows
     * Updates visibility of rows based on search query and status filter
     */
    function applyFilters() {
        // Get current filter values
        const searchQuery = (elements.searchInput?.value || '').toLowerCase().trim();
        const statusValue = elements.statusFilter?.value || '';

        // Reset statistics
        state.filterStats.visible = 0;
        state.filterStats.hidden = 0;

        // Apply filters to each row
        rows.forEach(row => {
            const matchesSearch = matchesSearchQuery(row, searchQuery);
            const matchesStatus = matchesStatusFilter(row, statusValue);

            // Row is visible only if it matches all filters
            const isVisible = matchesSearch && matchesStatus;

            // Update row visibility
            row.hidden = !isVisible;

            // Update statistics
            if (isVisible) {
                state.filterStats.visible++;
            } else {
                state.filterStats.hidden++;
            }
        });

        // Update UI to reflect filtered state
        updateFilteredState();

        // Update visible count
        updateVisibleCount();
    }

    /**
     * Updates the visible count display
     */
    function updateVisibleCount() {
        if (elements.visibleCount) {
            elements.visibleCount.textContent = state.filterStats.visible;
        }
    }

    /**
     * Clears all filters and resets the view
     */
    function clearFilters() {
        if (elements.searchInput) {
            elements.searchInput.value = '';
        }
        if (elements.statusFilter) {
            elements.statusFilter.value = '';
        }
        applyFilters();

        // Announce to screen readers
        announceToScreenReader('All filters cleared');
    }

    // ========== UI Update Functions ==========
    /**
     * Updates the UI to reflect the current filtered state
     * Shows "no results" message if all rows are hidden
     */
    function updateFilteredState() {
        const tableBody = document.getElementById('issueRows');
        if (!tableBody) return;

        // Remove existing "no results" row if present
        const existingNoResults = tableBody.querySelector('.no-results-row');
        if (existingNoResults) {
            existingNoResults.remove();
        }

        // If no rows are visible, show a "no results" message
        if (state.filterStats.visible === 0 && state.filterStats.total > 0) {
            const noResultsRow = document.createElement('tr');
            noResultsRow.className = 'no-results-row';
            noResultsRow.innerHTML = `
                <td colspan="7" class="text-center py-5">
                    <div class="text-muted">
                        <strong>No issues found</strong>
                        <div class="small mt-2">Try adjusting your search or filter criteria.</div>
                    </div>
                </td>
            `;
            tableBody.appendChild(noResultsRow);
        }
    }

    // ========== Accessibility Functions ==========
    /**
     * Announces a message to screen readers
     * @param {string} message - The message to announce
     */
    function announceToScreenReader(message) {
        const announcement = document.createElement('div');
        announcement.setAttribute('role', 'status');
        announcement.setAttribute('aria-live', 'polite');
        announcement.className = 'sr-only';
        announcement.textContent = message;
        document.body.appendChild(announcement);

        // Remove after announcement
        setTimeout(() => announcement.remove(), 1000);
    }

    // ========== Modal Functions ==========
    /**
     * Shows the issue details modal
     */
    function showModal() {
        if (elements.modal && window.bootstrap) {
            const modalInstance = new bootstrap.Modal(elements.modal);
            modalInstance.show();
        }
    }

    /**
     * Resets the modal to loading state
     */
    function resetModal() {
        if (elements.modalLoading) elements.modalLoading.style.display = 'block';
        if (elements.modalError) elements.modalError.style.display = 'none';
        if (elements.modalContent) elements.modalContent.style.display = 'none';
    }

    /**
     * Shows an error in the modal
     * @param {string} message - The error message to display
     */
    function showModalError(message) {
        if (elements.modalLoading) elements.modalLoading.style.display = 'none';
        if (elements.modalContent) elements.modalContent.style.display = 'none';
        if (elements.modalError) {
            elements.modalError.style.display = 'block';
            if (elements.modalErrorMessage) {
                elements.modalErrorMessage.textContent = message;
            }
        }
    }

    /**
     * Shows the modal content
     */
    function showModalContent() {
        if (elements.modalLoading) elements.modalLoading.style.display = 'none';
        if (elements.modalError) elements.modalError.style.display = 'none';
        if (elements.modalContent) elements.modalContent.style.display = 'block';
    }

    /**
     * Formats file size to human-readable format
     * @param {number} bytes - File size in bytes
     * @returns {string} Formatted file size
     */
    function formatFileSize(bytes) {
        if (bytes === 0) return '0 Bytes';
        const k = 1024;
        const sizes = ['Bytes', 'KB', 'MB', 'GB'];
        const i = Math.floor(Math.log(bytes) / Math.log(k));
        return Math.round((bytes / Math.pow(k, i)) * 100) / 100 + ' ' + sizes[i];
    }

    /**
     * Gets the appropriate badge class for priority
     * @param {string} priority - Priority level
     * @returns {string} Bootstrap badge class
     */
    function getPriorityBadgeClass(priority) {
        const p = (priority || '').toLowerCase();
        if (p.includes('high')) return 'badge text-bg-danger';
        if (p.includes('medium')) return 'badge text-bg-warning';
        return 'badge text-bg-secondary';
    }

    /**
     * Populates the modal with issue details
     * @param {object} data - Issue data from the API
     */
    function populateModal(data) {
        // Location
        const locationEl = document.getElementById('detailLocation');
        if (locationEl) locationEl.textContent = data.location || 'N/A';

        // Category
        const categoryEl = document.getElementById('detailCategory');
        if (categoryEl) categoryEl.textContent = data.category || 'N/A';

        // Priority
        const priorityEl = document.getElementById('detailPriority');
        if (priorityEl) {
            priorityEl.textContent = data.priority || 'N/A';
            priorityEl.className = getPriorityBadgeClass(data.priority);
        }

        // Status
        const statusEl = document.getElementById('detailStatus');
        const progressBar = document.getElementById('detailProgressBar');
        const progressBarInner = document.getElementById('detailProgressBarInner');

        if (statusEl) {
            const progress = data.progress || 0;
            const status = data.status || 'Unknown';

            if (progress <= 0) {
                statusEl.textContent = 'New';
                statusEl.className = 'badge text-bg-secondary';
                if (progressBar) progressBar.style.display = 'none';
            } else if (progress >= 100) {
                statusEl.textContent = 'Resolved';
                statusEl.style.cssText = 'background:#dcfce7;border-color:#bbf7d0;color:#166534;';
                statusEl.className = 'badge';
                if (progressBar) progressBar.style.display = 'none';
            } else {
                statusEl.textContent = 'In Progress';
                statusEl.className = 'badge text-bg-info';
                if (progressBar && progressBarInner) {
                    progressBar.style.display = 'block';
                    progressBarInner.style.width = progress + '%';
                    progressBarInner.textContent = progress + '%';
                    progressBarInner.setAttribute('aria-valuenow', progress);
                }
            }
        }

        // Created At
        const createdAtEl = document.getElementById('detailCreatedAt');
        if (createdAtEl) createdAtEl.textContent = data.createdAt || 'N/A';

        // Issue ID
        const idEl = document.getElementById('detailId');
        if (idEl) idEl.textContent = data.id || 'N/A';

        // Description
        const descriptionEl = document.getElementById('detailDescription');
        if (descriptionEl) descriptionEl.textContent = data.description || 'No description provided.';

        // Attachments
        const attachmentsSection = document.getElementById('attachmentsSection');
        const attachmentsList = document.getElementById('attachmentsList');

        if (data.attachments && data.attachments.length > 0) {
            if (attachmentsSection) attachmentsSection.style.display = 'block';
            if (attachmentsList) {
                attachmentsList.innerHTML = '';
                data.attachments.forEach(attachment => {
                    const attachmentCard = document.createElement('div');
                    attachmentCard.className = 'attachment-card';

                    const isImage = attachment.contentType && attachment.contentType.startsWith('image/');
                    const icon = isImage ? '<i class="fas fa-image"></i>' : attachment.contentType === 'application/pdf' ? '<i class="fas fa-file-pdf"></i>' : '<i class="fas fa-paperclip"></i>';

                    attachmentCard.innerHTML = `
                        <div class="attachment-icon" aria-hidden="true">${icon}</div>
                        <div class="attachment-info">
                            <div class="attachment-name" title="${attachment.fileName}">${attachment.fileName}</div>
                            <div class="attachment-meta">
                                <span class="attachment-size">${formatFileSize(attachment.sizeBytes)}</span>
                                <span class="attachment-date">${attachment.uploadedAt}</span>
                            </div>
                        </div>
                    `;

                    attachmentsList.appendChild(attachmentCard);
                });
            }
        } else {
            if (attachmentsSection) attachmentsSection.style.display = 'none';
        }

        showModalContent();
    }

    /**
     * Fetches and displays issue details in modal
     * @param {string} issueId - The GUID of the issue to fetch
     */
    async function loadIssueDetails(issueId) {
        resetModal();
        showModal();

        try {
            const response = await fetch(`/Issues/Details/${issueId}`);

            if (!response.ok) {
                throw new Error(`Failed to load issue details: ${response.status} ${response.statusText}`);
            }

            const data = await response.json();
            populateModal(data);
        } catch (error) {
            console.error('Error loading issue details:', error);
            showModalError(error.message || 'Failed to load issue details. Please try again.');
        }
    }

    // ========== Keyboard Navigation ==========
    /**
     * Handles keyboard navigation for table rows
     * @param {KeyboardEvent} event - The keyboard event
     */
    function handleRowKeyboard(event) {
        const row = event.currentTarget;

        // Enter or Space: Open modal with issue details
        if (event.key === 'Enter' || event.key === ' ') {
            event.preventDefault();
            const issueId = row.dataset.issueId;
            if (issueId) {
                loadIssueDetails(issueId);
            }
        }
    }

    /**
     * Handles keyboard navigation for sortable headers
     * @param {KeyboardEvent} event - The keyboard event
     */
    function handleHeaderKeyboard(event) {
        const header = event.currentTarget;

        // Enter or Space: Sort by this column
        if (event.key === 'Enter' || event.key === ' ') {
            event.preventDefault();
            const column = header.dataset.sort;
            if (column) {
                sortTable(column);
                announceToScreenReader(`Sorted by ${header.textContent.trim()} ${state.currentSort.direction === 'asc' ? 'ascending' : 'descending'}`);
            }
        }
    }

    // ========== Event Listeners ==========
    /**
     * Attach event listeners to all interactive elements
     */
    function attachEventListeners() {
        // Search input
        if (elements.searchInput) {
            elements.searchInput.addEventListener('input', applyFilters);
            elements.searchInput.addEventListener('search', applyFilters);
        }

        // Status filter
        if (elements.statusFilter) {
            elements.statusFilter.addEventListener('change', applyFilters);
        }

        // Clear filters button
        if (elements.clearFiltersBtn) {
            elements.clearFiltersBtn.addEventListener('click', clearFilters);
        }

        // Sortable headers
        elements.sortableHeaders.forEach(header => {
            header.addEventListener('click', () => {
                const column = header.dataset.sort;
                if (column) {
                    sortTable(column);
                }
            });
            header.addEventListener('keydown', handleHeaderKeyboard);
        });

        // Table rows - keyboard navigation
        rows.forEach(row => {
            row.addEventListener('keydown', handleRowKeyboard);
        });

        // View buttons - open modal
        elements.viewButtons.forEach(button => {
            button.addEventListener('click', () => {
                const issueId = button.dataset.issueId;
                if (issueId) {
                    loadIssueDetails(issueId);
                }
            });
        });
    }

    // ========== Initialization ==========
    /**
     * Initialize the filtering and sorting functionality
     */
    function init() {
        // Attach event listeners
        attachEventListeners();

        // Apply initial sort (by date, descending - newest first)
        sortTable('date');

        // Apply initial filters (in case there are pre-filled values)
        applyFilters();

        // Log initialization
        if (console && console.info) {
            console.info('Issue Index functionality initialized:', {
                totalRows: state.filterStats.total,
                hasSearchInput: !!elements.searchInput,
                hasStatusFilter: !!elements.statusFilter,
                sortableColumns: elements.sortableHeaders.length
            });
        }
    }

    // Run initialization when DOM is ready
    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', init);
    } else {
        init();
    }

    // ========== Public API ==========
    // Expose functions globally for potential external use or testing
    window.IssueIndexFilters = {
        applyFilters,
        clearFilters,
        sortTable,
        getStats: () => ({ ...state.filterStats }),
        getCurrentSort: () => ({ ...state.currentSort })
    };
})();
