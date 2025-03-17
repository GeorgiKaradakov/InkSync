import { getStroke } from "https://cdn.skypack.dev/perfect-freehand";
import { toolOptions } from "./optionsHtml.js";

function getSvgPathFromStroke(stroke) {
  if (!stroke.length) return "";

  const d = stroke.reduce(
    (acc, [x0, y0], i, arr) => {
      const [x1, y1] = arr[(i + 1) % arr.length];
      acc.push(x0, y0, (x0 + x1) / 2, (y0 + y1) / 2);
      return acc;
    },
    ["M", ...stroke[0], "Q"],
  );

  d.push("Z");
  return d.join(" ");
}

function setUpSizeControlFreeHand() {
  const btnIncrease = document.getElementById("btn-inc");
  const numericInput = document.getElementById("numeric-input");
  const btnDecrease = document.getElementById("btn-dec");

  const max = 100;
  const min = 2;
  const step = 1;

  function updateVal(change) {
    let currVal = parseInt(numericInput.value) || min;
    let newVal = currVal + change;

    if (min <= newVal && newVal <= max) numericInput.value = newVal;
    changeSize(numericInput.value);
  }

  btnIncrease.addEventListener("click", () => {
    updateVal(step);
  });

  btnDecrease.addEventListener("click", () => {
    updateVal(-step);
  });

  numericInput.addEventListener("change", (e) => {
    let val = parseInt(e.target.value);
    if (isNaN(val) || val < min) numericInput.value = min;
    else if (val > max) numericInput.value = max;

    changeSize(numericInput.value);
  });
}

let cursorTrails = {};

export let cursors = {};
export let color = "#000000";
export let mouseCoords = [];
export let toolUsed = "";
export let mouse = {
  X: 0,
  Y: 0,
  lastX: 0,
  lastY: 0,
};
export let options = {
  size: 10,
  thinning: 0.5,
  smoothing: 1.0,
  streamline: 0.5,
};

export function addMouseCoords(mx, my) {
  mouseCoords.push({ x: mx, y: my });
}

export function updateCursor(userName, points) {
  let cursor = cursors[userName];
  if (!cursor) {
    cursor = document.createElement("div");

    cursor.classList.add(
      "absolute",
      "w-[30px]",
      "h-[30px]",
      "flex",
      "flex-col",
      "justify-center",
      "items-center",
      "animate-cursor",
    );

    cursor.innerHTML = `
      <img src="/assets/cursor.png" alt="cursor">
      <p class="relative left-10/11 -top-3 text-sm text-neutral-300 font-bold">${userName}</p>
    `;

    document.body.appendChild(cursor);
    cursors[userName] = cursor;
    cursorTrails[userName] = [];
  }

  cursorTrails[userName] = [...points];

  // cursors[userName].style.top = `${my}px`;
  // cursors[userName].style.left = `${mx}px`;
}

export function animateCursor() {
  for (const userName in cursorTrails) {
    const cursor = cursors[userName];
    const trail = cursorTrails[userName];

    if (!cursor || trail.length === 0) continue;
    const delay = 0.5;
    const delayInd = Math.max(0, trail.length - delay);
    const pos = trail[delayInd];

    if (pos) {
      cursor.style.left = `${pos.x}px`;
      cursor.style.top = `${pos.y}px`;
    }

    if (trail.length > 1) {
      trail.shift();
    }
  }

  requestAnimationFrame(animateCursor);
}

export function changeSize(size) {
  options.size = size;
}

export function setUpCanvas() {
  const canvas = document.getElementById("whiteboard-canvas");
  canvas.width = window.innerWidth;
  canvas.height = window.innerHeight;
  return canvas;
}

export function drawPoints(ctx, points, color, options) {
  ctx.fillStyle = color;
  ctx.fill(new Path2D(getSvgPathFromStroke(getStroke(points, options))));
}

export function setMousePos(X, Y) {
  mouse.X = X;
  mouse.Y = Y;
}

export function setLastMousePos(lastX, lastY) {
  mouse.lastX = lastX;
  mouse.lastY = lastY;
}

export function getPoint(canvas, event) {
  const rect = canvas.getBoundingClientRect();
  return {
    x: (event.clientX - rect.left) * (canvas.width / rect.width),
    y: (event.clientY - rect.top) * (canvas.height / rect.height),
    pressure: 0.5,
  };
}

export function setUpColorPicker() {
  const colorsContainer = document.getElementById("colors");
  const pickedColorBox = document.querySelector("#picked-color div");

  colorsContainer.addEventListener("click", (event) => {
    if (
      event.target !== colorsContainer &&
      event.target.classList.contains("rounded-lg")
    ) {
      color = window.getComputedStyle(event.target).backgroundColor;
      pickedColorBox.style.backgroundColor = color;
    }
  });
}

export function checkWhichToolIsInUse() {
  const radioButtons = document.querySelectorAll(
    "#options input[type='radio']",
  );
  const pickedToolCont = document.getElementById("picked-option-icon");
  const pickedToolOptions = document.getElementById("picked-tool-options");

  radioButtons.forEach((radio) => {
    radio.addEventListener("change", () => {
      if (radio.checked) {
        toolUsed = radio.value;

        const toolIcon = radio.nextElementSibling.querySelector("img");

        if (toolIcon) {
          pickedToolCont.innerHTML = "";
          const clonedIcon = toolIcon.cloneNode(true);
          clonedIcon.classList.add("w-[35px]", "h-[35px]");
          pickedToolCont.appendChild(clonedIcon);
        }

        // show options for the tool
        pickedToolOptions.innerHTML = toolOptions[toolUsed];

        // set up eventlistenners for different tools
        if (toolUsed === "freehand") setUpSizeControlFreeHand();
      }
    });
  });
}
