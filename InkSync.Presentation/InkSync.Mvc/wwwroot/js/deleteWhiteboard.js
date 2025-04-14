async function deleteOnClick(whiteboardId) {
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
      window.location.href = response.url; // Go to the redirect page
    } else {
      const result = await response.text();
      console.log("Response:", result);
    }
  } catch (error) {
    console.error("Delete failed:", error);
  }
}
