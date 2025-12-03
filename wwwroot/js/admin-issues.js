/**
 * Admin Issues - Enhanced filtering, sorting, and management functionality
 * Handles AJAX updates, modal display, and client-side filtering
 */
(() => {
    'use strict';

    // DOM element references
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

    // Convert NodeList to Array
    const rows = Array.from(elements.issueRows);

    // State management
    let state = {
        filterStats: {
            total: rows.length,
            visible: rows.length,
            hidden: 0
        },
        currentSort: {
            column: 'date',
            direction: 'desc'
        }
    };

    // ========== Sorting Functions ==========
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

    function sortTable(column) {
        if (state.currentSort.column === column) {
            state.currentSort.direction = state.currentSort.direction === 'asc' ? 'desc' : 'asc';
        } else {
            state.currentSort.column = column;
            state.currentSort.direction = column === 'date' ? 'desc' : 'asc';
        }

        rows.sort((a, b) => {
            const aValue = getSortValue(a, column);
            const bValue = getSortValue(b, column);

            let comparison = 0;
            if (aValue < bValue) comparison = -1;
            if (aValue > bValue) comparison = 1;

            return state.currentSort.direction === 'asc' ? comparison : -comparison;
        });

        const tbody = document.getElementById('issueRows');
        if (tbody) {
            rows.forEach(row => tbody.appendChild(row));
        }

        updateSortIndicators();
    }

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
    function matchesSearchQuery(row, query) {
        if (!query) return true;
        const searchableText = (row.dataset.text || '').toLowerCase();
        return searchableText.includes(query);
    }

    function matchesStatusFilter(row, statusValue) {
        if (!statusValue) return true;

        const statusText = (row.dataset.status || '').toLowerCase().trim();

        // Maps IssueStatus enum integer values to lowercase status text for filtering.
        // This mapping must stay synchronised with the C# IssueStatus enum definition.
        // Used to convert filter dropdown selection (enum number) to comparable text.
        // Example: Filter dropdown value "2" matches rows with data-status="in progress".
        const statusMap = {
            '0': 'new',
            '1': 'received',
            '2': 'in progress',
            '3': 'pending review',
            '4': 'resolved',
            '5': 'archived'
        };

        const expectedStatus = statusMap[statusValue];
        return expectedStatus ? statusText === expectedStatus : true;
    }

    function applyFilters() {
        const searchQuery = (elements.searchInput?.value || '').toLowerCase().trim();
        const statusValue = elements.statusFilter?.value || '';

        state.filterStats.visible = 0;
        state.filterStats.hidden = 0;

        rows.forEach(row => {
            const matchesSearch = matchesSearchQuery(row, searchQuery);
            const matchesStatus = matchesStatusFilter(row, statusValue);
            const isVisible = matchesSearch && matchesStatus;

            row.hidden = !isVisible;

            if (isVisible) {
                state.filterStats.visible++;
            } else {
                state.filterStats.hidden++;
            }
        });

        updateVisibleCount();
    }

    function updateVisibleCount() {
        if (elements.visibleCount) {
            elements.visibleCount.textContent = state.filterStats.visible;
        }
    }

    function clearFilters() {
        if (elements.searchInput) {
            elements.searchInput.value = '';
        }
        if (elements.statusFilter) {
            elements.statusFilter.value = '';
        }
        applyFilters();
        announceToScreenReader('All filters cleared');
    }

    // ========== Resolution Cell Rendering ==========
    function renderResolutionCell(cell, value) {
        cell.innerHTML = '';

        if (value <= 0) {
            const span = document.createElement('span');
            span.className = 'badge text-bg-secondary';
            span.textContent = 'New';
            span.title = 'New';
            cell.appendChild(span);
            return;
        }

        if (value >= 100) {
            const span = document.createElement('span');
            span.className = 'badge';
            span.style.background = '#dcfce7';
            span.style.borderColor = '#bbf7d0';
            span.style.color = '#166534';
            span.textContent = 'Resolved';
            span.title = 'Resolved';
            cell.appendChild(span);
            return;
        }

        const wrap = document.createElement('div');
        wrap.className = 'progress';
        wrap.style.height = '.75rem';
        wrap.title = `Resolution progress: ${value}%`;

        const bar = document.createElement('div');
        bar.className = 'progress-bar';
        bar.setAttribute('role', 'progressbar');
        bar.style.width = `${value}%`;
        bar.setAttribute('aria-valuenow', String(value));
        bar.setAttribute('aria-valuemin', '0');
        bar.setAttribute('aria-valuemax', '100');
        bar.textContent = `${value}%`;

        wrap.appendChild(bar);
        cell.appendChild(wrap);
    }

    // ========== Action Button Helpers ==========
    function makeResolveBtn() {
        const btn = document.createElement('button');
        btn.type = 'submit';
        btn.name = 'value';
        btn.value = '100';
        btn.className = 'btn btn-sm btn-success';
        btn.setAttribute('data-action', 'resolve');
        btn.setAttribute('title', 'Mark as resolved');
        btn.textContent = 'Resolve';
        return btn;
    }

    function makeReopenBtn() {
        const btn = document.createElement('button');
        btn.type = 'submit';
        btn.name = 'value';
        btn.value = '0';
        btn.className = 'btn btn-sm btn-outline-secondary';
        btn.setAttribute('data-action', 'reopen');
        btn.setAttribute('title', 'Reopen issue');
        btn.textContent = 'Reopen';
        return btn;
    }

    // ========== AJAX Progress/Status Update with Bidirectional Synchronisation ==========
    // Handles form submissions for both progress slider and status dropdown updates.
    // Bidirectional sync behaviour:
    // - When progress is changed, status is automatically updated to match (e.g., 100% → "Resolved")
    // - When status is changed, progress is automatically updated to match (e.g., "In Progress" → 50%)
    // - Both UI controls (slider value, dropdown selection) are updated simultaneously
    // - Server response contains both values to ensure consistency between client and server state
    // This prevents users from seeing mismatched progress/status combinations in the interface.
    async function handleAjaxSubmit(e) {
        const form = e.target.closest('form[data-ajax="true"]');
        if (!form) return;
        e.preventDefault();

        const tr = form.closest('tr');
        const resCell = tr.querySelector('td[data-col="resolution"]');
        const isProgressForm = form.classList.contains('progress-form');
        const isStatusForm = form.classList.contains('status-form');

        // Capture which button was clicked (e.g., Resolve vs Reopen)
        const submitter = e.submitter;
        const fd = new FormData(form);
        if (submitter && submitter.name && typeof submitter.value !== 'undefined') {
            fd.set(submitter.name, submitter.value);
        }

        try {
            // Send AJAX request with Accept: application/json to trigger JSON response
            const resp = await fetch(form.action, {
                method: 'POST',
                body: fd,
                headers: { 'Accept': 'application/json' },
                credentials: 'same-origin'
            });

            if (!resp.ok) throw new Error('Request failed');
            const { ok, value, status } = await resp.json();
            if (!ok) throw new Error('Server rejected update');

            // Clamp progress value to valid range [0, 100]
            const v = Math.max(0, Math.min(100, parseInt(value, 10) || 0));

            // Update progress input and label (synchronises progress-form with server state)
            const progressForm = tr.querySelector('.progress-form');
            if (progressForm) {
                const progressInput = progressForm.querySelector('input[name="value"]');
                if (progressInput) progressInput.value = String(v);

                const progressLabel = progressForm.querySelector('[id^="progress-value-"]');
                if (progressLabel) progressLabel.textContent = String(v);
            }

            // Update status dropdown (synchronises status-form with server state)
            // Maps status text from server to IssueStatus enum integer values for <select>
            const statusForm = tr.querySelector('.status-form');
            if (statusForm && status) {
                const statusSelect = statusForm.querySelector('select[name="status"]');
                if (statusSelect) {
                    // Status enum mapping: text → numeric value for dropdown
                    // Must match IssueStatus enum in C# (New=0, Received=1, etc.)
                    const statusMap = {
                        'new': '0',
                        'received': '1',
                        'in progress': '2',
                        'pending review': '3',
                        'resolved': '4',
                        'archived': '5'
                    };
                    const statusValue = statusMap[status.toLowerCase()] || '0';
                    statusSelect.value = statusValue;
                }
            }

            // Update row data attributes for filtering and re-render resolution cell
            tr.dataset.progress = String(v);
            tr.dataset.status = status;
            renderResolutionCell(resCell, v);

            // Swap action buttons based on resolution state
            // Resolved issues (100%) show "Reopen" button, unresolved show "Resolve" button
            const resolveBtn = form.querySelector('[data-action="resolve"]');
            const reopenBtn = form.querySelector('[data-action="reopen"]');
            if (v >= 100 && resolveBtn) {
                resolveBtn.replaceWith(makeReopenBtn());
            } else if (v < 100 && reopenBtn) {
                reopenBtn.replaceWith(makeResolveBtn());
            }

            // Re-apply filters to hide/show rows based on new status
            applyFilters();

            // Show toast notification indicating which field was changed and what was synchronised
            if (window.Toast) {
                if (isProgressForm) {
                    announceToScreenReader(`Progress updated to ${v}%`);
                    Toast.success({
                        title: 'Progress Updated',
                        message: `Progress set to ${v}% (status synced to "${status}")`,
                        duration: 3000
                    });
                } else if (isStatusForm) {
                    announceToScreenReader(`Status changed to ${status}`);
                    Toast.success({
                        title: 'Status Updated',
                        message: `Status changed to "${status}" (progress synced to ${v}%)`,
                        duration: 3000
                    });
                }
            }

        } catch (err) {
            console.error(err);

            // Show error toast and fall back to traditional form submission
            if (window.Toast) {
                Toast.error({
                    title: 'Update Failed',
                    message: 'Could not update. Please try again.',
                    duration: 5000
                });
            }

            // Remove AJAX flag and submit traditionally as fallback
            form.removeAttribute('data-ajax');
            form.submit();
        }
    }

    // ========== Modal Functions ==========
    function showModal() {
        if (elements.modal && window.bootstrap) {
            const modalInstance = new bootstrap.Modal(elements.modal);
            modalInstance.show();
        }
    }

    function resetModal() {
        if (elements.modalLoading) {
            elements.modalLoading.style.display = 'block';
            elements.modalLoading.classList.remove('modal-hidden');
        }
        if (elements.modalError) {
            elements.modalError.style.display = 'none';
            elements.modalError.classList.add('modal-hidden');
        }
        if (elements.modalContent) {
            elements.modalContent.style.display = 'none';
            elements.modalContent.classList.add('modal-hidden');
        }
    }

    function showModalError(message) {
        if (elements.modalLoading) {
            elements.modalLoading.style.display = 'none';
            elements.modalLoading.classList.add('modal-hidden');
        }
        if (elements.modalContent) {
            elements.modalContent.style.display = 'none';
            elements.modalContent.classList.add('modal-hidden');
        }
        if (elements.modalError) {
            elements.modalError.style.display = 'block';
            elements.modalError.classList.remove('modal-hidden');
            if (elements.modalErrorMessage) {
                elements.modalErrorMessage.textContent = message;
            }
        }
    }

    function showModalContent() {
        if (elements.modalLoading) {
            elements.modalLoading.style.display = 'none';
            elements.modalLoading.classList.add('modal-hidden');
        }
        if (elements.modalError) {
            elements.modalError.style.display = 'none';
            elements.modalError.classList.add('modal-hidden');
        }
        if (elements.modalContent) {
            elements.modalContent.style.display = 'block';
            elements.modalContent.classList.remove('modal-hidden');
        }
    }

    function formatFileSize(bytes) {
        if (bytes === 0) return '0 Bytes';
        const k = 1024;
        const sizes = ['Bytes', 'KB', 'MB', 'GB'];
        const i = Math.floor(Math.log(bytes) / Math.log(k));
        return Math.round((bytes / Math.pow(k, i)) * 100) / 100 + ' ' + sizes[i];
    }

    function getPriorityBadgeClass(priority) {
        const p = (priority || '').toLowerCase();
        if (p.includes('high')) return 'badge text-bg-danger';
        if (p.includes('medium')) return 'badge text-bg-warning';
        return 'badge text-bg-secondary';
    }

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

    // ========== Accessibility ==========
    function announceToScreenReader(message) {
        const announcement = document.createElement('div');
        announcement.setAttribute('role', 'status');
        announcement.setAttribute('aria-live', 'polite');
        announcement.className = 'sr-only';
        announcement.textContent = message;
        document.body.appendChild(announcement);

        setTimeout(() => announcement.remove(), 1000);
    }

    // ========== Keyboard Navigation ==========
    function handleHeaderKeyboard(event) {
        const header = event.currentTarget;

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
    function attachEventListeners() {
        // Search and filters
        if (elements.searchInput) {
            elements.searchInput.addEventListener('input', applyFilters);
            elements.searchInput.addEventListener('search', applyFilters);
        }

        if (elements.statusFilter) {
            elements.statusFilter.addEventListener('change', applyFilters);
        }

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

        // View buttons
        elements.viewButtons.forEach(button => {
            button.addEventListener('click', () => {
                const issueId = button.dataset.issueId;
                if (issueId) {
                    loadIssueDetails(issueId);
                }
            });
        });

        // AJAX form submission
        document.addEventListener('submit', handleAjaxSubmit);
    }

    // ========== Initialization ==========
    function init() {
        attachEventListeners();
        sortTable('date'); // Default sort
        applyFilters();

        if (console && console.info) {
            console.info('Admin Issues functionality initialised:', {
                totalRows: state.filterStats.total,
                sortableColumns: elements.sortableHeaders.length
            });
        }
    }

    // Run initialisation
    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', init);
    } else {
        init();
    }

    // Public API
    window.AdminIssuesFilters = {
        applyFilters,
        clearFilters,
        sortTable,
        getStats: () => ({ ...state.filterStats }),
        getCurrentSort: () => ({ ...state.currentSort })
    };
})();
