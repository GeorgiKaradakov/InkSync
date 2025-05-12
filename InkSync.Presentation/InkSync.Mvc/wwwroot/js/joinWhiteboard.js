async function AcceptInvitation() {
  const whiteboardId =
    document.getElementById("form-cont").dataset.whiteboardId;

  try {
    const response = await fetch("/InvitationPage/AcceptInvitation", {
      method: "POST",
      headers: {
        "Content-Type": "application/json",
      },
      body: JSON.stringify(whiteboardId),
    });

    if (response.redirected) {
      window.location.href = response.url;
    } else {
      alert("Something went wrong while accepting the invitation.");
    }
  } catch (error) {
    console.error("AcceptInvitation failed:", error);
    alert("An error occurred while processing the invitation.");
  }
}

function DeclineInvitation() {
  console.log("decline");
}
