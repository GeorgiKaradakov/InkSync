let resolveDelete = null;
let resolveRestore = null;

function ApproveDelete() {
  if (resolveDelete) resolveDelete(true);
  CloseConfirmation();
}

function ApproveRestore() {
  if (resolveRestore) resolveRestore(true);
  CloseConfirmation();
}

async function deleteOnClick(whiteboardId) {
  const isTrashed = window.location.pathname
    .toString()
    .toLowerCase()
    .includes("deleted");

  const isApproved = await GetDeleteConfirmation(
    isTrashed ? "Delete project?" : "Move to Deleted Projects?",
    isTrashed
      ? "Are you sure you want to permanently delete this project?"
      : "Are you sure you want to move this board to Deleted Projects?",
    "Delete",
  );

  if (!isApproved) return;

  try {
    const response = await fetch(
      `/MyWhiteboards/${isTrashed ? "DeleteBoard" : "MoveToDeleted"}?whiteboardID=${whiteboardId}`,
      {
        method: "POST",
        headers: {
          "X-Requested-With": "XMLHttpRequest",
          "Content-Type": "application/json",
        },
        body: JSON.stringify(whiteboardId),
      },
    );

    if (response.redirected) {
      window.location.href = response.url;
    } else {
      const result = await response.text();
      console.log("Response:", result);
    }
  } catch (error) {
    console.error("Delete failed:", error);
  }
}

async function RestoreWhiteboard(whiteboardId) {
  const isApproved = await GetRestoreConfirmation(
    "Restore whiteboard?",
    "Would you like to restore this whiteboard?",
    "Restore",
  );

  if (!isApproved) return;

  try {
    const response = await fetch(
      `/MyWhiteboards/RestoreBoard?whiteboardID=${whiteboardId}`,
      {
        method: "POST",
        headers: {
          "X-Requested-With": "XMLHttpRequest",
          "Content-Type": "application/json",
        },
        body: JSON.stringify(whiteboardId),
      },
    );

    if (response.redirected) {
      window.location.href = response.url;
    } else {
      const result = await response.text();
      console.log("Response:", result);
    }
  } catch (error) {
    console.error("Restore failed:", error);
  }
}

async function GetDeleteConfirmation(header, message, action) {
  try {
    const response = await fetch("/Utils/GetConfirmPopUp", {
      method: "POST",
      headers: {
        "X-Requested-With": "XMLHttpRequest",
        "Content-Type": "application/json",
      },
      body: JSON.stringify({ header, message, action }),
    });

    const html = await response.text();

    const backdrop_div = document.createElement("div");
    backdrop_div.id = "delete-background-cont";
    backdrop_div.classList.add(
      "fixed",
      "inset-0",
      "z-10",
      "backdrop-blur-sm",
      "bg-black/30",
    );

    const popup_div = document.createElement("div");
    popup_div.id = "delete-popup-cont";
    popup_div.classList.add(
      "fixed",
      "inset-0",
      "z-30",
      "flex",
      "justify-center",
      "items-center",
    );
    popup_div.innerHTML = html;

    document.body.appendChild(backdrop_div);
    document.body.appendChild(popup_div);

    return new Promise((resolve) => {
      resolveDelete = resolve;
    });
  } catch (error) {
    console.error(error);
    return false;
  }
}

async function GetRestoreConfirmation(header, message, action) {
  try {
    const response = await fetch("/Utils/GetConfirmPopUp", {
      method: "POST",
      headers: {
        "X-Requested-With": "XMLHttpRequest",
        "Content-Type": "application/json",
      },
      body: JSON.stringify({ header, message, action }),
    });

    const html = await response.text();

    const backdrop_div = document.createElement("div");
    backdrop_div.id = "delete-background-cont";
    backdrop_div.classList.add(
      "fixed",
      "inset-0",
      "z-10",
      "backdrop-blur-sm",
      "bg-black/30",
    );

    const popup_div = document.createElement("div");
    popup_div.id = "delete-popup-cont";
    popup_div.classList.add(
      "fixed",
      "inset-0",
      "z-30",
      "flex",
      "justify-center",
      "items-center",
    );
    popup_div.innerHTML = html;

    document.body.appendChild(backdrop_div);
    document.body.appendChild(popup_div);

    return new Promise((resolve) => {
      resolveRestore = resolve;
    });
  } catch (error) {
    console.error(error);
    return false;
  }
}

function CloseConfirmation() {
  document.getElementById("delete-popup-cont")?.remove();
  document.getElementById("delete-background-cont")?.remove();
  resolveDelete = null;
  resolveRestore = null;
}

window.deleteOnClick = deleteOnClick;
window.RestoreWhiteboard = RestoreWhiteboard;
window.CloseConfirmation = CloseConfirmation;
window.ApproveDelete = ApproveDelete;
window.ApproveRestore = ApproveRestore;
