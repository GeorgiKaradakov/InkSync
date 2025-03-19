import {
  options,
  color,
  changeSize,
  drawPoints,
  updateCursor,
} from "./utils.js";

function getIdFromUrl() {
  const urlSegments = window.location.pathname.split("/");
  return urlSegments[urlSegments.length - 1];
}

const whiteboardID = getIdFromUrl();
const connection = new signalR.HubConnectionBuilder()
  .withUrl(`http://localhost:5170/whiteboard-hub`)
  .configureLogging(signalR.LogLevel.Information)
  .build();

async function connect() {
  try {
    let userName = window.prompt("Enter username: ");
    if (userName) sessionStorage.setItem("userName", userName);

    await connection.start();
    console.log(`client has joined with id = ${whiteboardID}`);
  } catch (err) {
    console.log("Connection with websockets failed: ", err);
    setTimeout(connect, 5000);
  }
}

connection.on("ReceiveFreeHandDrawing", (stroke, color, size) => {
  const ctx = document.getElementById("whiteboard-canvas").getContext("2d");
  let prevSize = options.size;

  changeSize(size);
  drawPoints(ctx, stroke, color, options);
  changeSize(prevSize);
});

connection.on("ReceiveFullBoard", (allStrokes) => {
  const ctx = document.getElementById("whiteboard-canvas").GetContext("2d");
  let prevSize = options.size;

  allStrokes.forEach((stroke) => {
    changeSize(stroke.BrushSize);
    drawPoints(ctx, stroke.Points, stroke.Color, options.size);
  });
  changeSize(prevSize);
});

connection.on("ReceiveMouseCoordiantes", (userName, mx, my) => {
  if (userName !== sessionStorage.getItem("userName")) {
    updateCursor(userName, mx, my);
  }
});

let lastSend = Date.now();

export async function SendMouseCoordinates(userName, mx, my) {
  const now = Date.now();
  if (now - lastSend < 125) return;

  lastSend = now;
  try {
    if (connection.state == signalR.HubConnectionState.Connected) {
      await connection.invoke("SendMouseCoordinates", userName, mx, my);
    }
  } catch (err) {
    console.log(err);
  }
}

export async function SendFreeHandDrawing(points) {
  try {
    if (
      connection.state == signalR.HubConnectionState.Connected &&
      points.length > 0
    ) {
      await connection
        .invoke(
          "SendFreeHandDrawing",
          whiteboardID,
          points,
          color,
          parseInt(options.size),
        )
        .catch((err) =>
          console.log("Something is wrong with the websockets: ", err),
        );
    }
  } catch (error) {
    console.log(error);
  }
}

connect();
