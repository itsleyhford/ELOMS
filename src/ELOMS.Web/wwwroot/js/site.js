// ELOMS shared scripts.

// Reads the anti-forgery token rendered by @Html.AntiForgeryToken() in _Layout.cshtml.
// Every AJAX POST sends it in the "RequestVerificationToken" header.
window.elomsToken = function () {
    const input = document.querySelector('input[name="__RequestVerificationToken"]');
    return input ? input.value : '';
};

// Auto-hide toasts after 6 seconds.
document.querySelectorAll('.toast.show').forEach(function (el) {
    setTimeout(function () { bootstrap.Toast.getOrCreateInstance(el).hide(); }, 6000);
});

// "Help me write the reason" (AI). Sends the current text as notes and puts the result back.
document.querySelectorAll('[data-ai-reason-url]').forEach(function (button) {
    button.addEventListener('click', async function () {
        const textarea = document.querySelector('textarea[data-test$="-reason"]');
        const status = document.querySelector('[data-test="ai-reason-status"]');
        if (!textarea || !textarea.value.trim()) {
            status.textContent = 'Type a few notes first, then click the button.';
            return;
        }
        button.disabled = true;
        status.textContent = 'Writing...';
        try {
            const response = await fetch(button.dataset.aiReasonUrl, {
                method: 'POST',
                headers: { 'Content-Type': 'application/json', 'RequestVerificationToken': window.elomsToken() },
                body: JSON.stringify({ notes: textarea.value })
            });
            const data = await response.json();
            if (data.success) {
                textarea.value = data.text;
                status.textContent = 'Done. Please review and edit before submitting.';
            } else {
                status.textContent = data.message;
            }
        } catch {
            status.textContent = 'AI assistant is not available right now. You can still type the reason yourself.';
        } finally {
            button.disabled = false;
        }
    });
});
