import { getStroke } from "https://cdn.skypack.dev/perfect-freehand";
import { getSvgPathFromStroke } from "./utils.js";

let isMouseDown = false;
let color = "#000000";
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

  canvas.addEventListener("mousedown", (e) => {
    isMouseDown = true;
    points.push({ x: e.x, y: e.y, pressure: 0.5 });
  });

  canvas.addEventListener("mouseup", () => {
    isMouseDown = false;
    if (points.length == 1) {
      drawPoints(ctx, points, color, options);
    }
    points = [];
  });

  canvas.addEventListener("mousemove", (e) => {
    if (isMouseDown) {
      points.push({ x: e.x, y: e.y, pressure: 0.5 });
      drawPoints(ctx, points, color, options);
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
