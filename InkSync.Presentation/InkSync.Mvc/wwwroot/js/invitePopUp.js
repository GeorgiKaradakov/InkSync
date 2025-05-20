const email_cont = (email) => `
    <div class="p-2 flex justify-start items-center space-x-4 rounded-xl hover:bg-neutral-200" onclick="selectEmail('${email}')">
      <img class="w-10 h-10 rounded-full" src="/assets/user-icon-placeholder.png" alt="placeholder">
      <p class="font-semibold text-lg select-none">${email}</p>
    </div>
`;
const info = (whiteboardId) => {
  return {
    invite: `
    <p class="my-4 w-full text-center text-4xl text-semibold">Send an invitation</p>
    <form action="/WhiteBoard/SendInvitation" method="POST" class="mt-2 px-3 py-2 w-full h-[75%] rounded-b-2xl space-y-3">
      <input id="email-input-invite" class="pl-3 py-3 w-full text-lg text-neutral-700 border-1 border-neutral-700 rounded-lg outline-none" type="text" name="Email" placeholder="The email of the invitee" oninput="getAutoComplete(this.value)">
      <input type="hidden" name="WhiteBoardID" value="${whiteboardId}">

      <div class="p-3 py-3 flex justify-between items-center rounded-lg">
        <p class="text-lg text-neutral-500 ">What kind of access would you want to give?</p>
        <select name="Role" class="py-2 px-3 border-1 border-neutral-700 rounded-lg hover:cursor-pointer">
          <option value="None">No Access</option>
          <option value="Editor">Editor</option>
          <option value="Viewer">Viewer</option>
        </select>
      </div>

      <div class="mt-15 w-full flex justify-center items-center space-x-3">

        <div class="w-1/5 h-[50px] flex justify-center items-center bg-neutral-300 rounded-lg hover:cursor-pointer hover:bg-neutral-400" onclick="closeInvitePopUp()">
          <p class="font-semibold text-md">Cancel</p>
        </div>
        
        <div class="w-1/3 h-[50px] flex justify-center items-center bg-indigo-600 rounded-lg hover:cursor-pointer hover:bg-indigo-700">
          <input type="submit" class="text-white font-semibold text-lg" value="Invite member">
        </div>

      </div>

    </form>
`,
    link: `
    <p class="my-5 w-full text-center text-4xl">Invite by link</p>

    <div class="w-full h-full space-y-3">

      <div class="px-3 p-2 flex justify-between items-center  border-1 border-neutral-700 rounded-lg">
        <div class="w-3/4 overflow-hidden relative pointer-events-none select-none">
          <p class="text-lg text-neutral-600 whitespace-nowrap">http://localhost:5170/WhiteBoard/Index/60c2b092-63a5-4fd7-8146-d5882c16b569</p>
          <div class="absolute right-0 top-0 h-full w-80 bg-gradient-to-l from-white to-transparent pointer-events-none"></div>
        </div>

        <div class="py-2 w-1/4 bg-indigo-500 flex justify-center items-center text-white font-semibold rounded-lg space-x-2 select-none hover:cursor-pointer hover:bg-indigo-600" onclick="copyLink()">
          <svg xmlns="http://www.w3.org/2000/svg" width="20" height="20" viewBox="0 0 24 24" fill="none" stroke="#ffffff" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" class="lucide font-bold lucide-link-icon lucide-link"><path d="M10 13a5 5 0 0 0 7.54.54l3-3a5 5 0 0 0-7.07-7.07l-1.72 1.71"/><path d="M14 11a5 5 0 0 0-7.54-.54l-3 3a5 5 0 0 0 7.07 7.07l1.71-1.71"/></svg>
          <p class="text-white font-semibold ">Copy link</p>
        </div>
      </div>

      <div class="p-3 flex justify-between items-center rounded-lg ">
        <p class="text-lg text-neutral-500 ">What kind of access would you want to give?</p>
        <select id="role-val" class="py-2 px-3 border-1 border-neutral-700 rounded-lg hover:cursor-pointer">
          <option name="role">Editor</option>
          <option name="role">Viewer</option>
        </select>
      </div>

      <div class="mx-auto my-10 p-3 w-1/4 bg-neutral-300 text-2xl font-semibold text-center rounded-lg hover:bg-neutral-400 hover:cursor-pointer select-none" onclick="closeInvitePopUp()">Cancel</div>
    </div>
`,
  };
};

function initJS() {
  const radios = document.querySelectorAll("input[type=radio][name=tabs]");
  const url = window.location.pathname.split("/");
  const whiteboardID = url[url.length - 1];
  const info_cont = document.getElementById("info-cont");
  const bg_cont = document.getElementById("pop-up-bg");

  for (const radio of radios) {
    const template = info(whiteboardID);
    if (radio.checked) {
      info_cont.innerHTML = template[radio.id.split("-")[0]];
    }

    radio.addEventListener("change", () => {
      info_cont.innerHTML = template[radio.id.split("-")[0]];
    });
  }

  bg_cont.addEventListener("click", () => {
    closeInvitePopUp();
  });
}

async function openInvitePopUp() {
  try {
    const res = await fetch("/WhiteBoard/GetInvitePopUp");

    if (!res) {
      console.log("failed fetch");
      return;
    }

    const html = await res.text();
    const temp = document.createElement("div");
    temp.innerHTML = html;

    if (temp.childNodes) {
      for (const child of temp.childNodes) {
        document.body.appendChild(child);
      }
    }

    initJS();
  } catch (ex) {
    console.log(ex);
  }
}

function closeInvitePopUp() {
  const pop_up = document.getElementById("pop-up");
  const bg_cont = document.getElementById("pop-up-bg");

  document.body.removeChild(pop_up);
  document.body.removeChild(bg_cont);
}

function selectEmail(email) {
  const email_input = document.getElementById("email-input-invite");
  const autocomplete_cont = document.getElementById("autocomplete-email");

  email_input.value = email;
  autocomplete_cont.innerHTML = "";
  autocomplete_cont.classList.add("hidden");
}

async function getAutoComplete(query) {
  fetch("/WhiteBoard/GetUserEmails", {
    method: "POST",
    headers: {
      "X-Requested-With": "XMLHttpRequest",
      "Content-Type": "application/json",
    },
    body: JSON.stringify(query),
  })
    .then((res) => {
      if (!res.ok) throw new Error("Failed to fetch user emails");
      return res.json();
    })
    .then((data) => {
      const cont = document.getElementById("autocomplete-email");
      if (data.length === 0) {
        cont.classList.add("hidden");
        cont.innerHTML = "";
        return;
      }

      cont.classList.remove("hidden");
      cont.innerHTML = "";
      for (const email of data) {
        cont.insertAdjacentHTML("beforeend", email_cont(email));
      }
    })
    .catch((err) => {
      console.error("Autocomplete error:", err);
    });
}

async function copyLink() {
  try {
    const role = document.getElementById("role-val").value;
    const url = window.location.pathname.split("/");
    const whiteboardID = url[url.length - 1];

    const response = await fetch("/WhiteBoard/GetInvitationLink", {
      method: "POST",
      headers: {
        "X-Requested-With": "XMLHttpRequest",
        "Content-Type": "application/json",
      },
      body: JSON.stringify({
        role: role,
        whiteboardID: whiteboardID,
      }),
    });
    const data = await response.json();

    if (data.link) {
      await navigator.clipboard.writeText(data.link.result);
      closeInvitePopUp();
      alert("Invitation link copied to clipboard!");
    } else {
      alert("Failed to get the invitation link.");
    }
  } catch (error) {
    console.error("Error copying link:", error);
    alert("Something went wrong.");
  }
}
