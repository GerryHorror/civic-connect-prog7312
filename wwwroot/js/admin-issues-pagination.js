// Admin Issues - Client-side pagination and filtering
(function () {
    'use strict';

    let currentPage = 1;
    let pageSize = 10;
    let allRows = [];
    let filteredRows = [];

    // Initialize pagination on DOM ready
    document.addEventListener('DOMContentLoaded', function () {
        initializePagination();
        attachEventListeners();
    });

    function initializePagination() {
        const tableBody = document.getElementById('issueRows');
        if (!tableBody) return;

        // Capture all rows
        allRows = Array.from(tableBody.querySelectorAll('tr'));

        // Filter out any rows that are already hidden by admin-issues.js
        filteredRows = allRows.filter(row => !row.hidden);

        // Attach event listeners to existing pagination UI
        attachPaginationEvents();

        // Listen for changes from admin-issues.js filter
        // Create a MutationObserver to detect when rows are hidden/shown
        const observer = new MutationObserver(() => {
            handleFilter();
        });

        // Observe changes to the tbody
        observer.observe(tableBody, {
            attributes: true,
            attributeFilter: ['hidden'],
            subtree: true
        });

        // Initial render
        renderPage();
    }

    function attachPaginationEvents() {
        const btnFirst = document.getElementById('btn-first');
        const btnPrev = document.getElementById('btn-prev');
        const btnNext = document.getElementById('btn-next');
        const btnLast = document.getElementById('btn-last');
        const pageSizeSelect = document.getElementById('page-size-select');

        if (btnFirst) btnFirst.addEventListener('click', () => goToPage(1));
        if (btnPrev) btnPrev.addEventListener('click', () => goToPage(currentPage - 1));
        if (btnNext) btnNext.addEventListener('click', () => goToPage(currentPage + 1));
        if (btnLast) btnLast.addEventListener('click', () => goToPage(getTotalPages()));
        if (pageSizeSelect) pageSizeSelect.addEventListener('change', handlePageSizeChange);
    }

    function attachEventListeners() {
        // Search and status filter
        const searchInput = document.getElementById('q');
        const statusFilter = document.getElementById('status');

        if (searchInput) {
            searchInput.addEventListener('input', debounce(handleFilter, 300));
        }

        if (statusFilter) {
            statusFilter.addEventListener('change', handleFilter);
        }
    }

    function handleFilter() {
        const searchTerm = (document.getElementById('q')?.value || '').toLowerCase().trim();
        const statusValue = document.getElementById('status')?.value || '';

        filteredRows = allRows.filter(row => {
            // Skip rows that are hidden by admin-issues.js filtering
            if (row.hidden) return false;

            // Search filter
            const rowText = row.textContent.toLowerCase();
            const matchesSearch = !searchTerm || rowText.includes(searchTerm);

            // Status filter using 6-status system matching IssueStatus enum.
            // Critical synchronisation requirement: This mapping MUST match the C# IssueStatus enum definition.
            // Enum definition (C#):
            //   public enum IssueStatus { New = 0, Received = 1, InProgress = 2, PendingReview = 3, Resolved = 4, Archived = 5 }
            // Mapping strategy:
            // - Filter dropdown values are enum integers ('0', '1', '2', etc.)
            // - Row data-status attributes contain display strings ('new', 'received', 'in progress', etc.)
            // - statusMap converts enum integer → lowercase display string for comparison
            // Fragility warning: If enum values or display string format changes in C#, this mapping breaks.
            //                    Changes to ToDisplayString() or enum values require updating this map.
            // Example: statusValue='2' → expectedStatus='in progress' → matches rows with data-status="in progress"
            let matchesStatus = true;
            if (statusValue) {
                const statusText = (row.dataset.status || '').toLowerCase().trim();
                const statusMap = {
                    '0': 'new',              // IssueStatus.New
                    '1': 'received',         // IssueStatus.Received
                    '2': 'in progress',      // IssueStatus.InProgress
                    '3': 'pending review',   // IssueStatus.PendingReview
                    '4': 'resolved',         // IssueStatus.Resolved
                    '5': 'archived'          // IssueStatus.Archived
                };
                const expectedStatus = statusMap[statusValue];
                matchesStatus = expectedStatus ? statusText === expectedStatus : true;
            }

            return matchesSearch && matchesStatus;
        });

        // Reset to page 1 after filtering
        currentPage = 1;
        renderPage();
    }

    function handlePageSizeChange(event) {
        pageSize = parseInt(event.target.value);
        currentPage = 1;
        renderPage();
    }

    function goToPage(page) {
        const totalPages = getTotalPages();
        if (page < 1 || page > totalPages) return;

        currentPage = page;
        renderPage();
    }

    function getTotalPages() {
        return Math.ceil(filteredRows.length / pageSize);
    }

    function renderPage() {
        const tableBody = document.getElementById('issueRows');
        if (!tableBody) return;

        const totalPages = getTotalPages();
        const startIndex = (currentPage - 1) * pageSize;
        const endIndex = Math.min(startIndex + pageSize, filteredRows.length);

        // Hide all rows
        allRows.forEach(row => {
            row.style.display = 'none';
        });

        // Show current page rows
        filteredRows.slice(startIndex, endIndex).forEach(row => {
            row.style.display = '';
        });

        // Update pagination info
        updatePaginationInfo(startIndex, endIndex);

        // Update page buttons
        updatePageButtons(totalPages);

        // Update pagination controls state
        updateControlsState(totalPages);

        // Scroll to top of table
        const tableCard = tableBody.closest('.table-card');
        if (tableCard) {
            tableCard.scrollIntoView({ behavior: 'smooth', block: 'start' });
        }
    }

    function updatePaginationInfo(startIndex, endIndex) {
        const pageStartEl = document.getElementById('page-start');
        const pageEndEl = document.getElementById('page-end');
        const totalItemsEl = document.getElementById('total-items');

        if (pageStartEl) pageStartEl.textContent = filteredRows.length > 0 ? startIndex + 1 : 0;
        if (pageEndEl) pageEndEl.textContent = endIndex;
        if (totalItemsEl) totalItemsEl.textContent = filteredRows.length;
    }

    function updatePageButtons(totalPages) {
        const pageNumbersContainer = document.getElementById('page-numbers');
        if (!pageNumbersContainer) return;

        pageNumbersContainer.innerHTML = '';

        if (totalPages <= 7) {
            // Show all pages
            for (let i = 1; i <= totalPages; i++) {
                pageNumbersContainer.appendChild(createPageButton(i));
            }
        } else {
            // Show first, last, current and surrounding pages with ellipsis
            pageNumbersContainer.appendChild(createPageButton(1));

            if (currentPage > 3) {
                pageNumbersContainer.appendChild(createEllipsis());
            }

            const startPage = Math.max(2, currentPage - 1);
            const endPage = Math.min(totalPages - 1, currentPage + 1);

            for (let i = startPage; i <= endPage; i++) {
                pageNumbersContainer.appendChild(createPageButton(i));
            }

            if (currentPage < totalPages - 2) {
                pageNumbersContainer.appendChild(createEllipsis());
            }

            pageNumbersContainer.appendChild(createPageButton(totalPages));
        }
    }

    function createPageButton(pageNumber) {
        const button = document.createElement('button');
        button.className = 'pagination-page-btn' + (pageNumber === currentPage ? ' active' : '');
        button.textContent = pageNumber;
        button.setAttribute('aria-label', `Page ${pageNumber}`);
        button.addEventListener('click', () => goToPage(pageNumber));
        return button;
    }

    function createEllipsis() {
        const span = document.createElement('span');
        span.className = 'pagination-page-btn ellipsis';
        span.textContent = '...';
        span.setAttribute('aria-hidden', 'true');
        return span;
    }

    function updateControlsState(totalPages) {
        const btnFirst = document.getElementById('btn-first');
        const btnPrev = document.getElementById('btn-prev');
        const btnNext = document.getElementById('btn-next');
        const btnLast = document.getElementById('btn-last');

        const isFirstPage = currentPage === 1;
        const isLastPage = currentPage === totalPages || totalPages === 0;

        if (btnFirst) btnFirst.disabled = isFirstPage;
        if (btnPrev) btnPrev.disabled = isFirstPage;
        if (btnNext) btnNext.disabled = isLastPage;
        if (btnLast) btnLast.disabled = isLastPage;
    }

    // Debounce helper for search input
    function debounce(func, wait) {
        let timeout;
        return function executedFunction(...args) {
            const later = () => {
                clearTimeout(timeout);
                func(...args);
            };
            clearTimeout(timeout);
            timeout = setTimeout(later, wait);
        };
    }

})();
