// Leave form AJAX: when the leave type (or start date) changes, load the remaining balance
// from GET /LeaveRequest/Balance?leaveTypeId=..&year=.. and show it without reloading the page.
// Also shows the number of working days (Mon–Fri) as a preview; the server re-checks everything.
(function () {
    const typeSelect = document.querySelector('[data-test="leave-type"]');
    const startInput = document.querySelector('[data-test="leave-start"]');
    const endInput = document.querySelector('[data-test="leave-end"]');
    const balanceBox = document.querySelector('[data-test="leave-balance"]');
    const daysBox = document.querySelector('[data-test="leave-days"]');
    const attachmentNote = document.querySelector('[data-test="leave-attachment-note"]');
    if (!typeSelect || !balanceBox) return;

    async function loadBalance() {
        if (attachmentNote) attachmentNote.classList.add('d-none');
        if (!typeSelect.value) {
            balanceBox.textContent = 'Select a leave type';
            return;
        }
        const year = startInput && startInput.value ? startInput.value.substring(0, 4) : '';
        const url = balanceBox.dataset.balanceUrl + '?leaveTypeId=' + encodeURIComponent(typeSelect.value) +
            (year ? '&year=' + year : '');
        balanceBox.textContent = 'Loading...';
        try {
            const response = await fetch(url, { headers: { 'Accept': 'application/json' } });
            const data = await response.json();
            if (data.success) {
                balanceBox.innerHTML = '<strong data-test="leave-balance-remaining">' + data.remaining + '</strong> of ' +
                    data.allocated + ' day(s) left (' + data.year + ')';
                balanceBox.dataset.remaining = data.remaining;
                // Leave types marked "Requires Attachment" show a reminder to hand in the document.
                if (attachmentNote && data.requiresAttachment) attachmentNote.classList.remove('d-none');
            } else {
                balanceBox.textContent = data.message;
            }
        } catch {
            balanceBox.textContent = 'Could not load the balance.';
        }
    }

    // Same rule as LeaveDayCalculator: count Monday to Friday, both dates included.
    function updateDays() {
        if (!daysBox || !startInput.value || !endInput.value) return;
        const start = new Date(startInput.value + 'T00:00:00');
        const end = new Date(endInput.value + 'T00:00:00');
        if (end < start) { daysBox.textContent = '—'; return; }
        let days = 0;
        for (let d = new Date(start); d <= end; d.setDate(d.getDate() + 1)) {
            const day = d.getDay();
            if (day !== 0 && day !== 6) days++;
        }
        daysBox.textContent = days + ' day(s)';
    }

    typeSelect.addEventListener('change', loadBalance);
    startInput.addEventListener('change', function () { loadBalance(); updateDays(); });
    endInput.addEventListener('change', updateDays);
    loadBalance();
    updateDays();
})();
