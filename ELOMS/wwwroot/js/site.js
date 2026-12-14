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

