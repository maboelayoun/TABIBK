(function () {
    'use strict';

    var SVG = function (inner) {
        return '<svg viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" ' +
               'stroke-linecap="round" stroke-linejoin="round">' + inner + '</svg>';
    };
    var ICONS = {
        danger:  SVG('<path d="M3 6h18"/><path d="M8 6V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2"/>' +
                     '<path d="M19 6l-1 14a2 2 0 0 1-2 2H8a2 2 0 0 1-2-2L5 6"/><path d="M10 11v6M14 11v6"/>'),
        warning: SVG('<path d="M10.3 3.9 1.8 18a2 2 0 0 0 1.7 3h17a2 2 0 0 0 1.7-3L13.7 3.9a2 2 0 0 0-3.4 0Z"/>' +
                     '<path d="M12 9v4M12 17h.01"/>'),
        primary: SVG('<circle cx="12" cy="12" r="10"/><path d="M12 8v4M12 16h.01"/>')
    };

    /**
     * confirmAction({ title, message, okText, cancelText, tone: 'danger'|'warning'|'primary' })
     * ترجع Promise: true لو اختار "نعم"، و false لو إلغاء/ESC/ضغط برّه النافذة.
     */
    window.confirmAction = function (opts) {
        opts = opts || {};
        var dlg = document.getElementById('tb-confirm');

        // احتياطي لو المتصفح قديم ومفيهوش <dialog>
        if (!dlg || typeof dlg.showModal !== 'function') {
            return Promise.resolve(window.confirm(opts.message || 'هل أنت متأكد؟'));
        }

        var tone = ICONS[opts.tone] ? opts.tone : 'danger';
        var okBtn = dlg.querySelector('[data-confirm-ok]');
        var cancelBtn = dlg.querySelector('[data-confirm-cancel]');

        dlg.setAttribute('data-tone', tone);
        dlg.querySelector('#tb-confirm-icon').innerHTML = ICONS[tone];
        dlg.querySelector('#tb-confirm-title').textContent = opts.title || 'تأكيد الحذف';
        dlg.querySelector('#tb-confirm-msg').textContent = opts.message || 'هل أنت متأكد؟';
        okBtn.textContent = opts.okText || 'نعم، احذف';
        cancelBtn.textContent = opts.cancelText || 'إلغاء';

        return new Promise(function (resolve) {
            var done = false;

            function finish(result) {
                if (done) return;
                done = true;
                okBtn.removeEventListener('click', onOk);
                cancelBtn.removeEventListener('click', onCancel);
                dlg.removeEventListener('cancel', onCancel);
                dlg.removeEventListener('click', onBackdrop);
                dlg.removeEventListener('close', onCancel);
                if (dlg.open) dlg.close();
                resolve(result);
            }
            function onOk()       { finish(true); }
            function onCancel()   { finish(false); }           // يشمل زرار ESC
            function onBackdrop(e){ if (e.target === dlg) finish(false); }

            okBtn.addEventListener('click', onOk);
            cancelBtn.addEventListener('click', onCancel);
            dlg.addEventListener('cancel', onCancel);
            dlg.addEventListener('click', onBackdrop);
            dlg.addEventListener('close', onCancel);

            dlg.showModal();
            cancelBtn.focus();           // الأمان أولاً: الفوكس على "إلغاء"
        });
    };

    /*
     * استخدام تلقائي: أي <form> (أو زرار submit) عليه data-confirm
     *   <form asp-action="Delete" method="post"
     *         data-confirm="هل أنت متأكد من حذف العنصر؟"
     *         data-confirm-title="حذف العنصر"      (اختياري)
     *         data-confirm-ok="نعم، احذف"          (اختياري)
     *         data-confirm-tone="danger|warning"   (اختياري)>
     */
    document.addEventListener('submit', function (e) {
        var form = e.target;
        if (!(form instanceof HTMLFormElement)) return;

        var src = (e.submitter && e.submitter.hasAttribute('data-confirm')) ? e.submitter : form;
        if (!src.hasAttribute('data-confirm')) return;

        // رجوع الفورم بعد التأكيد: يعدّي من غير سؤال تاني
        if (form.__tbConfirmed) { form.__tbConfirmed = false; return; }

        e.preventDefault();

        window.confirmAction({
            message: src.getAttribute('data-confirm'),
            title:   src.getAttribute('data-confirm-title'),
            okText:  src.getAttribute('data-confirm-ok'),
            tone:    src.getAttribute('data-confirm-tone')
        }).then(function (ok) {
            if (!ok) return;
            form.__tbConfirmed = true;
            if (form.requestSubmit) form.requestSubmit(e.submitter || undefined);
            else form.submit();
        });
    }, true);
})();
