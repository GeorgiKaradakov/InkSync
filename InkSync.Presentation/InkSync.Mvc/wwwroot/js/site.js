//my whiteboards js
function toggleSideBar() {
  const sidebar = document.getElementById("sidebar");
  const text_elems = document.querySelectorAll(".side-text");
  const toggle_btn = document.getElementById("toggle-btn");
  const sections = document.querySelectorAll("section");
  const sections_cont = document.getElementById("sections-cont");

  if (sidebar.classList.contains("w-16")) {
    sidebar.classList.remove("w-16");
    sidebar.classList.add("w-1/5");
  } else {
    sidebar.classList.remove("w-1/5");
    sidebar.classList.add("w-16");
  }

  toggle_btn.classList.toggle("left-1/3");
  toggle_btn.classList.toggle("left-0");
  sections_cont.classList.toggle("pl-8");

  sections_cont.querySelectorAll("svg").forEach((el) => {
    el.classList.toggle("m-auto");
  });

  sections.forEach((element) => {
    element.classList.toggle("pl-8");
  });

  text_elems.forEach((element) => {
    element.classList.toggle("hidden");
  });
}
