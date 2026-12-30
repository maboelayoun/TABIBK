"use strict";

document.addEventListener("DOMContentLoaded", () => {

    const dateInput = document.getElementById("newDate");
    const slotsContainer = document.getElementById("availableSlots");

    const startInput = document.getElementById("newStartTime");
    const endInput = document.getElementById("newEndTime");
    const currentDate =
        document.getElementById("currentDate")?.value;

    const currentStartTime =
        document.getElementById("currentStartTime")?.value;
    const submitButton = document.getElementById("confirmReschedule");

    const clinicId = document.querySelector(
        'input[name="ClinicId"]')?.value;

    function resetSelection() {
        startInput.value = "";
        endInput.value = "";
        submitButton.disabled = true;
    }

    async function loadSlots() {

        resetSelection();

        const date = dateInput.value;

        if (!date || !clinicId)
            return;

        slotsContainer.textContent = "جاري تحميل المواعيد...";

        try {

            const response = await fetch(
                `/Booking/RescheduleSlots?clinicId=${clinicId}&date=${date}`);

            if (!response.ok)
                throw new Error("تعذر تحميل المواعيد.");

            const data = await response.json();

            slotsContainer.replaceChildren();

            if (!data.slots || data.slots.length === 0) {
                slotsContainer.textContent =
                    "لا توجد مواعيد متاحة في هذا اليوم.";
                return;
            }

            data.slots.forEach(slot => {

                const button = document.createElement("button");

                button.type = "button";

                button.className = "reschedule-slot";

                button.textContent =
                    `${slot.startTime.substring(0, 5)} - ` +
                    `${slot.endTime.substring(0, 5)}`;

                const isCurrentSlot =
                    date === currentDate &&
                    slot.startTime === currentStartTime;

                button.disabled =
                    !slot.isAvailable || isCurrentSlot;

                button.addEventListener("click", () => {

                    slotsContainer.querySelectorAll(
                        ".reschedule-slot"
                    ).forEach(b =>
                        b.classList.remove("selected"));

                    button.classList.add("selected");

                    startInput.value = slot.startTime;
                    endInput.value = slot.endTime;

                    submitButton.disabled = false;
                });

                slotsContainer.appendChild(button);
            });

        } catch {

            slotsContainer.textContent =
                "تعذر تحميل المواعيد، حاول مرة أخرى.";
        }
    }

    dateInput.addEventListener("change", loadSlots);

    loadSlots();
});