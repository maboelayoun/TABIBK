"use strict";

document.addEventListener("DOMContentLoaded", () => {

    const container = document.querySelector("[data-notifications]");

    if (!container) return;

    const toggle = container.querySelector(
        "[data-notifications-toggle]");

    const dropdown = container.querySelector(
        "[data-notifications-dropdown]");

    const countElement = container.querySelector(
        "[data-notifications-count]");

    const listElement = container.querySelector(
        "[data-notifications-list]");

    const token = container.querySelector(
        'input[name="__RequestVerificationToken"]')?.value;

    function showCount(count) {

        countElement.hidden = count <= 0;

        countElement.textContent =
            count > 99 ? "99+" : count;
    }

    async function loadUnreadCount() {

        try {

            const response = await fetch(
                "/Notifications/unread-count");

            if (!response.ok)
                throw new Error("تعذر تحميل عدد الإشعارات.");

            const data = await response.json();

            showCount(data.count);

        } catch (error) {

            console.error(error.message);
        }
    }

    function createNotificationItem(notification) {

        const button = document.createElement("button");

        button.type = "button";

        button.className =
            "notification-item" +
            (notification.isRead ? "" : " notification-item--unread");

        const title = document.createElement("strong");
        title.textContent = notification.title;

        const message = document.createElement("span");
        message.textContent = notification.message;

        button.append(title, message);

        button.addEventListener("click", async () => {

            if (!notification.isRead) {

                const updated = await markAsRead(notification.id);

                if (!updated) return;

                notification.isRead = true;

                button.classList.remove(
                    "notification-item--unread");

                await loadUnreadCount();
            }

            // Appointment navigation will be connected
            // when the booking details page is implemented.
        });

        return button;
    }

    async function loadNotifications() {

        listElement.textContent = "جاري تحميل الإشعارات...";

        try {

            const response = await fetch(
                "/Notifications/latest");

            if (!response.ok)
                throw new Error("تعذر تحميل الإشعارات.");

            const notifications = await response.json();

            listElement.replaceChildren();

            if (notifications.length === 0) {

                const empty = document.createElement("p");

                empty.className = "nav-notifications-empty";

                empty.textContent = "لا توجد إشعارات.";

                listElement.appendChild(empty);

                return;
            }

            notifications.forEach(notification => {

                listElement.appendChild(
                    createNotificationItem(notification));

            });

        } catch (error) {

            listElement.textContent =
                "تعذر تحميل الإشعارات. حاول مرة أخرى.";
        }
    }

    async function markAsRead(id) {

        try {

            const response = await fetch(
                `/Notifications/${id}/read`,
                {
                    method: "POST",
                    headers: {
                        "RequestVerificationToken": token
                    }
                });

            return response.ok;

        } catch {

            return false;
        }
    }

    toggle.addEventListener("click", () => {

        if (!dropdown.hidden) {
            loadNotifications();
        }

    });

    loadUnreadCount();

    // Refresh unread count every 60 seconds.
    setInterval(loadUnreadCount, 60000);

});