const root = document.querySelector("[data-experience]");
const scene = JSON.parse(root.querySelector("[data-presentation]").textContent);
const animation = root.dataset.experience === "animation";
const captions = ["ref", "heading", "caption", "detail"].map(key => root.querySelector("[data-" + key + "]"));
const chapters = [...root.querySelectorAll("[data-chapter]")];
const hotspots = [...root.querySelectorAll("[data-hotspot]")];
const roomImages = [...root.querySelectorAll("[data-room-image]")];
const companion = root.querySelector("[data-companion]");
const play = root.querySelector("[data-play]");
const position = root.querySelector("[data-position]");
const time = root.querySelector("[data-time]");
const motion = matchMedia("(prefers-reduced-motion: reduce)");
let active = -1;
let elapsed = 0;
let started = 0;
let frame = null;

function select(index) {
  if (index === active) return;
  active = index;
  const station = scene.stations[index];
  root.dataset.active = String(index);
  root.style.setProperty("--view-pan", String(station.x / 5));
  [station.ref, station.label, station.caption, station.detail].forEach((text, i) => {
    captions[i].textContent = text;
  });
  chapters.forEach((button, i) => button.setAttribute("aria-pressed", String(i === index)));
  hotspots.forEach((button, i) => button.setAttribute("aria-pressed", String(i === index)));
  roomImages.forEach((image, i) => { image.hidden = i !== index; });
  const next = new URL(companion.href);
  next.searchParams.set("station", station.id);
  companion.href = next.href;
}

function clock(seconds) {
  return "0:" + String(Math.floor(seconds)).padStart(2, "0");
}

function seek(value) {
  elapsed = Math.max(0, Math.min(value, scene.duration));
  const index = scene.stations.findLastIndex(station => station.time <= elapsed);
  select(index);
  if (animation) {
    position.value = String(elapsed);
    time.textContent = clock(elapsed) + " / " + clock(scene.duration);
    const from = scene.stations[index];
    const to = scene.stations[index + 1] ?? { time: scene.duration, marker: scene.markerEnd };
    const ratio = (elapsed - from.time) / (to.time - from.time);
    const marker = motion.matches ? from.marker : from.marker + (to.marker - from.marker) * ratio;
    root.style.setProperty("--marker-x", String(marker));
    root.style.setProperty("--camera-x", String(scene.cameraStart + (scene.cameraEnd - scene.cameraStart) * elapsed / scene.duration));
  }
}

function pause() {
  if (frame !== null) cancelAnimationFrame(frame);
  frame = null;
  if (play) play.textContent = elapsed >= scene.duration ? "Replay" : "Play";
}

function advance(now) {
  seek((now - started) / 1000);
  if (elapsed >= scene.duration) pause();
  else frame = requestAnimationFrame(advance);
}

function choose(index) {
  pause();
  if (animation) seek(scene.stations[index].time);
  else select(index);
}

chapters.forEach((button, index) => button.addEventListener("click", () => choose(index)));
hotspots.forEach((button, index) => button.addEventListener("click", () => choose(index)));
play?.addEventListener("click", () => {
  if (frame !== null) {
    pause();
    return;
  }
  if (elapsed >= scene.duration) seek(0);
  started = performance.now() - elapsed * 1000;
  play.textContent = "Pause";
  frame = requestAnimationFrame(advance);
});
position?.addEventListener("input", () => {
  pause();
  seek(Number(position.value));
});
const requested = new URLSearchParams(location.search).get("station");
choose(Math.max(0, scene.stations.findIndex(station => station.id === requested)));
