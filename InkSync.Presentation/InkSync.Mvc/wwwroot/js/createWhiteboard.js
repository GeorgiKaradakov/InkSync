async function GetCreateForm() {
  try {
    if (document.getElementById("create-board-form")) return;

    const response = await fetch("/MyWhiteboards/GetCreateWhiteboardForm", {
      method: "GET",
      headers: {
        "X-Requested-With": "XMLHttpRequest",
      },
    });

    const html = await response.text();
    const temp = document.createElement("div");
    temp.innerHTML = html;
    document.body.appendChild(temp);
  } catch (err) {
    console.log(err);
  }
}

function CloseForm() {
  const form = document.getElementById("create-board-form");
  if (!form) return;

  document.body.removeChild(form.parentNode);
}
