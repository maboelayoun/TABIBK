(function () {
    'use strict';

    var SVG = function (inner) {
        return '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" ' +
               'stroke-linecap="round" stroke-linejoin="round" aria-hidden="true">' + inner + '</svg>';
    };

    var ICONS = {
        check: SVG('<path d="M20 6 9 17l-5-5"/>'),
        plus:  SVG('<path d="M12 5v14M5 12h14"/>'),
        edit:  SVG('<path d="M12 20h9"/><path d="M16.5 3.5a2.1 2.1 0 0 1 3 3L7 19l-4 1 1-4Z"/>'),
        trash: SVG('<path d="M3 6h18"/><path d="M8 6V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2"/>' +
                   '<path d="M19 6l-1 14a2 2 0 0 1-2 2H8a2 2 0 0 1-2-2L5 6"/><path d="M10 11v6M14 11v6"/>'),
        x:     SVG('<circle cx="12" cy="12" r="10"/><path d="m15 9-6 6M9 9l6 6"/>'),
        alert: SVG('<path d="M10.3 3.9 1.8 18a2 2 0 0 0 1.7 3h17a2 2 0 0 0 1.7-3L13.7 3.9a2 2 0 0 0-3.4 0Z"/>' +
                   '<path d="M12 9v4M12 17h.01"/>')
    };

    var TYPES = {
        added:   { title: 'تمت الإضافة',  icon: 'plus' },
        updated: { title: 'تم التعديل',   icon: 'edit' },
        deleted: { title: 'تم الحذف',     icon: 'trash' },
        success: { title: 'تمت بنجاح',    icon: 'check' },
        warning: { title: 'تنبيه',         icon: 'alert' },
        error:   { title: 'حدث خطأ',      icon: 'x' }
    };

    function getStack() {
        var s = document.getElementById('toast-stack');
        if (!s) {
            s = document.createElement('div');
            s.id = 'toast-stack';
            s.className = 'toast-stack';
            document.body.appendChild(s);
        }
        return s;
    }

    function remove(el) {
        if (!el || el.classList.contains('is-leaving')) return;
        el.classList.add('is-leaving');
        el.addEventListener('animationend', function () { el.remove(); }, { once: true });
    }

    /**
     * showToast('added' | 'updated' | 'deleted' | 'success' | 'warning' | 'error', 'الرسالة', { duration: 5000, title: '...' })
     * تُستخدم أيضاً من JavaScript (مثلاً بعد نداء fetch).
     */
    window.showToast = function (type, message, options) {
        options = options || {};
        var cfg = TYPES[type] || TYPES.success;
        var kind = TYPES[type] ? type : 'success';
        var duration = options.duration || 5000;

        var el = document.createElement('div');
        el.className = 'tb-toast tb-toast--' + kind;
        el.setAttribute('role', kind === 'error' || kind === 'warning' ? 'alert' : 'status');
        el.style.setProperty('--tb-duration', duration + 'ms');

        el.innerHTML =
            '<span class="tb-toast__icon">' + ICONS[cfg.icon] + '</span>' +
            '<div class="tb-toast__body"><div class="tb-toast__title"></div><div class="tb-toast__msg"></div></div>' +
            '<button type="button" class="tb-toast__close" aria-label="إغلاق">&times;</button>' +
            '<span class="tb-toast__bar"></span>';

        // textContent يمنع أي حقن HTML
        el.querySelector('.tb-toast__title').textContent = options.title || cfg.title;
        el.querySelector('.tb-toast__msg').textContent = message || '';

        el.querySelector('.tb-toast__close').addEventListener('click', function () { remove(el); });
        el.querySelector('.tb-toast__bar').addEventListener('animationend', function () { remove(el); });

        getStack().appendChild(el);
        return el;
    };

    function boot() {
        var s = getStack();
        var message = s.getAttribute('data-toast-message');
        if (message) window.showToast(s.getAttribute('data-toast-type') || 'success', message);
    }

    if (document.readyState === 'loading') document.addEventListener('DOMContentLoaded', boot);
    else boot();
})();
