// Approvals page AJAX: Approve / Reject / AI summary without reloading the page.
// Each button posts JSON { kind, id, remarks } to ApprovalsController with the anti-forgery
// token in the "RequestVerificationToken" header, then updates the row and its status badge.
(function () {
    const urls = window.elomsApprovalUrls;
    const badgeClass = {
        Pending: 'text-bg-warning',
        Approved: 'text-bg-success',
        Rejected: 'text-bg-danger',
        Cancelled: 'text-bg-secondary'
    };

    async function post(url, row, remarks) {
        const response = await fetch(url, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json', 'RequestVerificationToken': window.elomsToken() },
            body: JSON.stringify({ kind: row.dataset.kind, id: Number(row.dataset.id), remarks: remarks })
        });
        return response.json();
    }

    document.querySelectorAll('[data-test="approval-row"]').forEach(function (row) {
        const errorBox = row.querySelector('[data-test="approval-error"]');
        const resultBox = row.querySelector('[data-test="approval-result"]');
        const remarksInput = row.querySelector('[data-test="approval-remarks"]');
        const aiBox = row.querySelector('[data-test="approval-ai-text"]');

        row.querySelectorAll('button[data-action]').forEach(function (button) {
            button.addEventListener('click', async function () {
                const action = button.dataset.action;
                errorBox.textContent = '';
                const remarks = remarksInput.value.trim();

                // Quick check in the browser; the server checks the same rule (rule 9).
                if (action === 'reject' && !remarks) {
                    errorBox.textContent = 'Remarks are required when rejecting a request.';
                    remarksInput.focus();
                    return;
                }

                button.disabled = true;
                try {
                    const data = await post(urls[action], row, remarks);
                    if (action === 'summary') {
                        aiBox.classList.remove('d-none');
                        aiBox.textContent = data.success ? data.summary : data.message;
                        return;
                    }
                    if (!data.success) {
                        errorBox.textContent = data.message;
                        return;
                    }
                    // Update the badge and replace the buttons with the result.
                    const badge = row.querySelector('[data-test="status-badge"]');
                    badge.textContent = data.status;
                    badge.className = 'badge ' + badgeClass[data.status];
                    row.querySelector('[data-test="approval-actions"]').remove();
                    resultBox.textContent = data.message + ' By ' + data.processedBy + ', ' + data.processedAt + '.';
                    row.classList.add(data.status === 'Approved' ? 'table-success' : 'table-danger');
                } catch {
                    errorBox.textContent = 'Something went wrong. Please try again.';
                } finally {
                    button.disabled = false;
                }
            });
        });
    });
})();
