export let IsDropDownOpen = false;

document.addEventListener("click", function (e) {
  const wrapper = document.getElementById("notif-wrapper");
  const dropdown = document.getElementById("notif-dropdown");

  // Close only if click is outside the entire wrapper (icon + dropdown)
  if (!wrapper.contains(e.target)) {
    dropdown.classList.add("hidden");
    IsDropDownOpen = false;
  }
});

document.addEventListener("DOMContentLoaded", () => {
  getNotifications();
});

async function getNotifications() {
  try {
    const response = await fetch("/MyWhiteboards/GetNotifications", {
      method: "GET",
      headers: {
        "X-Requested-With": "XMLHttpRequest",
        "Content-Type": "application/json",
      },
    });

    const data = await response.json();

    if (!Array.isArray(data)) return;

    localStorage.setItem("notifications", JSON.stringify(data));
  } catch (err) {
    console.error("Error fetching notifications:", err);
  }
}

export function renderNotificationsFromStorage() {
  const notifs = JSON.parse(localStorage.getItem("notifications")) || [];
  const notif_cont = document.getElementById("notifications-cont");
  notif_cont.innerHTML = "";

  for (const notif of notifs) {
    const html = GenerateInviteNotification(notif);

    notif_cont.insertAdjacentHTML("afterbegin", html);
  }
}

function removeInviteNotificationFromUI(inviteId) {
  const notifElement = document.querySelector(`[data-invite-id="${inviteId}"]`);
  if (notifElement) {
    notifElement.remove();
  }

  const stored = localStorage.getItem("notifications");
  if (!stored) return;

  try {
    const notifications = JSON.parse(stored);
    const updated = notifications.filter((n) => n.inviteId !== inviteId);
    localStorage.setItem("notifications", JSON.stringify(updated));
  } catch (err) {
    console.error("Error updating localStorage notifications:", err);
  }
}

function toggleNotifications() {
  const dropdown = document.getElementById("notif-dropdown");
  dropdown.classList.toggle("hidden");
  IsDropDownOpen = true;

  renderNotificationsFromStorage();
}
window.toggleNotifications = toggleNotifications;

function GenerateInviteNotification(notification) {
  const [firstName, lastName] = notification.message.split(" ");

  return `<div data-invite-id="${notification.inviteID}" class="px-8 py-6 w-full flex justify-between items-center border-b border-neutral-400"> 
          <img class="w-10" src="/assets/user-icon-placeholder.png" alt="placeholder-icon">
          <div class="-ml-5 px-5 flex flex-col justify-center items-start">
            <p class="text-neutral-300 font-semibold text-md"><span class="text-blue-400 font-bold text-lg">${firstName} ${lastName}</span> invited you to their whiteboard.</p>
            <div class="pt-4 flex justify-start items-center space-x-4">

              <div class="py-1 w-32 flex justify-center items-center bg-indigo-500 rounded-sm hover:cursor-pointer hover:bg-indigo-400" onclick="AcceptInvite('${notification.inviteID}')">
                <p class="text-white font-semibold text-md">Accept</p>
              </div>

              <div class="py-1 w-32 flex justify-center items-center bg-neutral-500 rounded-sm hover:cursor-pointer hover:bg-neutral-400" onclick="DeclineInvite('${notification.inviteID}')">
                <p class="text-neutral-200 font-bold text-md">Decline</p>
              </div>

            </div>
          </div>
          <p class="-ml-4 text-neutral-400">${timeAgo(notification.sendAt)}</p>
         </div>`;
}

function timeAgo(datetime) {
  const now = new Date();
  const then = new Date(datetime);
  const seconds = Math.floor((now - then) / 1000);

  if (seconds < 60) return "Just now";
  if (seconds < 3600) return `${Math.floor(seconds / 60)} minute(s) ago`;
  if (seconds < 86400) return `${Math.floor(seconds / 3600)} hour(s) ago`;
  return `${Math.floor(seconds / 86400)} day(s) ago`;
}

function AcceptInvite(inviteId) {
  fetch("/Invite/AcceptInvitation", {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
      "X-Requested-With": "XMLHttpRequest",
    },
    body: JSON.stringify(inviteId),
  })
    .then(async (res) => {
      const data = await res.json();
      if (!res.ok || !data.success) {
        throw new Error(data.message || "Failed to accept invitation");
      }

      alert("Invitation accepted!");
      removeInviteNotificationFromUI(inviteId);
      window.location.href = `/WhiteBoard/Index/${data.whiteboardId}`;
    })
    .catch((err) => {
      console.error(err);
      alert("Error: " + err.message);
    });
}
window.AcceptInvite = AcceptInvite;

function DeclineInvite(inviteId) {
  fetch("/Invite/DeclineInvitation", {
    method: "POST",
    headers: {
      "Content-Type": "application/json",
      "X-Requested-With": "XMLHttpRequest",
    },
    body: JSON.stringify(inviteId),
  })
    .then(async (res) => {
      const data = await res.json();
      if (!res.ok || !data.success) {
        throw new Error(data.message || "Failed to decline invitation");
      }

      alert("Invitation declined.");
      removeInviteNotificationFromUI(inviteId);
    })
    .catch((err) => {
      console.error(err);
      alert("Error: " + err.message);
    });
}
window.DeclineInvite = DeclineInvite;
