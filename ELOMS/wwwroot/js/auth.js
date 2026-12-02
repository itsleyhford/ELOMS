// Login / Register card: slides the dark blade across instead of loading a new page.
// The links still work without JavaScript (they go to /Account/Login and /Account/Register).
(function () {
    const card = document.querySelector('[data-auth-card]');
    if (!card) return;

    const loginPane = card.querySelector('.auth-pane-login');
    const registerPane = card.querySelector('.auth-pane-register');

    function show(mode, push) {
        const register = mode === 'register';
        card.classList.toggle('is-register', register);
        // "inert" keeps the covered form out of the keyboard tab order and screen readers.
        loginPane.inert = register;
        registerPane.inert = !register;
        document.title = (register ? 'Create Account' : 'Login') + ' - ELOMS';
        if (push) {
            history.pushState({ mode }, '', register ? '/Account/Register' : '/Account/Login');
        }
        const firstField = (register ? registerPane : loginPane).querySelector('input:not([type=hidden])');
        // Wait for the slide to finish before moving focus, so the page does not jump.
        setTimeout(() => firstField && firstField.focus({ preventScroll: true }), 450);
    }

    card.querySelectorAll('[data-auth-switch]').forEach(link => {
        link.addEventListener('click', e => {
            e.preventDefault();
            show(link.dataset.authSwitch, true);
        });
    });

    window.addEventListener('popstate', () => {
        show(location.pathname.toLowerCase().includes('register') ? 'register' : 'login', false);
    });
})();
