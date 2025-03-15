import { getStroke } from "https://cdn.skypack.dev/perfect-freehand";
import { getSvgPathFromStroke } from "./utils.js";

let isMouseDown = false;
let color = "#000000";
let toolUsed = "none";
let points = [];
let options = {
  size: 10,
  thinning: 0.5,
  smoothing: 0.5,
  streamline: 0.5,
};

document.addEventListener("DOMContentLoaded", () => {
  const canvas = setUpCanvas();
  const ctx = canvas.getContext("2d");

  setUpColorPicker();
  checkWhichToolIsInUse();

  document.addEventListener("mousedown", (e) => {
    isMouseDown = true;
    switch (toolUsed) {
      case "freehand":
        points.push({ x: e.x, y: e.y, pressure: 0.5 });
        break;

      default:
        break;
    }
  });

  document.addEventListener("mouseup", () => {
    isMouseDown = false;

    switch (toolUsed) {
      case "freehand":
        if (points.length == 1) {
          drawPoints(ctx, points, color, options);
        }
        points = [];
        break;

      default:
        break;
    }
  });

  document.addEventListener("mousemove", (e) => {
    if (isMouseDown) {
      switch (toolUsed) {
        case "freehand":
          points.push({ x: e.x, y: e.y, pressure: 0.5 });
          points.push({ x: e.x, y: e.y, pressure: 0.5 });
          drawPoints(ctx, points, color, options);
          break;

        default:
          break;
      }
    }
  });
});

function setUpCanvas() {
  const canvas = document.getElementById("whiteboard-canvas");
  canvas.width = window.innerWidth;
  canvas.height = window.innerHeight;
  return canvas;
}

function drawPoints(ctx, points, color, options) {
  ctx.fillStyle = color;
  ctx.fill(new Path2D(getSvgPathFromStroke(getStroke(points, options))));
}

function setUpColorPicker() {
  const colorsContainer = document.getElementById("colors");
  const pickedColorBox = document.querySelector("#picked-color div");

  colorsContainer.addEventListener("click", (event) => {
    if (
      event.target !== colorsContainer &&
      event.target.classList.contains("rounded-lg")
    ) {
      color = window.getComputedStyle(event.target).backgroundColor;
      pickedColorBox.style.backgroundColor = color;
      console.log("New Selected Color:", color);
    }
  });
}

function checkWhichToolIsInUse() {
  const radioButtons = document.querySelectorAll(
    "#options input[type='radio']",
  );

  // Attach an event listener to each radio button
  radioButtons.forEach((radio) => {
    console.log(radio);
    radio.addEventListener("change", () => {
      if (radio.checked) {
        toolUsed = radio.value;
        console.log("Selected Tool:", toolUsed);
      }
    });
  });
}
