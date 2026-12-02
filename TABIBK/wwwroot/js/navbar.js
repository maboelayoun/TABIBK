"use strict";

const navbar = document.querySelector("[data-navbar]");
const navToggle = navbar.querySelector("[data-nav-toggle]");
const navMenu = navbar.querySelector("[data-nav-menu]");
const desktopNavigation = window.matchMedia("(min-width: 60rem)");

function setMenuOpen(open, restoreFocus = false) {
    navMenu.hidden = !open && !desktopNavigation.matches;
    navToggle.setAttribute("aria-expanded", String(open));
    navToggle.setAttribute("aria-label", open ? "إغلاق القائمة" : "فتح القائمة");
    if (restoreFocus && !desktopNavigation.matches) {
        navToggle.focus({ preventScroll: true });
    }
}

function updateNavigation() {
    const focusWasInMenu = navMenu.contains(document.activeElement);
    navToggle.hidden = desktopNavigation.matches;
    setMenuOpen(false, focusWasInMenu);
}

navToggle.addEventListener("click", () => {
    setMenuOpen(navToggle.getAttribute("aria-expanded") !== "true");
});

navbar.addEventListener("keydown", (event) => {
    if (event.key === "Escape" && navToggle.getAttribute("aria-expanded") === "true") {
        setMenuOpen(false, true);
    }
});

document.addEventListener("click", (event) => {
    if (navToggle.getAttribute("aria-expanded") !== "true") {
        return;
    }

    const menuAction = navMenu.contains(event.target) && event.target.closest("a, button");
    if (!navbar.contains(event.target) || menuAction) {
        setMenuOpen(false);
    }
});

desktopNavigation.addEventListener("change", updateNavigation);
updateNavigation();
