/*
 * قوائم منسدلة متسلسلة: محافظة ← مركز ← قرية (الداتا من الداتا بيز عن طريق الـ MVC)
 *
 *   var loc = createLocationCascade({
 *       url: '/Doctor/Locations',                 // action بيرجّع JSON: [{ id, name }]
 *       governorate: '#add-governorate',
 *       center: '#add-center',
 *       village: '#add-village'
 *   });
 *
 *   await loc.setValues(governorateId, centerId, villageId);   // للتعديل
 *   loc.clear();
 */
(function () {
    'use strict';

    function notifyError(message) {
        if (window.showToast) window.showToast('error', message);
    }

    window.createLocationCascade = function (cfg) {
        var gov = document.querySelector(cfg.governorate);
        var center = document.querySelector(cfg.center);
        var village = document.querySelector(cfg.village);
        var seq = { center: 0, village: 0 };       // علشان نتجاهل أي رد قديم لو المستخدم غيّر الاختيار بسرعة

        function reset(select, placeholder) {
            select.innerHTML = '';
            var option = document.createElement('option');
            option.value = '';
            option.textContent = placeholder;
            select.appendChild(option);
            select.disabled = true;
        }

        function fill(select, items, placeholder, selected) {
            reset(select, placeholder);
            items.forEach(function (item) {
                var option = document.createElement('option');
                option.value = item.id;
                option.textContent = item.name;
                select.appendChild(option);
            });
            select.disabled = items.length === 0;
            if (selected) select.value = String(selected);
        }

        async function fetchOptions(level, parentId) {
            var response = await fetch(cfg.url + '?level=' + level + '&parentId=' + encodeURIComponent(parentId), {
                headers: { 'Accept': 'application/json' },
                credentials: 'same-origin'
            });
            if (!response.ok) throw new Error('HTTP ' + response.status);
            return response.json();
        }

        async function loadCenters(governorateId, selected) {
            var ticket = ++seq.center;
            reset(village, 'اختر القرية');

            if (!governorateId) { reset(center, 'اختر المركز'); return; }

            reset(center, 'جاري التحميل...');
            try {
                var items = await fetchOptions('centers', governorateId);
                if (ticket !== seq.center) return;
                fill(center, items, 'اختر المركز', selected);
            } catch (err) {
                console.error(err);
                reset(center, 'اختر المركز');
                notifyError('تعذر تحميل المراكز');
            }
        }

        async function loadVillages(centerId, selected) {
            var ticket = ++seq.village;

            if (!centerId) { reset(village, 'اختر القرية'); return; }

            reset(village, 'جاري التحميل...');
            try {
                var items = await fetchOptions('villages', centerId);
                if (ticket !== seq.village) return;

                if (items.length === 0) reset(village, 'لا توجد قرى مسجلة لهذا المركز');
                else fill(village, items, 'اختر القرية (اختياري)', selected);
            } catch (err) {
                console.error(err);
                reset(village, 'اختر القرية');
                notifyError('تعذر تحميل القرى');
            }
        }

        gov.addEventListener('change', function () { loadCenters(gov.value); });
        center.addEventListener('change', function () { loadVillages(center.value); });

        // الحالة الأولية
        if (!gov.value) { reset(center, 'اختر المركز'); reset(village, 'اختر القرية'); }

        return {
            setValues: async function (governorateId, centerId, villageId) {
                gov.value = governorateId ? String(governorateId) : '';
                await loadCenters(gov.value, centerId);
                await loadVillages(center.value, villageId);
            },
            clear: function () {
                gov.value = '';
                reset(center, 'اختر المركز');
                reset(village, 'اختر القرية');
            }
        };
    };
})();
