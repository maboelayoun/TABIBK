// فورم البحث في الصفحة الرئيسية: محافظة ← مركز ← قرية + تنظيف الـ URL
document.addEventListener('DOMContentLoaded', function () {
    var form = document.querySelector('.hp-search');
    if (!form || !document.getElementById('governorateId') || !window.createLocationCascade) return;

    var location = createLocationCascade({
        url: form.getAttribute('data-locations-url'),
        governorate: '#governorateId',
        district: '#districtId',
        village: '#villageId'
    });

    // بعد البحث الصفحة بتتحمل من جديد: نرجّع المحافظة والمركز والقرية المختارين
    var governorate = form.getAttribute('data-governorate');
    if (governorate) {
        location.setValues(governorate, form.getAttribute('data-district'), form.getAttribute('data-village'));
    }

    // مانبعتش الحقول الفاضية في الـ URL (بدل ?doctorName=&specialtyId=&... يبقى الرابط نضيف)
    form.addEventListener('submit', function () {
        Array.prototype.forEach.call(form.elements, function (el) {
            if (el.name && !el.disabled && el.value === '') {
                el.disabled = true;
                el.setAttribute('data-auto-disabled', '1');
            }
        });
    });

    // لو رجع المستخدم بزرار الرجوع، نفعّل الحقول اللي عطلناها
    window.addEventListener('pageshow', function () {
        form.querySelectorAll('[data-auto-disabled]').forEach(function (el) {
            el.disabled = false;
            el.removeAttribute('data-auto-disabled');
        });
    });
});