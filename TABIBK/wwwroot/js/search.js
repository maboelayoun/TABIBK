"use strict";

const searchFilters = document.querySelector("[data-search-filters]");
if (!window.matchMedia("(min-width: 52rem)").matches) {
    searchFilters.open = false;
}

const range = searchFilters.querySelector("[data-search-fees]");
const min = range.querySelector('input[name="minFee"]');
const max = range.querySelector('input[name="maxFee"]');
const minLabel = range.querySelector("[data-fee-min-label]");
const maxLabel = range.querySelector("[data-fee-max-label]");
const arabicNumbers = new Intl.NumberFormat("ar-EG");

function updateFeeLabels() {
    minLabel.value = arabicNumbers.format(Number(min.value)) + " جنيه";
    maxLabel.value = arabicNumbers.format(Number(max.value)) + " جنيه";
    min.setAttribute("aria-valuetext", minLabel.value);
    max.setAttribute("aria-valuetext", maxLabel.value);
}

range.addEventListener("input", event => {
    if (Number(min.value) > Number(max.value)) {
        event.target.value = event.target === min ? max.value : min.value;
    }
    updateFeeLabels();
});
updateFeeLabels();

const sortForm = document.querySelector("[data-search-sort]");
sortForm.querySelector("select").addEventListener("change", () => sortForm.requestSubmit());

if (location.hash === "#doctors") {
    document.getElementById("doctors-title").focus({ preventScroll: true });
}
