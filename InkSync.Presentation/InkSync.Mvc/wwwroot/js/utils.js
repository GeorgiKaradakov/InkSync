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

export let cursors = {};
let cursorTargets = {};
export let color = "#000000";
export let toolUsed = "";
export let options = {
  size: 10,
  thinning: 0.5,
  smoothing: 1.0,
  streamline: 0.5,
};

export function updateCursor(userName, mx, my) {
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
    cursorTargets[userName] = {
      x: 0,
      y: 0,
    };
  }

  cursorTargets[userName].x = mx;
  cursorTargets[userName].y = my;
}

export function animateCursor() {
  if (!cursors) return;
  for (const userName in cursors) {
    const cursor = cursors[userName];
    const target = cursorTargets[userName];

    if (!cursor || !target) continue;

    const currentPosX = parseFloat(cursor.dataset.x) || 0;
    const currentPosY = parseFloat(cursor.dataset.y) || 0;

    const lerpFactor = 0.2;
    const newX = currentPosX + (target.x - currentPosX) * lerpFactor;
    const newY = currentPosY + (target.y - currentPosY) * lerpFactor;

    cursor.style.top = `${newY}px`;
    cursor.style.left = `${newX}px`;

    cursor.dataset.x = newX;
    cursor.dataset.y = newY;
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
  // ctx.fillStyle = color;
  // ctx.fill(new Path2D(getSvgPathFromStroke(getStroke(points, options))));
  const stroke = getStroke(points, options);
  const path = new Path2D(getSvgPathFromStroke(stroke));

  ctx.fillStyle = color;
  for (let i = 0; i < 3; i++) {
    ctx.save();
    ctx.translate(Math.random() * 1.5 - 0.75, Math.random() * 1.5 - 0.75); // Slight jitter
    ctx.fill(path);
    ctx.restore();
  }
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
