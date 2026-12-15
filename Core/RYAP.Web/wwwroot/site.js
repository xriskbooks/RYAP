// Peek buttons for password boxes: <button type="button" data-reveal="the-input-id">. The password
// shows only while the button is held down (mouse, finger, or Space/Enter), and hides the moment
// it's let go, so it's never left showing. Listeners sit on the document, so they keep working
// across Blazor's enhanced navigation.
const revealTarget = button => button && document.getElementById(button.dataset.reveal);
const revealButton = event => event.target instanceof Element && event.target.closest('button[data-reveal]');

function setRevealed(button, show) {
    const input = revealTarget(button);

    if (input) {
        input.type = show ? 'text' : 'password';
        button.setAttribute('aria-pressed', show ? 'true' : 'false');
    }
}

document.addEventListener('pointerdown', event => {
    const button = revealButton(event);

    if (button && event.button === 0) {
        // Keep the caret in the password box, and keep the button's pointer events while held.
        event.preventDefault();
        button.setPointerCapture?.(event.pointerId);
        setRevealed(button, true);
    }
});

for (const type of ['pointerup', 'pointercancel', 'lostpointercapture']) {
    document.addEventListener(type, event => {
        const button = revealButton(event);

        if (button) {
            setRevealed(button, false);
        }
    });
}

document.addEventListener('keydown', event => {
    const button = revealButton(event);

    if (button && (event.key === ' ' || event.key === 'Enter')) {
        event.preventDefault();
        setRevealed(button, true);
    }
});

document.addEventListener('keyup', event => {
    const button = revealButton(event);

    if (button && (event.key === ' ' || event.key === 'Enter')) {
        setRevealed(button, false);
    }
});

// Tabbing away while holding a key, or the window losing focus, hides it too.
document.addEventListener('focusout', event => {
    const button = revealButton(event);

    if (button) {
        setRevealed(button, false);
    }
});

window.addEventListener('blur', () => {
    document.querySelectorAll('button[data-reveal]').forEach(button => setRevealed(button, false));
});

// A click (or a long-press menu) on Peek does nothing on its own.
document.addEventListener('click', event => {
    if (revealButton(event)) {
        event.preventDefault();
    }
});

document.addEventListener('contextmenu', event => {
    if (revealButton(event)) {
        event.preventDefault();
    }
});

// A filter form marked data-autosubmit looks again as soon as one of its dropdowns changes.
document.addEventListener('change', event => {
    const form = event.target.matches('select') && event.target.closest('form[data-autosubmit]');

    if (form) {
        form.requestSubmit();
    }
});

// The captain's log (RYAP.Web.Client/Services/LogBook.cs) keeps itself in local storage, never a
// cookie, and listens here for keys pressed anywhere outside the boxes to type in, for the eggs
// hidden in them. A blocked or full storage just means the log lasts the visit.
let logBook = null;

window.ryap = {
    load: key => {
        try {
            return localStorage.getItem(key);
        } catch {
            return null;
        }
    },
    save: (key, value) => {
        try {
            localStorage.setItem(key, value);
        } catch {
            // Kept for this visit only.
        }
    },
    forget: key => {
        try {
            localStorage.removeItem(key);
        } catch {
            // Nothing was kept.
        }
    },
    listenKeys: book => {
        logBook = book;
    },
    // Shares a joke: the device's own share sheet where there is one, else the link on the
    // clipboard. Says which: "shared", "copied", "cancelled" or "failed".
    share: async (title, text, url) => {
        if (navigator.share) {
            try {
                await navigator.share({ title, text, url });
                return 'shared';
            } catch (error) {
                if (error?.name === 'AbortError') {
                    return 'cancelled';
                }
            }
        }

        try {
            await navigator.clipboard.writeText(url);
            return 'copied';
        } catch {
            return 'failed';
        }
    }
};

document.addEventListener('keydown', event => {
    if (!logBook || event.repeat || event.ctrlKey || event.metaKey || event.altKey) {
        return;
    }

    if (event.target instanceof Element && event.target.closest('input, textarea, select, [contenteditable]')) {
        return;
    }

    logBook.invokeMethodAsync('Key', event.key).catch(() => { });
});
