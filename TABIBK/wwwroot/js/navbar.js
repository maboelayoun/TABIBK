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

    //const menuAction = navMenu.contains(event.target) && event.target.closest("a, button");
    const menuAction =
        navMenu.contains(event.target) &&
        event.target.closest("a, button") &&
        !event.target.closest("[data-user-toggle]") &&
        !event.target.closest("[data-notifications-toggle]");

    if (!navbar.contains(event.target) || menuAction) {
        setMenuOpen(false);
    }
});

desktopNavigation.addEventListener("change", updateNavigation);
updateNavigation();
// Patient account dropdown

const userMenu = document.querySelector("[data-user-menu]");

if (userMenu) {
    const userToggle = userMenu.querySelector("[data-user-toggle]");
    const userDropdown = userMenu.querySelector("[data-user-dropdown]");

    function setUserMenuOpen(open) {
        userDropdown.hidden = !open;
        userToggle.setAttribute("aria-expanded", String(open));
    }

    userToggle.addEventListener("click", () => {
        setUserMenuOpen(userDropdown.hidden);
    });

    document.addEventListener("click", (event) => {
        if (!userMenu.contains(event.target)) {
            setUserMenuOpen(false);
        }
    });

    document.addEventListener("keydown", (event) => {
        if (event.key === "Escape" && !userDropdown.hidden) {
            setUserMenuOpen(false);
            userToggle.focus();
        }
    });
}
// Notifications dropdown

const notificationsMenu =
    document.querySelector("[data-notifications]");

if (notificationsMenu) {

    const toggle = notificationsMenu.querySelector(
        "[data-notifications-toggle]");

    const dropdown = notificationsMenu.querySelector(
        "[data-notifications-dropdown]");

    toggle.addEventListener("click", () => {
        const isOpen = !dropdown.hidden;

        dropdown.hidden = isOpen;

        toggle.setAttribute(
            "aria-expanded",
            String(!isOpen));
    });

    document.addEventListener("click", (event) => {
        if (!notificationsMenu.contains(event.target)) {
            dropdown.hidden = true;
            toggle.setAttribute("aria-expanded", "false");
        }
    });

    document.addEventListener("keydown", (event) => {
        if (event.key === "Escape") {
            dropdown.hidden = true;
            toggle.setAttribute("aria-expanded", "false");
        }
    });
}