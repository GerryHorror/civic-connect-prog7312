// History modal handling
(function () {
    'use strict';

    document.addEventListener('DOMContentLoaded', function () {
        const historyModalElement = document.getElementById('issueHistoryModal');
        if (!historyModalElement) return;

        const historyModal = new bootstrap.Modal(historyModalElement);
        const historyButtons = document.querySelectorAll('.view-history-btn');

        historyButtons.forEach(btn => {
            btn.addEventListener('click', async function () {
                const issueId = this.getAttribute('data-issue-id');

                // Reset modal state
                document.getElementById('historyLoading').classList.remove('modal-hidden');
                document.getElementById('historyContent').classList.add('modal-hidden');
                document.getElementById('historyError').classList.add('modal-hidden');

                historyModal.show();

                try {
                    const response = await fetch(`/ServiceRequest/Details/${issueId}`, {
                        headers: { 'Accept': 'application/json' }
                    });

                    if (!response.ok) throw new Error('Failed to fetch history');

                    const data = await response.json();
                    const timeline = document.querySelector('#historyContent .timeline-container');

                    if (!data.history || data.history.length === 0) {
                        timeline.innerHTML = '<p class="text-muted text-center">No history available yet.</p>';
                    } else {
                        timeline.innerHTML = data.history.map((entry, index) => {
                            const isFirst = index === 0;
                            const timestamp = new Date(entry.timestamp).toLocaleString();

                            return `
                                <div class="timeline-entry ${isFirst ? 'timeline-entry-current' : ''}">
                                    <div class="timeline-marker">
                                        <i class="fas fa-circle"></i>
                                    </div>
                                    <div class="timeline-content">
                                        <div class="timeline-status fw-semibold text-primary">
                                            ${entry.status}
                                            ${isFirst ? '<span class="badge bg-success ms-2">Latest</span>' : ''}
                                        </div>
                                        <div class="timeline-timestamp text-muted small mb-1">
                                            <i class="fas fa-clock me-1"></i>
                                            ${timestamp}
                                        </div>
                                        <div class="timeline-note">${entry.note || ''}</div>
                                    </div>
                                </div>
                            `;
                        }).join('');
                    }

                    document.getElementById('historyLoading').classList.add('modal-hidden');
                    document.getElementById('historyContent').classList.remove('modal-hidden');
                } catch (error) {
                    console.error('Error loading history:', error);
                    document.getElementById('historyLoading').classList.add('modal-hidden');
                    document.getElementById('historyError').classList.remove('modal-hidden');
                }
            });
        });
    });
})();
