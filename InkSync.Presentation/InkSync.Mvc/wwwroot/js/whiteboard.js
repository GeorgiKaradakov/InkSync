import { SendFreeHandDrawing, SendMouseCoordinates } from "./client.js";
import {
  toolUsed,
  color,
  options,
  setUpCanvas,
  drawPoints,
  getPoint,
  setUpColorPicker,
  checkWhichToolIsInUse,
  animateCursor,
} from "./utils.js";

let isMouseDown = false;
let points = [];

document.addEventListener("DOMContentLoaded", () => {
  const canvas = setUpCanvas();
  const ctx = canvas.getContext("2d");

  setUpColorPicker();
  checkWhichToolIsInUse();

  canvas.addEventListener("mousedown", (e) => {
    isMouseDown = true;
    switch (toolUsed) {
      case "freehand":
        points.push(getPoint(canvas, e));
        break;

      default:
        break;
    }
  });

  canvas.addEventListener("mouseup", () => {
    isMouseDown = false;

    switch (toolUsed) {
      case "freehand":
        if (points.length == 1) {
          drawPoints(ctx, points, color, options);
        }
        SendFreeHandDrawing(points);
        points = [];
        break;

      default:
        break;
    }
  });

  canvas.addEventListener("mousemove", (e) => {
    const mousePos = getPoint(canvas, e);
    SendMouseCoordinates(
      sessionStorage.getItem("userName"),
      mousePos.x,
      mousePos.y,
    );
    if (isMouseDown) {
      switch (toolUsed) {
        case "freehand":
          points.push(mousePos);
          drawPoints(ctx, points, color, options);
          break;

        default:
          break;
      }
    }
  });

  requestAnimationFrame(animateCursor);
});
