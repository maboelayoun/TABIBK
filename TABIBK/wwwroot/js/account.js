"use strict";

for (const toggle of document.querySelectorAll("[data-password-toggle]")) {
    const input = document.getElementById(toggle.getAttribute("aria-controls"));
    toggle.hidden = false;
    toggle.addEventListener("click", () => {
        const revealed = input.type === "password";
        input.type = revealed ? "text" : "password";
        toggle.setAttribute("aria-pressed", String(revealed));
    });
}

const otp = document.querySelector("[data-otp-code]");
if (otp) {
    const input = otp.querySelector("input");
    const display = otp.querySelector(".otp-code__cells");
    const cells = [...display.children];
    const normalize = value => value
        .replace(/[٠-٩۰-۹]/g, digit => String(digit.charCodeAt(0) & 15))
        .replace(/[^0-9]/g, "")
        .slice(0, cells.length);

    const render = () => {
        const value = normalize(input.value);
        if (input.value !== value) input.value = value;
        const caret = Math.min(input.selectionStart ?? value.length, cells.length - 1);
        cells.forEach((cell, index) => {
            cell.textContent = value[index] ?? "";
            cell.toggleAttribute("data-active", index === caret);
        });
    };

    otp.classList.add("otp-code--enhanced");
    display.hidden = false;
    input.addEventListener("input", render);
    input.addEventListener("focus", render);
    input.addEventListener("click", render);
    input.addEventListener("keyup", render);
    input.addEventListener("paste", event => {
        event.preventDefault();
        const value = normalize(event.clipboardData?.getData("text") ?? "");
        input.setRangeText(value, input.selectionStart, input.selectionEnd, "end");
        render();
    });
    render();
}
