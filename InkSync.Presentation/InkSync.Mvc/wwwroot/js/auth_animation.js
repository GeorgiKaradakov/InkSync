document.addEventListener("DOMContentLoaded", () => {
  bindAuthFormLogic();
});

// function bindAuthFormLogic() {
//   const formPicCont = document.getElementById("form-pic-cont");
//   const formCont = formPicCont.querySelector("#form-cont");
//   const authForm = formPicCont.querySelector("#auth-form");
//
//   // === SUBMIT HANDLER ===
//   authForm.addEventListener("submit", async (e) => {
//     e.preventDefault();
//     const url = authForm.action;
//     const formData = new FormData(authForm);
//
//     try {
//       const response = await fetch(url, {
//         method: "POST",
//         body: formData,
//         headers: {
//           "X-Requested-With": "XMLHttpRequest",
//         },
//       });
//
//       if (response.redirected) {
//         window.location.href = response.url;
//         return;
//       }
//
//       const html = await response.text();
//       const doc = new DOMParser().parseFromString(html, "text/html");
//       const newFormPicCont = doc.getElementById("form-pic-cont");
//
//       if (newFormPicCont) {
//         formPicCont.replaceWith(newFormPicCont);
//         bindAuthFormLogic(); // 🔁 rebind everything
//
//         const regErrorElem = document.getElementById("has-register-errors");
//         const logErrorElem = document.getElementById("has-login-errors");
//
//         const regError = regErrorElem?.value === "true";
//         const logError = logErrorElem?.value === "true";
//
//         if (!regError && logError) {
//           setTimeout(() => {
//             toggleAnimation(isSwitched); // ✅ guaranteed to be defined
//           }, 200);
//         }
//       } else {
//         console.warn("Could not find #form-pic-cont in response.");
//       }
//     } catch (error) {
//       console.error("Form submission failed:", error);
//     }
//   });
//
//   // === SWITCH HANDLER ===
//   formCont.addEventListener("click", (e) => {
//     if (!e.target || e.target.id !== "switch-btn") return;
//     toggleAnimation(isSwitched);
//   });
// }

function bindAuthFormLogic(forceLoginSwitch = false) {
  const formPicCont = document.getElementById("form-pic-cont");
  const formCont = formPicCont.querySelector("#form-cont");
  const authForm = formPicCont.querySelector("#auth-form");

  let isSwitched = { value: false };

  if (!formCont || !authForm) return;

  // === SUBMIT HANDLER ===
  authForm.addEventListener("submit", async (e) => {
    e.preventDefault();
    const url = authForm.action;
    const formData = new FormData(authForm);

    try {
      const response = await fetch(url, {
        method: "POST",
        body: formData,
        headers: {
          "X-Requested-With": "XMLHttpRequest",
        },
      });

      if (response.redirected) {
        window.location.href = response.url;
        return;
      }

      const html = await response.text();
      const doc = new DOMParser().parseFromString(html, "text/html");
      const newFormPicCont = doc.getElementById("form-pic-cont");

      if (newFormPicCont) {
        formPicCont.replaceWith(newFormPicCont);

        const regErrorElem = newFormPicCont.querySelector(
          "#has-register-errors",
        );
        const logErrorElem = newFormPicCont.querySelector("#has-login-errors");

        const regError = regErrorElem?.value === "true";
        const logError = logErrorElem?.value === "true";

        const shouldSwitch = !regError && logError;

        console.log(shouldSwitch);

        // 🔁 now rebind and let it run the animation inside it if needed
        bindAuthFormLogic(shouldSwitch);
      } else {
        console.warn("Could not find #form-pic-cont in response.");
      }
    } catch (error) {
      console.error("Form submission failed:", error);
    }
  });

  // === SWITCH HANDLER ===
  formCont.addEventListener("click", (e) => {
    if (!e.target || e.target.id !== "switch-btn") return;
    toggleAnimation(isSwitched);
  });

  // 🔥 Optional switch to login if told
  if (forceLoginSwitch) {
    setTimeout(() => {
      toggleAnimation(isSwitched);
    }, 50);
  }
}

function toggleAnimation(isSwitched) {
  const formCont = document.getElementById("form-cont");
  const picCont = document.getElementById("pic-cont");
  const authForm = document.getElementById("auth-form");
  const termsConds = document.getElementById("terms-conds");
  const inputs_cont = authForm;

  isSwitched.value = !isSwitched.value;

  formCont.classList.toggle("-translate-x-full", isSwitched.value);
  picCont.classList.toggle("translate-x-full", isSwitched.value);

  setTimeout(() => {
    const isLogin = isSwitched.value;

    formCont.querySelector("h1").innerText = isLogin
      ? "Enter InkSync"
      : "Create an account";
    authForm.action = isLogin ? "Auth/Login" : "Auth/Register";
    termsConds.innerHTML = isLogin
      ? "Remember me"
      : `I agree to the <a class="text-indigo-500 font-bold hover:cursor-pointer underline">Terms & Conditions</a>`;
    termsConds.classList.toggle("font-bold", isLogin);
    inputs_cont.querySelector("input[type=submit]").value = isLogin
      ? "Log In"
      : "Create Account";

    inputs_cont
      .querySelectorAll('[data-auth="register-only"]')
      .forEach((el) => {
        el.parentNode.classList.toggle("hidden", isLogin);
        el.toggleAttribute("disabled", isLogin);
      });

    inputs_cont.querySelectorAll('[data-auth="login-only"]').forEach((el) => {
      el.parentNode.classList.toggle("hidden", !isLogin);
      el.toggleAttribute("disabled", !isLogin);
    });

    authForm
      .querySelectorAll("input[type=checkbox], input[type=hidden]")
      .forEach((el) => {
        el.name = isLogin ? "RememberMe" : "AgreeTermsAndConditions";
      });

    formCont.querySelector("p").innerHTML = isLogin
      ? `Don't have an account?<a id="switch-btn" class="ml-2 text-indigo-500 font-bold hover:cursor-pointer underline">Register</a>`
      : `Already have an account?<a id="switch-btn" class="ml-2 text-indigo-500 font-bold hover:cursor-pointer underline">Log In</a>`;
  }, 250);
}

async function handleAuthFormSubmit(event) {
  event.preventDefault(); // Prevent normal form submission

  const form = event.target;
  const formData = new FormData(form);

  // Add returnUrl manually to the FormData
  const returnUrl =
    new URLSearchParams(window.location.search).get("returnUrl") || "/";
  formData.set("Item2.returnUrl", returnUrl);

  try {
    const response = await fetch(form.action, {
      method: "POST",
      body: formData,
    });

    if (response.redirected) {
      window.location.href = response.url;
    } else {
      const html = await response.text();
      document.documentElement.innerHTML = html; // fallback: replace body if needed
    }
  } catch (err) {
    console.error("Login failed", err);
  }
}
