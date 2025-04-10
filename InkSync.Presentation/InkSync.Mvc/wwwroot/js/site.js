//whiteboards js
document.addEventListener("DOMContentLoaded", () => {
  if (localStorage.getItem("sidebar-state") === "collapsed") {
    toggleSideBar();
  }

  const currentPath = window.location.pathname.split("/");
  const path = currentPath[currentPath.length - 2];
  document.querySelectorAll(".side-text").forEach((el) => {
    const text = el.textContent;
    const textPath = text.split(" ").join("");
    if (
      !["InkSync", "Workspace", "Account"].find((element) => {
        element === text;
      }) &&
      textPath === path
    ) {
      el.classList.add("text-white");
      const parent = el.parentNode;
      parent.classList.add("bg-indigo-600");
      parent.querySelector("svg").setAttribute("stroke", "#ffffff");
    }
  });
});

function toggleSideBar() {
  const sidebar = document.getElementById("sidebar");
  const text_elems = document.querySelectorAll(".side-text");
  const toggle_btn = document.getElementById("toggle-btn");
  const sections = document.querySelectorAll("section");
  const sections_cont = document.getElementById("sections-cont");
  const user_cont = document.getElementById("user-cont");
  const is_collapsing = sidebar.classList.contains("w-1/5");

  localStorage.setItem("sidebar-state", is_collapsing ? "collapsed" : "open");

  sidebar.classList.toggle("w-1/5");
  sidebar.classList.toggle("min-xl:max-2xl:w-2/5");
  sidebar.classList.toggle("w-20");

  user_cont.classList.toggle("px-2");
  toggle_btn.classList.toggle("left-1/3");
  toggle_btn.classList.toggle("left-0");
  sections_cont.classList.toggle("p-8");
  sections_cont.classList.toggle("px-3");

  document.querySelectorAll("svg").forEach((el) => {
    el.classList.toggle("m-auto");

    if (el.hasAttribute("data-user-icon")) {
      el.parentNode.classList.toggle("ml-10");
      el.parentNode.classList.toggle("m-auto");

      if (is_collapsing) {
        el.setAttribute("width", "36");
        el.setAttribute("height", "36");
      } else {
        el.setAttribute("width", "46");
        el.setAttribute("height", "46");
      }
    }
  });

  sections.forEach((element) => {
    element.classList.toggle("pt-20");
  });

  if (is_collapsing) {
    document.querySelectorAll(".side-text").forEach((el) => {
      el.classList.add("opacity-0");
    });

    setTimeout(() => {
      text_elems.forEach((element) => {
        element.classList.add("hidden");
      });
    }, 100);
  } else {
    document.querySelectorAll(".side-text").forEach((el) => {
      el.classList.remove("opacity-0");
    });

    setTimeout(() => {
      text_elems.forEach((element) => {
        element.classList.remove("hidden");
      });
    }, 50);
  }
}
