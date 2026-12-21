const WIDTH = 720;
const HEIGHT = 1280;
const FONT = "system-ui, 'Segoe UI Emoji', 'Apple Color Emoji', 'Noto Color Emoji', 'Noto Sans TC', 'Microsoft JhengHei', sans-serif";

let canvas;
let context;

function ensure() {
  if (context) return;
  canvas = document.querySelector("#screen");
  context = canvas.getContext("2d");
  fit();
  addEventListener("resize", fit);
}

function fit() {
  const stage = canvas.parentElement;
  const scale = Math.min(stage.clientWidth / WIDTH, stage.clientHeight / HEIGHT);
  const ratio = devicePixelRatio || 1;
  canvas.style.width = `${WIDTH * scale}px`;
  canvas.style.height = `${HEIGHT * scale}px`;
  canvas.width = Math.round(WIDTH * scale * ratio);
  canvas.height = Math.round(HEIGHT * scale * ratio);
  context.setTransform(canvas.width / WIDTH, 0, 0, canvas.height / HEIGHT, 0, 0);
}

const rgba = (r, g, b, a) => `rgba(${r},${g},${b},${a / 255})`;

export function clear(r, g, b, a) {
  ensure();
  context.fillStyle = rgba(r, g, b, a);
  context.fillRect(0, 0, WIDTH, HEIGHT);
}

export function fillRect(x, y, width, height, r, g, b, a, radius) {
  ensure();
  context.fillStyle = rgba(r, g, b, a);
  context.beginPath();
  context.roundRect(x, y, width, height, radius);
  context.fill();
}

export function text(value, x, y, size, r, g, b, a) {
  ensure();
  context.save();
  context.globalAlpha = a / 255;
  context.fillStyle = rgba(r, g, b, 255);
  context.font = `${size}px ${FONT}`;
  context.textAlign = "center";
  context.textBaseline = "middle";
  context.fillText(value, x, y);
  context.restore();
}

export function onFrame(frame) {
  let active = true;
  let id = requestAnimationFrame(function tick(time) {
    frame(time);
    if (active) id = requestAnimationFrame(tick);
  });
  return { dispose() { active = false; cancelAnimationFrame(id); } };
}

export function onPointer(tap) {
  ensure();
  const listener = event => {
    event.preventDefault();
    const box = canvas.getBoundingClientRect();
    tap((event.clientX - box.left) * WIDTH / box.width, (event.clientY - box.top) * HEIGHT / box.height);
  };
  canvas.addEventListener("pointerdown", listener);
  return { dispose() { canvas.removeEventListener("pointerdown", listener); } };
}
