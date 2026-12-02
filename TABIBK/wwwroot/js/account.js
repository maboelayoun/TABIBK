"use strict";

const accountForm = document.querySelector("[data-account-form]");
const isRegistration = accountForm.dataset.accountForm === "register";
const fields = [...accountForm.querySelectorAll("[data-account-field]")];
const password = accountForm.querySelector('[data-account-field="password"]');
const feedback = accountForm.querySelector("[data-account-feedback]");

function validationMessage(field) {
    switch (field.dataset.accountField) {
        case "name":
            return field.value.trim() ? "" : "أدخل اسمك بالكامل.";
        case "phone": {
            const number = field.value
                .replace(/[٠-٩۰-۹]/g, digit => String(digit.charCodeAt(0) & 15))
                .replace(/[\s()-]/g, "")
                .replace(/^\+20/, "");
            return /^0?1[0-9]{9}$/.test(number) ? "" : "أدخل رقم هاتف محمول مصرياً صحيحاً.";
        }
        case "email":
            return field.validity.typeMismatch ? "أدخل بريداً إلكترونياً صحيحاً." : "";
        case "password":
            if (!field.value) return "أدخل كلمة المرور.";
            return isRegistration && field.value.length < 8 ? "استخدم ٨ أحرف على الأقل." : "";
        case "confirmation":
            if (!field.value) return "أعد كتابة كلمة المرور.";
            return field.value === password.value ? "" : "كلمتا المرور غير متطابقتين.";
        case "consent":
            return field.checked ? "" : "وافق على الشروط والأحكام وسياسة الخصوصية للمتابعة.";
        default:
            return "";
    }
}

function validateField(field) {
    const message = validationMessage(field);
    const error = document.getElementById(field.id + "-error");
    error.textContent = message;
    error.hidden = !message;
    if (message) {
        field.setAttribute("aria-invalid", "true");
    } else {
        field.removeAttribute("aria-invalid");
    }
    return !message;
}

for (const toggle of accountForm.querySelectorAll("[data-password-toggle]")) {
    const input = document.getElementById(toggle.getAttribute("aria-controls"));
    toggle.hidden = false;
    toggle.addEventListener("click", () => {
        const revealed = input.type === "password";
        input.type = revealed ? "text" : "password";
        toggle.setAttribute("aria-pressed", String(revealed));
    });
}

accountForm.addEventListener("input", event => {
    feedback.hidden = true;
    const field = event.target;
    if (field.getAttribute("aria-invalid") === "true") {
        validateField(field);
    }
    if (field === password && isRegistration) {
        const confirmation = document.getElementById("account-confirmation");
        if (confirmation.value && accountForm.dataset.submitted === "true") {
            validateField(confirmation);
        }
    }
});

accountForm.addEventListener("submit", event => {
    event.preventDefault();
    accountForm.dataset.submitted = "true";
    feedback.hidden = true;

    const invalidFields = fields.filter(field => !validateField(field));
    if (invalidFields.length) {
        invalidFields[0].focus();
        return;
    }

    feedback.hidden = false;
    feedback.textContent = isRegistration
        ? "المدخلات صحيحة. إنشاء الحساب وإرسال رمز التحقق غير متاحين في النسخة التجريبية."
        : "المدخلات صحيحة. تسجيل الدخول غير متاح في النسخة التجريبية.";
});

accountForm.querySelector('button[type="submit"]').disabled = false;
