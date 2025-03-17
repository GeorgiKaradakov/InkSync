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
  setLastMousePos,
  setMousePos,
  mouse,
  addMouseCoords,
  mouseCoords,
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
    setLastMousePos(mouse.X, mouse.Y);
    const mousePos = getPoint(canvas, e);
    setMousePos(mousePos.x, mousePos.y);
    addMouseCoords(mouse.X, mouse.Y);
    // SendMouseCoordinates(sessionStorage.getItem("userName"), mouse.X, mouse.Y);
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

  //Set mouse location on interval
  setInterval(() => {
    SendMouseCoordinates(sessionStorage.getItem("userName"), mouseCoords);
  }, 1000 / 8);
});
