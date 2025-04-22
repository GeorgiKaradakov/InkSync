let resolveDelete = null;

function ApproveDelete() {
  if (resolveDelete) resolveDelete(true);
  CloseDeleteConfirmation();
}

function CancelDelete() {
  if (resolveDelete) resolveDelete(false);
  CloseDeleteConfirmation();
}

async function deleteOnClick(whiteboardId) {
  const isApproved = await GetDeleteConfirmation(
    "Delete Whiteboard?",
    "Would you like to delete this whiteboard?",
  );

  if (!isApproved) return;

  try {
    const response = await fetch(
      `/MyWhiteboards/MoveToTrash?whiteboardID=${whiteboardId}`,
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

async function GetDeleteConfirmation(header, message) {
  try {
    const response = await fetch("/Utils/GetConfirmDeletePopUp", {
      method: "POST",
      headers: {
        "X-Requested-With": "XMLHttpRequest",
        "Content-Type": "application/json",
      },
      body: JSON.stringify({ header, message }),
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

function CloseDeleteConfirmation() {
  document.getElementById("delete-popup-cont")?.remove();
  document.getElementById("delete-background-cont")?.remove();
  resolveDelete = null;
}

window.deleteOnClick = deleteOnClick;
window.CloseDeleteConfirmation = CancelDelete;
window.ApproveDelete = ApproveDelete;
