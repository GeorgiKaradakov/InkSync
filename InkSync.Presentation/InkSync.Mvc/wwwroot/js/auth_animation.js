document.addEventListener("DOMContentLoaded", () => {
  const formCont = document.getElementById("form-cont");
  const picCont = document.getElementById("pic-cont");
  const inputs_cont = document.querySelector("form");
  const redirect_cont = document.getElementById("redirect-cont");
  const terms_conds = document.getElementById("terms-conds");
  const auth_form = document.getElementById("auth-form");
  let isSwitched = false;

  formCont.addEventListener("click", (e) => {
    if (!e.target || e.target.id != "switch-btn") return;

    isSwitched = !isSwitched;

    formCont.classList.toggle("-translate-x-full", isSwitched);
    picCont.classList.toggle("translate-x-full", isSwitched);

    setTimeout(() => {
      if (isSwitched) {
        formCont.classList.add("-translate-x-full");
        picCont.classList.add("translate-x-full");

        formCont.querySelector("h1").innerText = "Enter InkSync";
        inputs_cont
          .querySelectorAll(
            "input[type=text], input[type=Email], input[type=Password]",
          )
          .forEach((el) => {
            const val = el.getAttribute("name");
            if (val != "Email" && val != "Password") {
              el.classList.add("hidden");
            }
          });

        auth_form.action = "Auth/Login";
        formCont.querySelector("p").innerHTML =
          `Don't have an account?<a id="switch-btn" class="ml-2 text-purple-400 font-bold hover:cursor-pointer underline">Register</a>`;
        terms_conds.innerText = "Remember me";
        terms_conds.classList.add("font-bold");
        inputs_cont.querySelector("input[type=Submit]").value = "Log In";
        auth_form
          .querySelectorAll("input[type=checkbox], input[type=hidden]")
          .forEach((item) => {
            item.name = "RememberMe";
          });
      } else {
        formCont.classList.remove("-translate-x-full");
        picCont.classList.remove("translate-x-full");

        formCont.querySelector("h1").innerText = "Create an account";
        inputs_cont
          .querySelectorAll(
            "input[type=text], input[type=Email], input[type=Password]",
          )
          .forEach((el) => {
            const val = el.value.trim();
            if (val != "Email" && val != "Password") {
              el.classList.remove("hidden");
            }
          });

        auth_form.action = "Auth/Register";
        formCont.querySelector("p").innerHTML =
          `Already have an account?<a id="switch-btn" class="ml-2 text-purple-400 font-bold hover:cursor-pointer underline">Log In</a>`;
        terms_conds.innerHTML = `I agree to the <a class="text-purple-400 font-bold hover:cursor-pointer underline">Terms & Conditions</a>`;
        terms_conds.classList.remove("font-bold");
        inputs_cont.querySelector("input[type=submit]").value =
          "Create Account";
        auth_form
          .querySelectorAll("input[type=checkbox], input[type=hidden]")
          .forEach((item) => {
            item.name = "AgreeTermsAndConditions";
          });
      }
    }, 250);
  });
});
