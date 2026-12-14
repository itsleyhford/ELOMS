// Sloth mascot: tap, click or press Enter/Space on any sloth (img.mascot) and it reacts with a
// little move, a speech bubble and a few floating hearts and leaves. Each pose has its own lines.
// With "reduce motion" turned on, the sloth only shows the bubble (no movement, no particles).
(function () {
    const sloths = document.querySelectorAll('img.mascot');
    if (!sloths.length) return;

    const reduceMotion = window.matchMedia('(prefers-reduced-motion: reduce)');
    const moves = ['wiggle', 'hop', 'spin', 'nuzzle', 'sway'];

    // Lines per pose (the file name after "sloth-"). "any" lines can come up on every pose.
    const lines = {
        landing:  ['Hiii! Welcome to ELOMS.', 'No more paper slips!', 'Approved, slowly but surely.'],
        login:    ['Welcome back!', '*slow wave*', 'Your password is safe with me.'],
        register: ['Fill it in, I will wait...', 'HR will activate you soon!', 'New friend!'],
        employee: ['Rest days matter!', 'Leave approved, yay!', 'Your balance looks cozy.'],
        manager:  ['Stamp! Approved.', 'Team first, naps second.', 'Pending? I am on it... slowly.'],
        admin:    ['All balances in order.', 'HR sloth on duty!', 'Everyone accounted for.'],
        any:      ['Hehe, that tickles!', 'Slow and steady.', 'Hug?', 'Zzz... oh, hi!']
    };
    const dizzyLine = 'Whoa, slow down! I am a sloth.';

    // One polite live region so screen readers hear what the sloth says.
    const live = document.createElement('div');
    live.className = 'visually-hidden';
    live.setAttribute('aria-live', 'polite');
    document.body.appendChild(live);

    function poseOf(img) {
        const match = /sloth-([a-z]+)\.svg/.exec(img.getAttribute('src') || '');
        return match ? match[1] : 'any';
    }

    function pick(list, last) {
        if (list.length < 2) return list[0];
        let item;
        do { item = list[Math.floor(Math.random() * list.length)]; } while (item === last);
        return item;
    }

    // Speech bubble and particles live in <body> so overflow: hidden panels do not clip them.
    function place(el, img, offsetY) {
        const r = img.getBoundingClientRect();
        el.style.left = (r.left + window.scrollX + r.width / 2) + 'px';
        el.style.top = (r.top + window.scrollY + offsetY) + 'px';
    }

    function say(img, text) {
        if (img._mascotBubble) img._mascotBubble.remove();
        const bubble = document.createElement('div');
        bubble.className = 'mascot-bubble';
        bubble.setAttribute('aria-hidden', 'true');
        bubble.textContent = text;
        document.body.appendChild(bubble);
        place(bubble, img, 0);
        img._mascotBubble = bubble;
        live.textContent = text;
        clearTimeout(img._mascotBubbleTimer);
        img._mascotBubbleTimer = setTimeout(() => {
            bubble.classList.add('is-leaving');
            setTimeout(() => bubble.remove(), 300);
        }, 2200);
    }

    function burst(img, count) {
        const r = img.getBoundingClientRect();
        for (let i = 0; i < count; i++) {
            const p = document.createElement('span');
            p.className = 'mascot-particle ' + (i % 3 === 2 ? 'is-leaf' : 'is-heart');
            p.setAttribute('aria-hidden', 'true');
            p.style.left = (r.left + window.scrollX + r.width * (0.25 + Math.random() * 0.5)) + 'px';
            p.style.top = (r.top + window.scrollY + r.height * 0.45) + 'px';
            p.style.setProperty('--dx', (Math.random() * 80 - 40).toFixed(0) + 'px');
            p.style.setProperty('--rot', (Math.random() * 60 - 30).toFixed(0) + 'deg');
            p.style.animationDelay = (i * 70) + 'ms';
            document.body.appendChild(p);
            p.addEventListener('animationend', () => p.remove());
            setTimeout(() => p.remove(), 2000); // fallback if animations are off
        }
    }

    function react(img) {
        const now = Date.now();
        // Five taps within two seconds makes the sloth dizzy.
        img._mascotTaps = (img._mascotTaps || []).filter(t => now - t < 2000).concat(now);
        const dizzy = img._mascotTaps.length >= 5;
        if (dizzy) img._mascotTaps = [];

        const pose = poseOf(img);
        const text = dizzy ? dizzyLine : pick((lines[pose] || []).concat(lines.any), img._mascotLast);
        img._mascotLast = text;
        say(img, text);

        if (reduceMotion.matches) return;
        const move = dizzy ? 'dizzy' : pick(moves, img._mascotMove);
        img._mascotMove = move;
        img.classList.remove(...moves.map(m => 'is-' + m), 'is-dizzy');
        void img.offsetWidth; // restart the animation when the same move comes up again
        img.classList.add('is-' + move);
        burst(img, dizzy ? 3 : 6);
    }

    sloths.forEach(img => {
        img.classList.add('is-pettable');
        img.setAttribute('role', 'button');
        img.setAttribute('tabindex', '0');
        img.setAttribute('aria-label', 'Pet the sloth');
        img.setAttribute('draggable', 'false');
        img.addEventListener('click', () => react(img));
        img.addEventListener('keydown', e => {
            if (e.key === 'Enter' || e.key === ' ') {
                e.preventDefault();
                react(img);
            }
        });
        img.addEventListener('animationend', () => img.classList.remove(...moves.map(m => 'is-' + m), 'is-dizzy'));
    });

    // Login/Register: the blade shows one sloth at a time. Keep the hidden one out of the tab order.
    const card = document.querySelector('[data-auth-card]');
    if (card) {
        const sync = () => card.querySelectorAll('.blade-copy img.mascot').forEach(img => {
            const hidden = getComputedStyle(img.closest('.blade-copy')).pointerEvents === 'none';
            img.setAttribute('tabindex', hidden ? '-1' : '0');
            img.setAttribute('aria-hidden', hidden ? 'true' : 'false');
        });
        sync();
        new MutationObserver(sync).observe(card, { attributes: true, attributeFilter: ['class'] });
    }
})();
