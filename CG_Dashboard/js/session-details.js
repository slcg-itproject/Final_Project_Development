(function () {
    'use strict';

    function setText(selector, value) {
        document.querySelectorAll(selector).forEach(function (element) {
            element.textContent = value;
        });
    }

    function loadJson(url) {
        var controller = new AbortController();
        var timeout = window.setTimeout(function () { controller.abort(); }, 15000);
        return fetch(url, { credentials: 'same-origin', cache: 'no-store', signal: controller.signal })
            .then(function (response) {
                if (!response.ok) throw new Error('Details unavailable');
                return response.json();
            })
            .finally(function () { window.clearTimeout(timeout); });
    }

    function renderNotifications(data) {
        var total = 0;
        var complete = true;
        ['Registrations', 'Passwords', 'Bills'].forEach(function (kind) {
            var count = document.querySelector('[data-pending-count="' + kind + '"]');
            if (!count) return;
            var section = data[kind];
            var available = section && section.Available;
            count.textContent = available ? section.Count + ' Pending' : 'Unavailable';
            var preview = document.querySelector('[data-pending-preview="' + kind + '"]');
            if (preview) {
                // Database text is always rendered as text, never as HTML.
                preview.textContent = !available ? 'Requests could not be loaded. Open the page to review.' :
                    section.Count === 0 ? 'No pending requests.' : section.Names.join('\n') +
                    (section.Count > 3 ? '\n+' + (section.Count - 3) + ' more' : '') + ' — Click to review';
                preview.style.whiteSpace = 'pre-line';
            }
            if (!available) { complete = false; return; }
            total += section.Count;
            document.querySelectorAll('[data-pending-menu="' + kind + '"]').forEach(function (menu) {
                if (section.Count <= 0) return;
                var badge = document.createElement('span');
                badge.className = 'badge badge-warning bg-warning text-dark ml-2';
                badge.textContent = section.Count + ' Pending';
                menu.appendChild(badge);
            });
        });
        var badge = document.querySelector('[data-pending-total]');
        if (badge) {
            badge.textContent = total + (complete ? '' : '+');
            badge.style.display = total > 0 ? '' : 'none';
            badge.title = complete ? 'Pending requests' : 'Some request counts are unavailable';
        }
    }

    function start() {
        var session = document.querySelector('[data-session-details-url]');
        if (!session) return;
        var url = session.getAttribute('data-session-details-url');
        loadJson(url + '?part=station').then(function (data) {
            setText('[data-session-station]', data.Available ? data.Station : 'Unavailable');
            setText('[data-session-base]', data.Available ? data.Base : 'Unavailable');
        }).catch(function () {
            setText('[data-session-station]', 'Unavailable');
            setText('[data-session-base]', 'Unavailable');
        });
        if (document.querySelector('[data-pending-count]')) {
            loadJson(url + '?part=notifications').then(renderNotifications).catch(function () {
                renderNotifications({});
            });
        }
    }

    if (document.readyState === 'loading') document.addEventListener('DOMContentLoaded', start);
    else start();
}());
