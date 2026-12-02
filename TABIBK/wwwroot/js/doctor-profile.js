"use strict";

const booking = document.querySelector("[data-booking]");
const clinicForm = booking.querySelector("[data-clinic-form]");
const slotLists = [...booking.querySelectorAll("[data-slot-list]")];
const selectedDay = booking.querySelector("[data-selected-day]");
const selectedTime = booking.querySelector("[data-selected-time]");
const continueButton = booking.querySelector("[data-booking-continue]");
const reviewDialog = document.getElementById("booking-review");
const reviewDay = reviewDialog.querySelector("[data-review-day]");
const reviewTime = reviewDialog.querySelector("[data-review-time]");

function updateBooking(resetOtherDays = false) {
    const day = booking.querySelector("[data-booking-day]:checked");
    let currentSlot;
    for (const list of slotLists) {
        const active = list.dataset.slotList === day.value;
        list.hidden = !active;
        const checked = list.querySelector("[data-booking-slot]:checked");
        if (active) {
            currentSlot = checked;
        } else if (checked && resetOtherDays) {
            checked.checked = false;
        }
    }

    selectedDay.textContent = day.dataset.dateLabel;
    selectedTime.textContent = currentSlot?.dataset.timeLabel ?? "اختر وقتاً متاحاً";
    continueButton.disabled = !currentSlot;
}

clinicForm.querySelector("select").addEventListener("change", () => clinicForm.requestSubmit());

booking.addEventListener("change", event => {
    if (event.target.matches("[data-booking-day]")) {
        updateBooking(true);
    } else if (event.target.matches("[data-booking-slot]")) {
        updateBooking();
    }
});

reviewDialog.addEventListener("dialog:opening", () => {
    reviewDay.textContent = selectedDay.textContent;
    reviewTime.textContent = selectedTime.textContent;
});

updateBooking();

if (window.location.hash === "#booking") {
    document.getElementById("booking-title").focus({ preventScroll: true });
}
