"use strict";

for (const form of document.querySelectorAll("[data-location-search]")) {
    const governorate = form.querySelector('select[name="governorate"]');
    const city = form.querySelector('select[name="city"]');
    const allCities = [...form.querySelector("[data-city-options]").content.querySelectorAll("option")];

    governorate.addEventListener("change", () => {
        const previousCity = city.value;
        const matchingCities = allCities.filter(option =>
            !governorate.value || option.dataset.governorate === governorate.value);
        city.replaceChildren(city.options[0], ...matchingCities.map(option => option.cloneNode(true)));
        city.value = matchingCities.some(option => option.value === previousCity) ? previousCity : "";
    });
}
