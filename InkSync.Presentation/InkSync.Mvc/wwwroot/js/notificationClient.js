import {
  IsDropDownOpen,
  renderNotificationsFromStorage,
} from "./notificationsDropDown.js";

const conn = new signalR.HubConnectionBuilder()
  .withUrl("/notification-hub", {
    accessTokenFactory: sessionStorage.getItem("access_token"),
  })
  .build();

async function connect() {
  try {
    await conn.start();
  } catch (err) {
    console.log(err);
    setTimeout(connect, 5000);
  }
}

conn.on("ReceiveInvite", (notification) => {
  const notifs = JSON.parse(localStorage.getItem("notifications")) || [];
  notifs.unshift(notification);
  localStorage.setItem("notifications", JSON.stringify(notifs));

  if (IsDropDownOpen) renderNotificationsFromStorage();
});

connect();
