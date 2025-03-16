import {
  toolUsed,
  color,
  options,
  setUpCanvas,
  drawPoints,
  setUpColorPicker,
  checkWhichToolIsInUse,
} from "./utils.js";

let isMouseDown = false;
let points = [];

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
          drawPoints(ctx, points, color, options);
          break;

        default:
          break;
      }
    }
  });
});
